using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TypingTrainer.App.Controls;

public sealed class CharStatusToBackgroundConverter : IValueConverter
{
    private static readonly Brush Correct = Freeze("#DCFCE7");
    private static readonly Brush Incorrect = Freeze("#FEE2E2");
    private static readonly Brush Cursor = Freeze("#E0E7FF");

    /// <summary>Курсор после неверного нажатия — заметнее обычной "красноты" уже исправленных мест.</summary>
    private static readonly Brush CursorError = Freeze("#FECACA");

    private static Brush Freeze(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        CharStatus.Correct => Correct,
        CharStatus.Incorrect => Incorrect,
        CharStatus.Cursor => Cursor,
        CharStatus.CursorError => CursorError,
        _ => System.Windows.Media.Brushes.Transparent,
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
