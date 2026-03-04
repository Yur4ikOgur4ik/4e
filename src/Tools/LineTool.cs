using DrawingApp.Utilities;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class LineTool : DrawingTool
    {
        private Point _startPoint;
        private bool _isDrawing;
        private WriteableBitmap? _originalBitmap;

        public LineTool()
        {
            Name = "Line";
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

            if (AntiAlias)
            {
                AntiAliasRenderer.DrawLine(bitmap, _startPoint, position, Color, Thickness);
            }
            else
            {
                DrawLineBresenham(bitmap, _startPoint, position, Color, Thickness);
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

            if (AntiAlias)
            {
                AntiAliasRenderer.DrawLine(bitmap, _startPoint, position, Color, Thickness);
            }
            else
            {
                DrawLineBresenham(bitmap, _startPoint, position, Color, Thickness);
            }

            _originalBitmap = null;
        }

        private void DrawLineBresenham(WriteableBitmap bitmap, Point start, Point end, Color color, int thickness)
        {
            int x0 = (int)start.X;
            int y0 = (int)start.Y;
            int x1 = (int)end.X;
            int y1 = (int)end.Y;

            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            int radius = thickness / 2;

            while (true)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    for (int y = -radius; y <= radius; y++)
                    {
                        if (x * x + y * y <= radius * radius)
                        {
                            ImageHelper.SetPixel(bitmap, x0 + x, y0 + y, color);
                        }
                    }
                }

                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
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
