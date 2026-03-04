using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace DrawingApp.Views
{
    public partial class SettingsDialog : Window, INotifyPropertyChanged
    {
        private bool _showStatusBar = true;
        private bool _showToolPanel = true;
        private bool _showPropertiesPanel = true;
        private bool _confirmBeforeClose = true;
        private int _maxRecentFiles = 10;
        private bool _clearRecentOnExit = false;
        private int _defaultCanvasWidth = 800;
        private int _defaultCanvasHeight = 600;
        private int _defaultPenThickness = 2;
        private bool _enableAntiAliasing = true;
        private bool _enableFillByDefault = false;
        private bool _isLightTheme = true;
        private bool _isDarkTheme = false;
        private bool _isSystemTheme = false;
        private bool _showTooltips = true;
        private bool _enableAnimations = true;
        private int _tooltipDelay = 500;
        private bool _enableHardwareAcceleration = true;
        private bool _enableUndoRedo = true;
        private int _undoHistoryLimit = 50;
        private bool _enableLogging = true;
        private int _logLevel = 2;

        public bool ShowStatusBar
        {
            get => _showStatusBar;
            set { _showStatusBar = value; OnPropertyChanged(); }
        }

        public bool ShowToolPanel
        {
            get => _showToolPanel;
            set { _showToolPanel = value; OnPropertyChanged(); }
        }

        public bool ShowPropertiesPanel
        {
            get => _showPropertiesPanel;
            set { _showPropertiesPanel = value; OnPropertyChanged(); }
        }

        public bool ConfirmBeforeClose
        {
            get => _confirmBeforeClose;
            set { _confirmBeforeClose = value; OnPropertyChanged(); }
        }

        public int MaxRecentFiles
        {
            get => _maxRecentFiles;
            set { _maxRecentFiles = value; OnPropertyChanged(); }
        }

        public bool ClearRecentOnExit
        {
            get => _clearRecentOnExit;
            set { _clearRecentOnExit = value; OnPropertyChanged(); }
        }

        public int DefaultCanvasWidth
        {
            get => _defaultCanvasWidth;
            set { _defaultCanvasWidth = value; OnPropertyChanged(); }
        }

        public int DefaultCanvasHeight
        {
            get => _defaultCanvasHeight;
            set { _defaultCanvasHeight = value; OnPropertyChanged(); }
        }

        public int DefaultPenThickness
        {
            get => _defaultPenThickness;
            set { _defaultPenThickness = value; OnPropertyChanged(); }
        }

        public bool EnableAntiAliasing
        {
            get => _enableAntiAliasing;
            set { _enableAntiAliasing = value; OnPropertyChanged(); }
        }

        public bool EnableFillByDefault
        {
            get => _enableFillByDefault;
            set { _enableFillByDefault = value; OnPropertyChanged(); }
        }

        public bool IsLightTheme
        {
            get => _isLightTheme;
            set { _isLightTheme = value; OnPropertyChanged(); }
        }

        public bool IsDarkTheme
        {
            get => _isDarkTheme;
            set { _isDarkTheme = value; OnPropertyChanged(); }
        }

        public bool IsSystemTheme
        {
            get => _isSystemTheme;
            set { _isSystemTheme = value; OnPropertyChanged(); }
        }

        public bool ShowTooltips
        {
            get => _showTooltips;
            set { _showTooltips = value; OnPropertyChanged(); }
        }

        public bool EnableAnimations
        {
            get => _enableAnimations;
            set { _enableAnimations = value; OnPropertyChanged(); }
        }

        public int TooltipDelay
        {
            get => _tooltipDelay;
            set { _tooltipDelay = value; OnPropertyChanged(); }
        }

        public bool EnableHardwareAcceleration
        {
            get => _enableHardwareAcceleration;
            set { _enableHardwareAcceleration = value; OnPropertyChanged(); }
        }

        public bool EnableUndoRedo
        {
            get => _enableUndoRedo;
            set { _enableUndoRedo = value; OnPropertyChanged(); }
        }

        public int UndoHistoryLimit
        {
            get => _undoHistoryLimit;
            set { _undoHistoryLimit = value; OnPropertyChanged(); }
        }

        public bool EnableLogging
        {
            get => _enableLogging;
            set { _enableLogging = value; OnPropertyChanged(); }
        }

        public int LogLevel
        {
            get => _logLevel;
            set { _logLevel = value; OnPropertyChanged(); }
        }

        public SettingsDialog()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            ShowStatusBar = true;
            ShowToolPanel = true;
            ShowPropertiesPanel = true;
            ConfirmBeforeClose = true;
            MaxRecentFiles = 10;
            ClearRecentOnExit = false;
            DefaultCanvasWidth = 800;
            DefaultCanvasHeight = 600;
            DefaultPenThickness = 2;
            EnableAntiAliasing = true;
            EnableFillByDefault = false;
            IsLightTheme = true;
            IsDarkTheme = false;
            IsSystemTheme = false;
            ShowTooltips = true;
            EnableAnimations = true;
            TooltipDelay = 500;
            EnableHardwareAcceleration = true;
            EnableUndoRedo = true;
            UndoHistoryLimit = 50;
            EnableLogging = true;
            LogLevel = 2;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
