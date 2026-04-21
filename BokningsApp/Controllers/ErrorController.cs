using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal class ErrorController : IPageController
{
    public async Task<RouteResult?> HandleRequest(PageRequest request)
    {
        return new PageResult(new ErrorPage(request));
    }
}
