using System.Windows;
using System.Windows.Controls;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Визуальная клавиатура: клавиши окрашены по пальцу (см. FingerToBrushConverter), при задании
/// <see cref="HighlightedChar"/> нужная клавиша обводится рамкой. Раскладка передаётся снаружи
/// (KeyboardLayout из Core), поэтому контрол не завязан на конкретный язык.
/// </summary>
public partial class KeyboardControl : UserControl
{
    public static readonly DependencyProperty LayoutProperty = DependencyProperty.Register(
        nameof(Layout), typeof(KeyboardLayout), typeof(KeyboardControl),
        new PropertyMetadata(null, OnVisualsChanged));

    public static readonly DependencyProperty HighlightedCharProperty = DependencyProperty.Register(
        nameof(HighlightedChar), typeof(char?), typeof(KeyboardControl),
        new PropertyMetadata(null, OnVisualsChanged));

    public KeyboardControl()
    {
        InitializeComponent();
    }

    public KeyboardLayout? Layout
    {
        get => (KeyboardLayout?)GetValue(LayoutProperty);
        set => SetValue(LayoutProperty, value);
    }

    public char? HighlightedChar
    {
        get => (char?)GetValue(HighlightedCharProperty);
        set => SetValue(HighlightedCharProperty, value);
    }

    private static void OnVisualsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((KeyboardControl)d).Rebuild();

    private void Rebuild()
    {
        if (Layout is null)
        {
            DigitsRow.ItemsSource = null;
            UpperRow.ItemsSource = null;
            HomeRow.ItemsSource = null;
            LowerRow.ItemsSource = null;
            SpaceBar.BorderBrush = System.Windows.Media.Brushes.Transparent;
            FingerHint.HighlightedFinger = null;
            FingerHint.IsSpaceHighlighted = false;
            return;
        }

        DigitsRow.ItemsSource = BuildRow(KeyRow.Digits);
        UpperRow.ItemsSource = BuildRow(KeyRow.Upper);
        HomeRow.ItemsSource = BuildRow(KeyRow.Home);
        LowerRow.ItemsSource = BuildRow(KeyRow.Lower);

        var isSpaceHighlighted = HighlightedChar == ' ';
        SpaceBar.BorderBrush = isSpaceHighlighted
            ? BoolToHighlightBrushConverter.Highlight
            : System.Windows.Media.Brushes.Transparent;

        FingerHint.IsSpaceHighlighted = isSpaceHighlighted;
        FingerHint.HighlightedFinger = HighlightedChar is { } highlighted && highlighted != ' '
            ? Layout.AllKeys.FirstOrDefault(k => char.ToLowerInvariant(highlighted) == k.Character)?.Finger
            : null;
    }

    /// <summary>
    /// Клавиши группируются по физической колонке (не по символу): база и Shift-вариант
    /// (например ";" и ":") — это одна физическая клавиша и должны стать одной плиткой, а не
    /// двумя соседними, как раньше по одной на каждый Character в Layout.AllKeys.
    /// </summary>
    private List<KeyDisplayItem> BuildRow(KeyRow row) =>
        Layout!.AllKeys
            .Where(k => k.Row == row)
            .GroupBy(k => k.Column)
            .OrderBy(g => g.Key)
            .Select(BuildKeyDisplayItem)
            .ToList();

    private KeyDisplayItem BuildKeyDisplayItem(IGrouping<int, KeySpec> column)
    {
        var baseKey = column.FirstOrDefault(k => !k.RequiresShift) ?? column.First();

        // "k != baseKey" — на случай, когда в столбце задан ТОЛЬКО верхний регистр (русский слэш:
        // Shift по клавише справа от "ъ", сама клавиша "\" курсом не изучается): без этой проверки
        // тот же знак рисовался бы на плитке дважды — и как основной, и как Shift-вариант.
        var shiftKey = column.FirstOrDefault(k => k.RequiresShift && k != baseKey);

        var isHighlighted = HighlightedChar is { } highlighted &&
            (char.ToLowerInvariant(highlighted) == baseKey.Character || (shiftKey is not null && highlighted == shiftKey.Character));

        // Физическое положение F/J не зависит от языка (см. RussianKeyboardLayout/EnglishKeyboardLayout —
        // домашняя клавиша указательного пальца всегда Column 4 слева и 7 справа), в отличие от
        // символа на ней ('а'/'f' или 'о'/'j').
        var isHomeRowBump = baseKey.Row == KeyRow.Home && (baseKey.Column == 4 || baseKey.Column == 7);

        return new KeyDisplayItem
        {
            Character = baseKey.Character,
            ShiftCharacter = shiftKey?.Character,
            Finger = baseKey.Finger,
            IsHighlighted = isHighlighted,
            IsHomeRowBump = isHomeRowBump,
            Background = isHighlighted ? FingerPalette.ByFinger[baseKey.Finger] : FingerPalette.Neutral,
        };
    }
}
