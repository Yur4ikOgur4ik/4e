using System.Windows;
using System.Windows.Forms.Integration;
using WeifenLuo.WinFormsUI.Docking;

namespace DrawingApp.Views.Docking
{
    public class DockContentHost : DockContent
    {
        private readonly ElementHost _elementHost;

        public DockContentHost(UIElement wpfContent, string title, object? dataContext = null)
        {
            _elementHost = new ElementHost
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Child = wpfContent
            };

            if (dataContext != null && wpfContent is FrameworkElement element)
            {
                element.DataContext = dataContext;
            }

            Controls.Add(_elementHost);
            Text = title;
            ShowHint = DockState.DockRight;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _elementHost?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
