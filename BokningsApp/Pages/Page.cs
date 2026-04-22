using BokningsApp.Requests;
using Entities;

namespace BokningsApp.Pages;

internal abstract class Page
{
    public User? User { get; set; }
    public abstract void Draw();
    public abstract PageRequest? Update();
}
