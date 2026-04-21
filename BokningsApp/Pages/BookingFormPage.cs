using BokningsApp.Requests;

namespace BokningsApp.Pages;

internal class BookingFormPage : Page
{
    private readonly DateOnly _date;
    private readonly int _roomId;
    public BookingFormPage(int roomId, DateOnly date)
    {
        _date = date;
        _roomId = roomId;
    }

    public override void Draw()
    {
        throw new NotImplementedException();
    }

    public override PageRequest? Update()
    {
        throw new NotImplementedException();
    }
}
