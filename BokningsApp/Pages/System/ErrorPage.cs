using BokningsApp.Requests;

namespace BokningsApp.Pages.System;

internal class ErrorPage : Page
{
    public PageRequest Request { get; set; }
    public ErrorPage(PageRequest request)
    {
        Request = request;
    }


    public override void Draw()
    {
        Console.WriteLine("Page not found");
        Console.WriteLine($"Route: {Request.Route}");
        Console.WriteLine($"Action: {Request.Action}");
        Console.WriteLine("Press any key to go back to main menu");
    }

    public override PageRequest? Update()
    {
        Console.ReadKey();
        return new MainMenuPageRequest();
    }
}
