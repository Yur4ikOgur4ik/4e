using System.Windows;
using System.Windows.Forms.Integration;
using WeifenLuo.WinFormsUI.Docking;
using DrawingApp.Models;

namespace DrawingApp.Views.Docking
{
    public class DocumentContent : DockContent
    {
        private readonly ElementHost _elementHost;
        private readonly DrawingCanvas _canvas;
        public DrawingDocument Document { get; }

        public DocumentContent(DrawingDocument document)
        {
            Document = document;
            
            _canvas = new DrawingCanvas();
            
            _elementHost = new ElementHost
            {
                Dock = System.Windows.Forms.DockStyle.Fill,
                Child = _canvas
            };

            Controls.Add(_elementHost);
            Text = document.FileName ?? "Untitled";
            ShowHint = DockState.Document;
            
            document.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(DrawingDocument.FileName))
                {
                    Text = document.FileName ?? "Untitled";
                }
            };
        }

        public DrawingCanvas Canvas => _canvas;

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
