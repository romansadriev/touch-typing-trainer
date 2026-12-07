using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TypingTrainer.App.Controls;

/// <summary>Подсветка "следующей клавиши" — акцентным цветом темы, а не голым чёрным.</summary>
public sealed class BoolToHighlightBrushConverter : IValueConverter
{
    /// <summary>internal, а не private — KeyboardControl переиспользует этот же цвет для подсветки пробела.</summary>
    internal static readonly Brush Highlight = CreateFrozenBrush("#4F46E5");

    private static Brush CreateFrozenBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? Highlight : System.Windows.Media.Brushes.Transparent;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
