using DrawingApp.Models;
using DrawingApp.Views.Docking;
using WeifenLuo.WinFormsUI.Docking;

namespace DrawingApp.Services
{
    public class DockingService : IDockingService
    {
        private DockPanel? _dockPanel;
        private DockContentHost? _toolPalettePanel;
        private DockContentHost? _propertiesPanel;
        private DockContentHost? _layersPanel;
        private readonly Dictionary<DrawingDocument, DocumentContent> _documentContents = new();
        private object? _viewModelDataContext;

        public DockPanel DockPanel => _dockPanel ?? throw new InvalidOperationException("DockPanel not initialized");

        public void Initialize(DockPanel dockPanel)
        {
            _dockPanel = dockPanel ?? throw new ArgumentNullException(nameof(dockPanel));
            
            // DockPanel Suite 3.1.0 uses default theme
            _dockPanel.DocumentStyle = DocumentStyle.DockingWindow;
            _dockPanel.AllowEndUserDocking = true;
        }

        public void SetDataContext(object dataContext)
        {
            _viewModelDataContext = dataContext;
        }

        public void ShowToolPalette()
        {
            if (_toolPalettePanel == null || _toolPalettePanel.IsDisposed)
            {
                var panel = new ToolPalettePanel();
                _toolPalettePanel = new DockContentHost(panel, "Tool Palette", _viewModelDataContext)
                {
                    ShowHint = DockState.DockLeft,
                    CloseButton = false,
                    CloseButtonVisible = false
                };
            }

            if (_toolPalettePanel.Pane == null)
            {
                _toolPalettePanel.Show(_dockPanel, DockState.DockLeft);
            }
            else
            {
                _toolPalettePanel.Show();
            }
        }

        public void ShowPropertiesPanel()
        {
            if (_propertiesPanel == null || _propertiesPanel.IsDisposed)
            {
                var panel = new PropertiesPanel();
                _propertiesPanel = new DockContentHost(panel, "Properties", _viewModelDataContext)
                {
                    ShowHint = DockState.DockRight,
                    CloseButton = false,
                    CloseButtonVisible = false
                };
            }

            if (_propertiesPanel.Pane == null)
            {
                _propertiesPanel.Show(_dockPanel, DockState.DockRight);
            }
            else
            {
                _propertiesPanel.Show();
            }
        }

        public void ShowLayersPanel()
        {
            if (_layersPanel == null || _layersPanel.IsDisposed)
            {
                var panel = new LayersPanel();
                _layersPanel = new DockContentHost(panel, "Layers", _viewModelDataContext)
                {
                    ShowHint = DockState.DockRight,
                    CloseButton = false,
                    CloseButtonVisible = false
                };
            }

            if (_layersPanel.Pane == null)
            {
                if (_propertiesPanel?.Pane != null)
                {
                    _layersPanel.Show(_propertiesPanel.Pane, DockAlignment.Bottom, 0.5);
                }
                else
                {
                    _layersPanel.Show(_dockPanel, DockState.DockRight);
                }
            }
            else
            {
                _layersPanel.Show();
            }
        }

        public void OpenDocument(DrawingDocument document)
        {
            if (_documentContents.ContainsKey(document))
            {
                _documentContents[document].Activate();
                return;
            }

            var docContent = new DocumentContent(document);
            _documentContents[document] = docContent;
            
            docContent.FormClosed += (s, e) =>
            {
                _documentContents.Remove(document);
            };

            docContent.Show(_dockPanel, DockState.Document);
        }

        public void CloseDocument(DrawingDocument document)
        {
            if (_documentContents.TryGetValue(document, out var docContent))
            {
                docContent.Close();
                _documentContents.Remove(document);
            }
        }

        public void SaveLayout(string filePath)
        {
            if (_dockPanel == null) return;
            
            try
            {
                _dockPanel.SaveAsXml(filePath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save layout: {ex.Message}");
            }
        }

        public void LoadLayout(string filePath)
        {
            if (_dockPanel == null || !File.Exists(filePath)) return;
            
            try
            {
                _dockPanel.LoadFromXml(filePath, DeserializeDockContent);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load layout: {ex.Message}");
                ResetLayout();
            }
        }

        public void ResetLayout()
        {
            CloseAllPanels();
            ShowToolPalette();
            ShowPropertiesPanel();
            ShowLayersPanel();
        }

        private void CloseAllPanels()
        {
            _toolPalettePanel?.Close();
            _propertiesPanel?.Close();
            _layersPanel?.Close();
            
            foreach (var doc in _documentContents.Values.ToList())
            {
                doc.Close();
            }
            _documentContents.Clear();
        }

        private IDockContent? DeserializeDockContent(string persistString)
        {
            return persistString switch
            {
                "ToolPalette" => _toolPalettePanel,
                "Properties" => _propertiesPanel,
                "Layers" => _layersPanel,
                _ => null
            };
        }
    }
}
