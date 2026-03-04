using DrawingApp.Utilities;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class RectangleTool : DrawingTool
    {
        private Point _startPoint;
        private bool _isDrawing;
        private WriteableBitmap? _originalBitmap;

        public RectangleTool()
        {
            Name = "Rectangle";
            Thickness = 2;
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
            var rect = GeometryHelper.GetBoundingRect(_startPoint, position);

            if (AntiAlias)
            {
                AntiAliasRenderer.DrawRectangle(bitmap, rect, Color, Thickness, IsFilled);
            }
            else
            {
                DrawRectangle(bitmap, rect, Color, Thickness, IsFilled);
            }
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            if (!_isDrawing) return;

            _isDrawing = false;

            if (_originalBitmap != null)
            {
                CopyBitmap(_originalBitmap, bitmap);
            }

            var rect = GeometryHelper.GetBoundingRect(_startPoint, position);

            if (AntiAlias)
            {
                AntiAliasRenderer.DrawRectangle(bitmap, rect, Color, Thickness, IsFilled);
            }
            else
            {
                DrawRectangle(bitmap, rect, Color, Thickness, IsFilled);
            }

            _originalBitmap = null;
        }

        private void DrawRectangle(WriteableBitmap bitmap, Rect rect, Color color, int thickness, bool filled)
        {
            int x = (int)rect.X;
            int y = (int)rect.Y;
            int w = (int)rect.Width;
            int h = (int)rect.Height;

            if (w <= 0 || h <= 0) return;

            if (filled)
            {
                for (int py = y; py < y + h; py++)
                {
                    for (int px = x; px < x + w; px++)
                    {
                        ImageHelper.SetPixel(bitmap, px, py, color);
                    }
                }
            }
            else
            {
                int radius = thickness / 2;
                // Top and bottom edges
                for (int px = x; px < x + w; px++)
                {
                    for (int t = -radius; t <= radius; t++)
                    {
                        ImageHelper.SetPixel(bitmap, px, y + t, color);
                        ImageHelper.SetPixel(bitmap, px, y + h - 1 + t, color);
                    }
                }
                // Left and right edges
                for (int py = y; py < y + h; py++)
                {
                    for (int t = -radius; t <= radius; t++)
                    {
                        ImageHelper.SetPixel(bitmap, x + t, py, color);
                        ImageHelper.SetPixel(bitmap, x + w - 1 + t, py, color);
                    }
                }
            }
        }

        private void CopyBitmap(WriteableBitmap source, WriteableBitmap destination)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];

            source.CopyPixels(pixels, stride, 0);
            destination.WritePixels(new System.Windows.Int32Rect(0, 0, width, height), pixels, stride, 0);
        }
    }
}
