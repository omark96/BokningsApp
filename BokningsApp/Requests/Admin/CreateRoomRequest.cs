namespace BokningsApp.Requests.Admin;

internal class CreateRoomRequest : PageRequest
{
    public string Name { get; set; }
    public List<int> FeatureIds { get; }

    public CreateRoomRequest(string name, List<int> featureIds) : base(RequestAction.Post, "rooms")
    {
        Name = name;
        FeatureIds = featureIds;
    }
}
