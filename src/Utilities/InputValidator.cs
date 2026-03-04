using System;
using System.IO;
using System.Linq;

namespace DrawingApp.Utilities
{
    public static class InputValidator
    {
        public static bool ValidateImageDimensions(int width, int height, out string? errorMessage)
        {
            errorMessage = null;

            if (width <= 0 || height <= 0)
            {
                errorMessage = "Width and height must be greater than 0.";
                return false;
            }

            if (width > 10000 || height > 10000)
            {
                errorMessage = "Width and height must not exceed 10,000 pixels.";
                return false;
            }

            long totalPixels = (long)width * height;
            if (totalPixels > 100_000_000) // 100 megapixels
            {
                errorMessage = "Total image size exceeds maximum allowed (100 megapixels).";
                return false;
            }

            return true;
        }

        public static bool ValidateFilePath(string? filePath, out string? errorMessage)
        {
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(filePath))
            {
                errorMessage = "File path cannot be empty.";
                return false;
            }

            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    errorMessage = $"Directory does not exist: {directory}";
                    return false;
                }

                var invalidChars = Path.GetInvalidPathChars();
                if (filePath.Any(c => invalidChars.Contains(c)))
                {
                    errorMessage = "File path contains invalid characters.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Invalid file path: {ex.Message}";
                return false;
            }
        }

        public static bool ValidateNumericInput(string input, int min, int max, out int value, out string? errorMessage)
        {
            errorMessage = null;
            value = 0;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Input cannot be empty.";
                return false;
            }

            if (!int.TryParse(input, out value))
            {
                errorMessage = "Input must be a valid number.";
                return false;
            }

            if (value < min || value > max)
            {
                errorMessage = $"Value must be between {min} and {max}.";
                return false;
            }

            return true;
        }

        public static bool ValidateColorValue(int value, out string? errorMessage)
        {
            errorMessage = null;

            if (value < 0 || value > 255)
            {
                errorMessage = "Color value must be between 0 and 255.";
                return false;
            }

            return true;
        }

        public static bool ValidateThickness(int thickness, out string? errorMessage)
        {
            errorMessage = null;

            if (thickness < 1)
            {
                errorMessage = "Thickness must be at least 1 pixel.";
                return false;
            }

            if (thickness > 100)
            {
                errorMessage = "Thickness cannot exceed 100 pixels.";
                return false;
            }

            return true;
        }

        public static bool ValidateFontSize(double fontSize, out string? errorMessage)
        {
            errorMessage = null;

            if (fontSize < 6)
            {
                errorMessage = "Font size must be at least 6 points.";
                return false;
            }

            if (fontSize > 200)
            {
                errorMessage = "Font size cannot exceed 200 points.";
                return false;
            }

            return true;
        }

        public static bool ValidateZoomLevel(double zoom, out string? errorMessage)
        {
            errorMessage = null;

            if (zoom < 0.1)
            {
                errorMessage = "Zoom level cannot be less than 10%.";
                return false;
            }

            if (zoom > 10.0)
            {
                errorMessage = "Zoom level cannot exceed 1000%.";
                return false;
            }

            return true;
        }
    }
}
