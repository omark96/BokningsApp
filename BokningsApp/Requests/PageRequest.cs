using Services.DTOs;

namespace BokningsApp.Requests;

internal abstract class PageRequest
{
    public RequestAction Action { get; set; }
    public string Route { get; set; } = null!;
    public UserDto? User { get; set; }
    protected PageRequest(RequestAction action, string route)
    {
        Action = action;
        Route = route;
    }
}