using System;
using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Extensions.Logging;

namespace DrawingApp.Services
{
    public class MemoryManagementService : IMemoryManagementService
    {
        private readonly ILogger<MemoryManagementService> _logger;
        private const long HighMemoryThreshold = 500 * 1024 * 1024; // 500 MB

        public MemoryManagementService(ILogger<MemoryManagementService> logger)
        {
            _logger = logger;
        }

        public BitmapSource OptimizeImage(BitmapSource image, int maxWidth = 4096, int maxHeight = 4096)
        {
            try
            {
                if (image.PixelWidth <= maxWidth && image.PixelHeight <= maxHeight)
                {
                    return image;
                }

                _logger.LogInformation("Optimizing large image: {Width}x{Height}", image.PixelWidth, image.PixelHeight);

                double scaleX = (double)maxWidth / image.PixelWidth;
                double scaleY = (double)maxHeight / image.PixelHeight;
                double scale = Math.Min(scaleX, scaleY);

                int newWidth = (int)(image.PixelWidth * scale);
                int newHeight = (int)(image.PixelHeight * scale);

                var transformedBitmap = new TransformedBitmap(image, new ScaleTransform(scale, scale));
                
                var renderTarget = new RenderTargetBitmap(
                    newWidth, newHeight, 96, 96, PixelFormats.Pbgra32);
                
                var visual = new DrawingVisual();
                using (var context = visual.RenderOpen())
                {
                    context.DrawImage(transformedBitmap, new System.Windows.Rect(0, 0, newWidth, newHeight));
                }
                
                renderTarget.Render(visual);
                renderTarget.Freeze();

                _logger.LogInformation("Image optimized to: {Width}x{Height}", newWidth, newHeight);
                return renderTarget;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to optimize image");
                return image;
            }
        }

        public void ForceGarbageCollection()
        {
            try
            {
                _logger.LogInformation("Forcing garbage collection");
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during garbage collection");
            }
        }

        public long GetMemoryUsage()
        {
            try
            {
                using var process = Process.GetCurrentProcess();
                return process.WorkingSet64;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get memory usage");
                return 0;
            }
        }

        public bool IsMemoryPressureHigh()
        {
            var memoryUsage = GetMemoryUsage();
            var isHigh = memoryUsage > HighMemoryThreshold;
            
            if (isHigh)
            {
                _logger.LogWarning("High memory pressure detected: {MemoryMB} MB", memoryUsage / (1024 * 1024));
            }
            
            return isHigh;
        }
    }
}
