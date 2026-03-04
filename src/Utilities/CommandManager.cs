using System;
using System.Windows.Media.Imaging;

namespace DrawingApp.Utilities
{
    public interface IDrawingCommand
    {
        void Execute();
        void Undo();
        string Description { get; }
    }

    public class DrawCommand : IDrawingCommand
    {
        private readonly WriteableBitmap _bitmap;
        private readonly byte[] _previousState;
        private readonly byte[] _newState;
        private readonly string _description;

        public string Description => _description;

        public DrawCommand(WriteableBitmap bitmap, byte[] previousState, byte[] newState, string description)
        {
            _bitmap = bitmap;
            _previousState = previousState;
            _newState = newState;
            _description = description;
        }

        public void Execute()
        {
            ApplyState(_newState);
        }

        public void Undo()
        {
            ApplyState(_previousState);
        }

        private void ApplyState(byte[] state)
        {
            int stride = _bitmap.PixelWidth * 4;
            _bitmap.WritePixels(new System.Windows.Int32Rect(0, 0, _bitmap.PixelWidth, _bitmap.PixelHeight), state, stride, 0);
        }
    }

    public class CommandManager
    {
        private readonly System.Collections.Generic.Stack<IDrawingCommand> _undoStack = new();
        private readonly System.Collections.Generic.Stack<IDrawingCommand> _redoStack = new();
        private const int MaxHistorySize = 50;

        public bool CanUndo => _undoStack.Count > 0;
        public bool CanRedo => _redoStack.Count > 0;

        public event EventHandler? CanUndoChanged;
        public event EventHandler? CanRedoChanged;

        public void ExecuteCommand(IDrawingCommand command)
        {
            command.Execute();
            _undoStack.Push(command);
            _redoStack.Clear(); // Clear redo stack when new command is executed
            
            // Limit history size
            if (_undoStack.Count > MaxHistorySize)
            {
                // Remove oldest command
                var tempStack = new System.Collections.Generic.Stack<IDrawingCommand>();
                while (_undoStack.Count > 1)
                {
                    tempStack.Push(_undoStack.Pop());
                }
                _undoStack.Pop(); // Remove the oldest
                while (tempStack.Count > 0)
                {
                    _undoStack.Push(tempStack.Pop());
                }
            }

            OnCanUndoChanged();
            OnCanRedoChanged();
        }

        public void Undo()
        {
            if (!CanUndo) return;

            var command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);

            OnCanUndoChanged();
            OnCanRedoChanged();
        }

        public void Redo()
        {
            if (!CanRedo) return;

            var command = _redoStack.Pop();
            command.Execute();
            _undoStack.Push(command);

            OnCanUndoChanged();
            OnCanRedoChanged();
        }

        public void Clear()
        {
            _undoStack.Clear();
            _redoStack.Clear();
            OnCanUndoChanged();
            OnCanRedoChanged();
        }

        private void OnCanUndoChanged()
        {
            CanUndoChanged?.Invoke(this, EventArgs.Empty);
        }

        private void OnCanRedoChanged()
        {
            CanRedoChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
