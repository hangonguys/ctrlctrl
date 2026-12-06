using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;

namespace Desktop.ViewModels.Pages
{
    public partial class DevicesViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial int CountMembers { get; set; } = 0;

        [RelayCommand]
        private void OnMemberConnect()
        {
            WeakReferenceMessenger.Default.Send(new ServiceRestartMessage());
            CountMembers++;
        }
    }
}
