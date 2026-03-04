using System.Windows.Media.Imaging;

namespace DrawingApp.Services
{
    public interface IMemoryManagementService
    {
        BitmapSource OptimizeImage(BitmapSource image, int maxWidth = 4096, int maxHeight = 4096);
        void ForceGarbageCollection();
        long GetMemoryUsage();
        bool IsMemoryPressureHigh();
    }
}
