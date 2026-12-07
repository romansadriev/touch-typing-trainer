using System.Windows.Media;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Единый источник цветов для пальцев — используется и подсветкой клавиш
/// (<see cref="FingerToBrushConverter"/>), и диаграммой рук (<see cref="FingerHintControl"/>),
/// чтобы цвет клавиши и цвет пальца, которым её нужно бить, всегда совпадали.
/// </summary>
public static class FingerPalette
{
    public static readonly IReadOnlyDictionary<Finger, Brush> ByFinger = new Dictionary<Finger, Brush>
    {
        [Finger.LeftPinky] = MakeBrush(0xFE, 0xE2, 0xE2),
        [Finger.LeftRing] = MakeBrush(0xFF, 0xED, 0xD5),
        [Finger.LeftMiddle] = MakeBrush(0xFE, 0xF9, 0xC3),
        [Finger.LeftIndex] = MakeBrush(0xDC, 0xFC, 0xE7),
        [Finger.RightIndex] = MakeBrush(0xDB, 0xEA, 0xFE),
        [Finger.RightMiddle] = MakeBrush(0xE0, 0xE7, 0xFF),
        [Finger.RightRing] = MakeBrush(0xF3, 0xE8, 0xFF),
        [Finger.RightPinky] = MakeBrush(0xFC, 0xE7, 0xF3),
    };

    /// <summary>Пробел бьётся большими пальцами, которые не входят в <see cref="Finger"/> — нейтральный цвет.</summary>
    public static readonly Brush Thumb = MakeBrush(0xE4, 0xE4, 0xE7);

    /// <summary>
    /// Цвет клавиши в состоянии покоя (не она сейчас нужна) — совпадает с SurfaceHoverBrush
    /// темы. Цвет пальца показывается только на клавише, которую нужно нажать прямо сейчас,
    /// чтобы вся клавиатура не спорила по яркости с печатаемым текстом.
    /// </summary>
    public static readonly Brush Neutral = MakeBrush(0xF4, 0xF4, 0xF5);

    private static Brush MakeBrush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }
}
