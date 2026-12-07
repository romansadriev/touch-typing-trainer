namespace TypingTrainer.Core.Layouts;

/// <summary>
/// Один из восьми "рабочих" пальцев (большие пальцы бьют по пробелу и в разметку зон не входят).
/// Используется для подсветки клавиатуры и для написания слов/паттернов ("аоиеаоие" и т.п.),
/// но НЕ определяет порядок освоения клавиатуры — за это отвечает <see cref="LearningStage"/>.
/// </summary>
public enum Finger
{
    LeftPinky,
    LeftRing,
    LeftMiddle,
    LeftIndex,
    RightIndex,
    RightMiddle,
    RightRing,
    RightPinky,
}
