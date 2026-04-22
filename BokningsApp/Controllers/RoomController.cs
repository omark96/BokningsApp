using BokningsApp.Pages;
using BokningsApp.Pages.Admin;
using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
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
        ManageRoomsRequest => await HandleManageRooms(),
        CreateRoomFormRequest => await HandleCreateRoomForm(),
        CreateRoomRequest createRoomRequest => await HandleCreateRoom(createRoomRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleCreateRoom(CreateRoomRequest request)
    {
        string name = request.Name;
        int seats = request.Seats;
        List<int> featureIds = request.FeatureIds;
        await _roomService.AddRoomAsync(name, seats, featureIds);
        return new RedirectResult(new ManageRoomsRequest());
    }

    private async Task<RouteResult?> HandleCreateRoomForm()
    {
        List<Feature> features = await _roomService.GetAllFeaturesAsync();
        return new PageResult(new CreateRoomPage(features));
    }

    private async Task<RouteResult?> HandleManageRooms()
    {
        return new PageResult(new ManageRoomsPage());
    }

    private async Task<RouteResult?> HandleDisplayRooms()
    {
        List<Room> rooms = await _roomService.GetAllRoomsAsync();
        return new PageResult(new DisplayRoomsPage(rooms));
    }
}
