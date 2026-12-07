using System.Collections.ObjectModel;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Controls;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Engine;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Training;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Тренировка по одному показателю табеля: "после выполнения каждой тренировки учтенных в табеле
/// параметров производился замер скорости с обязательной регистрацией результатов". Поэтому
/// тренировка идёт в три шага — замер, сама тренировка, повторный замер, — а прирост между
/// замерами и есть результат. Отдельный замер без тренировки — один шаг.
/// Замер начинается с первого нажатия (а не с открытия экрана) и длится ровно заданное время;
/// во время замера нет работы над ошибками — вставленная строка криптограммы исказила бы скорость.
/// </summary>
public sealed partial class TrainingSessionViewModel : ObservableObject
{
    private readonly TrainingContext _context;
    private readonly TrainingDrill _drill;
    private readonly int _measurementSeconds;
    private readonly bool _measureOnly;
    private readonly Guid _userProfileId;
    private readonly IReadOnlyList<TrainingMeasurement> _existingMeasurements;
    private readonly INavigationService _navigationService;
    private readonly ITrainingMeasurementStore _measurementStore;
    private readonly IAppSettingsService _appSettings;
    private readonly IErrorSoundPlayer _errorSoundPlayer;
    private readonly ILocalizationService _localization;
    private readonly IReadOnlyList<string> _measurementLines;
    private readonly IReadOnlyList<ExerciseUnit> _practiceExercises;
    private readonly DispatcherTimer _timer;

