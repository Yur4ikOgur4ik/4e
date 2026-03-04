using DrawingApp.Services;
using DrawingApp.Utilities;
using DrawingApp.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Windows;

namespace DrawingApp
{
    public partial class App : Application
    {
        private IHost? _host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _host = CreateHostBuilder().Build();
            await _host.StartAsync();

            // Register global exception handlers
            var exceptionHandler = _host.Services.GetRequiredService<ExceptionHandler>();
            exceptionHandler.RegisterGlobalHandlers();

            var mainWindow = _host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (_host != null)
            {
                await _host.StopAsync();
                _host.Dispose();
            }

            base.OnExit(e);
        }

        private static IHostBuilder CreateHostBuilder()
        {
            return Host.CreateDefaultBuilder()
                .UseSerilog((context, configuration) =>
                {
                    configuration
                        .MinimumLevel.Debug()
                        .WriteTo.Debug()
                        .WriteTo.File("logs/DrawingApp.log", rollingInterval: RollingInterval.Day);
                })
                .ConfigureServices((context, services) =>
                {
                    // Services
                    services.AddSingleton<IFileService, FileService>();
                    services.AddSingleton<IDialogService, DialogService>();
                    services.AddSingleton<IToolService, ToolService>();
                    services.AddSingleton<IRecentFilesService, RecentFilesService>();
                    services.AddSingleton<IDockingService, DockingService>();
                    services.AddSingleton<IThemeService, ThemeService>();
                    services.AddSingleton<IWindowArrangementService, WindowArrangementService>();
                    services.AddSingleton<IBackupService, BackupService>();
                    services.AddSingleton<IMemoryManagementService, MemoryManagementService>();
                    services.AddSingleton<IAccessibilityService, AccessibilityService>();
                    services.AddSingleton<ExceptionHandler>();
                    
                    // ViewModels
                    services.AddTransient<MainViewModel>();
                    services.AddSingleton<DrawingViewModel>();
                    services.AddSingleton<ToolViewModel>();
                    
                    // Views
                    services.AddTransient<MainWindow>();
                });
        }
    }
}
