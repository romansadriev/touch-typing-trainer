using System.Windows.Media;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Одна клавиша для отрисовки в <see cref="KeyboardControl"/>. Физическая клавиша может печатать
/// два символа (базовый и через Shift, например ";"/":") — оба показываются на одной плитке, как
/// на настоящей клавиатуре, а не как две соседние плитки.
/// </summary>
public sealed class KeyDisplayItem
{
    public required char Character { get; init; }

    public char? ShiftCharacter { get; init; }

    /// <summary>"" when there's no Shift variant — lets the view bind Visibility via StringNotEmptyToVisibility.</summary>
    public string ShiftLabel => ShiftCharacter?.ToString() ?? string.Empty;

    public required Finger Finger { get; init; }

    public required bool IsHighlighted { get; init; }

    /// <summary>Физическая клавиша "домашней" позиции указательного пальца (F/J) — см. BuildKeyDisplayItem.</summary>
    public required bool IsHomeRowBump { get; init; }

    /// <summary>
    /// Цвет плитки: нейтральный в состоянии покоя, цвет пальца — только когда клавиша реально
    /// нужна прямо сейчас. Раньше вся клавиатура была раскрашена одновременно и спорила за
    /// внимание с печатаемым текстом; постоянную цветовую легенду "какой палец — какой цвет"
    /// теперь несёт только диаграмма рук под клавиатурой (см. FingerHintControl).
    /// </summary>
    public required Brush Background { get; init; }
}
