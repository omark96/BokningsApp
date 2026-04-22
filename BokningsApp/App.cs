using BokningsApp.Pages;
using BokningsApp.Router;

namespace BokningsApp;

internal class App
{
    public Page Page { get; set; } = null!;
    public PageRouter Router { get; set; }

    public App(PageRouter router)
    {
        Router = router;
    }

    public async Task Run()
    {
        Console.CursorVisible = false;
        Page = new MainMenuPage();
        Page.Init();
        while (true)
        {
            Console.Clear();
            Page.Draw();
            var request = Page.Update();
            if (request != null)
            {
                Page = await Router.RouteAsync(request);
            }
        }
    }
}
