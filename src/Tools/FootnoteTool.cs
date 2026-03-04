using DrawingApp.Utilities;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    /// <summary>
    /// Footnote tool - draws a callout/dialog box shape with optional text.
    /// The shape consists of a rounded rectangle with a triangular pointer at the bottom.
    /// </summary>
    public class FootnoteTool : DrawingTool
    {
        private Point _startPoint;
        private bool _isDrawing;
        private WriteableBitmap? _originalBitmap;

        public string FootnoteText { get; set; } = "";
        public string FontFamily { get; set; } = "Segoe UI";
        public double FontSize { get; set; } = 12;
        public int CornerRadius { get; set; } = 8;
        public int PointerHeight { get; set; } = 20;

        public FootnoteTool()
        {
            Name = "Footnote";
            ToolCursor = Cursors.Cross;
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            _startPoint = position;
            _isDrawing = true;
            _originalBitmap = bitmap.Clone();
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            if (!_isDrawing || _originalBitmap == null) return;

            CopyBitmap(_originalBitmap, bitmap);
            DrawFootnote(bitmap, _startPoint, position, Color, Thickness, IsFilled);
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            if (!_isDrawing) return;

            _isDrawing = false;

            if (_originalBitmap != null)
            {
                CopyBitmap(_originalBitmap, bitmap);
            }

            DrawFootnote(bitmap, _startPoint, position, Color, Thickness, IsFilled);
            _originalBitmap = null;
        }

        private void DrawFootnote(WriteableBitmap bitmap, Point start, Point end, Color color, int thickness, bool filled)
        {
            var rect = GeometryHelper.GetBoundingRect(start, end);

            if (rect.Width < 10 || rect.Height < 10) return;

            // Reserve space for the pointer at the bottom
            int bodyHeight = Math.Max((int)rect.Height - PointerHeight, 10);
            int bodyX = (int)rect.X;
            int bodyY = (int)rect.Y;
            int bodyW = (int)rect.Width;

            // Use DrawingVisual for anti-aliased rendering
            var drawingVisual = new DrawingVisual();
            RenderOptions.SetEdgeMode(drawingVisual, EdgeMode.Unspecified);
            RenderOptions.SetBitmapScalingMode(drawingVisual, BitmapScalingMode.HighQuality);

            using (var dc = drawingVisual.RenderOpen())
            {
                // Draw existing bitmap first
                dc.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));

                var pen = new Pen(new SolidColorBrush(color), thickness);
                var fillBrush = filled ? new SolidColorBrush(Color.FromArgb(60, color.R, color.G, color.B)) : Brushes.Transparent;

                double bx = bodyX;
                double by = bodyY;
                double bw = bodyW;
                double bh = bodyHeight;

                // Build the callout shape geometry
                var geometry = new StreamGeometry();
                using (var ctx = geometry.Open())
                {
                    double cr = Math.Min(CornerRadius, Math.Min(bw / 2.0, bh / 2.0));

                    // Pointer origin: center-left of bottom edge
                    double pointerBaseLeft = bx + bw * 0.3;
                    double pointerBaseRight = bx + bw * 0.5;
                    double pointerTipX = bx + bw * 0.2;
                    double pointerTipY = by + bh + PointerHeight;

                    // Start at top-left after corner radius
                    ctx.BeginFigure(new Point(bx + cr, by), true, true);

                    // Top edge
                    ctx.LineTo(new Point(bx + bw - cr, by), true, true);
                    // Top-right corner
                    ctx.ArcTo(new Point(bx + bw, by + cr), new Size(cr, cr), 0, false, SweepDirection.Clockwise, true, true);
                    // Right edge
                    ctx.LineTo(new Point(bx + bw, by + bh - cr), true, true);
                    // Bottom-right corner
                    ctx.ArcTo(new Point(bx + bw - cr, by + bh), new Size(cr, cr), 0, false, SweepDirection.Clockwise, true, true);
                    // Bottom edge right portion
                    ctx.LineTo(new Point(pointerBaseRight, by + bh), true, true);
                    // Pointer tip
                    ctx.LineTo(new Point(pointerTipX, pointerTipY), true, true);
                    // Pointer back to bottom edge
                    ctx.LineTo(new Point(pointerBaseLeft, by + bh), true, true);
                    // Bottom edge left portion
                    ctx.LineTo(new Point(bx + cr, by + bh), true, true);
                    // Bottom-left corner
                    ctx.ArcTo(new Point(bx, by + bh - cr), new Size(cr, cr), 0, false, SweepDirection.Clockwise, true, true);
                    // Left edge
                    ctx.LineTo(new Point(bx, by + cr), true, true);
                    // Top-left corner
                    ctx.ArcTo(new Point(bx + cr, by), new Size(cr, cr), 0, false, SweepDirection.Clockwise, true, true);
                }

                geometry.Freeze();
                dc.DrawGeometry(fillBrush, pen, geometry);

                // Render footnote text inside the box if provided
                if (!string.IsNullOrEmpty(FootnoteText))
                {
                    var formattedText = new FormattedText(
                        FootnoteText,
                        CultureInfo.CurrentCulture,
                        FlowDirection.LeftToRight,
                        new Typeface(new FontFamily(FontFamily), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                        FontSize,
                        new SolidColorBrush(color),
                        1.0);

                    formattedText.MaxTextWidth = Math.Max(bw - 10, 1);
                    formattedText.MaxTextHeight = Math.Max(bh - 10, 1);

                    dc.DrawText(formattedText, new Point(bx + 5, by + 5));
                }
            }

            var renderTarget = new RenderTargetBitmap(
                bitmap.PixelWidth, bitmap.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            renderTarget.Render(drawingVisual);

            int stride = bitmap.PixelWidth * 4;
            byte[] pixels = new byte[bitmap.PixelHeight * stride];
            renderTarget.CopyPixels(pixels, stride, 0);
            bitmap.WritePixels(
                new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight),
                pixels, stride, 0);
        }

        private void CopyBitmap(WriteableBitmap source, WriteableBitmap destination)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];

            source.CopyPixels(pixels, stride, 0);
            destination.WritePixels(new Int32Rect(0, 0, width, height), pixels, stride, 0);
        }
    }
}
