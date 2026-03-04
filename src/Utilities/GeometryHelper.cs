using System;
using System.Windows;

namespace DrawingApp.Utilities
{
    public static class GeometryHelper
    {
        public static double Distance(Point p1, Point p2)
        {
            var dx = p1.X - p2.X;
            var dy = p1.Y - p2.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public static Point Midpoint(Point p1, Point p2)
        {
            return new Point((p1.X + p2.X) / 2, (p1.Y + p2.Y) / 2);
        }

        public static Rect GetBoundingRect(Point p1, Point p2)
        {
            var x = Math.Min(p1.X, p2.X);
            var y = Math.Min(p1.Y, p2.Y);
            var width = Math.Abs(p2.X - p1.X);
            var height = Math.Abs(p2.Y - p1.Y);
            return new Rect(x, y, width, height);
        }

        public static bool IsPointInRect(Point point, Rect rect)
        {
            return point.X >= rect.Left && point.X <= rect.Right &&
                   point.Y >= rect.Top && point.Y <= rect.Bottom;
        }

        public static Point ClampPointToRect(Point point, Rect rect)
        {
            var x = Math.Max(rect.Left, Math.Min(point.X, rect.Right));
            var y = Math.Max(rect.Top, Math.Min(point.Y, rect.Bottom));
            return new Point(x, y);
        }
    }
}
