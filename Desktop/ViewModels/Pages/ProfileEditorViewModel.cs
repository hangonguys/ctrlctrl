using Desktop.Models;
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
    }
}
