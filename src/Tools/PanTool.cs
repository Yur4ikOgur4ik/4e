using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DrawingApp.Tools
{
    public class PanTool : DrawingTool
    {
        private Point _lastPosition;
        private bool _isPanning;

        // Raised when user drags on canvas to request pan
        public event EventHandler<PanRequestEventArgs>? PanRequested;

        public PanTool()
        {
            Name = "Pan";
            ToolCursor = Cursors.Hand;
        }

        public override void OnMouseDown(Point position, WriteableBitmap bitmap)
        {
            _lastPosition = position;
            _isPanning = true;
        }

        public override void OnMouseMove(Point position, WriteableBitmap bitmap)
        {
            if (!_isPanning) return;

            double deltaX = position.X - _lastPosition.X;
            double deltaY = position.Y - _lastPosition.Y;

            PanRequested?.Invoke(this, new PanRequestEventArgs(deltaX, deltaY));
            _lastPosition = position;
        }

        public override void OnMouseUp(Point position, WriteableBitmap bitmap)
        {
            _isPanning = false;
        }
    }

    public class PanRequestEventArgs : EventArgs
    {
        public double DeltaX { get; }
        public double DeltaY { get; }

        public PanRequestEventArgs(double deltaX, double deltaY)
        {
            DeltaX = deltaX;
            DeltaY = deltaY;
        }
    }
}
