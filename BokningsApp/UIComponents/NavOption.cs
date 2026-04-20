using BokningsApp.Requests;

namespace BokningsApp.UIComponents;

internal class NavOption
{
    public string Text { get; set; }
    public PageRequest Request { get; set; }

    public NavOption(string text, PageRequest request)
    {
        Text = text;
        Request = request;
    }
}