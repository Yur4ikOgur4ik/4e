using CommunityToolkit.Mvvm.ComponentModel;
using DrawingApp.Services;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.ViewModels
{
    public partial class DrawingViewModel : ObservableObject
    {
        private readonly IToolService _toolService;

        [ObservableProperty]
        private BitmapSource? _currentImage;

        [ObservableProperty]
        private int _canvasWidth = 800;

        [ObservableProperty]
        private int _canvasHeight = 600;

        [ObservableProperty]
        private bool _isModified;

        [ObservableProperty]
        private string? _filePath;

        [ObservableProperty]
        private double _currentZoom = 1.0;

        public DrawingViewModel(IToolService toolService)
        {
            _toolService = toolService;
        }

        public Color CurrentColor => _toolService.CurrentColor;
        public int CurrentThickness => _toolService.CurrentThickness;
    }
}
