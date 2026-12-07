using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Controls;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Engine;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Экран экзамена на скорость печати (входной — до уроков, итоговый — после), см. HomeViewModel.
/// Технически почти LessonViewModel: тот же LessonRunner/TypingSession поверх фиксированного
/// связного текста (см. RussianExamText/EnglishExamText), но с пустой ErrorTable — коррекция
/// (см. LessonRunner.IsInCorrectionMode) никогда не срабатывает, поэтому здесь её просто нет, как и
/// советов "как заниматься" (это тест, а не урок) — и результат идёт в отдельный IExamAttemptStore,
/// не в IAchievementStore, чтобы не путаться с прогрессом по урокам и не участвовать в их разблокировке.
/// </summary>
public sealed partial class ExamViewModel : ObservableObject
{
    private readonly LessonRunner _runner;
    private readonly TypingSession _examSession = new();
    private readonly ExamStage _stage;
    private readonly Guid _userProfileId;
    private readonly INavigationService _navigationService;
    private readonly IExamAttemptStore _examAttemptStore;
    private readonly IAppSettingsService _appSettings;
    private readonly IErrorSoundPlayer _errorSoundPlayer;
    private readonly ILocalizationService _localization;
    private readonly KeyboardLayout _layout;
    private readonly IReadOnlyList<string> _examLines;
    private string? _renderedLine;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentSpeedText))]
    private double currentSpeed;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentErrorRateText))]
    private double currentErrorRate;

    /// <summary>Последнее нажатие было неверным: символ не принят, ждём правильную клавишу.</summary>
    [ObservableProperty]
    private bool isAwaitingCorrectKey;

    [ObservableProperty]
    private char? nextExpectedChar;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ErrorSoundToggleLabel))]
    private bool errorSoundEnabled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExamProgressText))]
    private double examProgress;

    public ExamViewModel(
        ExamStage stage,
        KeyboardLayout layout,
        IReadOnlyList<string> examLines,
        Guid userProfileId,
        INavigationService navigationService,
        IExamAttemptStore examAttemptStore,
        IAppSettingsService appSettings,
        IErrorSoundPlayer errorSoundPlayer,
        ILocalizationService localization)
    {
        _stage = stage;
        _layout = layout;
        _examLines = examLines;
        _userProfileId = userProfileId;
        _navigationService = navigationService;
        _examAttemptStore = examAttemptStore;
        _appSettings = appSettings;
        _errorSoundPlayer = errorSoundPlayer;
        _localization = localization;
        errorSoundEnabled = appSettings.ErrorSoundEnabled;

        var examLesson = new Lesson
        {
            Number = 0,
            Title = "Exam",
            Goal = "",
            Stage = null,
            Exercises = [new ExerciseUnit(ExerciseKind.TextTyping, "exam", examLines)],
        };
        // repeatFinalExercise: false — экзамен печатается ОДИН раз по фиксированному тексту и должен
        // закончиться, когда текст закончился, а не зациклиться на начало (в отличие от урока, где
        // зацикливание последнего пункта — намеренное поведение, см. LessonRunner).
        _runner = new LessonRunner(examLesson, new ErrorTable([]), repeatFinalExercise: false);

        SyncFromRunner();
    }

    public string HeadingText => _localization.Get(_stage == ExamStage.Initial ? "Str_InitialExamHeading" : "Str_FinalExamHeading");

    public string GoalText => _localization.Get("Str_ExamGoal");

    public string ErrorSoundToggleLabel => _localization.Get(ErrorSoundEnabled ? "Str_ErrorSoundOn" : "Str_ErrorSoundOff");

    public string CurrentSpeedText => $"{CurrentSpeed:0.#} {_localization.Get("Str_StrokesPerMinuteUnit")}";

    public string CurrentErrorRateText => $"{CurrentErrorRate:0.#%}";

    public string ExamProgressText => string.Format(_localization.Get("Str_ExamProgress"), (int)Math.Round(ExamProgress * 100));

    /// <summary>Показывает язык, на который переключит клик — не нуждается в переводе, это имя языка (то же слово в обоих направлениях).</summary>
    public string LanguageToggleLabel => _localization.CurrentLanguage == UiLanguage.Russian ? "English" : "Русский";

    public KeyboardLayout Layout => _layout;

    public ObservableCollection<CharDisplayItem> LineChars { get; } = [];

    /// <summary>Те же объекты, что в <see cref="LineChars"/>, сгруппированные по словам — для переноса строки между словами (см. CharDisplayItem.GroupIntoWords).</summary>
    public ObservableCollection<IReadOnlyList<CharDisplayItem>> LineWords { get; } = [];

    public void HandleTextInput(string text)
    {
        if (text.Length == 0 || !_runner.HasContent)
        {
            return;
        }

        foreach (var typed in text)
        {
            if (!_runner.HasContent)
            {
                break;
            }

            // Управляющие символы (Backspace/Enter/Escape/Tab) приходят тем же TextInput — они не
            // часть текста экзамена и не должны засчитываться как опечатка, см. LessonViewModel.
            if (char.IsControl(typed))
            {
                continue;
            }

            var timestamp = DateTime.UtcNow.Ticks;
            var expected = _runner.CurrentLineText[_runner.CurrentPosition];
            if (typed != expected && ErrorSoundEnabled)
            {
                _errorSoundPlayer.Play();
            }

            _examSession.Record(expected, typed, timestamp);
            _runner.RecordKeystroke(typed, timestamp);
        }

        SyncFromRunner();

        // Текст экзамена конечен и не зацикливается (см. конструктор) — как только он напечатан
        // целиком, экзамен завершается сам, без ожидания клика по "Завершить экзамен" (та кнопка
        // остаётся для добровольного досрочного завершения).
        if (!_runner.HasContent)
        {
            FinishExam();
        }
    }

    private void SyncFromRunner()
    {
        IsAwaitingCorrectKey = _runner.IsAwaitingCorrectKey;
        NextExpectedChar = _runner.HasContent ? _runner.CurrentLineText[_runner.CurrentPosition] : null;
        CurrentSpeed = _examSession.SpeedStrokesPerMinute;
        CurrentErrorRate = _examSession.ErrorRate;
        ExamProgress = _runner.ProgressFraction;

        RefreshLineChars();
    }

    /// <summary>Пересборка только при смене строки, статусы — на месте (см. LessonViewModel.RefreshLineChars).</summary>
    private void RefreshLineChars()
    {
        var line = _runner.CurrentLineText;

        if (_renderedLine != line)
        {
            _renderedLine = line;
            LineChars.Clear();
            foreach (var character in line)
            {
                LineChars.Add(new CharDisplayItem { Character = character, Status = CharStatus.Untyped });
            }

            LineWords.Clear();
            foreach (var word in CharDisplayItem.GroupIntoWords(LineChars))
            {
                LineWords.Add(word);
            }
        }

        for (var i = 0; i < LineChars.Count; i++)
        {
            LineChars[i].Status = StatusAt(i);
        }
    }

    private CharStatus StatusAt(int index)
    {
        if (index < _runner.CurrentPosition)
        {
            return _runner.WasMistakenAt(index) ? CharStatus.Incorrect : CharStatus.Correct;
        }

        if (index == _runner.CurrentPosition)
        {
            return _runner.IsAwaitingCorrectKey ? CharStatus.CursorError : CharStatus.Cursor;
        }

        return CharStatus.Untyped;
    }

    [RelayCommand]
    private void FinishExam()
    {
        var result = new ExamAttemptResult(
            _userProfileId,
            _stage,
            DateTimeOffset.UtcNow,
            _examSession.TotalKeystrokes,
            _examSession.IncorrectKeystrokes,
            _examSession.SpeedStrokesPerMinute);

        _examAttemptStore.Add(result);

        // Замыкание, а не сохранённый объект ExamViewModel — пересдача должна быть СВЕЖИМ прогоном
        // (новый LessonRunner/TypingSession), а не продолжением уже законченной попытки.
        var retryCommand = new RelayCommand(() => _navigationService.NavigateToInstance(
            new ExamViewModel(_stage, _layout, _examLines, _userProfileId, _navigationService, _examAttemptStore, _appSettings, _errorSoundPlayer, _localization)));

        _navigationService.NavigateToInstance(new ExamSummaryViewModel(result, _navigationService, _examAttemptStore, retryCommand, _localization));
    }

    [RelayCommand]
    private void GoBackToList() => _navigationService.NavigateTo<HomeViewModel>();

    [RelayCommand]
    private void ToggleErrorSound()
    {
        ErrorSoundEnabled = !ErrorSoundEnabled;
        _appSettings.SetErrorSoundEnabled(ErrorSoundEnabled);
    }

    [RelayCommand]
    private void ToggleLanguage()
    {
        var next = _localization.CurrentLanguage == UiLanguage.Russian ? UiLanguage.English : UiLanguage.Russian;
        _appSettings.SetLanguageOverride(next);
        _localization.SetLanguage(next);
        OnPropertyChanged(string.Empty);
    }
}
