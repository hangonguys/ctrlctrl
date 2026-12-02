using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Desktop.Helpers
{
    public sealed class LocalIpChanged(IPAddress? endpoint)
    : ValueChangedMessage<IPAddress?>(endpoint);
}
