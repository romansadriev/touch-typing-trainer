using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Табель достижений (Приложение 1 книги) текущего профиля — SQLite-репозиторий,
/// результаты других профилей не видны.
/// </summary>
public sealed partial class AchievementsViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public AchievementsViewModel(IAchievementStore achievementStore, ICurrentUserSession session, INavigationService navigationService)
    {
        _navigationService = navigationService;
        var profileId = session.CurrentProfile?.Id ?? Guid.Empty;
        var all = achievementStore.GetForProfile(profileId);

        Results = new ObservableCollection<LessonAttemptResult>(all.OrderByDescending(r => r.CompletedAt));

        // Хронологический порядок (в отличие от Results) — для графика: слева направо = раньше -> позже.
        SpeedTrend = all.OrderBy(r => r.CompletedAt).Select(r => r.SpeedStrokesPerMinute).ToList();
    }

    public ObservableCollection<LessonAttemptResult> Results { get; }

    public IReadOnlyList<double> SpeedTrend { get; }

    public bool HasResults => Results.Count > 0;

    public bool HasNoResults => !HasResults;

    [RelayCommand]
    private void GoBackToList() => _navigationService.NavigateTo<HomeViewModel>();
}
