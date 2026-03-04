using DrawingApp.Utilities;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class EraserTool : DrawingTool
    {
        private Point _lastPoint;
        private bool _isDrawing;
        private int _radius = 10;

        public EraserTool()
        {
            Name = "Eraser";
        }

        public int Radius
        {
            get => _radius;
            set => _radius = Math.Clamp(value, 5, 100);
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            _lastPoint = position;
            _isDrawing = true;
            
            // Erase initial point
            ErasePoint(bitmap, (int)position.X, (int)position.Y);
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            if (!_isDrawing) return;

            // Erase along the path from last point to current point
            EraseLine(bitmap, _lastPoint, position);
            _lastPoint = position;
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            _isDrawing = false;
            // Erase final point
            ErasePoint(bitmap, (int)position.X, (int)position.Y);
        }

        private void ErasePoint(WriteableBitmap bitmap, int centerX, int centerY)
        {
            var eraseColor = Colors.White;
            
            for (int x = -_radius; x <= _radius; x++)
            {
                for (int y = -_radius; y <= _radius; y++)
                {
                    if (x * x + y * y <= _radius * _radius)
                    {
                        int px = centerX + x;
                        int py = centerY + y;
                        ImageHelper.SetPixel(bitmap, px, py, eraseColor);
                    }
                }
            }
        }

        private void EraseLine(WriteableBitmap bitmap, Point start, Point end)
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

            var eraseColor = Colors.White;

            while (true)
            {
                // Erase point with radius
                for (int x = -_radius; x <= _radius; x++)
                {
                    for (int y = -_radius; y <= _radius; y++)
                    {
                        if (x * x + y * y <= _radius * _radius)
                        {
                            int px = x0 + x;
                            int py = y0 + y;
                            ImageHelper.SetPixel(bitmap, px, py, eraseColor);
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
    }
}
