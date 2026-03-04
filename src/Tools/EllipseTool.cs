using DrawingApp.Utilities;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class EllipseTool : DrawingTool
    {
        private Point _startPoint;
        private bool _isDrawing;
        private WriteableBitmap? _originalBitmap;

        public EllipseTool()
        {
            Name = "Ellipse";
            Thickness = 2;
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            _startPoint = position;
            _isDrawing = true;
            
            // Save original bitmap state for preview
            _originalBitmap = bitmap.Clone();
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            if (!_isDrawing || _originalBitmap == null) return;

            CopyBitmap(_originalBitmap, bitmap);
            var rect = GeometryHelper.GetBoundingRect(_startPoint, position);

            if (AntiAlias)
            {
                AntiAliasRenderer.DrawEllipse(bitmap, rect, Color, Thickness, IsFilled);
            }
            else
            {
                DrawEllipse(bitmap, rect, Color, Thickness, IsFilled);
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
                AntiAliasRenderer.DrawEllipse(bitmap, rect, Color, Thickness, IsFilled);
            }
            else
            {
                DrawEllipse(bitmap, rect, Color, Thickness, IsFilled);
            }

            _originalBitmap = null;
        }

        private void DrawEllipse(WriteableBitmap bitmap, Rect rect, Color color, int thickness, bool filled)
        {
            int centerX = (int)(rect.X + rect.Width / 2);
            int centerY = (int)(rect.Y + rect.Height / 2);
            int radiusX = (int)(rect.Width / 2);
            int radiusY = (int)(rect.Height / 2);

            if (radiusX <= 0 || radiusY <= 0) return;

            if (filled)
            {
                DrawFilledEllipse(bitmap, centerX, centerY, radiusX, radiusY, color);
            }
            else
            {
                DrawEllipseOutline(bitmap, centerX, centerY, radiusX, radiusY, color, thickness);
            }
        }

        private void DrawFilledEllipse(WriteableBitmap bitmap, int centerX, int centerY, int radiusX, int radiusY, Color color)
        {
            for (int y = -radiusY; y <= radiusY; y++)
            {
                for (int x = -radiusX; x <= radiusX; x++)
                {
                    // Check if point is inside ellipse: (x/a)^2 + (y/b)^2 <= 1
                    double normalizedX = (double)x / radiusX;
                    double normalizedY = (double)y / radiusY;
                    
                    if (normalizedX * normalizedX + normalizedY * normalizedY <= 1.0)
                    {
                        int px = centerX + x;
                        int py = centerY + y;
                        ImageHelper.SetPixel(bitmap, px, py, color);
                    }
                }
            }
        }

        private void DrawEllipseOutline(WriteableBitmap bitmap, int centerX, int centerY, int radiusX, int radiusY, Color color, int thickness)
        {
            // Use parametric equation of ellipse: x = a*cos(t), y = b*sin(t)
            int steps = Math.Max(radiusX, radiusY) * 4;
            if (steps < 4) steps = 4;

            double prevX = centerX + radiusX;
            double prevY = centerY;

            for (int i = 1; i <= steps; i++)
            {
                double t = 2 * Math.PI * i / steps;
                double x = centerX + radiusX * Math.Cos(t);
                double y = centerY + radiusY * Math.Sin(t);

                // Draw line from previous point to current point
                DrawThickLine(bitmap, (int)prevX, (int)prevY, (int)x, (int)y, color, thickness);

                prevX = x;
                prevY = y;
            }
        }

        private void DrawThickLine(WriteableBitmap bitmap, int x0, int y0, int x1, int y1, Color color, int thickness)
        {
            int dx = Math.Abs(x1 - x0);
            int dy = Math.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            int radius = thickness / 2;

            while (true)
            {
                // Draw point with thickness
                for (int x = -radius; x <= radius; x++)
                {
                    for (int y = -radius; y <= radius; y++)
                    {
                        if (x * x + y * y <= radius * radius)
                        {
                            int px = x0 + x;
                            int py = y0 + y;
                            ImageHelper.SetPixel(bitmap, px, py, color);
                        }
                    }
                }

                if (x0 == x1 && y0 == y1) break;

                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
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
