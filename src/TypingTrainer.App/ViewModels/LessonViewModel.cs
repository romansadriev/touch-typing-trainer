using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Controls;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Content.En;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Engine;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Экран урока: печатаемая строка с подсветкой по символам, визуальная клавиатура, живые
/// метрики (уд/мин, % ошибок), режим "работы над ошибками" — всё поверх <see cref="LessonRunner"/>
/// из Core. По методике книги посимвольная коррекция (backspace) не предусмотрена: неверно
/// напечатанный символ всё равно продвигает курсор вперёд (см. KeystrokeEvent).
/// </summary>
public sealed partial class LessonViewModel : ObservableObject
{
    private readonly Lesson _lesson;
    private readonly ErrorTable _errorTable;
    private readonly LessonRunner _runner;
    private readonly TypingSession _lessonSession = new();
    private readonly INavigationService _navigationService;
    private readonly IAchievementStore _achievementStore;
    private readonly IAppSettingsService _appSettings;
    private readonly IErrorSoundPlayer _errorSoundPlayer;
    private readonly ILocalizationService _localization;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentSpeedText))]
    private double currentSpeed;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentErrorRateText))]
    private double currentErrorRate;

    [ObservableProperty]
    private bool isInCorrectionMode;

    /// <summary>Последнее нажатие было неверным: символ не принят, ждём правильную клавишу.</summary>
    [ObservableProperty]
    private bool isAwaitingCorrectKey;

    [ObservableProperty]
    private char? nextExpectedChar;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ErrorSoundToggleLabel))]
    private bool errorSoundEnabled;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LessonProgressText))]
    private double lessonProgress;

    private readonly Guid _userProfileId;
    private string? _renderedLine;
    private readonly string _leftHomeRow;
    private readonly string _rightHomeRow;
    private readonly UiLanguage _contentLanguage;

    private static readonly Finger[] LeftHandFingers = [Finger.LeftPinky, Finger.LeftRing, Finger.LeftMiddle, Finger.LeftIndex];
    private static readonly Finger[] RightHandFingers = [Finger.RightIndex, Finger.RightMiddle, Finger.RightRing, Finger.RightPinky];

    public LessonViewModel(
        Lesson lesson,
        KeyboardLayout layout,
        ErrorTable errorTable,
        Guid userProfileId,
        INavigationService navigationService,
        IAchievementStore achievementStore,
        IAppSettingsService appSettings,
        IErrorSoundPlayer errorSoundPlayer,
        ILocalizationService localization)
    {
        _lesson = lesson;
        _errorTable = errorTable;
        Layout = layout;
        _runner = new LessonRunner(lesson, errorTable);
        _userProfileId = userProfileId;
        _navigationService = navigationService;
        _achievementStore = achievementStore;
        _appSettings = appSettings;
        _errorSoundPlayer = errorSoundPlayer;
        _localization = localization;
        _contentLanguage = layout.Id == EnglishKeyboardLayout.Id ? UiLanguage.English : UiLanguage.Russian;
        errorSoundEnabled = appSettings.ErrorSoundEnabled;

        // Буквы домашнего ряда РЕАЛЬНО изучаемой раскладки — независимо от того, на каком языке
        // сейчас интерфейс (его можно переключить на лету, см. ToggleLanguageCommand), подсказка
        // про "куда возвращать пальцы" обязана оставаться верной для того, что физически на
        // клавиатуре, а не подстраиваться под выбранный язык текста.
        _leftHomeRow = BuildHomeRowString(LeftHandFingers);
        _rightHomeRow = BuildHomeRowString(RightHandFingers);

        SyncFromRunner();
    }

    /// <summary>
    /// Именно клавиши пар стадии HomePosition (4 пары = 8 клавиш, классическое "ФЫВА"/"ОЛДЖ" —
    /// см. HomePositionKeys_OrderedByFinger_SpellFyvaOldzh в тестах раскладок), а НЕ вообще все
    /// клавиши на домашнем ряду для этих пальцев: у указательных и мизинцев на домашнем ряду есть
    /// ещё по одной "лишней" клавише (G/H, апостроф — изучаются позже, в других уроках), которая
    /// раздула бы подсказку до "ASDFG"/"HJKL;'" вместо привычного "ASDF"/"JKL;".
    /// </summary>
    private string BuildHomeRowString(IReadOnlyCollection<Finger> fingers) =>
        string.Concat(Layout.PairsForStage(LearningStage.HomePosition)
            .SelectMany(p => p.Keys)
            .Where(k => fingers.Contains(k.Finger))
            .OrderBy(k => k.Column)
            .Select(k => char.ToUpperInvariant(k.Character)));

    public string ErrorSoundToggleLabel => _localization.Get(ErrorSoundEnabled ? "Str_ErrorSoundOn" : "Str_ErrorSoundOff");

    public string CurrentSpeedText => $"{CurrentSpeed:0.#} {_localization.Get("Str_StrokesPerMinuteUnit")}";

    public string CurrentErrorRateText => $"{CurrentErrorRate:0.#%}";

    public string LessonProgressText => string.Format(_localization.Get("Str_LessonProgress"), (int)Math.Round(LessonProgress * 100));

    public string TipHomePositionText => string.Format(_localization.Get("Str_TipHomePositionRest"), _leftHomeRow, _rightHomeRow);

    /// <summary>Показывает язык, на который переключит клик — не нуждается в переводе, это имя языка (то же слово в обоих направлениях).</summary>
    public string LanguageToggleLabel => _localization.CurrentLanguage == UiLanguage.Russian ? "English" : "Русский";

    // Родной язык текста урока = язык РАСКЛАДКИ (_contentLanguage), не обязательно текущий язык
    // интерфейса (он переключается независимо, см. ToggleLanguageCommand) — если они разошлись,
    // показываем перевод (см. Lesson.TitleTranslation).
    public string LessonTitle => _localization.CurrentLanguage == _contentLanguage ? _lesson.Title : (_lesson.TitleTranslation ?? _lesson.Title);

    public string LessonGoal => _localization.CurrentLanguage == _contentLanguage ? _lesson.Goal : (_lesson.GoalTranslation ?? _lesson.Goal);

    public KeyboardLayout Layout { get; }

    public ObservableCollection<CharDisplayItem> LineChars { get; } = [];

    /// <summary>Те же объекты, что в <see cref="LineChars"/>, сгруппированные по словам — для переноса строки между словами (см. CharDisplayItem.GroupIntoWords).</summary>
    public ObservableCollection<IReadOnlyList<CharDisplayItem>> LineWords { get; } = [];

    /// <summary>
    /// Принимает "сырой" текст из WPF TextInput (может быть несколько символов сразу, например
    /// при автоповторе клавиши) и прогоняет каждый символ через движок урока.
    /// </summary>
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

            // WPF присылает через TextInput и управляющие символы (Backspace — "\b", Enter — "\r",
            // Escape, Tab, Ctrl+буква). В упражнениях таких символов нет, поэтому раньше любое
            // такое нажатие засчитывалось как ОШИБКА и съедало позицию в строке — в частности
            // рефлекторный Backspace, который по методике просто не должен ничего делать
            // (посимвольная коррекция не предусмотрена, см. класс-докстрингу), а не портить строку.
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

            _lessonSession.Record(expected, typed, timestamp);
            _runner.RecordKeystroke(typed, timestamp);
        }

        SyncFromRunner();
    }

    private void SyncFromRunner()
    {
        IsInCorrectionMode = _runner.IsInCorrectionMode;
        IsAwaitingCorrectKey = _runner.IsAwaitingCorrectKey;
        NextExpectedChar = _runner.HasContent ? _runner.CurrentLineText[_runner.CurrentPosition] : null;
        CurrentSpeed = _lessonSession.SpeedStrokesPerMinute;
        CurrentErrorRate = _lessonSession.ErrorRate;
        LessonProgress = _runner.ProgressFraction;

        RefreshLineChars();
    }

    /// <summary>
    /// Пересобирает коллекцию символов только при СМЕНЕ строки; внутри строки статусы меняются
    /// на месте (CharDisplayItem — ObservableObject). Полная пересборка на каждое нажатие — это
    /// сброс и перестроение всех визуальных элементов строки в самом горячем пути приложения.
    /// </summary>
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

    /// <summary>
    /// Позиции до курсора уже набраны (красным помечены те, где была ошибка — курсор не идёт
    /// дальше, пока не нажата правильная клавиша, поэтому "неверных" символов в строке не бывает,
    /// бывают только места, где учащийся споткнулся); на самом курсоре видно, ждём ли мы
    /// исправления неверного нажатия.
    /// </summary>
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
    private void FinishLesson()
    {
        var result = new LessonAttemptResult(
            _userProfileId,
            _lesson.Number,
            _lesson.Title,
            DateTimeOffset.UtcNow,
            _lessonSession.TotalKeystrokes,
            _lessonSession.IncorrectKeystrokes,
            _lessonSession.SpeedStrokesPerMinute);

        _achievementStore.Add(result);

        // Замыкание, а не сохранённый объект LessonViewModel — повтор должен быть СВЕЖИМ прогоном
        // (новый LessonRunner/TypingSession), а не продолжением уже законченной попытки.
        var retryCommand = new RelayCommand(() => _navigationService.NavigateToInstance(
            new LessonViewModel(_lesson, Layout, _errorTable, _userProfileId, _navigationService, _achievementStore, _appSettings, _errorSoundPlayer, _localization)));

        _navigationService.NavigateToInstance(new LessonSummaryViewModel(result, _navigationService, retryCommand, _localization));
    }

    [RelayCommand]
    private void GoBackToList() => _navigationService.NavigateTo<HomeViewModel>();

    /// <summary>Видимость панели советов переключается во вью (LessonView.OnToggleTips), здесь только сохраняется выбор.</summary>
    public bool TipsHidden => _appSettings.TipsHidden;

    public void SetTipsHidden(bool hidden) => _appSettings.SetTipsHidden(hidden);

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

        // Не пересоздаём LessonViewModel (это сбросило бы прогресс текущей попытки) — вместо этого
        // сигналим WPF перечитать ВСЕ биндинги этого объекта разом (PropertyName == "" — стандартный
        // приём "обновить всё" в биндинге WPF). XAML-текст на {DynamicResource} (советы, подписи,
        // кнопки) обновится сам при смене словаря; здесь нужны только C#-вычисляемые строки
        // (ErrorSoundToggleLabel, CurrentSpeedText, TipHomePositionText, LanguageToggleLabel и т.д.).
        OnPropertyChanged(string.Empty);
    }
}
