using TypingTrainer.App.Localization;
using TypingTrainer.Content.En;
using TypingTrainer.Core.Progress;

namespace TypingTrainer.App.Services;

public sealed class CurrentUserSession(ILocalizationService localization, IAppSettingsService appSettings) : ICurrentUserSession
{
    public UserProfile? CurrentProfile { get; private set; }

    public void SetCurrentProfile(UserProfile profile)
    {
        CurrentProfile = profile;

        // Язык интерфейса по умолчанию следует за раскладкой профиля — но только пока
        // пользователь ни разу не воспользовался явным переключателем (см. LanguageOverride).
        // После первого ручного переключения этот выбор запоминается и больше не переопределяется
        // автоматически при смене профиля — это то самое "переключение на лету", которое просили
        // добавить, а не просто одноразовый авто-выбор.
        var language = appSettings.LanguageOverride
            ?? (profile.PreferredLayoutId == EnglishKeyboardLayout.Id ? UiLanguage.English : UiLanguage.Russian);
        localization.SetLanguage(language);
    }
}
