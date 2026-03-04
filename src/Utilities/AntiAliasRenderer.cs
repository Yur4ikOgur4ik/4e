using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Utilities
{
    /// <summary>
    /// Provides anti-aliased rendering for drawing operations using WPF's DrawingVisual.
    /// </summary>
    public static class AntiAliasRenderer
    {
        public static void DrawLine(WriteableBitmap bitmap, Point start, Point end, Color color, int thickness)
        {
            var visual = CreateVisual(bitmap);
            using (var dc = visual.RenderOpen())
            {
                dc.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
                var pen = new Pen(new SolidColorBrush(color), thickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round
                };
                dc.DrawLine(pen, start, end);
            }
            RenderToWriteableBitmap(visual, bitmap);
        }

        public static void DrawEllipse(WriteableBitmap bitmap, Rect rect, Color color, int thickness, bool filled)
        {
            var visual = CreateVisual(bitmap);
            using (var dc = visual.RenderOpen())
            {
                dc.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
                var pen = new Pen(new SolidColorBrush(color), thickness);
                Brush? fillBrush = filled ? new SolidColorBrush(color) : null;
                double cx = rect.X + rect.Width / 2;
                double cy = rect.Y + rect.Height / 2;
                double rx = rect.Width / 2;
                double ry = rect.Height / 2;
                dc.DrawEllipse(fillBrush, pen, new Point(cx, cy), rx, ry);
            }
            RenderToWriteableBitmap(visual, bitmap);
        }

        public static void DrawRectangle(WriteableBitmap bitmap, Rect rect, Color color, int thickness, bool filled)
        {
            var visual = CreateVisual(bitmap);
            using (var dc = visual.RenderOpen())
            {
                dc.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
                var pen = new Pen(new SolidColorBrush(color), thickness);
                Brush? fillBrush = filled ? new SolidColorBrush(color) : null;
                dc.DrawRectangle(fillBrush, pen, rect);
            }
            RenderToWriteableBitmap(visual, bitmap);
        }

        private static DrawingVisual CreateVisual(WriteableBitmap bitmap)
        {
            var visual = new DrawingVisual();
            RenderOptions.SetEdgeMode(visual, EdgeMode.Unspecified);
            RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
            return visual;
        }

        public static void RenderToWriteableBitmap(DrawingVisual visual, WriteableBitmap bitmap)
        {
            var renderTarget = new RenderTargetBitmap(
                bitmap.PixelWidth, bitmap.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            renderTarget.Render(visual);

            int stride = bitmap.PixelWidth * 4;
            byte[] pixels = new byte[bitmap.PixelHeight * stride];
            renderTarget.CopyPixels(pixels, stride, 0);
            bitmap.WritePixels(
                new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight),
                pixels, stride, 0);
        }
    }
}
