using System.Globalization;
using System.Windows.Data;

namespace TypingTrainer.App.Controls;

/// <summary>Значок итога урока — та же градация, что и <see cref="ErrorRateToBrushConverter"/>.</summary>
public sealed class ErrorRateToGlyphConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var rate = value is double d ? d : 0.0;
        return rate switch
        {
            <= 0.10 => "✓",
            <= 0.30 => "!",
            _ => "✕",
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
