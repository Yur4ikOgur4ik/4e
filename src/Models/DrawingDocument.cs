using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media.Imaging;

namespace DrawingApp.Models
{
    public class DrawingDocument : INotifyPropertyChanged
    {
        private BitmapSource? _image;
        private bool _isModified;
        private string? _filePath;
        private int _width;
        private int _height;

        public event PropertyChangedEventHandler? PropertyChanged;

        public BitmapSource? Image
        {
            get => _image;
            set
            {
                _image = value;
                if (_image != null)
                {
                    _width = (int)_image.PixelWidth;
                    _height = (int)_image.PixelHeight;
                }
            }
        }

        public bool IsModified
        {
            get => _isModified;
            set => _isModified = value;
        }

        public string? FilePath
        {
            get => _filePath;
            set
            {
                if (_filePath != value)
                {
                    _filePath = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FileName));
                    OnPropertyChanged(nameof(DisplayName));
                }
            }
        }

        public int Width => _width;
        public int Height => _height;

        public string? FileName => string.IsNullOrEmpty(_filePath) 
            ? null 
            : System.IO.Path.GetFileName(_filePath);

        public string DisplayName => string.IsNullOrEmpty(_filePath) 
            ? "Untitled" 
            : System.IO.Path.GetFileName(_filePath);

        public bool IsNewDocument => string.IsNullOrEmpty(_filePath);

        public void MarkAsModified()
        {
            _isModified = true;
        }

        public void MarkAsSaved(string? path = null)
        {
            _isModified = false;
            if (!string.IsNullOrEmpty(path))
            {
                _filePath = path;
            }
        }

        public void CreateNew(int width = 800, int height = 600)
        {
            var bitmap = new WriteableBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32, null);
            
            // Fill with white background
            var stride = width * 4;
            var pixels = new byte[height * stride];
            for (int i = 0; i < pixels.Length; i++)
            {
                pixels[i] = 255; // White
            }
            bitmap.WritePixels(new System.Windows.Int32Rect(0, 0, width, height), pixels, stride, 0);
            
            Image = bitmap;
            _filePath = null;
            _isModified = false;
            _width = width;
            _height = height;
        }

        public bool CanClose()
        {
            return !_isModified;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
