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

        public MainViewModel(
            IFileService fileService, 
            IDialogService dialogService, 
            IToolService toolService,
            ExceptionHandler exceptionHandler,
            ILogger<MainViewModel> logger)
        {
            _fileService = fileService;
            _dialogService = dialogService;
            _toolService = toolService;
            _exceptionHandler = exceptionHandler;
            _logger = logger;

            _toolService.InitializeTools();
            _logger.LogInformation("MainViewModel initialized");
        }

        partial void OnCurrentDocumentChanged(DrawingDocument? value)
        {
            HasDocument = value != null;
            if (value != null)
            {
                CurrentDocumentSize = $"{value.Width}x{value.Height}";
            }
            UpdateWindowTitle();
        }

        partial void OnIsFilledChanged(bool value)
        {
            _toolService.IsFilled = value;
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

        [RelayCommand]
        private void NewFile()
        {
            try
            {
                _logger.LogInformation("Creating new file");
                
                if (CurrentDocument != null && !CurrentDocument.CanClose())
                {
                    var result = _dialogService.ShowConfirmDialog(
                        $"Do you want to save changes to {CurrentDocument.DisplayName}?", 
                        "Save Changes");
                    
                    if (result)
                    {
                        SaveFile();
                    }
                }

                CurrentDocument = new DrawingDocument();
                CurrentDocument.CreateNew(800, 600);
                DocumentCount++;
                StatusMessage = "New document created";
                CurrentDocumentSize = "800x600";
                
                _logger.LogInformation("New document created successfully");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to create new document");
            }
        }

        [RelayCommand]
        private async Task OpenFileAsync()
        {
            try
            {
                _logger.LogInformation("Opening file");
                
                var filePath = _dialogService.ShowOpenFileDialog(_fileService.GetFilterString());
                if (string.IsNullOrEmpty(filePath))
                    return;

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
                            SaveFile();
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
                    _logger.LogInformation("File opened successfully: {FilePath}", filePath);
                }
                else
                {
                    _dialogService.ShowErrorDialog("Failed to load the selected file.", "Error");
                }
            }
            catch (Exception ex)
            {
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
        private void Exit()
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
                        SaveFile();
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
                StatusMessage = "Cascade windows";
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
                StatusMessage = "Tile horizontal";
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
                StatusMessage = "Tile vertical";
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
                _logger.LogInformation("Resize canvas command executed");
                // Implementation in Stage 4
                StatusMessage = "Resize canvas - Stage 4";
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
        private void ShowAbout()
        {
            try
            {
                _dialogService.ShowInfoDialog("Drawing Application v1.0\n\nA professional drawing application with Ribbon UI.\n\nFeatures:\n- Multiple drawing tools\n- File support (BMP, JPG, PNG)\n- Zoom and pan\n- Ribbon interface\n\nGrade 10 Implementation", "About Drawing Application");
                _logger.LogInformation("About dialog shown");
            }
            catch (Exception ex)
            {
                _exceptionHandler.HandleException(ex, "Failed to show about dialog");
            }
        }
    }
}
