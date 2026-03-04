using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DrawingApp.Services;
using System.Windows.Media;

namespace DrawingApp.ViewModels
{
    public partial class ToolViewModel : ObservableObject
    {
        private readonly IToolService _toolService;

        [ObservableProperty]
        private string _activeToolName = "Pen";

        [ObservableProperty]
        private Color _selectedColor = Colors.Black;

        [ObservableProperty]
        private int _penThickness = 2;

        [ObservableProperty]
        private bool _isFilled = false;

        public ToolViewModel(IToolService toolService)
        {
            _toolService = toolService;
        }

        partial void OnSelectedColorChanged(Color value)
        {
            _toolService.CurrentColor = value;
        }

        partial void OnPenThicknessChanged(int value)
        {
            _toolService.CurrentThickness = value;
        }

        partial void OnIsFilledChanged(bool value)
        {
            _toolService.IsFilled = value;
        }

        [RelayCommand]
        private void SelectTool(string toolName)
        {
            ActiveToolName = toolName;
            _toolService.SelectTool(toolName);
        }
    }
}
