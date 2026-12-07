using Microsoft.Extensions.DependencyInjection;

namespace TypingTrainer.App.Navigation;

public sealed class NavigationService(IServiceProvider serviceProvider) : INavigationService
{
    public object? CurrentView { get; private set; }

    public event Action? CurrentViewChanged;

    public void NavigateTo<TViewModel>() where TViewModel : class
    {
        NavigateToInstance(serviceProvider.GetRequiredService<TViewModel>());
    }

    public void NavigateToInstance(object viewModel)
    {
        CurrentView = viewModel;
        CurrentViewChanged?.Invoke();
    }
}
