using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Utilities
{
    public static class ImageHelper
    {
        public static WriteableBitmap CreateBlankCanvas(int width, int height, Color backgroundColor)
        {
            var bitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Pbgra32, null);
            
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            
            // Fill with background color
            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i] = backgroundColor.B;
                pixels[i + 1] = backgroundColor.G;
                pixels[i + 2] = backgroundColor.R;
                pixels[i + 3] = backgroundColor.A;
            }
            
            bitmap.WritePixels(new System.Windows.Int32Rect(0, 0, width, height), pixels, stride, 0);
            return bitmap;
        }

        public static Color GetPixel(WriteableBitmap bitmap, int x, int y)
        {
            if (x < 0 || x >= bitmap.PixelWidth || y < 0 || y >= bitmap.PixelHeight)
                return Colors.Transparent;

            var rect = new System.Windows.Int32Rect(x, y, 1, 1);
            var stride = bitmap.PixelWidth * 4;
            var pixels = new byte[4];
            
            bitmap.CopyPixels(rect, pixels, stride, 0);
            
            return Color.FromArgb(pixels[3], pixels[2], pixels[1], pixels[0]);
        }

        public static void SetPixel(WriteableBitmap bitmap, int x, int y, Color color)
        {
            if (x < 0 || x >= bitmap.PixelWidth || y < 0 || y >= bitmap.PixelHeight)
                return;

            var rect = new System.Windows.Int32Rect(x, y, 1, 1);
            var pixels = new byte[] { color.B, color.G, color.R, color.A };
            
            bitmap.WritePixels(rect, pixels, 4, 0);
        }

        public static bool IsSameColor(Color c1, Color c2, int tolerance = 0)
        {
            return Math.Abs(c1.R - c2.R) <= tolerance &&
                   Math.Abs(c1.G - c2.G) <= tolerance &&
                   Math.Abs(c1.B - c2.B) <= tolerance &&
                   Math.Abs(c1.A - c2.A) <= tolerance;
        }
    }
}
