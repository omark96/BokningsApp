namespace Services.DTOs;

public class MostBookedRoomsDto
{
    public int Year { get; set; }
    public int Week { get; set; }
    public List<MostBookedRoomRowDto> Rows { get; set; } = [];
}
