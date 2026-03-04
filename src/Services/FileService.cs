using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using Microsoft.Extensions.Logging;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.PixelFormats;

namespace DrawingApp.Services
{
    public class FileService : IFileService
    {
        private readonly ILogger<FileService> _logger;

        public FileService(ILogger<FileService> logger)
        {
            _logger = logger;
        }

        public async Task<BitmapSource?> LoadImageAsync(string filePath)
        {
            try
            {
                _logger.LogInformation("Loading image from: {FilePath}", filePath);
                
                if (!File.Exists(filePath))
                {
                    _logger.LogWarning("File not found: {FilePath}", filePath);
                    return null;
                }

                var extension = Path.GetExtension(filePath).ToLowerInvariant();
                
                using var stream = File.OpenRead(filePath);
                using var image = await Image.LoadAsync(stream);
                
                var bitmap = ConvertToBitmapSource(image);
                _logger.LogInformation("Image loaded successfully: {FilePath}", filePath);
                return bitmap;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load image: {FilePath}", filePath);
                throw;
            }
        }

        public async Task<bool> SaveImageAsync(BitmapSource image, string filePath, string format, SaveOptions? options = null)
        {
            try
            {
                _logger.LogInformation("Saving image to: {FilePath} with format: {Format}", filePath, format);
                
                options ??= new SaveOptions();
                var encoder = GetEncoder(format, options);
                if (encoder == null)
                {
                    _logger.LogWarning("Unsupported format: {Format}", format);
                    return false;
                }

                using var stream = File.Create(filePath);
                
                // Convert BitmapSource to ImageSharp Image
                var bitmap = ConvertToImage(image);
                await bitmap.SaveAsync(stream, encoder);
                
                _logger.LogInformation("Image saved successfully: {FilePath}", filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save image: {FilePath}", filePath);
                throw;
            }
        }

        public async Task<bool> SaveImageAsync(BitmapSource image, string filePath, SaveOptions? options = null)
        {
            var extension = Path.GetExtension(filePath).ToLowerInvariant();
            var format = extension switch
            {
                ".bmp" => "bmp",
                ".jpg" or ".jpeg" => "jpg",
                ".png" => "png",
                _ => "png"
            };
            
            return await SaveImageAsync(image, filePath, format, options);
        }

        public string[] GetSupportedOpenFormats()
        {
            return new[] { ".bmp", ".jpg", ".jpeg", ".png" };
        }

        public string[] GetSupportedSaveFormats()
        {
            return new[] { ".bmp", ".jpg", ".png" };
        }

        public string GetFilterString()
        {
            return "Image Files (*.bmp;*.jpg;*.jpeg;*.png)|*.bmp;*.jpg;*.jpeg;*.png|" +
                   "Bitmap Files (*.bmp)|*.bmp|" +
                   "JPEG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|" +
                   "PNG Files (*.png)|*.png|" +
                   "All Files (*.*)|*.*";
        }

        private static IImageEncoder? GetEncoder(string format, SaveOptions? options = null)
        {
            options ??= new SaveOptions();
            
            return format.ToLowerInvariant() switch
            {
                "bmp" => new BmpEncoder(),
                "jpg" or "jpeg" => new JpegEncoder { Quality = Math.Clamp(options.JpegQuality, 1, 100) },
                "png" => new PngEncoder 
                { 
                    CompressionLevel = options.PngCompressionLevel,
                    ColorType = PngColorType.RgbWithAlpha
                },
                _ => null
            };
        }

        private static BitmapSource ConvertToBitmapSource(Image image)
        {
            var imageSharpImage = image.CloneAs<Rgba32>();
            int width = imageSharpImage.Width;
            int height = imageSharpImage.Height;
            
            // Convert ImageSharp image to byte array
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var pixel = imageSharpImage[x, y];
                    int index = (y * width + x) * 4;
                    pixels[index] = pixel.B;
                    pixels[index + 1] = pixel.G;
                    pixels[index + 2] = pixel.R;
                    pixels[index + 3] = pixel.A;
                }
            }
            
            // Create WriteableBitmap
            var bitmap = new WriteableBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32, null);
            bitmap.WritePixels(new System.Windows.Int32Rect(0, 0, width, height), pixels, stride, 0);
            
            return bitmap;
        }

        private static Image<Rgba32> ConvertToImage(BitmapSource bitmapSource)
        {
            int width = bitmapSource.PixelWidth;
            int height = bitmapSource.PixelHeight;
            
            // Get pixel data from BitmapSource
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            bitmapSource.CopyPixels(pixels, stride, 0);
            
            // Create ImageSharp image
            var image = new Image<Rgba32>(width, height);
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = (y * width + x) * 4;
                    image[x, y] = new Rgba32(
                        pixels[index + 2], // R
                        pixels[index + 1], // G
                        pixels[index],     // B
                        pixels[index + 3]  // A
                    );
                }
            }
            
            return image;
        }
    }
}
