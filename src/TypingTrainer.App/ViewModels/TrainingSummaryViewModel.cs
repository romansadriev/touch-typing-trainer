using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.Core.Training;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Итог тренировки или замера. Главное здесь — прирост: "как правило, важна не абсолютная
/// величина измеряемых величин, а их относительный прирост в результате выполнения упражнений".
/// После тренировки сравниваются замеры до и после неё, после отдельного замера — с прошлым
/// замером той же длительности.
/// </summary>
public sealed partial class TrainingSummaryViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly ILocalizationService _localization;

    public TrainingSummaryViewModel(
        string title,
        TrainingMeasurement result,
        TrainingMeasurement? before,
        TrainingMeasurement? previous,
        ICommand retryCommand,
        INavigationService navigationService,
        ILocalizationService localization)
    {
        Title = title;
        Result = result;
        Before = before;
        Previous = previous;
        RetryCommand = retryCommand;
        _navigationService = navigationService;
        _localization = localization;
    }

    public string Title { get; }

    public TrainingMeasurement Result { get; }

    public TrainingMeasurement? Before { get; }

    public TrainingMeasurement? Previous { get; }

    public ICommand RetryCommand { get; }

    private TrainingMeasurement? Baseline => Before ?? Previous;

    public string SpeedText => $"{Result.SpeedStrokesPerMinute:0} {_localization.Get("Str_StrokesPerMinuteUnit")}";

    public string ErrorRateText => $"{Result.ErrorRate:0.#%}";

    public string DurationText => Result.DurationSeconds % 60 == 0
        ? string.Format(_localization.Get("Str_TrainingDurationMinutes"), Result.DurationSeconds / 60)
        : string.Format(_localization.Get("Str_TrainingDurationSeconds"), Result.DurationSeconds);

    public bool HasComparison => Baseline is not null;

    public bool IsImproved => Baseline is not null && Result.SpeedStrokesPerMinute >= Baseline.SpeedStrokesPerMinute;

    public string ComparisonText
    {
        get
        {
            if (Baseline is null)
            {
                return _localization.Get("Str_TrainingFirstMeasurement");
            }

            var delta = Result.SpeedStrokesPerMinute - Baseline.SpeedStrokesPerMinute;
            return string.Format(
                _localization.Get(Before is not null ? "Str_TrainingBeforeAfter" : "Str_TrainingVsPrevious"),
                Baseline.SpeedStrokesPerMinute,
                Result.SpeedStrokesPerMinute,
                _localization.Get("Str_StrokesPerMinuteUnit"),
                $"{(delta >= 0 ? "+" : "−")}{Math.Abs(delta):0}");
        }
    }

    public string ErrorComparisonText => Baseline is null
        ? string.Empty
        : string.Format(_localization.Get("Str_ErrorRateComparison"), Baseline.ErrorRate, Result.ErrorRate);

    /// <summary>
    /// Если прироста нет — совет книги: не повторять упражнение сразу, а вернуться к нему позже,
    /// после тренировок в письме текстов или слогов.
    /// </summary>
    public string? NoGainAdviceText => Before is not null && !IsImproved ? _localization.Get("Str_TrainingNoGainAdvice") : null;

    public bool HasNoGainAdvice => NoGainAdviceText is not null;

    [RelayCommand]
    private void GoBack() => _navigationService.NavigateTo<TrainingViewModel>();
}
