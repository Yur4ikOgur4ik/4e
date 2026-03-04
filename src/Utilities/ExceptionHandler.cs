using DrawingApp.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Windows;
using System.Windows.Threading;

namespace DrawingApp.Utilities
{
    public class ExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;
        private readonly IDialogService _dialogService;

        public ExceptionHandler(ILogger<ExceptionHandler> logger, IDialogService dialogService)
        {
            _logger = logger;
            _dialogService = dialogService;
        }

        public void RegisterGlobalHandlers()
        {
            Application.Current.DispatcherUnhandledException += OnDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnCurrentDomainUnhandledException;
            TaskScheduler.UnobservedTaskException += OnTaskSchedulerUnobservedTaskException;
        }

        private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            _logger.LogError(e.Exception, "Dispatcher unhandled exception");
            
            e.Handled = true;
            ShowErrorDialog(e.Exception, "An unexpected error occurred in the UI thread.");
        }

        private void OnCurrentDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            _logger.LogError(exception, "Unhandled exception in current domain");
            
            if (exception != null)
            {
                ShowErrorDialog(exception, "A critical error occurred.");
            }
        }

        private void OnTaskSchedulerUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            _logger.LogError(e.Exception, "Unobserved task exception");
            
            e.SetObserved();
            ShowErrorDialog(e.Exception, "An error occurred in a background task.");
        }

        public void HandleException(Exception exception, string userMessage, bool showDialog = true)
        {
            _logger.LogError(exception, userMessage);
            
            if (showDialog)
            {
                ShowErrorDialog(exception, userMessage);
            }
        }

        public void HandleWarning(string message)
        {
            _logger.LogWarning(message);
        }

        public void HandleInfo(string message)
        {
            _logger.LogInformation(message);
        }

        private void ShowErrorDialog(Exception exception, string message)
        {
            var fullMessage = $"{message}\n\nDetails: {exception.Message}";
            _dialogService?.ShowErrorDialog(fullMessage, "Error");
        }
    }
}
