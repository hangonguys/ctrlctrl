using DependencyPropertyGenerator;
using Desktop.Models;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace Desktop.Views.Controls
{
    [DependencyProperty<ProfileDefinition>("ProfileDefinition")]

    [DependencyProperty<Cursor>("EditorCursor", IsReadOnly = true)]
    [DependencyProperty<double>("Scale", DefaultValue = 1, IsReadOnly = true)]
    [DependencyProperty<double>("OffsetX", DefaultValue = 0, IsReadOnly = true)]
    [DependencyProperty<double>("OffsetY", DefaultValue = 0, IsReadOnly = true)]
    public partial class ProfileEditable : UserControl
    {
        private Point _lastPointer;
        private bool _panning = false;
        private AdornerLayer? _editorAdornerLayer;

        public ProfileEditable()
        {
            EditorCursor = Cursors.Arrow;
            InitializeComponent();
        }

        [RelayCommand]
        public void LoadedAction()
        {
            _editorAdornerLayer = AdornerLayer.GetAdornerLayer(EditorGrid);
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

                var pointer = ev.GetPosition(EditorGrid);
                OffsetX = pointer.X - (pointer.X - OffsetX) * factor;
                OffsetY = pointer.Y - (pointer.Y - OffsetY) * factor;
                Scale = nextScale;

                _editorAdornerLayer?.Update();

                return;
            }

            double change = ev.Delta > 0 ? 32 : -32;

            if (Keyboard.IsKeyDown(Key.LeftShift))
            {
                OffsetX += change;
                _editorAdornerLayer?.Update();
                return;
            }

            OffsetY += change;
            _editorAdornerLayer?.Update();
        }

        [RelayCommand]
        public void MouseDownAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.SizeAll;
            Mouse.Capture(EditorGrid, CaptureMode.SubTree);

            _lastPointer = ev.GetPosition(EditorGrid);
            _panning = true;
        }

        [RelayCommand]
        public void MouseMoveAction(MouseEventArgs ev)
        {
            if (!_panning) return;

            var pointer = ev.GetPosition(EditorGrid);
            OffsetX += pointer.X - _lastPointer.X;
            OffsetY += pointer.Y - _lastPointer.Y;
            _lastPointer = pointer;

            _editorAdornerLayer?.Update();
        }

        [RelayCommand]
        public void MouseUpAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.Arrow;
            EditorGrid.ReleaseMouseCapture();

            _panning = false;
        }
    }
}
