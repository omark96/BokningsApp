using BokningsApp.Requests;

namespace BokningsApp.Router;

internal class RedirectResult : RouteResult
{
    public PageRequest Request { get; set; }

    public RedirectResult(PageRequest request)
    {
        Request = request;
    }
}
