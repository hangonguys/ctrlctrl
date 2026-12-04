using CommunityToolkit.Mvvm.Messaging.Messages;
using Desktop.Models;
using System.Net;

namespace Desktop.Helpers
{
    public sealed class ClientSelfDisposeMessage(IPEndPoint client)
    : ValueChangedMessage<IPEndPoint>(client);
}
