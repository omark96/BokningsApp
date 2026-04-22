using BokningsApp.Pages.Admin;
using BokningsApp.Requests;
using BokningsApp.Requests.Admin;
using BokningsApp.Router;
using Services.DTOs;
using Services.Interfaces;

namespace BokningsApp.Controllers;

internal class AdminController : IPageController
{
    private readonly IQueryService _queryService;

    public AdminController(IQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<RouteResult?> HandleRequest(PageRequest request) => request switch
    {
        AdminMenuRequest adminMenuRequest => await HandleAdminMenu(),
        MostBookedRoomRequest mostBookedRoomRequest => await HandleMostBookedRoom(mostBookedRoomRequest),
        MostValuableBookerRequest mostValuableBookerRequest => await HandleMostValuableBooker(mostValuableBookerRequest),
        RoomFillrateRequest roomFillrateRequest => await HandleRoomFillrate(roomFillrateRequest),
        _ => null
    };

    private async Task<RouteResult?> HandleRoomFillrate(RoomFillrateRequest request)
    {
        int year = request.Year;
        int week = request.Week;
        RoomFillrateDto roomFillRateDto = await _queryService.GetRoomFillRateAsync(year, week);
        return new PageResult(new RoomFillRatePage(roomFillRateDto));
    }

    private async Task<RouteResult?> HandleMostValuableBooker(MostValuableBookerRequest request)
    {
        List<MostValuableBookerDto> bookers = await _queryService.GetMostValuableBookersAsync();
        return new PageResult(new MostValuableBookerPage(bookers));
    }

    private async Task<RouteResult?> HandleMostBookedRoom(MostBookedRoomRequest request)
    {
        int year = request.Year;
        int week = request.Week;
        MostBookedRoomsDto rooms = await _queryService.GetMostBookedRoomsInDateRangeAsync(year, week);
        return new PageResult(new MostBookedRoomPage(rooms, year, week));
    }

    private async Task<RouteResult?> HandleAdminMenu()
    {
        return new PageResult(new AdminMenuPage());
    }
}
