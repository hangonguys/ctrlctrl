using Desktop.Models;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace Desktop.ViewModels.Pages
{
    public partial class ProfileEditorViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial Cursor EditorCursor { get; set; } = Cursors.Arrow;

        [ObservableProperty]
        public partial double Scale { get; set; } = 1;

        [ObservableProperty]
        public partial double OffsetX { get; set; } = 0;

        [ObservableProperty]
        public partial double OffsetY { get; set; } = 0;

        [ObservableProperty]
        public partial ProfileDefinition? Profile { get; set; }

        private Grid? _editorGrid;
        private AdornerLayer? _editorAdorner;
        private Point _lastPointer;
        private bool _panning = false;

        public void SupplyEditorGrid(Grid editorGrid)
        {
            _editorGrid = editorGrid;
            _editorAdorner = AdornerLayer.GetAdornerLayer(editorGrid);
        }

        [RelayCommand]
        public void ScrollWheelAction(MouseWheelEventArgs ev)
        {
            var ctrl = Keyboard.IsKeyDown(Key.LeftCtrl);
            var shift = Keyboard.IsKeyDown(Key.LeftShift);

            if (ctrl && shift)
                return;

            if (Keyboard.IsKeyDown(Key.LeftCtrl))
            {
                double nextScale = Math.Clamp(Scale + (ev.Delta > 0 ? 0.2 : -0.2), 0.8, 10);
                double factor = nextScale / Scale;

                var pointer = ev.GetPosition(_editorGrid);
                OffsetX = pointer.X - (pointer.X - OffsetX) * factor;
                OffsetY = pointer.Y - (pointer.Y - OffsetY) * factor;
                Scale = nextScale;

                _editorAdorner?.Update();

                return;
            }

            double change = ev.Delta > 0 ? 32 : -32;

            if (Keyboard.IsKeyDown(Key.LeftShift))
            {
                OffsetX += change;
                _editorAdorner?.Update();
                return;
            }

            OffsetY += change;
            _editorAdorner?.Update();
        }

        [RelayCommand]
        public void MouseDownAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.SizeAll;
            Mouse.Capture(_editorGrid, CaptureMode.SubTree);

            _lastPointer = ev.GetPosition(_editorGrid);
            _panning = true;
        }

        [RelayCommand]
        public void MouseMoveAction(MouseEventArgs ev)
        {
            if (!_panning) return;

            var pointer = ev.GetPosition(_editorGrid);
            OffsetX += pointer.X - _lastPointer.X;
            OffsetY += pointer.Y - _lastPointer.Y;
            _lastPointer = pointer;

            _editorAdorner?.Update();
        }

        [RelayCommand]
        public void MouseUpAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.Arrow;
            _editorGrid?.ReleaseMouseCapture();

            _panning = false;
        }

        public void ResetEditorStates()
        {
            EditorCursor = Cursors.Arrow;
            Scale = 1;
            OffsetX = 0;
            OffsetY = 0;
        }
    }
}
