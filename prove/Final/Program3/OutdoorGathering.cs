public class OutdoorGathering : Event
{
    private string _weather;

    public OutdoorGathering(string title, string description, string date,
                            string time, Address address, string weather)
        : base(title, description, date, time, address)
    {
        _weather = weather;
    }

    public override string GetEventType()
    {
        return "Outdoor Gathering";
    }

    public override string GetFullDetails()
    {
        return base.GetStandardDetails() +
               $"\nEvent Type: Outdoor Gathering" +
               $"\nWeather: {_weather}";
    }
}
