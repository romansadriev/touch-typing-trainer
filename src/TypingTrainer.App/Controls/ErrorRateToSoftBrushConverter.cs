using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TypingTrainer.App.Controls;

/// <summary>Приглушённый фон для бейджа-иконки итога — та же градация, что и <see cref="ErrorRateToBrushConverter"/>.</summary>
public sealed class ErrorRateToSoftBrushConverter : IValueConverter
{
    private static readonly Brush SuccessSoft = Freeze("#DCFCE7");
    private static readonly Brush WarningSoft = Freeze("#FEF3C7");
    private static readonly Brush DangerSoft = Freeze("#FEE2E2");

    private static Brush Freeze(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var rate = value is double d ? d : 0.0;
        return rate switch
        {
            <= 0.10 => SuccessSoft,
            <= 0.30 => WarningSoft,
            _ => DangerSoft,
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
