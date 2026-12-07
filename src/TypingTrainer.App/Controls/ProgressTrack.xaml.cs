using System.Windows;
using System.Windows.Controls;

namespace TypingTrainer.App.Controls;

/// <summary>Плоская полоса прогресса 0..1 (см. ProgressTrack.xaml для причины, почему не встроенный ProgressBar).</summary>
public partial class ProgressTrack : UserControl
{
    public static readonly DependencyProperty ProgressProperty = DependencyProperty.Register(
        nameof(Progress), typeof(double), typeof(ProgressTrack),
        new PropertyMetadata(0.0, OnProgressChanged));

    public ProgressTrack()
    {
        InitializeComponent();
    }

    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }

    private static void OnProgressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var control = (ProgressTrack)d;
        var fraction = Math.Clamp((double)e.NewValue, 0.0, 1.0);
        control.FillColumn.Width = new GridLength(fraction, GridUnitType.Star);
        control.RemainderColumn.Width = new GridLength(1 - fraction, GridUnitType.Star);
    }
}
