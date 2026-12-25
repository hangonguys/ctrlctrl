using Desktop.Services;
using Desktop.ViewModels.Pages;
using System.Windows.Controls;

namespace Desktop.Views.Pages
{
    public partial class ProfileEditorPage : Page
    {
        public ProfileEditorViewModel? ViewModel => DataContext as ProfileEditorViewModel;

        public ClientsCentral ClientsCentral { get; private set; }

        public ProfileEditorPage(ClientsCentral clientsCentral)
        {
            ClientsCentral = clientsCentral;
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
