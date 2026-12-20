using CommunityToolkit.Mvvm.Messaging.Messages;
using System.Net;

namespace Desktop.Helpers.Messages
{
    /// <summary>
    /// This is for internal event callback from any network changes only.
    /// </summary>
    public sealed class LocalIpMessage(IPAddress? endpoint)
    : ValueChangedMessage<IPAddress?>(endpoint);
}
