using BokningsApp.Requests;
using BokningsApp.UIComponents.Form;
using Services.DTOs;

namespace BokningsApp.Pages;

internal class EditBookingFormPage : Page
{
    private BookingDto Booking { get; set; }
    private Form Form { get; set; } = null!;
    private bool ShouldReturn { get; set; }
    private bool ShouldDelete { get; set; }
    public EditBookingFormPage(BookingDto booking)
    {
        Booking = booking;
    }


    public override void Draw()
    {
        Console.WriteLine($"Room: {Booking.RoomName}");
        Console.WriteLine($"Date: {Booking.Date}");
        Console.WriteLine($"Booked by: {Booking.BookerName}");
        Form.Draw();
    }

    public override PageRequest? Update()
    {
        ConsoleKeyInfo input = Console.ReadKey(true);
        Form.HandleInput(input);
        if (ShouldReturn)
        {
            return new DisplayBookingsRequest();
        }
        if (ShouldDelete)
        {
            return new DeleteBookingRequest(Booking.BookingId);
        }
        return null;
    }

    public override void Init()
    {
        Form = new Form(
        [],
        [
            new Button("Back", () => ShouldReturn = true),
            new Button("Delete booking", () => ShouldDelete = true)
        ],
        y: 1
        );
    }
}
