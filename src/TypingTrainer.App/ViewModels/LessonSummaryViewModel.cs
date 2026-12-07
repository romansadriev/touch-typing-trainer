using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>Итог урока: показывается сразу после завершения попытки (см. LessonViewModel.FinishLesson).</summary>
public sealed partial class LessonSummaryViewModel(
    LessonAttemptResult result,
    INavigationService navigationService,
    ICommand retryCommand,
    ILocalizationService localization) : ObservableObject
{
    public LessonAttemptResult Result { get; } = result;

    public string SpeedText => $"{Result.SpeedStrokesPerMinute:0.#} {localization.Get("Str_StrokesPerMinuteUnit")}";

    public string ErrorRateText => $"{Result.ErrorRate:0.#%}";

    public bool IsPassed => Result.IsPassed;

    /// <summary>По методике книги следующий урок открывается только реальным результатом (см. LessonAttemptResult.IsPassed) — не так, как раньше, когда достаточно было просто начать урок.</summary>
    public string PassStatusText => IsPassed
        ? localization.Get("Str_PassedStatus")
        : string.Format(localization.Get("Str_FailedStatus"), LessonAttemptResult.PassingErrorRateThreshold * 100);

    public ICommand RetryCommand { get; } = retryCommand;

    [RelayCommand]
    private void GoToAchievements() => navigationService.NavigateTo<AchievementsViewModel>();

    [RelayCommand]
    private void GoBackToList() => navigationService.NavigateTo<HomeViewModel>();
}
