using DrawingApp.Services;
using DrawingApp.Tools;
using DrawingApp.Utilities;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Views
{
    public partial class DrawingCanvas : UserControl
    {
        private Point _lastPosition;
        private bool _isDrawing;
        private WriteableBitmap? _bitmap;
        private IToolService? _toolService;
        private double _currentZoom = 1.0;

        private const double MinZoom = 0.1;
        private const double MaxZoom = 10.0;

        public event EventHandler<PositionChangedEventArgs>? PositionChanged;
        public event EventHandler<ZoomChangedEventArgs>? ZoomChanged;

        public DrawingCanvas()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            InitializeCanvas(800, 600);
        }

        public void SetToolService(IToolService toolService)
        {
            _toolService = toolService;
            UpdateCursor();
        }

        public double CurrentZoom
        {
            get => _currentZoom;
            set
            {
                var newZoom = Math.Clamp(value, MinZoom, MaxZoom);
                if (Math.Abs(_currentZoom - newZoom) < 0.001) return;

                _currentZoom = newZoom;
                CanvasScale.ScaleX = _currentZoom;
                CanvasScale.ScaleY = _currentZoom;
                ZoomChanged?.Invoke(this, new ZoomChangedEventArgs(_currentZoom));
            }
        }

        public void InitializeCanvas(int width, int height)
        {
            _bitmap = ImageHelper.CreateBlankCanvas(width, height, Colors.White);
            CanvasImage.Source = _bitmap;
            CanvasImage.Width = width;
            CanvasImage.Height = height;
        }

        public void SetImage(BitmapSource image)
        {
            if (image is WriteableBitmap writeableBitmap)
            {
                _bitmap = writeableBitmap;
            }
            else
            {
                _bitmap = new WriteableBitmap(image);
            }

            CanvasImage.Source = _bitmap;
            CanvasImage.Width = _bitmap.PixelWidth;
            CanvasImage.Height = _bitmap.PixelHeight;
        }

        public BitmapSource? GetImage() => _bitmap;

        public void UpdateCursor()
        {
            var tool = _toolService?.ActiveTool;
            if (tool != null)
            {
                CanvasGrid.Cursor = tool.ToolCursor ?? Cursors.Cross;
            }
            else
            {
                CanvasGrid.Cursor = Cursors.Cross;
            }
        }

        private void OnMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (_bitmap == null) return;

            var position = e.GetPosition(CanvasImage);
            _isDrawing = true;
            _lastPosition = position;

            var tool = _toolService?.ActiveTool;
            if (tool is ZoomTool zoomTool)
            {
                HandleZoomClick(zoomTool, position);
                return;
            }

            if (tool is PanTool)
            {
                CanvasGrid.CaptureMouse();
                return;
            }

            tool?.OnMouseDown(position, _bitmap);
            CanvasGrid.CaptureMouse();
            OnPositionChanged(position);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            var position = e.GetPosition(CanvasImage);
            OnPositionChanged(position);

            if (!_isDrawing || _bitmap == null) return;

            var tool = _toolService?.ActiveTool;

            if (tool is PanTool panTool)
            {
                double deltaX = position.X - _lastPosition.X;
                double deltaY = position.Y - _lastPosition.Y;
                
                CanvasScrollViewer.ScrollToHorizontalOffset(
                    CanvasScrollViewer.HorizontalOffset - deltaX * _currentZoom);
                CanvasScrollViewer.ScrollToVerticalOffset(
                    CanvasScrollViewer.VerticalOffset - deltaY * _currentZoom);
                return;
            }

            tool?.OnMouseMove(position, _bitmap);
            _lastPosition = position;
        }

        private void OnMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDrawing || _bitmap == null) return;

            _isDrawing = false;
            var position = e.GetPosition(CanvasImage);

            var tool = _toolService?.ActiveTool;
            if (tool is not ZoomTool && tool is not PanTool)
            {
                tool?.OnMouseUp(position, _bitmap);
            }

            CanvasGrid.ReleaseMouseCapture();
        }

        private void OnMouseLeave(object sender, MouseEventArgs e)
        {
            // Continue drawing if mouse leaves (captured)
        }

        private void OnMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                double factor = e.Delta > 0 ? 1.15 : 1.0 / 1.15;
                CurrentZoom *= factor;
                e.Handled = true;
            }
        }

        private void HandleZoomClick(ZoomTool zoomTool, Point position)
        {
            _isDrawing = false;
            double factor = zoomTool.Mode == ZoomMode.ZoomIn ? 1.25 : 1.0 / 1.25;
            CurrentZoom *= factor;
        }

        private void OnPositionChanged(Point position)
        {
            PositionChanged?.Invoke(this, new PositionChangedEventArgs(position));
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            CurrentZoom *= 1.25;
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            CurrentZoom /= 1.25;
        }

        private void ResetZoom_Click(object sender, RoutedEventArgs e)
        {
            CurrentZoom = 1.0;
        }

        private void ClearCanvas_Click(object sender, RoutedEventArgs e)
        {
            if (_bitmap != null)
            {
                var result = MessageBox.Show("Are you sure you want to clear the canvas?", 
                    "Clear Canvas", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    InitializeCanvas(_bitmap.PixelWidth, _bitmap.PixelHeight);
                }
            }
        }

        private void ResizeCanvas_Click(object sender, RoutedEventArgs e)
        {
            if (_bitmap != null)
            {
                var dialog = new ResizeCanvasDialog(_bitmap.PixelWidth, _bitmap.PixelHeight);
                dialog.Owner = Window.GetWindow(this);
                if (dialog.ShowDialog() == true)
                {
                    InitializeCanvas(dialog.NewWidth, dialog.NewHeight);
                }
            }
        }
    }

    public class PositionChangedEventArgs : EventArgs
    {
        public Point Position { get; }
        public int X => (int)Position.X;
        public int Y => (int)Position.Y;

        public PositionChangedEventArgs(Point position)
        {
            Position = position;
        }
    }

    public class ZoomChangedEventArgs : EventArgs
    {
        public double Zoom { get; }

        public ZoomChangedEventArgs(double zoom)
        {
            Zoom = zoom;
        }
    }
}
