using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DrawingApp.Models;
using DrawingApp.Services;
using DrawingApp.Utilities;
using Microsoft.Extensions.Logging;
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
            UpdateWindowTitle();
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
    }
}