    private LessonRunner _runner = null!;
    private TypingSession _phaseSession = new();
    private DateTime? _phaseStartedUtc;
    private bool _isFinalMeasurement;
    private bool _isFinished;
    private TrainingMeasurement? _before;
    private string? _renderedLine;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PhaseTitle), nameof(PhaseHint), nameof(IsPractice), nameof(IsMeasurement))]
    private TrainingPhase phase;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PhaseHint))]
    private bool isStarted;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PhaseHint))]
    private bool isIntermission;

    [ObservableProperty]
    private string intermissionText = string.Empty;

    [ObservableProperty]
    private string timerText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentSpeedText))]
    private double currentSpeed;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CurrentErrorRateText))]
    private double currentErrorRate;

    [ObservableProperty]
    private bool isAwaitingCorrectKey;

    [ObservableProperty]
    private bool isInCorrectionMode;

    [ObservableProperty]
    private char? nextExpectedChar;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ErrorSoundToggleLabel))]
    private bool errorSoundEnabled;

    public TrainingSessionViewModel(
        TrainingContext context,
        TrainingDrill drill,
        int measurementSeconds,
        bool measureOnly,
        Guid userProfileId,
        IReadOnlyList<TrainingMeasurement> existingMeasurements,
        INavigationService navigationService,
        ITrainingMeasurementStore measurementStore,
        IAppSettingsService appSettings,
        IErrorSoundPlayer errorSoundPlayer,
        ILocalizationService localization)
    {
        _context = context;
        _drill = drill;
        _measurementSeconds = measurementSeconds;
        _measureOnly = measureOnly;
        _userProfileId = userProfileId;
        _existingMeasurements = existingMeasurements;
        _navigationService = navigationService;
        _measurementStore = measurementStore;
        _appSettings = appSettings;
        _errorSoundPlayer = errorSoundPlayer;
        _localization = localization;
        errorSoundEnabled = appSettings.ErrorSoundEnabled;

        if (drill.Indicator == TrainingIndicator.Text)
        {
            // Замер, тренировка и повторный замер — по одному и тому же тексту, как в книге.
            var text = context.NextText(existingMeasurements);
            _measurementLines = text;
            _practiceExercises = [new ExerciseUnit(ExerciseKind.TextTyping, drill.Title, text)];
        }
        else
        {
            _measurementLines = drill.MeasurementLines;
            _practiceExercises = drill.PracticeExercises;
        }

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        _timer.Tick += (_, _) => OnTimerTick();

        _isFinalMeasurement = measureOnly;
        StartMeasurement();
    }

    public string Title => _context.TitleOf(_drill, _localization);

    public string Description => _context.DescriptionOf(_drill, _localization);

    public bool IsPractice => Phase == TrainingPhase.Practice;

    public bool IsMeasurement => Phase == TrainingPhase.Measurement;

    public KeyboardLayout Layout => _context.Layout;

    public ObservableCollection<CharDisplayItem> LineChars { get; } = [];

    /// <summary>Символы строки, сгруппированные по словам — для переноса между словами (см. CharDisplayItem.GroupIntoWords).</summary>
    public ObservableCollection<IReadOnlyList<CharDisplayItem>> LineWords { get; } = [];

    public string PhaseTitle => Phase == TrainingPhase.Practice
        ? _localization.Get("Str_TrainingStepPractice")
        : _measureOnly
            ? _localization.Get("Str_TrainingStepMeasureOnly")
            : _localization.Get(_isFinalMeasurement ? "Str_TrainingStepMeasureAfter" : "Str_TrainingStepMeasureBefore");

    public string PhaseHint => Phase == TrainingPhase.Practice
        ? string.Format(_localization.Get("Str_TrainingPracticeHint"), _drill.RecommendedPracticeMinutes)
        : IsIntermission
            ? _localization.Get("Str_TrainingMeasurementDone")
            : IsStarted
                ? _localization.Get("Str_TrainingMeasuringHint")
                : string.Format(_localization.Get("Str_TrainingMeasureStartHint"), MeasurementLengthText);

    private string MeasurementLengthText => _measurementSeconds % 60 == 0
        ? string.Format(_localization.Get("Str_TrainingDurationMinutes"), _measurementSeconds / 60)
        : string.Format(_localization.Get("Str_TrainingDurationSeconds"), _measurementSeconds);

    public string ErrorSoundToggleLabel => _localization.Get(ErrorSoundEnabled ? "Str_ErrorSoundOn" : "Str_ErrorSoundOff");

    public string CurrentSpeedText => $"{CurrentSpeed:0} {_localization.Get("Str_StrokesPerMinuteUnit")}";

    public string CurrentErrorRateText => $"{CurrentErrorRate:0.#%}";

    public string LanguageToggleLabel => _localization.CurrentLanguage == UiLanguage.Russian ? "English" : "Русский";

    private void StartMeasurement()
    {
        var lesson = BuildLesson([new ExerciseUnit(ExerciseKind.TextTyping, "measurement", _measurementLines)]);
        StartPhase(TrainingPhase.Measurement, new LessonRunner(lesson, new ErrorTable([])));
        TimerText = FormatDuration(_measurementSeconds);
    }

    private void StartPhase(TrainingPhase newPhase, LessonRunner runner)
    {
        _runner = runner;
        _phaseSession = new TypingSession();
        _phaseStartedUtc = null;
        IsStarted = false;
        Phase = newPhase;
        TimerText = FormatDuration(0);
        Sync();
    }

    private static Lesson BuildLesson(IReadOnlyList<ExerciseUnit> exercises) => new()
    {
        Number = 0,
        Title = "Training",
        Goal = string.Empty,
        Exercises = exercises,
    };

    public void HandleTextInput(string text)
    {
        if (text.Length == 0 || IsIntermission || _isFinished || !_runner.HasContent)
        {
            return;
        }

        var now = DateTime.UtcNow;
        if (_phaseStartedUtc is null)
        {
            _phaseStartedUtc = now;
            IsStarted = true;
            _timer.Start();
        }
        else if (Phase == TrainingPhase.Measurement && now - _phaseStartedUtc.Value >= TimeSpan.FromSeconds(_measurementSeconds))
        {
            // Нажатие уже за пределами замера — не учитываем и завершаем замер (таймер мог не успеть).
            EndMeasurement();
            return;
        }

        foreach (var typed in text)
        {
            // Управляющие символы (Backspace/Enter/Escape) не часть текста — см. LessonViewModel.
            if (char.IsControl(typed) || !_runner.HasContent)
            {
                continue;
            }

            var timestamp = DateTime.UtcNow.Ticks;
            var expected = _runner.CurrentLineText[_runner.CurrentPosition];
            if (typed != expected && ErrorSoundEnabled)
            {
                _errorSoundPlayer.Play();
            }

            _phaseSession.Record(expected, typed, timestamp);
            _runner.RecordKeystroke(typed, timestamp);
        }

        Sync();
    }

    private void OnTimerTick()
    {
        if (_phaseStartedUtc is null)
        {
            return;
        }

        var elapsed = DateTime.UtcNow - _phaseStartedUtc.Value;
        if (Phase == TrainingPhase.Measurement)
        {
            var remaining = TimeSpan.FromSeconds(_measurementSeconds) - elapsed;
            if (remaining <= TimeSpan.Zero)
            {
                EndMeasurement();
                return;
            }

            TimerText = FormatDuration((int)Math.Ceiling(remaining.TotalSeconds));
            CurrentSpeed = _phaseSession.CorrectKeystrokes / Math.Max(elapsed.TotalMinutes, 1.0 / 60);
        }
        else
        {
            TimerText = FormatDuration((int)elapsed.TotalSeconds);
        }
    }

    private void EndMeasurement()
    {
        _timer.Stop();
        var measurement = TrainingMeasurement.FromSession(_userProfileId, _drill.Indicator, DateTimeOffset.UtcNow, _measurementSeconds, _phaseSession);
        _measurementStore.Add(measurement);

        if (_isFinalMeasurement)
        {
            _isFinished = true;
            ShowSummary(measurement);
            return;
        }

        _before = measurement;
        TimerText = FormatDuration(0);
        // Во время перерыва на экране — итог замера, а не последняя "живая" скорость, и никакая
        // клавиша не подсвечивается: печатать сейчас нечего.
        CurrentSpeed = measurement.SpeedStrokesPerMinute;
        CurrentErrorRate = measurement.ErrorRate;
        NextExpectedChar = null;
        IsAwaitingCorrectKey = false;
        IntermissionText = string.Format(
            _localization.Get("Str_TrainingIntermission"),
            measurement.SpeedStrokesPerMinute,
            _localization.Get("Str_StrokesPerMinuteUnit"),
            measurement.ErrorRate,
            _drill.RecommendedPracticeMinutes);
        IsIntermission = true;
    }

    private void ShowSummary(TrainingMeasurement result)
    {
        var previous = _existingMeasurements
            .Where(m => m.Indicator == result.Indicator && m.DurationSeconds == result.DurationSeconds)
            .MaxBy(m => m.MeasuredAt);

        var retry = new RelayCommand(() => _navigationService.NavigateToInstance(new TrainingSessionViewModel(
            _context, _drill, _measurementSeconds, _measureOnly, _userProfileId,
            _measurementStore.GetForProfile(_userProfileId),
            _navigationService, _measurementStore, _appSettings, _errorSoundPlayer, _localization)));

        _navigationService.NavigateToInstance(new TrainingSummaryViewModel(
            Title, result, _before, previous, retry, _navigationService, _localization));
    }

    [RelayCommand]
    private void StartPractice()
    {
        IsIntermission = false;
        StartPhase(TrainingPhase.Practice, new LessonRunner(BuildLesson(_practiceExercises), _context.ErrorTable));
    }

    [RelayCommand]
    private void FinishPractice()
    {
        if (Phase != TrainingPhase.Practice)
        {
            return;
        }

        _timer.Stop();
        _isFinalMeasurement = true;
        StartMeasurement();
    }

    [RelayCommand]
    private void GoBack()
    {
        _timer.Stop();
        _isFinished = true;
        _navigationService.NavigateTo<TrainingViewModel>();
    }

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

        // Не пересоздаём экран — это сбросило бы идущий замер; обновляем все подписи.
        OnPropertyChanged(string.Empty);
    }

    private void Sync()
    {
        IsAwaitingCorrectKey = _runner.IsAwaitingCorrectKey;
        IsInCorrectionMode = _runner.IsInCorrectionMode;
        NextExpectedChar = _runner.HasContent ? _runner.CurrentLineText[_runner.CurrentPosition] : null;
        CurrentErrorRate = _phaseSession.ErrorRate;
        if (Phase == TrainingPhase.Practice || _phaseStartedUtc is null)
        {
            CurrentSpeed = _phaseSession.SpeedStrokesPerMinute;
        }

        RefreshLineChars();
    }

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
            LineChars[i].Status = i < _runner.CurrentPosition
                ? _runner.WasMistakenAt(i) ? CharStatus.Incorrect : CharStatus.Correct
                : i == _runner.CurrentPosition
                    ? _runner.IsAwaitingCorrectKey ? CharStatus.CursorError : CharStatus.Cursor
                    : CharStatus.Untyped;
        }
    }

    private static string FormatDuration(int totalSeconds) => $"{totalSeconds / 60}:{totalSeconds % 60:00}";
}

public enum TrainingPhase
{
    Measurement,
    Practice,
}
