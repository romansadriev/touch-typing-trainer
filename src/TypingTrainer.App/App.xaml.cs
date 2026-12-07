using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TypingTrainer.App.Localization;
using TypingTrainer.App.Navigation;
using TypingTrainer.App.Services;
using TypingTrainer.App.ViewModels;
using TypingTrainer.Core.Progress;
using TypingTrainer.Core.Training;
using TypingTrainer.Data;

namespace TypingTrainer.App;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private IServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // Явно выбранный язык интерфейса применяется ДО первого экрана: экран выбора профиля
        // показывается раньше, чем известен профиль и его раскладка (см. CurrentUserSession),
        // и без этого он всегда открывался бы по-русски, даже если пользователь переключил язык.
        var appSettings = _serviceProvider.GetRequiredService<IAppSettingsService>();
        if (appSettings.LanguageOverride is { } language)
        {
            _serviceProvider.GetRequiredService<ILocalizationService>().SetLanguage(language);
        }

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        // Navigation / shell
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        // Локальная SQLite-БД прогресса (%LocalAppData%\TypingTrainer\progress.db) — профили и
        // табель достижений переживают перезапуск приложения.
        services.AddSingleton<AppDatabase>();
        services.AddSingleton<IUserProfileStore, SqliteUserProfileStore>();
        services.AddSingleton<IAchievementStore, SqliteAchievementStore>();
        services.AddSingleton<IExamAttemptStore, SqliteExamAttemptStore>();
        services.AddSingleton<ITrainingMeasurementStore, SqliteTrainingMeasurementStore>();
        services.AddSingleton<ICurrentUserSession, CurrentUserSession>();
        services.AddSingleton<IAppSettingsService, AppSettingsService>();
        services.AddSingleton<IErrorSoundPlayer, ErrorSoundPlayer>();
        services.AddSingleton<ILocalizationService, LocalizationService>();

        // Экраны (transient — каждый переход создаёт свежую вьюмодель).
        // LessonViewModel и LessonSummaryViewModel не регистрируются здесь: им нужны параметры
        // (конкретный урок, конкретный результат), которые обычный DI-контейнер не подставит —
        // они создаются вручную в ProfileSelectionViewModel/HomeViewModel/LessonViewModel и
        // подключаются через INavigationService.NavigateToInstance.
        services.AddTransient<ProfileSelectionViewModel>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<AchievementsViewModel>();
        services.AddTransient<TrainingViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        (_serviceProvider as IDisposable)?.Dispose();
        base.OnExit(e);
    }
}
