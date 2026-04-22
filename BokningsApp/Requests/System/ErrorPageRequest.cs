namespace BokningsApp.Requests.System;

internal class ErrorPageRequest : PageRequest
{
    public string ErrorMessage { get; set; }
    public ErrorPageRequest(string errorMessage = "") : base(RequestAction.Get, "error")
    {
        ErrorMessage = errorMessage;
    }
}
