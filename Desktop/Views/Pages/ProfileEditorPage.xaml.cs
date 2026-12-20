using Desktop.ViewModels.Pages;
using System.Windows.Documents;
using System.Windows.Input;
using Wpf.Ui.Abstractions.Controls;

namespace Desktop.Views.Pages
{
    /// <summary>
    /// Interaction logic for EditorPage.xaml
    /// </summary>
    public partial class ProfileEditorPage : INavigableView<ProfileEditorViewModel>
    {
        public ProfileEditorViewModel ViewModel { get; }

        private Point _lastPointer;
        private bool _panning = false;
        private AdornerLayer? _editorAdornerLayer;

        public ProfileEditorPage()
        {
            ViewModel = new();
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
                double nextScale = Math.Clamp(ViewModel.Scale + (ev.Delta > 0 ? 0.2 : -0.2), 0.8, 10);
                double factor = nextScale / ViewModel.Scale;

                var pointer = ev.GetPosition(EditorGrid);
                ViewModel.OffsetX = pointer.X - (pointer.X - ViewModel.OffsetX) * factor;
                ViewModel.OffsetY = pointer.Y - (pointer.Y - ViewModel.OffsetY) * factor;
                ViewModel.Scale = nextScale;

                _editorAdornerLayer?.Update();

                return;
            }

            double change = ev.Delta > 0 ? 32 : -32;

            if (Keyboard.IsKeyDown(Key.LeftShift))
            {
                ViewModel.OffsetX += change;
                _editorAdornerLayer?.Update();
                return;
            }

            ViewModel.OffsetY += change;
            _editorAdornerLayer?.Update();
        }

        [RelayCommand]
        public void MouseDownAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            ViewModel.EditorCursor = Cursors.SizeAll;
            Mouse.Capture(EditorGrid, CaptureMode.SubTree);

            _lastPointer = ev.GetPosition(EditorGrid);
            _panning = true;
        }

        [RelayCommand]
        public void MouseMoveAction(MouseEventArgs ev)
        {
            if (!_panning) return;

            var pointer = ev.GetPosition(EditorGrid);
            ViewModel.OffsetX += pointer.X - _lastPointer.X;
            ViewModel.OffsetY += pointer.Y - _lastPointer.Y;
            _lastPointer = pointer;

            _editorAdornerLayer?.Update();
        }

        [RelayCommand]
        public void MouseUpAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            ViewModel.EditorCursor = Cursors.Arrow;
            EditorGrid.ReleaseMouseCapture();

            _panning = false;
        }
    }

}
