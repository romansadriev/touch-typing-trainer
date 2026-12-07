using TypingTrainer.App.Localization;

namespace TypingTrainer.App.Services;

/// <summary>
/// Настройки приложения, не привязанные к конкретному профилю (в отличие от UserProfile) —
/// например, звук ошибки. Хранится локально в %LocalAppData%\TypingTrainer\settings.json,
/// рядом с progress.db (см. AppDatabase), тем же принципом "офлайн, без сети/аккаунтов".
/// </summary>
public interface IAppSettingsService
{
    bool ErrorSoundEnabled { get; }

    void SetErrorSoundEnabled(bool enabled);

    /// <summary>Явно выбранный пользователем язык интерфейса (кнопка-переключатель) — null, если ещё не переключали, тогда язык следует за раскладкой профиля (см. CurrentUserSession.SetCurrentProfile).</summary>
    UiLanguage? LanguageOverride { get; }

    void SetLanguageOverride(UiLanguage language);

    /// <summary>Скрыта ли панель советов на экране урока — запоминается между уроками и запусками.</summary>
    bool TipsHidden { get; }

    void SetTipsHidden(bool hidden);
}
