namespace TypingTrainer.Core.Content;

/// <summary>
/// Одно упражнение: набор строк для печати. Соответствует одному "Упражнение № N" из книги —
/// строки печатаются по порядку, как правило многократно (см. <see cref="Lesson"/>).
/// </summary>
/// <param name="Kind">Тип упражнения.</param>
/// <param name="Title">Название/номер (например, "Упражнение № 1").</param>
/// <param name="Lines">Строки для печати в заданном порядке.</param>
public sealed record ExerciseUnit(ExerciseKind Kind, string Title, IReadOnlyList<string> Lines);
