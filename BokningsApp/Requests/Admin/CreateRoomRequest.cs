namespace BokningsApp.Requests.Admin;

internal class CreateRoomRequest : PageRequest
{
    public string Name { get; set; }
    public int Seats { get; }
    public List<int> FeatureIds { get; }

    public CreateRoomRequest(string name, int seats, List<int> featureIds) : base(RequestAction.Post, "rooms")
    {
        Name = name;
        Seats = seats;
        FeatureIds = featureIds;
    }
}
