using BokningsApp.Pages;
using BokningsApp.Requests;
using BokningsApp.Router;
using Entities;
using Services.Interfaces;

namespace BokningsApp.Controllers;

internal class RoomController : IPageController
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        DisplayRoomsRequest => await HandleDisplayRooms(),
        _ => null
    };

    private async Task<RouteResult?> HandleDisplayRooms()
    {
        List<Room> rooms = await _roomService.GetAllRoomsAsync();
        return new PageResult(new DisplayRoomsPage(rooms));
    }
}
