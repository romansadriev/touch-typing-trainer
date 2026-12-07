namespace TypingTrainer.App.Localization;

/// <summary>
/// Язык интерфейса привязан к раскладке ПРОФИЛЯ (RU-раскладка -> RU-интерфейс, EN -> EN), а не к
/// отдельной настройке — так уже устроен выбор раскладки при создании профиля, а не потому что
/// это единственный разумный вариант (см. CurrentUserSession.SetCurrentProfile).
/// Экран выбора/создания профиля НЕ локализован (всегда на русском) — язык неизвестен, пока
/// профиль не выбран.
/// </summary>
public interface ILocalizationService
{
    UiLanguage CurrentLanguage { get; }

    void SetLanguage(UiLanguage language);

    /// <summary>Строка по ключу из Strings.ru.xaml / Strings.en.xaml. Возвращает сам ключ, если не найдена (заметно при отладке, не падает).</summary>
    string Get(string key);
}
