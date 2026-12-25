using Desktop.Models;
using System.Diagnostics;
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
        public partial bool IsRenameOpen { get; set; } = false;

        [ObservableProperty]
        public partial bool IsDimensionOpen { get; set; } = false;

        [ObservableProperty]
        public partial bool IsActivationOpen { get; set; } = false;

        [ObservableProperty]
        public partial bool IsLivePreviewOpen { get; set; } = false;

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
        private void PromptSelectPrograms()
        {
            using System.Windows.Forms.OpenFileDialog dialog = new();
            dialog.Title = "Select activation executables";
            dialog.Multiselect = true;
            dialog.Filter = "Executable Files (*.exe)|*.exe";
            dialog.FilterIndex = 1;
            dialog.RestoreDirectory = true;

            if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;

            foreach (string path in dialog.FileNames)
            {
                Profile?.ActivationPrograms.Add(path);
            }
        }

        [RelayCommand]
        private void ScrollWheelAction(MouseWheelEventArgs ev)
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
        private void MouseDownAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.SizeAll;
            Mouse.Capture(_editorGrid, CaptureMode.SubTree);

            _lastPointer = ev.GetPosition(_editorGrid);
            _panning = true;
        }

        [RelayCommand]
        private void MouseMoveAction(MouseEventArgs ev)
        {
            if (!_panning) return;

            var pointer = ev.GetPosition(_editorGrid);
            OffsetX += pointer.X - _lastPointer.X;
            OffsetY += pointer.Y - _lastPointer.Y;
            _lastPointer = pointer;

            _editorAdorner?.Update();
        }

        [RelayCommand]
        private void MouseUpAction(MouseButtonEventArgs ev)
        {
            if (ev.ChangedButton != MouseButton.Middle)
                return;

            EditorCursor = Cursors.Arrow;
            _editorGrid?.ReleaseMouseCapture();

            _panning = false;
        }

        [RelayCommand]
        private void RenamePanel()
        {
            bool tmp = IsRenameOpen;
            ResetSidePanels();
            IsRenameOpen = !tmp;
        }

        [RelayCommand]
        private void DimensionPanel()
        {
            bool tmp = IsDimensionOpen;
            ResetSidePanels();
            IsDimensionOpen = !tmp;
        }

        [RelayCommand]
        private void ActivationPanel()
        {
            bool tmp = IsActivationOpen;
            ResetSidePanels();
            IsActivationOpen = !tmp;
        }

        [RelayCommand]
        private void LivePreviewPanel()
        {
            bool tmp = IsLivePreviewOpen;
            ResetSidePanels();
            IsLivePreviewOpen = !tmp;
        }

        public void ResetSidePanels()
        {
            IsRenameOpen = false;
            IsDimensionOpen = false;
            IsActivationOpen = false;
            IsLivePreviewOpen = false;
        }

        public void ResetEditorPosition()
        {
            EditorCursor = Cursors.Arrow;
            Scale = 1;
            OffsetX = 0;
            OffsetY = 0;
        }
    }
}
