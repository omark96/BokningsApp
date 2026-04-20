using BokningsApp.Pages;

namespace BokningsApp.Router;

internal class PageResult : RouteResult
{
    public Page Page { get; set; }

    public PageResult(Page page)
    {
        Page = page;
    }
}
