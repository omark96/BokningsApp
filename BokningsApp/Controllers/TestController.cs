using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal class TestController : IPageController
{
    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        TestPageRequest => new PageResult(new TestPage()),
        _ => null
    };

}
