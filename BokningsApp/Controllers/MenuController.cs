using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal class MenuController : IPageController
{
    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        MainMenuPageRequest => new PageResult(new MainMenuPage()),
        _ => null
    };
}
