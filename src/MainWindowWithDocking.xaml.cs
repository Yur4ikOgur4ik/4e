using System;
using System.IO;
using System.Windows;
using DrawingApp.Services;
using DrawingApp.ViewModels;
using Fluent;
using Microsoft.Extensions.DependencyInjection;
using WeifenLuo.WinFormsUI.Docking;

namespace DrawingApp
{
    public partial class MainWindowWithDocking : RibbonWindow
    {
        private readonly IDockingService _dockingService;
        private readonly MainViewModel _viewModel;
        private readonly string _layoutFilePath;

        public MainWindowWithDocking(MainViewModel viewModel, IDockingService dockingService)
        {
            InitializeComponent();
            
            _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
            _dockingService = dockingService ?? throw new ArgumentNullException(nameof(dockingService));
            
            DataContext = _viewModel;
            
            _layoutFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DrawingApp",
                "layout.xml");
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dockPanel = new DockPanel
            {
                Dock = System.Windows.Forms.DockStyle.Fill
            };
            
            DockPanelHost.Child = dockPanel;
            
            _dockingService.Initialize(dockPanel);
            
            // Set the ViewModel as DataContext for dockable panels
            if (_dockingService is DockingService dockingService)
            {
                dockingService.SetDataContext(_viewModel);
            }
            
            if (File.Exists(_layoutFilePath))
            {
                _dockingService.LoadLayout(_layoutFilePath);
            }
            else
            {
                _dockingService.ResetLayout();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            try
            {
                var directory = Path.GetDirectoryName(_layoutFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                
                _dockingService.SaveLayout(_layoutFilePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save layout on closing: {ex.Message}");
            }
        }
    }
}
