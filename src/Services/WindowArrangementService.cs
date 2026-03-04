using System;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DrawingApp.Services
{
    public class WindowArrangementService : IWindowArrangementService
    {
        private readonly ILogger<WindowArrangementService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public WindowArrangementService(ILogger<WindowArrangementService> logger, IServiceProvider serviceProvider)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public void OpenNewWindow()
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    var window = _serviceProvider.GetRequiredService<DrawingApp.MainWindow>();
                    if (window.DataContext is DrawingApp.ViewModels.MainViewModel vm)
                    {
                        vm.InitializeNewDocument();
                    }
                    window.Show();
                    _logger.LogInformation("New window opened");
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to open new window");
            }
        }

        public void CascadeWindows()
        {
            try
            {
                var windows = Application.Current.Windows.OfType<DrawingApp.MainWindow>()
                    .Cast<Window>()
                    .ToList();

                if (windows.Count == 0)
                {
                    _logger.LogInformation("No windows to cascade");
                    return;
                }

                const int offsetX = 30;
                const int offsetY = 30;
                const int startX = 50;
                const int startY = 50;

                for (int i = 0; i < windows.Count; i++)
                {
                    var window = windows[i];
                    window.Left = startX + (i * offsetX);
                    window.Top = startY + (i * offsetY);
                    window.WindowState = WindowState.Normal;
                }

                _logger.LogInformation("Cascaded {Count} windows", windows.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to cascade windows");
            }
        }

        public void TileHorizontal()
        {
            try
            {
                var windows = Application.Current.Windows.OfType<DrawingApp.MainWindow>()
                    .Cast<Window>()
                    .ToList();

                if (windows.Count == 0)
                {
                    _logger.LogInformation("No windows to tile horizontally");
                    return;
                }

                var mainWindow = Application.Current.MainWindow;
                if (mainWindow == null) return;

                var workArea = SystemParameters.WorkArea;
                var windowHeight = workArea.Height / windows.Count;

                for (int i = 0; i < windows.Count; i++)
                {
                    var window = windows[i];
                    window.Left = workArea.Left;
                    window.Top = workArea.Top + (i * windowHeight);
                    window.Width = workArea.Width;
                    window.Height = windowHeight;
                    window.WindowState = WindowState.Normal;
                }

                _logger.LogInformation("Tiled {Count} windows horizontally", windows.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to tile windows horizontally");
            }
        }

        public void TileVertical()
        {
            try
            {
                var windows = Application.Current.Windows.OfType<DrawingApp.MainWindow>()
                    .Cast<Window>()
                    .ToList();

                if (windows.Count == 0)
                {
                    _logger.LogInformation("No windows to tile vertically");
                    return;
                }

                var mainWindow = Application.Current.MainWindow;
                if (mainWindow == null) return;

                var workArea = SystemParameters.WorkArea;
                var windowWidth = workArea.Width / windows.Count;

                for (int i = 0; i < windows.Count; i++)
                {
                    var window = windows[i];
                    window.Left = workArea.Left + (i * windowWidth);
                    window.Top = workArea.Top;
                    window.Width = windowWidth;
                    window.Height = workArea.Height;
                    window.WindowState = WindowState.Normal;
                }

                _logger.LogInformation("Tiled {Count} windows vertically", windows.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to tile windows vertically");
            }
        }
    }
}
