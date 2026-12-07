using CommunityToolkit.Mvvm.ComponentModel;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Вьюмодель окна-шелла: держит ссылку на "текущий экран" и подставляет его в MainWindow.
/// Здесь же решается стартовый маршрут — если локальный профиль ровно один, экран выбора
/// профиля пропускается и приложение сразу входит в него (см. план: "не нужно каждый раз
/// спрашивать, если пользователь один"). Это намеренно НЕ побочный эффект конструктора
/// ProfileSelectionViewModel — иначе кнопка "Сменить профиль" с одним профилем не имела бы
/// смысла (её обязательно должно быть можно нажать, чтобы завести второй профиль).
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private object? currentViewModel;

    public MainViewModel(INavigationService navigationService, IUserProfileStore profileStore, ICurrentUserSession session)
    {
        navigationService.CurrentViewChanged += () => CurrentViewModel = navigationService.CurrentView;

        var profiles = profileStore.GetAll();
        if (profiles.Count == 1)
        {
            session.SetCurrentProfile(profiles[0]);
            navigationService.NavigateTo<HomeViewModel>();
        }
        else
        {
            navigationService.NavigateTo<ProfileSelectionViewModel>();
        }
    }
}
