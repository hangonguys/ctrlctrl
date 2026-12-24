using Desktop.Models;
using System.Windows.Input;

namespace Desktop.ViewModels.Pages
{
    public partial class ProfileEditorViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial Cursor EditorCursor { get; set; } = Cursors.Cross;

        [ObservableProperty]
        public partial double Scale { get; set; } = 1;

        [ObservableProperty]
        public partial double OffsetX { get; set; } = 0;

        [ObservableProperty]
        public partial double OffsetY { get; set; } = 0;

        [ObservableProperty]
        public partial ProfileDefinition? Profile { get; set; }

        public void Reset()
        {
            EditorCursor = Cursors.Cross;
            Scale = 1;
            OffsetX = 0;
            OffsetY = 0;
            Profile = null;
        }
    }
}
