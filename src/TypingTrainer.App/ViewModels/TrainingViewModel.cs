using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Core.Training;

namespace TypingTrainer.App.ViewModels;

/// <summary>Строка табеля достижений: один показатель (для текста — отдельно по длительности замера, как в книге).</summary>
public sealed class TrainingRowViewModel
{
    public required TrainingDrill Drill { get; init; }

    public required int MeasurementSeconds { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    /// <summary>"упр. 12" для материала из книги, пусто — для английского курса.</summary>
    public required string ExerciseLabel { get; init; }

    public required string LastSpeedText { get; init; }

    public required string DeltaText { get; init; }

    /// <summary>true — рост, false — спад, null — сравнивать не с чем.</summary>
    public required bool? IsImproved { get; init; }

    public required string BestSpeedText { get; init; }

    public required string LastMeasuredText { get; init; }

    /// <summary>Тренировку текста предлагаем только в строке минутного замера — строки 3 и 5 минут для замеров.</summary>
    public required bool CanTrain { get; init; }

    public required string MeasureButtonText { get; init; }
}

public sealed class TrainingRecommendationItemViewModel
{
    public required TrainingDrill Drill { get; init; }

    public required string Title { get; init; }

    public required string ReasonText { get; init; }

    /// <summary>Для "начните с замера текста" — сразу замер, а не тренировка.</summary>
    public required bool IsMeasurementOnly { get; init; }
}

/// <summary>
/// Раздел тренировки: табель достижений (Приложение 1 книги) с последними замерами по каждому
/// показателю и рекомендации, что тренировать сейчас (см. TrainingAdvisor).
/// </summary>
public sealed partial class TrainingViewModel : ObservableObject
{
    private const int TextTrainingMeasurementSeconds = 60;

    private readonly INavigationService _navigationService;
    private readonly ITrainingMeasurementStore _measurementStore;
    private readonly ICurrentUserSession _session;
    private readonly IAppSettingsService _appSettings;
    private readonly IErrorSoundPlayer _errorSoundPlayer;
    private readonly ILocalizationService _localization;
    private readonly TrainingContext _context;
    private readonly IReadOnlyList<TrainingMeasurement> _measurements;

    public TrainingViewModel(
        INavigationService navigationService,
        ITrainingMeasurementStore measurementStore,
        ICurrentUserSession session,
        IAppSettingsService appSettings,
        IErrorSoundPlayer errorSoundPlayer,
        ILocalizationService localization)
    {
        _navigationService = navigationService;
        _measurementStore = measurementStore;
        _session = session;
        _appSettings = appSettings;
        _errorSoundPlayer = errorSoundPlayer;
        _localization = localization;
        _context = TrainingContext.For(session.CurrentProfile);
        _measurements = session.CurrentProfile is null ? [] : measurementStore.GetForProfile(session.CurrentProfile.Id);

        Rows = BuildRows();
        Recommendations = TrainingAdvisor.Recommend(_measurements).Select(BuildRecommendation).ToList();

        var plateau = TrainingAdvisor.DetectPlateau(_measurements);
        PlateauText = plateau is null ? null : string.Format(localization.Get("Str_TrainingPlateau"), plateau.From, plateau.To);
    }

    public IReadOnlyList<TrainingRowViewModel> Rows { get; }

    public IReadOnlyList<TrainingRecommendationItemViewModel> Recommendations { get; }

    public string? PlateauText { get; }

    public bool HasPlateau => PlateauText is not null;

    /// <summary>Показывает язык, на который переключит клик.</summary>
    public string LanguageToggleLabel => _localization.CurrentLanguage == UiLanguage.Russian ? "English" : "Русский";

    private IReadOnlyList<TrainingRowViewModel> BuildRows()
    {
        var rows = new List<TrainingRowViewModel>();
        foreach (var drill in _context.Course.Drills)
        {
            if (drill.Indicator == TrainingIndicator.Text)
            {
                // В табеле книги — три строки скорости текста: замеры 1, 3 и 5 минут.
                foreach (var seconds in new[] { 60, 180, 300 })
                {
                    rows.Add(BuildRow(drill, seconds, canTrain: seconds == TextTrainingMeasurementSeconds));
                }
            }
            else
            {
                rows.Add(BuildRow(drill, TrainingMeasurement.StandardDurationSeconds, canTrain: true));
            }
        }

        return rows;
    }

