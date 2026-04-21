namespace BokningsApp.UIComponents.Form;

internal interface IUIElement
{
    public int X { get; set; }
    public int Y { get; set; }
    public bool IsSelected { get; set; }
    public void Draw();
    public void HandleInput(ConsoleKeyInfo keyInfo);
}
