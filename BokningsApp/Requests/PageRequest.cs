using Entities;

namespace BokningsApp.Requests;

internal abstract class PageRequest
{
    public RequestAction Action { get; set; }
    public string Route { get; set; } = null!;
    public User? User { get; set; }
    protected PageRequest(RequestAction action, string route)
    {
        Action = action;
        Route = route;
    }
}