using System.Windows;

namespace TypingTrainer.App.Localization;

public sealed class LocalizationService : ILocalizationService
{
    private const string RuSource = "Localization/Strings.ru.xaml";
    private const string EnSource = "Localization/Strings.en.xaml";

    public UiLanguage CurrentLanguage { get; private set; } = UiLanguage.Russian;

    public void SetLanguage(UiLanguage language)
    {
        CurrentLanguage = language;

        var resources = Application.Current.Resources;
        var dictionaries = resources.MergedDictionaries;

        for (var i = dictionaries.Count - 1; i >= 0; i--)
        {
            var source = dictionaries[i].Source?.OriginalString;
            if (source is not null && (source.EndsWith(RuSource, StringComparison.Ordinal) || source.EndsWith(EnSource, StringComparison.Ordinal)))
            {
                dictionaries.RemoveAt(i);
            }
        }

        var path = language == UiLanguage.English ? EnSource : RuSource;
        dictionaries.Add(new ResourceDictionary { Source = new Uri(path, UriKind.Relative) });
    }

    public string Get(string key) => Application.Current.TryFindResource(key) as string ?? key;
}
