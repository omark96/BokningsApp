using BokningsApp.Requests;

namespace BokningsApp.Pages;

internal abstract class Page
{
    public abstract void Draw();
    public abstract PageRequest? Update();
}
