using TypingTrainer.App.Localization;
using TypingTrainer.Content.En;
using TypingTrainer.Content.Ru;
using TypingTrainer.Core.Content;
using TypingTrainer.Core.Layouts;
using TypingTrainer.Core.Progress;
using TypingTrainer.Core.Training;

namespace TypingTrainer.App.ViewModels;

/// <summary>
/// Материал раздела тренировки под раскладку профиля — тот же выбор раскладки, что в HomeViewModel,
/// собранный в одном месте для всех экранов раздела.
/// </summary>
public sealed class TrainingContext
{
    private TrainingContext(TrainingCourse course, KeyboardLayout layout, ErrorTable errorTable, UiLanguage contentLanguage)
    {
        Course = course;
        Layout = layout;
        ErrorTable = errorTable;
        ContentLanguage = contentLanguage;
    }

    public TrainingCourse Course { get; }

    public KeyboardLayout Layout { get; }

    public ErrorTable ErrorTable { get; }

    /// <summary>Язык материала (= язык раскладки); если интерфейс на другом языке, названия упражнений показываются в переводе.</summary>
    public UiLanguage ContentLanguage { get; }

    public static TrainingContext For(UserProfile? profile) => profile?.PreferredLayoutId == EnglishKeyboardLayout.Id
        ? new TrainingContext(EnglishTraining.Create(), EnglishKeyboardLayout.Create(), EnglishErrorTable.Create(), UiLanguage.English)
        : new TrainingContext(RussianTraining.Create(), RussianKeyboardLayout.Create(), RussianErrorTable.Create(), UiLanguage.Russian);

    public string TitleOf(TrainingDrill drill, ILocalizationService localization) =>
        localization.CurrentLanguage == ContentLanguage ? drill.Title : drill.TitleTranslation ?? drill.Title;

    public string DescriptionOf(TrainingDrill drill, ILocalizationService localization) =>
        localization.CurrentLanguage == ContentLanguage ? drill.Description : drill.DescriptionTranslation ?? drill.Description;

    /// <summary>
    /// Текст для очередного замера или тренировки текста: по кругу по числу уже сделанных замеров
    /// текста, чтобы подряд идущие замеры шли по разным текстам и скорость не росла от заучивания.
    /// </summary>
    public IReadOnlyList<string> NextText(IEnumerable<TrainingMeasurement> measurements) =>
        Course.TextFor(measurements.Count(m => m.Indicator == TrainingIndicator.Text));
}
