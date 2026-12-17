using CommunityToolkit.Mvvm.Messaging.Messages;
using System.Net;

namespace Desktop.Helpers.Messages
{
    /// <summary>
    /// A disposing `Client` asking `ClientsCentral` to remove itself from the central.
    /// </summary>
    public sealed class ClientSelfBanishMessage(IPEndPoint endpoint)
    : ValueChangedMessage<IPEndPoint>(endpoint);
}
