using Desktop.ViewModels.Pages;
using System.Windows.Controls;

namespace Desktop.Views.Pages
{
    public partial class ProfileEditorPage : Page, INavigationGuard
    {
        public ProfileEditorViewModel? ViewModel => DataContext as ProfileEditorViewModel;

        public ProfileEditorPage()
        {
            InitializeComponent();
        }

        [RelayCommand]
        public void LoadedAction()
        {
            if (ViewModel is null)
                return;

            ViewModel.SupplyEditorGrid(EditorGrid);
        }
    }

}
