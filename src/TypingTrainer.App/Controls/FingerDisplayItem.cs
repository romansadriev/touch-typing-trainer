using System.Windows.Media;

namespace TypingTrainer.App.Controls;

/// <summary>Один палец в диаграмме рук под клавиатурой (см. <see cref="FingerHintControl"/>).</summary>
public sealed class FingerDisplayItem
{
    public required double Height { get; init; }

    public required Brush Background { get; init; }

    public required bool IsHighlighted { get; init; }
}
