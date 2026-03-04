using System;
using System.Linq;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;
using Microsoft.Extensions.Logging;

namespace DrawingApp.Services
{
    public class AccessibilityService : IAccessibilityService
    {
        private readonly ILogger<AccessibilityService> _logger;
        private bool _isHighContrastEnabled;

        public bool IsHighContrastEnabled => _isHighContrastEnabled;

        public AccessibilityService(ILogger<AccessibilityService> logger)
        {
            _logger = logger;
            DetectSystemHighContrast();
        }

        public void EnableHighContrast(bool enable)
        {
            try
            {
                _isHighContrastEnabled = enable;
                ApplyHighContrastTheme(enable);
                _logger.LogInformation("High contrast {Status}", enable ? "enabled" : "disabled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to toggle high contrast");
            }
        }

        public void AnnounceToScreenReader(string message)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(message))
                    return;

                Application.Current?.Dispatcher.Invoke(() =>
                {
                    var mainWindow = Application.Current.MainWindow;
                    if (mainWindow != null)
                    {
                        var peer = UIElementAutomationPeer.FromElement(mainWindow);
                        peer?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
                    }
                });

                _logger.LogDebug("Screen reader announcement: {Message}", message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to announce to screen reader");
            }
        }

        public void SetKeyboardNavigationMode(bool enable)
        {
            try
            {
                Application.Current?.Dispatcher.Invoke(() =>
                {
                    var mainWindow = Application.Current.MainWindow;
                    if (mainWindow != null)
                    {
                        System.Windows.Input.KeyboardNavigation.SetTabNavigation(
                            mainWindow, 
                            enable ? System.Windows.Input.KeyboardNavigationMode.Cycle : System.Windows.Input.KeyboardNavigationMode.Continue);
                    }
                });

                _logger.LogInformation("Keyboard navigation mode {Status}", enable ? "enabled" : "disabled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to set keyboard navigation mode");
            }
        }

        private void DetectSystemHighContrast()
        {
            try
            {
                _isHighContrastEnabled = SystemParameters.HighContrast;
                if (_isHighContrastEnabled)
                {
                    ApplyHighContrastTheme(true);
                    _logger.LogInformation("System high contrast mode detected");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to detect system high contrast");
            }
        }

        private void ApplyHighContrastTheme(bool enable)
        {
            Application.Current?.Dispatcher.Invoke(() =>
            {
                var app = Application.Current;
                if (app == null) return;

                if (enable)
                {
                    var highContrastResources = new ResourceDictionary();
                    
                    highContrastResources.Add("HighContrastBackground", new SolidColorBrush(Colors.Black));
                    highContrastResources.Add("HighContrastForeground", new SolidColorBrush(Colors.White));
                    highContrastResources.Add("HighContrastBorder", new SolidColorBrush(Colors.Yellow));
                    highContrastResources.Add("HighContrastAccent", new SolidColorBrush(Colors.Cyan));
                    
                    app.Resources.MergedDictionaries.Add(highContrastResources);
                }
                else
                {
                    var toRemove = app.Resources.MergedDictionaries
                        .FirstOrDefault(d => d.Contains("HighContrastBackground"));
                    if (toRemove != null)
                    {
                        app.Resources.MergedDictionaries.Remove(toRemove);
                    }
                }
            });
        }
    }
}
