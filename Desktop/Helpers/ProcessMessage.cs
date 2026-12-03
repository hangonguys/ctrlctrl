using CommunityToolkit.Mvvm.Messaging.Messages;
using EventHook;
using System.Net;

namespace Desktop.Helpers
{
    /// <summary>
    /// Message produced by `ProcessEventService` for tracking processes event.
    /// </summary>
    public sealed class ProcessMessage(WindowData data)
    : ValueChangedMessage<WindowData>(data);
}
