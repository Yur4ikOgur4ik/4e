using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public enum ZoomMode
    {
        ZoomIn,
        ZoomOut
    }

    public class ZoomTool : DrawingTool
    {
        public ZoomMode Mode { get; set; } = ZoomMode.ZoomIn;

        // Raised when user clicks on canvas to request zoom
        public event EventHandler<ZoomRequestEventArgs>? ZoomRequested;

        public ZoomTool()
        {
            Name = "Zoom";
            ToolCursor = Cursors.Cross;
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            double factor = Mode == ZoomMode.ZoomIn ? 1.25 : 1.0 / 1.25;
            ZoomRequested?.Invoke(this, new ZoomRequestEventArgs(position, factor));
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            // Zoom tool does not draw
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            // No action needed
        }
    }

    public class ZoomRequestEventArgs : EventArgs
    {
        public Point Center { get; }
        public double Factor { get; }

        public ZoomRequestEventArgs(Point center, double factor)
        {
            Center = center;
            Factor = factor;
        }
    }
}
