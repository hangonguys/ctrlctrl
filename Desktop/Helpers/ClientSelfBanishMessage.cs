using CommunityToolkit.Mvvm.Messaging.Messages;
using Desktop.Models;
using System.Net;

namespace Desktop.Helpers
{
    /// <summary>
    /// A disposing `Client` asking `ClientsCentral` to remove itself from the central.
    /// </summary>
    public sealed class ClientSelfBanishMessage(IPEndPoint endpoint)
    : ValueChangedMessage<IPEndPoint>(endpoint);
}
