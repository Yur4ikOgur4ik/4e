using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public abstract class DrawingTool
    {
        public string Name { get; protected set; } = "Tool";
        public string IconPath { get; protected set; } = "";
        public Cursor? ToolCursor { get; protected set; }
        
        public Color Color { get; set; } = Colors.Black;
        public int Thickness { get; set; } = 2;
        public bool IsFilled { get; set; } = false;
        public bool AntiAlias { get; set; } = true;

        public abstract void OnMouseDown(Point position, WriteableBitmap bitmap);
        public abstract void OnMouseMove(Point position, WriteableBitmap bitmap);
        public abstract void OnMouseUp(Point position, WriteableBitmap bitmap);
        
        public virtual void OnActivate() { }
        public virtual void OnDeactivate() { }
    }
}
