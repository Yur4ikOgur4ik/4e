using DrawingApp.Utilities;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class TextTool : DrawingTool
    {
        private Point _insertPoint;

        public string FontFamily { get; set; } = "Segoe UI";
        public double FontSize { get; set; } = 16;
        public bool IsBold { get; set; } = false;
        public bool IsItalic { get; set; } = false;
        public string TextContent { get; set; } = "";

        public TextTool()
        {
            Name = "Text";
            ToolCursor = Cursors.IBeam;
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            _insertPoint = position;

            if (string.IsNullOrEmpty(TextContent))
                return;

            RenderTextToBitmap(bitmap, _insertPoint, TextContent);
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            // Text tool doesn't use mouse move
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            // No action needed
        }

        public void RenderTextToBitmap(WriteableBitmap bitmap, Point position, string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            var fontWeight = IsBold ? FontWeights.Bold : FontWeights.Normal;
            var fontStyle = IsItalic ? FontStyles.Italic : FontStyles.Normal;

            var formattedText = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(new FontFamily(FontFamily), fontStyle, fontWeight, FontStretches.Normal),
                FontSize,
                new SolidColorBrush(Color),
                1.0);

            // Render using DrawingVisual
            var drawingVisual = new DrawingVisual();
            
            // Enable anti-aliasing
            RenderOptions.SetEdgeMode(drawingVisual, EdgeMode.Unspecified);
            RenderOptions.SetBitmapScalingMode(drawingVisual, BitmapScalingMode.HighQuality);

            using (var dc = drawingVisual.RenderOpen())
            {
                // Draw existing bitmap
                dc.DrawImage(bitmap, new Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
                // Draw text
                dc.DrawText(formattedText, position);
            }

            var renderTarget = new RenderTargetBitmap(
                bitmap.PixelWidth, bitmap.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            renderTarget.Render(drawingVisual);

            // Copy back to the WriteableBitmap
            int stride = bitmap.PixelWidth * 4;
            byte[] pixels = new byte[bitmap.PixelHeight * stride];
            renderTarget.CopyPixels(pixels, stride, 0);
            bitmap.WritePixels(
                new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight),
                pixels, stride, 0);
        }
    }
}
