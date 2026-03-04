using DrawingApp.Services;
using DrawingApp.ViewModels;
using DrawingApp.Views;
using Fluent;
using System.ComponentModel;

namespace DrawingApp
{
    public partial class MainWindow : RibbonWindow
    {
        private readonly MainViewModel _viewModel;
        private readonly IToolService _toolService;

        public MainWindow(MainViewModel viewModel, IToolService toolService)
        {
            InitializeComponent();
            _viewModel = viewModel;
            _toolService = toolService;
            DataContext = viewModel;

            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, System.Windows.RoutedEventArgs e)
        {
            _toolService.InitializeTools();
            Canvas.SetToolService(_toolService);

            Canvas.PositionChanged += (s, args) =>
            {
                _viewModel.CursorPosition = $"{args.X},{args.Y}";
            };

            Canvas.ZoomChanged += (s, args) =>
            {
                _viewModel.CurrentZoom = args.Zoom;
            };

            _viewModel.PropertyChanged += OnViewModelPropertyChanged;

            SyncCanvasWithDocument();
        }

        private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.CurrentDocument))
            {
                SyncCanvasWithDocument();
            }
        }

        private void SyncCanvasWithDocument()
        {
            var doc = _viewModel.CurrentDocument;
            if (doc?.Image != null)
            {
                Canvas.SetImage(doc.Image);
            }
            else if (doc != null)
            {
                Canvas.InitializeCanvas(800, 600);
            }
        }
    }
}
