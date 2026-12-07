using TypingTrainer.Core.Layouts;

namespace TypingTrainer.Core.Content;

/// <summary>
/// Урок по методике (Раздел IV/V книги): цель, список упражнений в порядке выполнения,
/// и стадия освоения клавиатуры, к которой урок относится (если применимо).
/// </summary>
/// <remarks>
/// <see cref="Exercises"/> — это ПОДПУНКТЫ упражнения (а, б, в... из книги), а не упражнения
/// целиком: например, Урок 1 = Упражнение №1 книги, и его Exercises — это шесть пунктов
/// (а-д — криптограммы с накоплением пар букв, е — слова и фразы). Это важно, потому что по
/// методике "Закончив выполнение упражнения, учащиеся должны многократно повторять выполнение
/// ПОСЛЕДНЕГО ПУНКТА... вплоть до окончания урока" — т.е. зацикливается именно последний
/// ExerciseUnit (обычно WordDrill/PhraseDrill), а не всё упражнение целиком (см. LessonRunner).
/// </remarks>
public sealed class Lesson
{
    public required int Number { get; init; }

    public required string Title { get; init; }

    public required string Goal { get; init; }

    /// <summary>
    /// Title/Goal на ДРУГОМ языке интерфейса, чем родной для этой раскладки (родной язык
    /// контента = язык раскладки: русский для RussianLessons, английский для EnglishLessons).
    /// Нужно потому, что язык интерфейса переключается независимо от изучаемой раскладки (см.
    /// TypingTrainer.App.Localization) — а описание урока должно читаться на выбранном языке
    /// интерфейса, даже когда сам текст упражнений (реальные буквы раскладки) остаётся как есть.
    /// Буквенные обозначения клавиш внутри перевода (например "J-K", "О-Л") НЕ переводятся — это
    /// реальные клавиши, а не слова. Null для уроков, где перевод ещё не добавлен.
    /// </summary>
    public string? TitleTranslation { get; init; }

    public string? GoalTranslation { get; init; }

    /// <summary>Подпункты упражнения в порядке прохождения; последний — тот, что зацикливается до конца урока.</summary>
    public required IReadOnlyList<ExerciseUnit> Exercises { get; init; }

    /// <summary>Стадия освоения клавиатуры для уроков Раздела IV; null для уроков Раздела V+.</summary>
    public LearningStage? Stage { get; init; }
}
