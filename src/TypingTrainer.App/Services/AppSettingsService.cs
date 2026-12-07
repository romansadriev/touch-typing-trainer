using System.IO;
using System.Text.Json;
using TypingTrainer.App.Localization;

namespace TypingTrainer.App.Services;

public sealed class AppSettingsService : IAppSettingsService
{
    private sealed class SettingsData
    {
        public bool ErrorSoundEnabled { get; set; } = true;

        /// <summary>"Russian"/"English"/null — null = не переопределён явно, язык следует за раскладкой профиля (см. CurrentUserSession).</summary>
        public string? Language { get; set; }

        public bool TipsHidden { get; set; }
    }

    private readonly string _path;
    private readonly SettingsData _data;

    public AppSettingsService()
    {
        var directory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TypingTrainer");
        Directory.CreateDirectory(directory);
        _path = Path.Combine(directory, "settings.json");
        _data = Load(_path);
    }

    public bool ErrorSoundEnabled => _data.ErrorSoundEnabled;

    public void SetErrorSoundEnabled(bool enabled)
    {
        _data.ErrorSoundEnabled = enabled;
        Save();
    }

    public UiLanguage? LanguageOverride => _data.Language switch
    {
        nameof(UiLanguage.English) => UiLanguage.English,
        nameof(UiLanguage.Russian) => UiLanguage.Russian,
        _ => null,
    };

    public void SetLanguageOverride(UiLanguage language)
    {
        _data.Language = language.ToString();
        Save();
    }

    public bool TipsHidden => _data.TipsHidden;

    public void SetTipsHidden(bool hidden)
    {
        _data.TipsHidden = hidden;
        Save();
    }

    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_data));

    private static SettingsData Load(string path)
    {
        if (!File.Exists(path))
        {
            return new SettingsData();
        }

        try
        {
            return JsonSerializer.Deserialize<SettingsData>(File.ReadAllText(path)) ?? new SettingsData();
        }
        catch (Exception ex) when (ex is IOException or JsonException)
        {
            // Файл настроек мог не создаться ранее корректно (сбой при записи, ручное редактирование) —
            // откатываемся на значения по умолчанию вместо падения приложения при старте.
            return new SettingsData();
        }
    }
}
