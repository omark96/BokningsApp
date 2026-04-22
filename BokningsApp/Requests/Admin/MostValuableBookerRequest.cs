namespace BokningsApp.Requests.Admin;

internal class MostValuableBookerRequest : PageRequest
{
    public MostValuableBookerRequest() : base(RequestAction.Get, "queries")
    {
    }
}