using BokningsApp.Pages.Admin;
using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal class AdminController : IPageController
{
    public Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        AdminMenuRequest adminMenuRequest => HandleAdminMenu()
    };
    private async Task<RouteResult?> HandleAdminMenu()
    {
        return new PageResult(new AdminMenuPage());
    }
}
