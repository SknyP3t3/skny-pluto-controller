using System.Globalization;
using System.Windows;
using System.Windows.Media;
using SKNY.PlutoControl.Services;

namespace SKNY.PlutoControl.Controls;

public sealed class SpectrumControl : FrameworkElement
{
    public static readonly DependencyProperty FrameProperty = DependencyProperty.Register(nameof(Frame), typeof(float[]), typeof(SpectrumControl), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty FrequencyProperty = DependencyProperty.Register(nameof(Frequency), typeof(double), typeof(SpectrumControl), new FrameworkPropertyMetadata(2437d, FrameworkPropertyMetadataOptions.AffectsRender));
    public static readonly DependencyProperty SampleRateProperty = DependencyProperty.Register(nameof(SampleRate), typeof(double), typeof(SpectrumControl), new FrameworkPropertyMetadata(4d, FrameworkPropertyMetadataOptions.AffectsRender));

    public float[]? Frame { get => (float[]?)GetValue(FrameProperty); set => SetValue(FrameProperty, value); }
    public double Frequency { get => (double)GetValue(FrequencyProperty); set => SetValue(FrequencyProperty, value); }
    public double SampleRate { get => (double)GetValue(SampleRateProperty); set => SetValue(SampleRateProperty, value); }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        var width = ActualWidth;
        var height = ActualHeight;
        if (width < 70 || height < 50) return;
        var background = new SolidColorBrush(Color.FromRgb(11, 18, 23));
        var grid = new Pen(new SolidColorBrush(Color.FromRgb(35, 50, 58)), 1);
        var muted = new SolidColorBrush(Color.FromRgb(127, 146, 157));
        var cyan = new SolidColorBrush(Color.FromRgb(39, 215, 231));
        drawingContext.DrawRectangle(background, null, new Rect(0, 0, width, height));
        var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
        const double left = 43, top = 16, right = 12, bottom = 22;
        var plotWidth = width - left - right;
        var plotHeight = height - top - bottom;
        for (var row = 0; row <= 5; row++)
        {
            var y = top + plotHeight * row / 5;
            drawingContext.DrawLine(grid, new Point(left, y), new Point(width - right, y));
            DrawText(drawingContext, (-20 - row * 18).ToString(), 8, y - 6, 10, muted, dpi);
        }
        for (var column = 0; column <= 8; column++)
        {
            var x = left + plotWidth * column / 8;
            drawingContext.DrawLine(grid, new Point(x, top), new Point(x, height - bottom));
        }

        var frame = Frame ?? SignalModel.CreateFrame(new Models.RxConfiguration { FrequencyMHz = Frequency, SampleRateMSs = SampleRate }, 0);
        var lineGeometry = new StreamGeometry();
        using (var context = lineGeometry.Open())
        {
            for (var index = 0; index < frame.Length; index++)
            {
                var point = TracePoint(index, frame[index], left, top, plotWidth, plotHeight, frame.Length);
                if (index == 0) context.BeginFigure(point, true, false);
                else context.LineTo(point, true, false);
            }
        }
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            var first = TracePoint(0, frame[0], left, top, plotWidth, plotHeight, frame.Length);
            context.BeginFigure(first, true, true);
            for (var index = 1; index < frame.Length; index++) context.LineTo(TracePoint(index, frame[index], left, top, plotWidth, plotHeight, frame.Length), true, false);
            context.LineTo(new Point(width - right, height - bottom), false, false);
            context.LineTo(new Point(left, height - bottom), false, false);
        }
        var fill = new LinearGradientBrush(Color.FromArgb(60, 35, 217, 232), Color.FromArgb(0, 35, 217, 232), 90);
        drawingContext.DrawGeometry(fill, null, geometry);
        drawingContext.DrawGeometry(null, new Pen(cyan, 1.5), lineGeometry);
        drawingContext.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(95, 39, 215, 231)), 1) { DashStyle = DashStyles.Dash }, new Point(left + plotWidth / 2, top), new Point(left + plotWidth / 2, height - bottom));
        DrawText(drawingContext, "CF", left + plotWidth / 2 + 4, top + 3, 8, cyan, dpi);
        var start = Frequency - SampleRate / 2;
        for (var column = 0; column <= 4; column++)
            DrawText(drawingContext, (start + SampleRate * column / 4).ToString("F1"), left + plotWidth * column / 4 - 12, height - 16, 10, muted, dpi);
    }

    private static Point TracePoint(int index, float value, double left, double top, double width, double height, int count) =>
        new(left + (double)index / (count - 1) * width, top + ((-20 - value) / 90d) * height);

    internal static void DrawText(DrawingContext context, string text, double x, double y, double size, Brush brush, double dpi)
    {
        var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Arial"), size, brush, dpi);
        context.DrawText(formatted, new Point(x, y));
    }
}
