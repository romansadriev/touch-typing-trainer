using TypingTrainer.Core.Content;

namespace TypingTrainer.Core.Training;

/// <summary>
/// Упражнение раздела тренировки для одного показателя табеля: материал для замера и для самой
/// тренировки. Для текста материал берётся из <see cref="TrainingCourse.Texts"/>, а не отсюда.
/// </summary>
public sealed class TrainingDrill
{
    public required TrainingIndicator Indicator { get; init; }

    public required string Title { get; init; }

    public required string Description { get; init; }

    /// <summary>Title/Description на другом языке интерфейса — тот же принцип, что у Lesson.TitleTranslation.</summary>
    public string? TitleTranslation { get; init; }

    public string? DescriptionTranslation { get; init; }

    /// <summary>Номер упражнения книги, если материал взят из неё (null для английского курса).</summary>
    public int? BookExercise { get; init; }

    /// <summary>
    /// Материал замера. По книге замер идёт "на материале первой строки упражнения" — одна-две
    /// строки, которые при необходимости повторяются до конца замера.
    /// </summary>
    public required IReadOnlyList<string> MeasurementLines { get; init; }

    /// <summary>
    /// Пункты тренировки по порядку; последний повторяется, пока учащийся не закончит тренировку.
    /// Для слогов это слоги, а затем слова из таких слогов: книга требует закреплять слоговую
    /// тренировку письмом слов.
    /// </summary>
    public required IReadOnlyList<ExerciseUnit> PracticeExercises { get; init; }

    /// <summary>Рекомендуемая длительность тренировки: у криптограмм по книге не больше 20 минут подряд.</summary>
    public required int RecommendedPracticeMinutes { get; init; }
}

/// <summary>Весь материал раздела тренировки для одной раскладки.</summary>
public sealed class TrainingCourse
{
    public required IReadOnlyList<TrainingDrill> Drills { get; init; }

    /// <summary>Тексты для замеров и тренировки письма текстов; замеры идут по ним по очереди, чтобы текст не заучивался.</summary>
    public required IReadOnlyList<IReadOnlyList<string>> Texts { get; init; }

    public TrainingDrill DrillFor(TrainingIndicator indicator) => Drills.Single(d => d.Indicator == indicator);

    /// <summary>Текст для очередного замера или тренировки: по кругу, начиная с первого.</summary>
    public IReadOnlyList<string> TextFor(int sequenceNumber) =>
        Texts[((sequenceNumber % Texts.Count) + Texts.Count) % Texts.Count];
}
