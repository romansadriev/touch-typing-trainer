using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Итог экзамена. Если это ИТОГОВЫЙ экзамен и есть хотя бы одна попытка ВХОДНОГО — показывает
/// сравнение (см. HasComparison), ради которого вся эта пара экзаменов и существует ("видеть
/// разницу"). Для входного экзамена сравнивать не с чем, просто фиксируем стартовую точку.
/// </summary>
public sealed partial class ExamSummaryViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;
    private readonly ILocalizationService _localization;

    public ExamSummaryViewModel(
        ExamAttemptResult result,
        INavigationService navigationService,
        IExamAttemptStore examAttemptStore,
        ICommand retryCommand,
        ILocalizationService localization)
    {
        Result = result;
        RetryCommand = retryCommand;
        _navigationService = navigationService;
        _localization = localization;

        if (result.Stage == ExamStage.Final)
        {
            // САМАЯ РАННЯЯ входная попытка, а не последняя: точка отсчёта — это состояние "до
            // обучения". Если учащийся пересдавал входной экзамен уже после нескольких уроков,
            // сравнение с той, более быстрой попыткой занижало бы реальный прогресс.
            InitialResult = examAttemptStore.GetForProfile(result.UserProfileId)
                .Where(r => r.Stage == ExamStage.Initial)
                .OrderBy(r => r.CompletedAt)
                .FirstOrDefault();
        }
    }

    public ExamAttemptResult Result { get; }

    public ExamAttemptResult? InitialResult { get; }

    public bool HasComparison => InitialResult is not null;

    public bool IsFinalExam => Result.Stage == ExamStage.Final;

    public string HeadingText => _localization.Get(IsFinalExam ? "Str_FinalExamHeading" : "Str_InitialExamHeading");

    public string SpeedText => $"{Result.SpeedStrokesPerMinute:0.#} {_localization.Get("Str_StrokesPerMinuteUnit")}";

    public string ErrorRateText => $"{Result.ErrorRate:0.#%}";

    /// <summary>Без сравнения — просто нейтральное подтверждение, что стартовая точка зафиксирована.</summary>
    public string NoComparisonText => _localization.Get("Str_ExamBaselineSaved");

    public string SpeedComparisonText
    {
        get
        {
            if (InitialResult is null)
            {
                return string.Empty;
            }

            return string.Format(
                _localization.Get("Str_SpeedComparison"),
                InitialResult.SpeedStrokesPerMinute,
                Result.SpeedStrokesPerMinute,
                _localization.Get("Str_StrokesPerMinuteUnit"),
                ExamComparisonFormatter.FormatSignedPercent(InitialResult.SpeedStrokesPerMinute, Result.SpeedStrokesPerMinute));
        }
    }

    public string ErrorRateComparisonText
    {
        get
        {
            if (InitialResult is null)
            {
                return string.Empty;
            }

            return string.Format(
                _localization.Get("Str_ErrorRateComparison"),
                InitialResult.ErrorRate,
                Result.ErrorRate);
        }
    }

    public ICommand RetryCommand { get; }

    [RelayCommand]
    private void GoBackToList() => _navigationService.NavigateTo<HomeViewModel>();
}
