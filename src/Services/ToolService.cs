using DrawingApp.Tools;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Windows.Input;
using System.Windows.Media;

namespace DrawingApp.Services
{
    public class ToolService : IToolService
    {
        private readonly ILogger<ToolService> _logger;
        private readonly Dictionary<string, DrawingTool> _tools = new();
        private DrawingTool? _activeTool;

        public DrawingTool? ActiveTool
        {
            get => _activeTool;
            set
            {
                if (_activeTool != null)
                {
                    _activeTool.OnDeactivate();
                }
                
                _activeTool = value;
                
                if (_activeTool != null)
                {
                    _activeTool.OnActivate();
                    _activeTool.Color = CurrentColor;
                    _activeTool.Thickness = CurrentThickness;
                    _activeTool.IsFilled = IsFilled;
                }
            }
        }

        public Color CurrentColor { get; set; } = Colors.Black;
        public int CurrentThickness { get; set; } = 2;
        public bool IsFilled { get; set; } = false;

        public ToolService(ILogger<ToolService> logger)
        {
            _logger = logger;
        }

        public void InitializeTools()
        {
            // Register all drawing tools
            RegisterTool(new PenTool());
            RegisterTool(new LineTool());
            RegisterTool(new RectangleTool());
            RegisterTool(new EllipseTool());
            RegisterTool(new EraserTool());
            RegisterTool(new FillTool());
            RegisterTool(new TextTool());
            RegisterTool(new ZoomTool());
            RegisterTool(new PanTool());
            RegisterTool(new FootnoteTool());
            
            // Set default tool
            SelectTool("Pen");
            
            _logger.LogInformation("Tools initialized. Available tools: {ToolCount}", _tools.Count);
        }

        private void RegisterTool(DrawingTool tool)
        {
            _tools[tool.Name] = tool;
            _logger.LogDebug("Tool registered: {ToolName}", tool.Name);
        }

        public void SelectTool(string toolName)
        {
            if (_tools.TryGetValue(toolName, out var tool))
            {
                ActiveTool = tool;
                _logger.LogInformation("Tool selected: {ToolName}", toolName);
            }
            else
            {
                _logger.LogWarning("Tool not found: {ToolName}", toolName);
            }
        }

        public void SetColor(Color color)
        {
            CurrentColor = color;
            if (ActiveTool != null)
            {
                ActiveTool.Color = color;
            }
            _logger.LogDebug("Color changed to: {Color}", color);
        }

        public void SetThickness(int thickness)
        {
            CurrentThickness = thickness;
            if (ActiveTool != null)
            {
                ActiveTool.Thickness = thickness;
            }
            _logger.LogDebug("Thickness changed to: {Thickness}", thickness);
        }

        public void SetFilled(bool filled)
        {
            IsFilled = filled;
            if (ActiveTool != null)
            {
                ActiveTool.IsFilled = filled;
            }
            _logger.LogDebug("Fill mode changed to: {IsFilled}", filled);
        }

        public string[] GetAvailableTools()
        {
            var toolNames = new string[_tools.Count];
            _tools.Keys.CopyTo(toolNames, 0);
            return toolNames;
        }

        public Cursor? GetCurrentCursor()
        {
            return ActiveTool?.ToolCursor ?? Cursors.Cross;
        }
    }
}
