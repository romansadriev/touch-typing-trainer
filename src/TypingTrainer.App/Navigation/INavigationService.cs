namespace TypingTrainer.App.Navigation;

/// <summary>
/// Простой view-model-first навигационный сервис: переключает "текущую" вьюмодель,
/// а WPF DataTemplate'ы (см. App.xaml) сами подставляют нужный View.
/// </summary>
public interface INavigationService
{
    object? CurrentView { get; }

    event Action? CurrentViewChanged;

    /// <summary>Навигация на вьюмодель без параметров конструктора (кроме тех, что берёт DI-контейнер).</summary>
    void NavigateTo<TViewModel>() where TViewModel : class;

    /// <summary>
    /// Навигация на уже готовый экземпляр вьюмодели — нужна там, где экрану нужны параметры,
    /// не резолвящиеся из DI (конкретный урок, конкретный результат попытки и т.п.).
    /// </summary>
    void NavigateToInstance(object viewModel);
}
