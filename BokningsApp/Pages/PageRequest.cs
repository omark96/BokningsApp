namespace BokningsApp.Pages;

internal record PageRequest
{
    public RequestAction Action { get; set; }
    public string Route { get; set; } = null!;
    public object? Data { get; set; } = null!;
}
