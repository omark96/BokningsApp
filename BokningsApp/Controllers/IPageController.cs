using BokningsApp.Requests;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal interface IPageController
{
    Task<RouteResult?> HandleRequest(PageRequest request);
}
