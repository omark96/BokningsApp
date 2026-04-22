using BokningsApp.Requests;
using Services.DTOs;

namespace BokningsApp.Pages;

internal abstract class Page
{
    public UserDto? User { get; set; }
    public abstract void Draw();
    public abstract PageRequest? Update();
    public virtual void Init() { }
}
