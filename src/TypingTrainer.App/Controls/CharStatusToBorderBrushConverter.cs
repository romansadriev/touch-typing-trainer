using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Акцентная рамка вокруг символа-курсора в печатаемом тексте — тот же визуальный язык
/// "рамка = сюда сейчас нужно смотреть", что уже используют подсветка клавиши
/// (<see cref="BoolToHighlightBrushConverter"/>) и пальца. Текст должен привлекать взгляд
/// сильнее, чем клавиатура, а не наоборот.
/// </summary>
public sealed class CharStatusToBorderBrushConverter : IValueConverter
{
    /// <summary>Курсор после неверного нажатия обводится красным: видно, что ввод остановлен именно здесь.</summary>
    private static readonly Brush ErrorBorder = CreateFrozenBrush("#DC2626");

    private static Brush CreateFrozenBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        CharStatus.Cursor => BoolToHighlightBrushConverter.Highlight,
        CharStatus.CursorError => ErrorBorder,
        _ => Brushes.Transparent,
    };

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
