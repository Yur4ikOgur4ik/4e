using System;
using System.Windows;
using Microsoft.Extensions.Logging;

namespace DrawingApp.Services
{
    public class ThemeService : IThemeService
    {
        private readonly ILogger<ThemeService> _logger;
        private AppTheme _currentTheme = AppTheme.Light;

        public AppTheme CurrentTheme => _currentTheme;

        public ThemeService(ILogger<ThemeService> logger)
        {
            _logger = logger;
        }

        public void SetTheme(AppTheme theme)
        {
            _currentTheme = theme;
            ApplyTheme();
            _logger.LogInformation("Theme changed to: {Theme}", theme);
        }

        public void ApplyTheme()
        {
            try
            {
                var app = Application.Current;
                if (app == null) return;

                var themeName = _currentTheme switch
                {
                    AppTheme.Dark => "Dark",
                    AppTheme.Light => "Light",
                    AppTheme.System => GetSystemTheme(),
                    _ => "Light"
                };

                app.Resources.MergedDictionaries.Clear();

                var fluentRibbonTheme = new ResourceDictionary
                {
                    Source = new Uri($"pack://application:,,,/Fluent;component/Themes/Themes/{themeName}.xaml")
                };
                app.Resources.MergedDictionaries.Add(fluentRibbonTheme);

                _logger.LogInformation("Applied theme: {ThemeName}", themeName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to apply theme");
            }
        }

        private string GetSystemTheme()
        {
            try
            {
                using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
                var value = key?.GetValue("AppsUseLightTheme");
                return value is int intValue && intValue == 0 ? "Dark" : "Light";
            }
            catch
            {
                return "Light";
            }
        }
    }
}
