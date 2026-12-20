using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers.Messages;

namespace Desktop.ViewModels.Pages
{
    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial int Counter { get; set; } = 0;

        [RelayCommand]
        private void OnCounterIncrement()
        {
            WeakReferenceMessenger.Default.Send(new ServiceRestartMessage());
            Counter++;
        }
    }
}
