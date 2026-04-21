namespace BokningsApp.Requests.Admin;

internal class AdminMenuRequest : PageRequest
{
    public AdminMenuRequest() : base(RequestAction.Get, "admin-menu")
    { }
}