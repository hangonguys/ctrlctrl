using Desktop.Models;
using DependencyPropertyGenerator;
using Desktop.Helpers;
using Wpf.Ui.Controls;

namespace Desktop.Controls
{
    [DependencyProperty<ProfileDefinition>("Profile")]
    [DependencyProperty<double>("InputWidth")]
    [DependencyProperty<double>("InputHeight")]
    public partial class CustomProfileDialog : ContentDialog
    {
        private readonly Debouncer _debouncer = new(250);

        public CustomProfileDialog(ContentDialogHost? contentDialogHost) : base(contentDialogHost)
        {
            InitializeComponent();
        }

        [RelayCommand]
        private void InitializeInputs()
        {
            if (Profile is null) return;

            InputWidth = Profile.Width;
            InputHeight = Profile.Height;
        }

        [RelayCommand]
        private void SyncToProfile() => Application.Current.Dispatcher.Invoke(() =>
        {
            if (Profile is null) return;

            Profile.Width = InputWidth;
            Profile.Height = InputHeight;
        });

        partial void OnInputWidthChanged() => _debouncer.Bounce(SyncToProfile);

        partial void OnInputHeightChanged() => _debouncer.Bounce(SyncToProfile);
    }
}