    private TrainingRowViewModel BuildRow(TrainingDrill drill, int seconds, bool canTrain)
    {
        // Сравнивать между собой можно только замеры одинаковой длительности.
        var history = _measurements
            .Where(m => m.Indicator == drill.Indicator && m.DurationSeconds == seconds)
            .OrderByDescending(m => m.MeasuredAt)
            .ToList();
        var unit = _localization.Get("Str_StrokesPerMinuteUnit");
        var last = history.FirstOrDefault();
        var previous = history.Skip(1).FirstOrDefault();
        var delta = last is not null && previous is not null ? last.SpeedStrokesPerMinute - previous.SpeedStrokesPerMinute : (double?)null;

        var title = _context.TitleOf(drill, _localization);
        if (drill.Indicator == TrainingIndicator.Text)
        {
            title = string.Format(_localization.Get("Str_TrainingTextRowTitle"), title, seconds / 60);
        }

        return new TrainingRowViewModel
        {
            Drill = drill,
            MeasurementSeconds = seconds,
            Title = title,
            // Три строки текста отличаются только длительностью — описание достаточно показать один раз.
            Description = drill.Indicator == TrainingIndicator.Text && !canTrain ? string.Empty : _context.DescriptionOf(drill, _localization),
            ExerciseLabel = drill.BookExercise is { } number ? string.Format(_localization.Get("Str_TrainingExerciseLabel"), number) : string.Empty,
            LastSpeedText = last is null ? "—" : $"{last.SpeedStrokesPerMinute:0} {unit}",
            DeltaText = delta is null ? string.Empty : $"{(delta >= 0 ? "+" : "−")}{Math.Abs(delta.Value):0}",
            IsImproved = delta is null ? null : delta >= 0,
            BestSpeedText = history.Count == 0 ? string.Empty : string.Format(_localization.Get("Str_TrainingBest"), history.Max(m => m.SpeedStrokesPerMinute)),
            LastMeasuredText = last is null ? _localization.Get("Str_TrainingNotMeasured") : last.MeasuredAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm"),
            CanTrain = canTrain,
            MeasureButtonText = seconds == TrainingMeasurement.StandardDurationSeconds
                ? _localization.Get("Str_TrainingMeasure30")
                : string.Format(_localization.Get("Str_TrainingMeasureMinutes"), seconds / 60),
        };
    }

    private TrainingRecommendationItemViewModel BuildRecommendation(TrainingRecommendation recommendation)
    {
        var drill = _context.Course.DrillFor(recommendation.Indicator);
        var text = TrainingAdvisor.BaselineTextSpeed(_measurements);

        var reason = recommendation.Reason switch
        {
            RecommendationReason.MeasureTextFirst => _localization.Get("Str_ReasonMeasureTextFirst"),
            RecommendationReason.NotMeasuredYet when recommendation.TargetSpeed is { } target =>
                string.Format(_localization.Get("Str_ReasonNotMeasuredWithTarget"), target),
            RecommendationReason.NotMeasuredYet => _localization.Get("Str_ReasonNotMeasured"),
            RecommendationReason.SyllablesBehindText =>
                string.Format(_localization.Get("Str_ReasonSyllablesBehind"), recommendation.CurrentSpeed, recommendation.TargetSpeed),
            RecommendationReason.VowelsBehindText =>
                string.Format(_localization.Get("Str_ReasonVowelsBehind"), recommendation.CurrentSpeed, recommendation.TargetSpeed),
            RecommendationReason.AnchorPairTooCloseToText =>
                string.Format(_localization.Get("Str_ReasonAnchorPairTooClose"), recommendation.CurrentSpeed, recommendation.TargetSpeed),
            RecommendationReason.CryptogramBehindPacketWriting =>
                string.Format(_localization.Get("Str_ReasonCryptogramBehind"), recommendation.CurrentSpeed, text),
            RecommendationReason.KeepInRotation => _localization.Get("Str_ReasonKeepInRotation"),
            _ => string.Empty,
        };

        return new TrainingRecommendationItemViewModel
        {
            Drill = drill,
            Title = _context.TitleOf(drill, _localization),
            ReasonText = reason,
            IsMeasurementOnly = recommendation.Reason == RecommendationReason.MeasureTextFirst,
        };
    }

    [RelayCommand]
    private void Train(TrainingRowViewModel? row)
    {
        if (row is not null)
        {
            StartSession(row.Drill, row.Drill.Indicator == TrainingIndicator.Text ? TextTrainingMeasurementSeconds : row.MeasurementSeconds, measureOnly: false);
        }
    }

    [RelayCommand]
    private void Measure(TrainingRowViewModel? row)
    {
        if (row is not null)
        {
            StartSession(row.Drill, row.MeasurementSeconds, measureOnly: true);
        }
    }

    [RelayCommand]
    private void StartRecommended(TrainingRecommendationItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var seconds = item.Drill.Indicator == TrainingIndicator.Text ? TextTrainingMeasurementSeconds : TrainingMeasurement.StandardDurationSeconds;
        StartSession(item.Drill, seconds, item.IsMeasurementOnly);
    }

    private void StartSession(TrainingDrill drill, int measurementSeconds, bool measureOnly)
    {
        if (_session.CurrentProfile is null)
        {
            return;
        }

        _navigationService.NavigateToInstance(new TrainingSessionViewModel(
            _context, drill, measurementSeconds, measureOnly, _session.CurrentProfile.Id, _measurements,
            _navigationService, _measurementStore, _appSettings, _errorSoundPlayer, _localization));
    }

    [RelayCommand]
    private void GoBack() => _navigationService.NavigateTo<HomeViewModel>();

    [RelayCommand]
    private void ToggleLanguage()
    {
        var next = _localization.CurrentLanguage == UiLanguage.Russian ? UiLanguage.English : UiLanguage.Russian;
        _appSettings.SetLanguageOverride(next);
        _localization.SetLanguage(next);

        // Как в HomeViewModel: проще и надёжнее пересобрать экран целиком на новом языке.
        _navigationService.NavigateTo<TrainingViewModel>();
    }
}
