using DrawingApp.Models;
using WeifenLuo.WinFormsUI.Docking;

namespace DrawingApp.Services
{
    public interface IDockingService
    {
        DockPanel DockPanel { get; }
        void Initialize(DockPanel dockPanel);
        void ShowToolPalette();
        void ShowPropertiesPanel();
        void ShowLayersPanel();
        void OpenDocument(DrawingDocument document);
        void CloseDocument(DrawingDocument document);
        void SaveLayout(string filePath);
        void LoadLayout(string filePath);
        void ResetLayout();
    }
}
