using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace TypingTrainer.App.Controls;

/// <summary>
/// Простой линейный график скорости по попыткам (хронологически, слева направо) — то, что в
/// плане проекта называлось "ступенчатая визуализация" по образцу рис. 1/4 книги: не сглаженный
/// тренд, а фактические точки замеров, чтобы было видно и плато, и скачки.
/// </summary>
public partial class SpeedTrendChart : UserControl
{
    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(IReadOnlyList<double>), typeof(SpeedTrendChart),
        new PropertyMetadata(null, OnValuesChanged));

    private static readonly Brush LineBrush = FreezeBrush("#4F46E5");
    private static readonly Brush PointBrush = FreezeBrush("#4F46E5");
    private static readonly Brush GridBrush = FreezeBrush("#E4E4E7");

    public SpeedTrendChart()
    {
        InitializeComponent();
    }

    public IReadOnlyList<double>? Values
    {
        get => (IReadOnlyList<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    private static Brush FreezeBrush(string hex)
    {
        var brush = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)!;
        brush.Freeze();
        return brush;
    }

    private static void OnValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((SpeedTrendChart)d).Redraw();

    private void OnSizeChanged(object sender, SizeChangedEventArgs e) => Redraw();

    private void Redraw()
    {
        RootCanvas.Children.Clear();

        var values = Values;
        var width = RootCanvas.ActualWidth;
        var height = RootCanvas.ActualHeight;

        if (values is null || values.Count == 0 || width <= 0 || height <= 0)
        {
            return;
        }

        const double padding = 12;
        var min = values.Min();
        var max = values.Max();
        if (Math.Abs(max - min) < 1)
        {
            // Плоская линия (все замеры одинаковые/единственный замер) — не даём графику "схлопнуться".
            max += 5;
            min = Math.Max(0, min - 5);
        }

        double XFor(int index) => values.Count == 1
            ? width / 2
            : padding + (width - 2 * padding) * index / (values.Count - 1);

        double YFor(double value) => padding + (height - 2 * padding) * (1 - (value - min) / (max - min));

        // Базовая линия.
        RootCanvas.Children.Add(new Line
        {
            X1 = 0,
            Y1 = height - padding,
            X2 = width,
            Y2 = height - padding,
            Stroke = GridBrush,
            StrokeThickness = 1,
        });

        var polyline = new Polyline { Stroke = LineBrush, StrokeThickness = 2.5, StrokeLineJoin = PenLineJoin.Round };
        for (var i = 0; i < values.Count; i++)
        {
            polyline.Points.Add(new Point(XFor(i), YFor(values[i])));
        }

        RootCanvas.Children.Add(polyline);

        for (var i = 0; i < values.Count; i++)
        {
            var x = XFor(i);
            var y = YFor(values[i]);
            var dot = new Ellipse { Width = 8, Height = 8, Fill = PointBrush };
            Canvas.SetLeft(dot, x - 4);
            Canvas.SetTop(dot, y - 4);
            RootCanvas.Children.Add(dot);
        }
    }
}
