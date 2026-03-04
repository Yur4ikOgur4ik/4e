using DrawingApp.Tools;
using System.Windows.Media;

namespace DrawingApp.Services
{
    public interface IToolService
    {
        DrawingTool? ActiveTool { get; set; }
        Color CurrentColor { get; set; }
        int CurrentThickness { get; set; }
        bool IsFilled { get; set; }
        void SelectTool(string toolName);
        void InitializeTools();
        void SetColor(Color color);
        void SetThickness(int thickness);
    }
}
