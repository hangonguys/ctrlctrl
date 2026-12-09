using CommunityToolkit.Mvvm.Messaging;
using Desktop.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Desktop.Models
{
    public partial class ServicesActivation : ObservableObject, IRecipient<ServiceRestartMessage>
    {
        [ObservableProperty]
        public partial bool BeaconDiscoverable { get; set; } = true;

        [ObservableProperty]
        public partial bool ClientsJoinable { get; set; } = true;

        public ServicesActivation(IMessenger messenger) => messenger.RegisterAll(this);

        public void Receive(ServiceRestartMessage message)
        {
            BeaconDiscoverable = true;
            ClientsJoinable = true;
        }
    }
}
