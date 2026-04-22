using BokningsApp.Pages.System;
using BokningsApp.Requests;
using BokningsApp.Requests.System;
using BokningsApp.Router;

namespace BokningsApp.Controllers;

internal class SystemController : IPageController
{
    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        MessageRequest messageRequest => new PageResult(new MessagePage(messageRequest.Message)),
        _ => new PageResult(new ErrorPage(request))
    };


}
