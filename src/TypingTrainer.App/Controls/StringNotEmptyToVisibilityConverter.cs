using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace TypingTrainer.App.Controls;

/// <summary>Показывает элемент, только если строка (например, текст ошибки валидации) непустая.</summary>
public sealed class StringNotEmptyToVisibilityConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string s && s.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
