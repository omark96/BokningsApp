namespace BokningsApp.Requests;

internal class TestPageRequest : PageRequest
{
    public TestPageRequest() : base(RequestAction.Get, "test")
    {
    }
}