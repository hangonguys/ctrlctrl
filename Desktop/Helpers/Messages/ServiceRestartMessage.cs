using CommunityToolkit.Mvvm.Messaging.Messages;

namespace Desktop.Helpers.Messages
{
    /// <summary>
    /// An empty message signaling that the server needs a restart.
    /// 
    /// This message can be sent after user updates any value on the server config.
    /// </summary>
    public sealed class ServiceRestartMessage()
    : ValueChangedMessage<bool>(true);
}
