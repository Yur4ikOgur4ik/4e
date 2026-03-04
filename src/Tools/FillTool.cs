using DrawingApp.Utilities;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class FillTool : DrawingTool
    {
        public FillTool()
        {
            Name = "Fill";
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            int x = (int)position.X;
            int y = (int)position.Y;
            
            var targetColor = ImageHelper.GetPixel(bitmap, x, y);
            
            // Don't fill if clicking on the same color
            if (ImageHelper.IsSameColor(targetColor, Color))
                return;

            FloodFill(bitmap, x, y, targetColor, Color);
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            // Fill tool doesn't support dragging
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            // No action needed
        }

        private void FloodFill(WriteableBitmap bitmap, int startX, int startY, Color targetColor, Color replacementColor)
        {
            int width = bitmap.PixelWidth;
            int height = bitmap.PixelHeight;
            
            if (startX < 0 || startX >= width || startY < 0 || startY >= height)
                return;

            var stack = new Stack<(int x, int y)>();
            stack.Push((startX, startY));

            while (stack.Count > 0)
            {
                var (x, y) = stack.Pop();

                if (x < 0 || x >= width || y < 0 || y >= height)
                    continue;

                var currentColor = ImageHelper.GetPixel(bitmap, x, y);
                
                if (!ImageHelper.IsSameColor(currentColor, targetColor))
                    continue;

                ImageHelper.SetPixel(bitmap, x, y, replacementColor);

                // Add neighboring pixels
                stack.Push((x + 1, y));
                stack.Push((x - 1, y));
                stack.Push((x, y + 1));
                stack.Push((x, y - 1));
            }
        }
    }
}
