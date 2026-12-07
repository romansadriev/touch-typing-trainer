using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TypingTrainer.App.Controls;

/// <summary>Цвет для показателя ошибок: до 10% — зелёный, 10-30% — жёлтый, выше — красный.</summary>
public sealed class ErrorRateToBrushConverter : IValueConverter
{
    private static readonly Brush Success = Freeze("#16A34A");
    private static readonly Brush Warning = Freeze("#D97706");
    private static readonly Brush Danger = Freeze("#DC2626");

    private static Brush Freeze(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var rate = value switch
        {
            double d => d,
            _ => 0.0,
        };

        return rate switch
        {
            <= 0.10 => Success,
            <= 0.30 => Warning,
            _ => Danger,
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
