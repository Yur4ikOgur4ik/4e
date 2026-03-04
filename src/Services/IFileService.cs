using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using SixLabors.ImageSharp.Formats.Png;

namespace DrawingApp.Services
{
    public interface IFileService
    {
        Task<BitmapSource?> LoadImageAsync(string filePath);
        Task<bool> SaveImageAsync(BitmapSource image, string filePath, string format, SaveOptions? options = null);
        Task<bool> SaveImageAsync(BitmapSource image, string filePath, SaveOptions? options = null);
        string[] GetSupportedOpenFormats();
        string[] GetSupportedSaveFormats();
        string GetFilterString();
    }

    public class SaveOptions
    {
        public int JpegQuality { get; set; } = 90; // 1-100
        public PngCompressionLevel PngCompressionLevel { get; set; } = PngCompressionLevel.BestCompression;
    }
}
