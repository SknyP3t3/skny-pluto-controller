using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SKNY.PlutoControl.Controls;

public sealed class WaterfallControl : FrameworkElement
{
    private const int Columns = 192;
    private const int Rows = 72;
    private readonly int[] _pixels = new int[Columns * Rows];
    private readonly WriteableBitmap _bitmap = new(Columns, Rows, 96, 96, PixelFormats.Bgr32, null);
    private int _frameCount;

    public static readonly DependencyProperty FrameProperty = DependencyProperty.Register(nameof(Frame), typeof(float[]), typeof(WaterfallControl), new FrameworkPropertyMetadata(null, OnFrameChanged));
    public static readonly DependencyProperty RunningProperty = DependencyProperty.Register(nameof(Running), typeof(bool), typeof(WaterfallControl), new FrameworkPropertyMetadata(true));

    public float[]? Frame { get => (float[]?)GetValue(FrameProperty); set => SetValue(FrameProperty, value); }
    public bool Running { get => (bool)GetValue(RunningProperty); set => SetValue(RunningProperty, value); }

    public WaterfallControl()
    {
        RenderOptions.SetBitmapScalingMode(this, BitmapScalingMode.HighQuality);
        Clear();
    }

    private static void OnFrameChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
    {
        var control = (WaterfallControl)sender;
        control._frameCount++;
        if (control.Running && control._frameCount % 2 == 0 && args.NewValue is float[] frame) control.AddRow(frame);
    }

    public void Clear()
    {
        var background = Color.FromRgb(11, 18, 23);
        var packed = (background.R << 16) | (background.G << 8) | background.B;
        Array.Fill(_pixels, packed);
        UpdateBitmap();
    }

    private void AddRow(float[] frame)
    {
        Array.Copy(_pixels, 0, _pixels, Columns, (Rows - 1) * Columns);
        for (var column = 0; column < Columns; column++)
        {
            var value = frame[Math.Min(frame.Length - 1, (int)((double)column / Columns * frame.Length))];
            var intensity = Math.Max(0, Math.Min(1, (value + 105) / 75d));
            var red = (int)Math.Round(7 + intensity * intensity * 70);
            var green = (int)Math.Round(20 + intensity * 166);
            var blue = (int)Math.Round(29 + intensity * 171);
            _pixels[column] = (red << 16) | (green << 8) | blue;
        }
        UpdateBitmap();
    }

    private void UpdateBitmap()
    {
        _bitmap.Lock();
        _bitmap.WritePixels(new Int32Rect(0, 0, Columns, Rows), _pixels, Columns * 4, 0);
        _bitmap.Unlock();
        InvalidateVisual();
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        base.OnRender(drawingContext);
        drawingContext.DrawImage(_bitmap, new Rect(0, 0, ActualWidth, ActualHeight));
    }
}
