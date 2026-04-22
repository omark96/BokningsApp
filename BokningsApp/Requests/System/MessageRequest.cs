namespace BokningsApp.Requests.System;

internal class MessageRequest : PageRequest
{
    public string Message { get; }
    public MessageRequest(string message) : base(RequestAction.Get, "display-message")
    {
        Message = message;
    }

}
