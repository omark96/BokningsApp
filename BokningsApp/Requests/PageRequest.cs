namespace BokningsApp.Requests;

internal abstract class PageRequest
{
    public RequestAction Action { get; set; }
    public string Route { get; set; } = null!;
    protected PageRequest(RequestAction action, string route)
    {
        Action = action;
        Route = route;
    }
}

internal abstract class PageRequest<T> : PageRequest
{
    public T? Data { get; set; }
    protected PageRequest(RequestAction action, string route, T? data) : base(action, route)
    {
        Data = data;
    }
}