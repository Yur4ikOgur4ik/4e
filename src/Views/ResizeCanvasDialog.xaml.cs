using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using DrawingApp.Utilities;

namespace DrawingApp.Views
{
    public partial class ResizeCanvasDialog : Window, INotifyPropertyChanged
    {
        private int _currentWidth;
        private int _currentHeight;
        private int _newWidth;
        private int _newHeight;
        private bool _maintainAspectRatio;
        private double _aspectRatio;
        private bool _isUpdating;

        public int CurrentWidth
        {
            get => _currentWidth;
            set
            {
                _currentWidth = value;
                OnPropertyChanged();
            }
        }

        public int CurrentHeight
        {
            get => _currentHeight;
            set
            {
                _currentHeight = value;
                OnPropertyChanged();
            }
        }

        public int NewWidth
        {
            get => _newWidth;
            set
            {
                if (_newWidth != value && value > 0)
                {
                    _newWidth = value;
                    OnPropertyChanged();
                    
                    if (_maintainAspectRatio && !_isUpdating)
                    {
                        _isUpdating = true;
                        NewHeight = (int)(_newWidth / _aspectRatio);
                        _isUpdating = false;
                    }
                }
            }
        }

        public int NewHeight
        {
            get => _newHeight;
            set
            {
                if (_newHeight != value && value > 0)
                {
                    _newHeight = value;
                    OnPropertyChanged();
                    
                    if (_maintainAspectRatio && !_isUpdating)
                    {
                        _isUpdating = true;
                        NewWidth = (int)(_newHeight * _aspectRatio);
                        _isUpdating = false;
                    }
                }
            }
        }

        public bool MaintainAspectRatio
        {
            get => _maintainAspectRatio;
            set
            {
                _maintainAspectRatio = value;
                OnPropertyChanged();
            }
        }

        public ResizeCanvasDialog(int currentWidth, int currentHeight)
        {
            InitializeComponent();
            DataContext = this;
            
            CurrentWidth = currentWidth;
            CurrentHeight = currentHeight;
            NewWidth = currentWidth;
            NewHeight = currentHeight;
            MaintainAspectRatio = false;
            
            _aspectRatio = (double)currentWidth / currentHeight;
            
            WidthTextBox.Focus();
            WidthTextBox.SelectAll();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (!InputValidator.ValidateImageDimensions(NewWidth, NewHeight, out string? errorMessage))
            {
                MessageBox.Show(errorMessage, "Invalid Size", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            DialogResult = true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
