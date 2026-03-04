using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DrawingApp.Models;
using DrawingApp.Services;
using DrawingApp.Utilities;
using Microsoft.Extensions.Logging;
using System.Windows.Media;
using System.Threading.Tasks;

namespace DrawingApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IFileService _fileService;
        private readonly IDialogService _dialogService;
        private readonly IToolService _toolService;
        private readonly IRecentFilesService _recentFilesService;
        private readonly IDockingService? _dockingService;
        private readonly IWindowArrangementService _windowArrangementService;
        private readonly IThemeService _themeService;
        private readonly IBackupService _backupService;
        private readonly IMemoryManagementService _memoryManagementService;
        private readonly IAccessibilityService _accessibilityService;
        private readonly ExceptionHandler _exceptionHandler;
        private readonly ILogger<MainViewModel> _logger;

        [ObservableProperty]
        private string _windowTitle = "Drawing Application";

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _statusMessage = "Ready";

        [ObservableProperty]
        private DrawingDocument? _currentDocument;

        [ObservableProperty]
        private bool _hasDocument;

        [ObservableProperty]
        private int _documentCount;

        // Ribbon Properties
        [ObservableProperty]
        private bool _isFilled = false;

        [ObservableProperty]
        private bool _isStatusBarVisible = true;

        [ObservableProperty]
        private bool _isToolPanelVisible = true;

        [ObservableProperty]
        private bool _isPropertiesPanelVisible = true;

        [ObservableProperty]
        private string _cursorPosition = "0,0";

        [ObservableProperty]
        private string _currentDocumentSize = "800x600";

        [ObservableProperty]
        private string _currentToolName = "Pen";

        [ObservableProperty]
        private double _currentZoom = 1.0;

        [ObservableProperty]
        private Color _currentColor = Colors.Black;

        [ObservableProperty]
        private int _currentThickness = 2;

        [ObservableProperty]
        private System.Collections.Generic.IReadOnlyList<string> _recentFiles = new System.Collections.Generic.List<string>();

        public MainViewModel(
            IFileService fileService, 
            IDialogService dialogService, 
            IToolService toolService,
            IRecentFilesService recentFilesService,
            IWindowArrangementService windowArrangementService,
            IThemeService themeService,
            IBackupService backupService,
            IMemoryManagementService memoryManagementService,
            IAccessibilityService accessibilityService,
            ExceptionHandler exceptionHandler,
            ILogger<MainViewModel> logger,
            IDockingService? dockingService = null)
        {
            _fileService = fileService;
            _dialogService = dialogService;
            _toolService = toolService;
            _recentFilesService = recentFilesService;
            _dockingService = dockingService;
            _windowArrangementService = windowArrangementService;
            _themeService = themeService;
            _backupService = backupService;
            _memoryManagementService = memoryManagementService;
            _accessibilityService = accessibilityService;
            _exceptionHandler = exceptionHandler;
            _logger = logger;

            _toolService.InitializeTools();
            _recentFiles = _recentFilesService.RecentFiles;
            _recentFilesService.RecentFilesChanged += (s, e) => RecentFiles = _recentFilesService.RecentFiles;
            
            _backupService.EnableAutoBackup(true, 5);
            
            CheckForBackup();
            
            _logger.LogInformation("MainViewModel initialized");
        }

        private static bool _backupChecked = false;

        private async void CheckForBackup()
        {
            if (_backupChecked) return;
            _backupChecked = true;
            try
            {
                if (_backupService.HasBackup())
                {
                    var result = _dialogService.ShowConfirmDialog(
                        "A backup from a previous session was found. Would you like to restore it?",
                        "Restore Backup");
                    
                    if (result)
                    {
                        var document = await _backupService.RestoreBackupAsync();
                        if (document != null)
                        {
                            CurrentDocument = document;
                            StatusMessage = "Backup restored successfully";
                            _logger.LogInformation("Backup restored");
                        }
                    }
                    else
                    {
                        _backupService.ClearBackup();
                    }
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to check for backup");
            }
        }

        partial void OnCurrentDocumentChanged(DrawingDocument? value)
        {
            HasDocument = value != null;
            if (value != null)
            {
                CurrentDocumentSize = $"{value.Width}x{value.Height}";
                
                Task.Run(async () =>
                {
                    await _backupService.CreateBackupAsync(value);
                });
            }
            UpdateWindowTitle();
        }

        partial void OnIsFilledChanged(bool value)
        {
            _toolService.IsFilled = value;
        }

        partial void OnCurrentColorChanged(System.Windows.Media.Color value)
        {
            _toolService.SetColor(value);
        }

        partial void OnCurrentThicknessChanged(int value)
        {
            _toolService.SetThickness(value);
        }

        private void UpdateWindowTitle()
        {
            if (CurrentDocument == null)
            {
                WindowTitle = "Drawing Application";
            }
            else
            {
                var modifiedIndicator = CurrentDocument.IsModified ? " *" : "";
                WindowTitle = $"{CurrentDocument.DisplayName}{modifiedIndicator} - Drawing Application";
            }
        }

        public void InitializeNewDocument()
        {
            CurrentDocument = new DrawingDocument();
            CurrentDocument.CreateNew(800, 600);
            DocumentCount++;
            StatusMessage = "New document created";
            CurrentDocumentSize = "800x600";
        }

        [RelayCommand]
        private async Task NewFileAsync()
        {
            try
            {
                _logger.LogInformation("Creating new file");

                if (CurrentDocument == null)
                {
                    InitializeNewDocument();
                    _logger.LogInformation("New document created in current window");
                }
                else
                {
                    _windowArrangementService.OpenNewWindow();
                    _logger.LogInformation("New window opened");
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to create new document");
            }
        }

        [RelayCommand]
        private async Task OpenFileAsync()
        {
            DrawingApp.Views.ProgressDialog? progressDialog = null;
            try
            {
                _logger.LogInformation("Opening file");
                
                var filePath = _dialogService.ShowOpenFileDialog(_fileService.GetFilterString());
                if (string.IsNullOrEmpty(filePath))
                    return;

                if (CurrentDocument != null && !CurrentDocument.CanClose())
                {
                    var result = _dialogService.ShowConfirmDialog(
                        $"Do you want to save changes to {CurrentDocument.DisplayName}?", 
                        "Save Changes");
                    
                    if (result)
                    {
                        await SaveFileAsync();
                    }
                }

                progressDialog = new DrawingApp.Views.ProgressDialog();
                progressDialog.Owner = System.Windows.Application.Current.MainWindow;
                progressDialog.SetTitle("Loading Image");
                progressDialog.SetMessage($"Loading {System.IO.Path.GetFileName(filePath)}...");
                progressDialog.Show();

                IsBusy = true;
                StatusMessage = "Loading image...";

                var image = await _fileService.LoadImageAsync(filePath);
                if (image != null)
                {
                    progressDialog.SetMessage("Optimizing image...");
                    
                    if (_memoryManagementService.IsMemoryPressureHigh())
                    {
                        _memoryManagementService.ForceGarbageCollection();
                    }
                    
                    var optimizedImage = _memoryManagementService.OptimizeImage(image);

                    CurrentDocument = new DrawingDocument
                    {
                        Image = optimizedImage,
                        FilePath = filePath,
                        IsModified = false
                    };
                    
                    DocumentCount++;
                    CurrentDocumentSize = $"{CurrentDocument.Width}x{CurrentDocument.Height}";
                    StatusMessage = $"Opened {System.IO.Path.GetFileName(filePath)}";
                    
                    _recentFilesService.AddFile(filePath);
                    _accessibilityService.AnnounceToScreenReader($"File opened: {System.IO.Path.GetFileName(filePath)}");
                    
                    progressDialog.Complete();
                    _logger.LogInformation("File opened successfully: {FilePath}", filePath);
                }
                else
                {
                    progressDialog.Error("Failed to load the selected file.");
                }
            }
            catch (Exception ex)
            {
                progressDialog?.Error($"Error loading file: {ex.Message}");
                _exceptionHandler.HandleException(ex, "Failed to open file");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveFileAsync()
        {
            try
            {
                if (CurrentDocument == null)
                    return;

                if (CurrentDocument.IsNewDocument)
                {
                    await SaveFileAsAsync();
                    return;
                }

                _logger.LogInformation("Saving file: {FilePath}", CurrentDocument.FilePath);
                IsBusy = true;
                StatusMessage = "Saving...";

                if (CurrentDocument.Image != null && CurrentDocument.FilePath != null)
                {
                    var success = await _fileService.SaveImageAsync(
                        CurrentDocument.Image, 
                        CurrentDocument.FilePath);
                    
                    if (success)
                    {
                        CurrentDocument.MarkAsSaved();
                        StatusMessage = $"Saved {CurrentDocument.DisplayName}";
                        UpdateWindowTitle();
                        _logger.LogInformation("File saved successfully");
                    }
                    else
                    {
                        _dialogService.ShowErrorDialog("Failed to save the file.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to save file");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task SaveFileAsAsync()
        {
            try
            {
                if (CurrentDocument == null)
                    return;

                var filePath = _dialogService.ShowSaveFileDialog(
                    _fileService.GetFilterString(), 
                    ".png");
                
                if (string.IsNullOrEmpty(filePath))
                    return;

                _logger.LogInformation("Saving file as: {FilePath}", filePath);
                IsBusy = true;
                StatusMessage = "Saving...";

                if (CurrentDocument.Image != null)
                {
                    var success = await _fileService.SaveImageAsync(
                        CurrentDocument.Image, 
                        filePath);
                    
                    if (success)
                    {
                        CurrentDocument.MarkAsSaved(filePath);
                        StatusMessage = $"Saved as {System.IO.Path.GetFileName(filePath)}";
                        UpdateWindowTitle();
                        
                        // Add to recent files
                        _recentFilesService.AddFile(filePath);
                        
                        _logger.LogInformation("File saved successfully as: {FilePath}", filePath);
                    }
                    else
                    {
                        _dialogService.ShowErrorDialog("Failed to save the file.", "Error");
                    }
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to save file as");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ExitAsync()
        {
            try
            {
                _logger.LogInformation("Exiting application");
                
                if (CurrentDocument != null && !CurrentDocument.CanClose())
                {
                    var result = _dialogService.ShowConfirmDialog(
                        $"Do you want to save changes to {CurrentDocument.DisplayName}?", 
                        "Save Changes");
                    
                    if (result)
                    {
                        await SaveFileAsync();
                    }
                }

                System.Windows.Application.Current.Shutdown();
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Error during application exit");
            }
        }

        // Ribbon Commands
        [RelayCommand]
        private void SelectTool(string toolName)
        {
            try
            {
                CurrentToolName = toolName;
                _toolService.SelectTool(toolName);
                StatusMessage = $"Selected {toolName} tool";
                _logger.LogInformation("Tool selected: {ToolName}", toolName);
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, $"Failed to select tool: {toolName}");
            }
        }

        [RelayCommand]
        private void ZoomIn()
        {
            try
            {
                CurrentZoom = Math.Min(CurrentZoom * 1.25, 5.0);
                StatusMessage = $"Zoom: {CurrentZoom:P0}";
                _logger.LogInformation("Zoom in: {Zoom}", CurrentZoom);
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to zoom in");
            }
        }

        [RelayCommand]
        private void ZoomOut()
        {
            try
            {
                CurrentZoom = Math.Max(CurrentZoom / 1.25, 0.1);
                StatusMessage = $"Zoom: {CurrentZoom:P0}";
                _logger.LogInformation("Zoom out: {Zoom}", CurrentZoom);
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to zoom out");
            }
        }

        [RelayCommand]
        private void ResetZoom()
        {
            try
            {
                CurrentZoom = 1.0;
                StatusMessage = "Zoom: 100%";
                _logger.LogInformation("Zoom reset");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to reset zoom");
            }
        }

        [RelayCommand]
        private void CascadeWindows()
        {
            try
            {
                _windowArrangementService.CascadeWindows();
                StatusMessage = "Windows cascaded";
                _logger.LogInformation("Cascade windows command executed");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to cascade windows");
            }
        }

        [RelayCommand]
        private void TileHorizontal()
        {
            try
            {
                _windowArrangementService.TileHorizontal();
                StatusMessage = "Windows tiled horizontally";
                _logger.LogInformation("Tile horizontal command executed");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to tile horizontal");
            }
        }

        [RelayCommand]
        private void TileVertical()
        {
            try
            {
                _windowArrangementService.TileVertical();
                StatusMessage = "Windows tiled vertically";
                _logger.LogInformation("Tile vertical command executed");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to tile vertical");
            }
        }

        [RelayCommand]
        private void ResizeCanvas()
        {
            try
            {
                if (CurrentDocument == null)
                {
                    _dialogService.ShowErrorDialog("No document is currently open.", "Error");
                    return;
                }

                var dialog = new DrawingApp.Views.ResizeCanvasDialog(
                    CurrentDocument.Width, 
                    CurrentDocument.Height);
                dialog.Owner = System.Windows.Application.Current.MainWindow;

                if (dialog.ShowDialog() == true)
                {
                    var newWidth = dialog.NewWidth;
                    var newHeight = dialog.NewHeight;

                    CurrentDocument.CreateNew(newWidth, newHeight);
                    CurrentDocument.MarkAsModified();
                    CurrentDocumentSize = $"{newWidth}x{newHeight}";
                    StatusMessage = $"Canvas resized to {newWidth}x{newHeight}";
                    _logger.LogInformation("Canvas resized to {Width}x{Height}", newWidth, newHeight);
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to resize canvas");
            }
        }

        [RelayCommand]
        private void ClearCanvas()
        {
            try
            {
                if (CurrentDocument != null)
                {
                    CurrentDocument.CreateNew(CurrentDocument.Width, CurrentDocument.Height);
                    CurrentDocument.MarkAsModified();
                    StatusMessage = "Canvas cleared";
                    _logger.LogInformation("Canvas cleared");
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to clear canvas");
            }
        }

        [RelayCommand]
        private void ShowHelp()
        {
            try
            {
                _dialogService.ShowInfoDialog("Help documentation will be implemented in Stage 8.", "Help");
                _logger.LogInformation("Help command executed");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show help");
            }
        }

        [RelayCommand]
        private void ShowTextDialog()
        {
            try
            {
                var textTool = _toolService.ActiveTool as DrawingApp.Tools.TextTool;
                if (textTool == null)
                {
                    _toolService.SelectTool("Text");
                    textTool = _toolService.ActiveTool as DrawingApp.Tools.TextTool;
                }

                if (textTool != null)
                {
                    var dialog = new DrawingApp.Views.TextToolDialog(
                        textTool.FontFamily, textTool.FontSize,
                        textTool.IsBold, textTool.IsItalic,
                        textTool.Color, textTool.TextContent);
                    dialog.Owner = System.Windows.Application.Current.MainWindow;

                    if (dialog.ShowDialog() == true)
                    {
                        textTool.FontFamily = dialog.SelectedFontFamily;
                        textTool.FontSize = dialog.SelectedFontSize;
                        textTool.IsBold = dialog.IsBold;
                        textTool.IsItalic = dialog.IsItalic;
                        textTool.TextContent = dialog.TextContent;
                        CurrentToolName = "Text";
                        StatusMessage = "Text tool configured - click on canvas to place text";
                    }
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show text dialog");
            }
        }

        [RelayCommand]
        private void ShowFootnoteDialog()
        {
            try
            {
                var footnoteTool = _toolService.ActiveTool as DrawingApp.Tools.FootnoteTool;
                if (footnoteTool == null)
                {
                    _toolService.SelectTool("Footnote");
                    footnoteTool = _toolService.ActiveTool as DrawingApp.Tools.FootnoteTool;
                }

                if (footnoteTool != null)
                {
                    var dialog = new DrawingApp.Views.FootnoteToolDialog(
                        footnoteTool.FontFamily, footnoteTool.FontSize,
                        footnoteTool.CornerRadius, footnoteTool.PointerHeight,
                        footnoteTool.FootnoteText);
                    dialog.Owner = System.Windows.Application.Current.MainWindow;

                    if (dialog.ShowDialog() == true)
                    {
                        footnoteTool.FontFamily = dialog.SelectedFontFamily;
                        footnoteTool.FontSize = dialog.SelectedFontSize;
                        footnoteTool.CornerRadius = dialog.SelectedCornerRadius;
                        footnoteTool.PointerHeight = dialog.SelectedPointerHeight;
                        footnoteTool.FootnoteText = dialog.FootnoteText;
                        CurrentToolName = "Footnote";
                        StatusMessage = "Footnote tool configured - drag on canvas to draw";
                    }
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show footnote dialog");
            }
        }

        [RelayCommand]
        private void SelectZoomInTool()
        {
            try
            {
                _toolService.SelectTool("Zoom");
                if (_toolService.ActiveTool is DrawingApp.Tools.ZoomTool zoomTool)
                {
                    zoomTool.Mode = DrawingApp.Tools.ZoomMode.ZoomIn;
                }
                CurrentToolName = "Zoom In";
                StatusMessage = "Zoom In - click on canvas to zoom in";
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to select zoom in tool");
            }
        }

        [RelayCommand]
        private void SelectZoomOutTool()
        {
            try
            {
                _toolService.SelectTool("Zoom");
                if (_toolService.ActiveTool is DrawingApp.Tools.ZoomTool zoomTool)
                {
                    zoomTool.Mode = DrawingApp.Tools.ZoomMode.ZoomOut;
                }
                CurrentToolName = "Zoom Out";
                StatusMessage = "Zoom Out - click on canvas to zoom out";
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to select zoom out tool");
            }
        }

        [RelayCommand]
        private void ShowAbout()
        {
            try
            {
                var dialog = new DrawingApp.Views.AboutDialog();
                dialog.Owner = System.Windows.Application.Current.MainWindow;
                dialog.ShowDialog();
                _logger.LogInformation("About dialog shown");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show about dialog");
            }
        }

        [RelayCommand]
        private async Task OpenRecentFileAsync(string filePath)
        {
            try
            {
                _logger.LogInformation("Opening recent file: {FilePath}", filePath);
                
                if (!System.IO.File.Exists(filePath))
                {
                    _dialogService.ShowErrorDialog($"File not found: {filePath}", "Error");
                    _recentFilesService.RemoveFile(filePath);
                    return;
                }

                IsBusy = true;
                StatusMessage = "Loading image...";

                var image = await _fileService.LoadImageAsync(filePath);
                if (image != null)
                {
                    if (CurrentDocument != null && !CurrentDocument.CanClose())
                    {
                        var result = _dialogService.ShowConfirmDialog(
                            $"Do you want to save changes to {CurrentDocument.DisplayName}?", 
                            "Save Changes");
                        
                        if (result)
                        {
                            await SaveFileAsync();
                        }
                    }

                    CurrentDocument = new DrawingDocument
                    {
                        Image = image,
                        FilePath = filePath,
                        IsModified = false
                    };
                    
                    DocumentCount++;
                    CurrentDocumentSize = $"{CurrentDocument.Width}x{CurrentDocument.Height}";
                    StatusMessage = $"Opened {System.IO.Path.GetFileName(filePath)}";
                    
                    // Move to top of recent files
                    _recentFilesService.AddFile(filePath);
                    
                    _logger.LogInformation("Recent file opened successfully: {FilePath}", filePath);
                }
                else
                {
                    _dialogService.ShowErrorDialog("Failed to load the selected file.", "Error");
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to open recent file");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void ShowSettings()
        {
            try
            {
                var dialog = new DrawingApp.Views.SettingsDialog();
                dialog.Owner = System.Windows.Application.Current.MainWindow;
                
                if (dialog.ShowDialog() == true)
                {
                    IsStatusBarVisible = dialog.ShowStatusBar;
                    IsToolPanelVisible = dialog.ShowToolPanel;
                    IsPropertiesPanelVisible = dialog.ShowPropertiesPanel;
                    
                    if (dialog.IsLightTheme)
                        _themeService.SetTheme(AppTheme.Light);
                    else if (dialog.IsDarkTheme)
                        _themeService.SetTheme(AppTheme.Dark);
                    else if (dialog.IsSystemTheme)
                        _themeService.SetTheme(AppTheme.System);
                    
                    StatusMessage = "Settings updated";
                    _logger.LogInformation("Settings updated");
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show settings");
            }
        }

        // Docking Panel Commands
        [RelayCommand]
        private void ShowToolPalette()
        {
            try
            {
                _dockingService?.ShowToolPalette();
                StatusMessage = "Tool Palette panel shown";
                _logger.LogInformation("Tool Palette panel shown");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show Tool Palette panel");
            }
        }

        [RelayCommand]
        private void ShowPropertiesPanel()
        {
            try
            {
                _dockingService?.ShowPropertiesPanel();
                StatusMessage = "Properties panel shown";
                _logger.LogInformation("Properties panel shown");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show Properties panel");
            }
        }

        [RelayCommand]
        private void ShowLayersPanel()
        {
            try
            {
                _dockingService?.ShowLayersPanel();
                StatusMessage = "Layers panel shown";
                _logger.LogInformation("Layers panel shown");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show Layers panel");
            }
        }

        [RelayCommand]
        private void ResetLayout()
        {
            try
            {
                _dockingService?.ResetLayout();
                StatusMessage = "Layout reset to default";
                _logger.LogInformation("Layout reset to default");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to reset layout");
            }
        }

        [RelayCommand]
        private void SaveLayout()
        {
            try
            {
                var filePath = _dialogService.ShowSaveFileDialog("Layout Files (*.xml)|*.xml", ".xml");
                if (!string.IsNullOrEmpty(filePath))
                {
                    _dockingService?.SaveLayout(filePath);
                    StatusMessage = "Layout saved";
                    _logger.LogInformation("Layout saved to: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to save layout");
            }
        }

        [RelayCommand]
        private void LoadLayout()
        {
            try
            {
                var filePath = _dialogService.ShowOpenFileDialog("Layout Files (*.xml)|*.xml");
                if (!string.IsNullOrEmpty(filePath))
                {
                    _dockingService?.LoadLayout(filePath);
                    StatusMessage = "Layout loaded";
                    _logger.LogInformation("Layout loaded from: {FilePath}", filePath);
                }
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to load layout");
            }
        }
    }
}
