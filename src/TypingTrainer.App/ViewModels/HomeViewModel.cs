using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>Список уроков Раздела IV книги для текущего профиля — раскладка (RU/EN) берётся из профиля.</summary>
public sealed partial class HomeViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly IAchievementStore _achievementStore;
    private readonly IExamAttemptStore _examAttemptStore;
    private readonly ICurrentUserSession _session;
    private readonly IAppSettingsService _appSettings;
    private readonly IErrorSoundPlayer _errorSoundPlayer;
    private readonly ILocalizationService _localization;
    private readonly Core.Layouts.KeyboardLayout _layout;
    private readonly ErrorTable _errorTable;
    private readonly IReadOnlyList<string> _examLines;

    public HomeViewModel(
        INavigationService navigationService,
        IAchievementStore achievementStore,
        IExamAttemptStore examAttemptStore,
        ICurrentUserSession session,
        IAppSettingsService appSettings,
        IErrorSoundPlayer errorSoundPlayer,
        ILocalizationService localization)
    {
        _navigationService = navigationService;
        _achievementStore = achievementStore;
        _examAttemptStore = examAttemptStore;
        _session = session;
        _appSettings = appSettings;
        _errorSoundPlayer = errorSoundPlayer;
        _localization = localization;

        IReadOnlyList<Lesson> allLessons;
        UiLanguage contentLanguage;
        if (session.CurrentProfile?.PreferredLayoutId == EnglishKeyboardLayout.Id)
        {
            _layout = EnglishKeyboardLayout.Create();
            _errorTable = EnglishErrorTable.Create();
            allLessons = EnglishLessons.All();
            _examLines = EnglishExamText.Lines;
            contentLanguage = UiLanguage.English;
        }
        else
        {
            _layout = RussianKeyboardLayout.Create();
            _errorTable = RussianErrorTable.Create();
            allLessons = RussianLessons.All();
            _examLines = RussianExamText.Lines;
            contentLanguage = UiLanguage.Russian;
        }

        // Урок описан на языке РАСКЛАДКИ (contentLanguage) — если интерфейс сейчас на другом
        // языке, показываем перевод (Lesson.TitleTranslation/GoalTranslation), а не родной текст
        // урока. См. Lesson.TitleTranslation — буквенные обозначения клавиш внутри перевода не
        // переводятся, меняется только описательный текст вокруг них.
        var useTranslation = localization.CurrentLanguage != contentLanguage;

        // "Пройден" = есть попытка с IsPassed (не любая попытка) — иначе ниже урок открывался бы
        // просто за то, что его когда-то начинали, без реального результата (см. LessonAttemptResult).
        var passedLessonNumbers = session.CurrentProfile is null
            ? []
            : achievementStore.GetForProfile(session.CurrentProfile.Id).Where(r => r.IsPassed).Select(r => r.LessonNumber).ToHashSet();
        var nextLesson = allLessons.FirstOrDefault(l => !passedLessonNumbers.Contains(l.Number));
        var nextLessonNumber = nextLesson?.Number;

        // Итоговый экзамен гейтится прохождением ВСЕХ уроков (тот же принцип, что уже используется
        // для блокировки уроков ниже) — в отличие от входного, который сознательно не гейтится
        // ничем (см. комментарий в HomeView.xaml у карточки входного экзамена).
        var allLessonsPassed = allLessons.Count > 0 && allLessons.All(l => passedLessonNumbers.Contains(l.Number));

        Lessons = allLessons
            .Select(lesson =>
            {
                var isLocked = nextLessonNumber is not null && lesson.Number > nextLessonNumber;
                return new LessonListItemViewModel
                {
                    Lesson = lesson,
                    DisplayTitle = useTranslation ? (lesson.TitleTranslation ?? lesson.Title) : lesson.Title,
                    DisplayGoal = useTranslation ? (lesson.GoalTranslation ?? lesson.Goal) : lesson.Goal,
                    IsCompleted = passedLessonNumbers.Contains(lesson.Number),
                    IsNext = lesson.Number == nextLessonNumber,
                    IsLocked = isLocked,
                    LockedReasonText = isLocked
                        ? string.Format(localization.Get("Str_LockedReason"), nextLessonNumber, LessonAttemptResult.PassingErrorRateThreshold * 100)
                        : null,
                };
            })
            .ToList();

        // Считаем пройденными только уроки ТЕКУЩЕГО куррикулума: в табеле профиля могут лежать
        // записи с номерами, которых в нём больше нет (курс переверстали между версиями), и тогда
        // прогресс уезжал бы за 100% ("10 из 9").
        var passedCount = allLessons.Count(l => passedLessonNumbers.Contains(l.Number));
        CourseProgress = allLessons.Count == 0 ? 0.0 : (double)passedCount / allLessons.Count;
        CourseProgressText = string.Format(localization.Get("Str_CourseProgress"), passedCount, allLessons.Count);

        // Точка отсчёта — САМАЯ РАННЯЯ входная попытка (состояние "до обучения"), результат —
        // САМАЯ СВЕЖАЯ итоговая (текущее состояние). Именно эта пара и есть "видеть разницу";
        // брать последнюю входную попытку было бы неверно: пересдав входной экзамен уже после
        // нескольких уроков, учащийся сам бы занизил собственный прогресс. Та же логика, что и в
        // ExamSummaryViewModel — экраны обязаны показывать одно и то же сравнение.
        var examAttempts = session.CurrentProfile is null ? [] : examAttemptStore.GetForProfile(session.CurrentProfile.Id);
        BaselineInitialExam = examAttempts.Where(r => r.Stage == ExamStage.Initial).OrderBy(r => r.CompletedAt).FirstOrDefault();
        LatestFinalExam = examAttempts.Where(r => r.Stage == ExamStage.Final).OrderByDescending(r => r.CompletedAt).FirstOrDefault();

        // Входной и итоговый экзамен теперь в двух РАЗНЫХ карточках экрана (см. HomeView.xaml) —
        // входная, рядом со списком уроков сверху, доступна всегда; итоговая — под списком уроков,
        // видна как заблокированная, пока не пройдены все уроки (IsFinalExamLocked). Раньше был один
        // общий ExamSummaryText для обеих сразу, что и приводило к тому, что оба экзамена
        // показывались вместе в самом начале экрана.
        IsFinalExamLocked = !allLessonsPassed;
        FinalExamLockedReasonText = IsFinalExamLocked ? localization.Get("Str_FinalExamLockedReason") : null;

        InitialExamSummaryText = BaselineInitialExam is null
            ? localization.Get("Str_ExamNotTakenYet")
            : string.Format(localization.Get("Str_ExamInitialOnly"), BaselineInitialExam.SpeedStrokesPerMinute, localization.Get("Str_StrokesPerMinuteUnit"));

        FinalExamSummaryText = BuildFinalExamSummaryText();
    }

    public ExamAttemptResult? BaselineInitialExam { get; }

    public ExamAttemptResult? LatestFinalExam { get; }

    public bool IsFinalExamLocked { get; }

    public bool CanStartFinalExam => !IsFinalExamLocked;

    public string? FinalExamLockedReasonText { get; }

    public string InitialExamSummaryText { get; }

    public string FinalExamSummaryText { get; }

    private string BuildFinalExamSummaryText()
    {
        if (IsFinalExamLocked)
        {
            return FinalExamLockedReasonText!;
        }

        if (LatestFinalExam is null)
        {
            return _localization.Get("Str_ExamReadyForFinal");
        }

        if (BaselineInitialExam is null)
        {
            return string.Format(
                _localization.Get("Str_ExamFinalOnly"),
                LatestFinalExam.SpeedStrokesPerMinute,
                _localization.Get("Str_StrokesPerMinuteUnit"));
        }

        return string.Format(
            _localization.Get("Str_SpeedComparison"),
            BaselineInitialExam.SpeedStrokesPerMinute,
            LatestFinalExam.SpeedStrokesPerMinute,
            _localization.Get("Str_StrokesPerMinuteUnit"),
            ExamComparisonFormatter.FormatSignedPercent(BaselineInitialExam.SpeedStrokesPerMinute, LatestFinalExam.SpeedStrokesPerMinute));
    }

    // _layout.DisplayName (Core) — всегда русский ("Английская (QWERTY)"), т.к. Core не знает про
    // язык интерфейса. Для подстановки в локализованный Subtitle используем свой локализованный
    // ключ, а не значение из Core напрямую, иначе EN-интерфейс показывал бы русское название
    // раскладки посреди английского предложения.
    public string Subtitle => string.Format(
        _localization.Get("Str_Subtitle"),
        _localization.Get(_session.CurrentProfile?.PreferredLayoutId == EnglishKeyboardLayout.Id ? "Str_LayoutNameEn" : "Str_LayoutNameRu"),
        _session.CurrentProfile?.Name);

    public double CourseProgress { get; }

    public string CourseProgressText { get; }

    public IReadOnlyList<LessonListItemViewModel> Lessons { get; }

    /// <summary>Показывает язык, на который переключит клик — не нуждается в переводе, это имя языка (то же слово в обоих направлениях).</summary>
    public string LanguageToggleLabel => _localization.CurrentLanguage == UiLanguage.Russian ? "English" : "Русский";

    [RelayCommand]
    private void ToggleLanguage()
    {
        var next = _localization.CurrentLanguage == UiLanguage.Russian ? UiLanguage.English : UiLanguage.Russian;
        _appSettings.SetLanguageOverride(next);
        _localization.SetLanguage(next);

        // В отличие от LessonViewModel (где пересоздание сбросило бы прогресс попытки), здесь
        // самый простой надёжный способ обновить ВСЁ (включая LockedReasonText во вложенных
        // LessonListItemViewModel, которые сами по себе не ObservableObject) — просто перейти на
        // свежий HomeViewModel: конструктор пересоберёт список уроков и подписи уже на новом языке.
        _navigationService.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private void StartLesson(LessonListItemViewModel? item)
    {
        if (item is null || item.IsLocked || _session.CurrentProfile is null)
        {
            return;
        }

        var lessonViewModel = new LessonViewModel(
            item.Lesson, _layout, _errorTable, _session.CurrentProfile.Id, _navigationService, _achievementStore,
            _appSettings, _errorSoundPlayer, _localization);
        _navigationService.NavigateToInstance(lessonViewModel);
    }

    [RelayCommand]
    private void StartInitialExam() => StartExam(ExamStage.Initial);

    [RelayCommand]
    private void StartFinalExam()
    {
        if (IsFinalExamLocked)
        {
            return;
        }

        StartExam(ExamStage.Final);
    }

    private void StartExam(ExamStage stage)
    {
        if (_session.CurrentProfile is null)
        {
            return;
        }

        var examViewModel = new ExamViewModel(
            stage, _layout, _examLines, _session.CurrentProfile.Id, _navigationService, _examAttemptStore,
            _appSettings, _errorSoundPlayer, _localization);
        _navigationService.NavigateToInstance(examViewModel);
    }

    [RelayCommand]
    private void OpenAchievements() => _navigationService.NavigateTo<AchievementsViewModel>();

    [RelayCommand]
    private void OpenTraining() => _navigationService.NavigateTo<TrainingViewModel>();

    [RelayCommand]
    private void SwitchProfile() => _navigationService.NavigateTo<ProfileSelectionViewModel>();
}
