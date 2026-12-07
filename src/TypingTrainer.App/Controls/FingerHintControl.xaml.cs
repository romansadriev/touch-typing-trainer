using System.Windows;
using System.Windows.Controls;
using TypingTrainer.Core.Layouts;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Диаграмма десяти пальцев под клавиатурой: раскрашена той же палитрой, что и клавиши
/// (см. <see cref="FingerPalette"/>), а палец, которым нужно бить следующую клавишу, подсвечивается
/// синхронно с подсветкой самой клавиши в <see cref="KeyboardControl"/>. Большие пальцы (бьют по
/// пробелу) в зональную модель <see cref="Finger"/> не входят, поэтому подсвечиваются оба сразу,
/// когда следующий символ — пробел.
/// </summary>
public partial class FingerHintControl : UserControl
{
    // Высоты капсул имитируют естественную длину пальцев (средний длиннее, мизинец короче).
    private static readonly (Finger? Finger, double Height)[] LeftHandFingers =
    [
        (Finger.LeftPinky, 56), (Finger.LeftRing, 66), (Finger.LeftMiddle, 74), (Finger.LeftIndex, 66), (null, 42),
    ];

    private static readonly (Finger? Finger, double Height)[] RightHandFingers =
    [
        (null, 42), (Finger.RightIndex, 66), (Finger.RightMiddle, 74), (Finger.RightRing, 66), (Finger.RightPinky, 56),
    ];

    public static readonly DependencyProperty HighlightedFingerProperty = DependencyProperty.Register(
        nameof(HighlightedFinger), typeof(Finger?), typeof(FingerHintControl),
        new PropertyMetadata(null, OnVisualsChanged));

    public static readonly DependencyProperty IsSpaceHighlightedProperty = DependencyProperty.Register(
        nameof(IsSpaceHighlighted), typeof(bool), typeof(FingerHintControl),
        new PropertyMetadata(false, OnVisualsChanged));

    public FingerHintControl()
    {
        InitializeComponent();
        Rebuild();
    }

    public Finger? HighlightedFinger
    {
        get => (Finger?)GetValue(HighlightedFingerProperty);
        set => SetValue(HighlightedFingerProperty, value);
    }

    public bool IsSpaceHighlighted
    {
        get => (bool)GetValue(IsSpaceHighlightedProperty);
        set => SetValue(IsSpaceHighlightedProperty, value);
    }

    private static void OnVisualsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((FingerHintControl)d).Rebuild();

    private void Rebuild()
    {
        LeftHand.ItemsSource = LeftHandFingers.Select(BuildItem).ToList();
        RightHand.ItemsSource = RightHandFingers.Select(BuildItem).ToList();
    }

    private FingerDisplayItem BuildItem((Finger? Finger, double Height) spec) => new()
    {
        Height = spec.Height,
        Background = spec.Finger is { } finger ? FingerPalette.ByFinger[finger] : FingerPalette.Thumb,
        IsHighlighted = spec.Finger is { } f ? HighlightedFinger == f : IsSpaceHighlighted,
    };
}
