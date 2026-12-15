public class Reception : Event
{
    private string _email;

    public Reception(string title, string description, string date,
                     string time, Address address, string email)
        : base(title, description, date, time, address)
    {
        _email = email;
    }

    public override string GetEventType()
    {
        return "Reception";
    }

    public override string GetFullDetails()
    {
        return base.GetStandardDetails() +
               $"\nEvent Type: Reception" +
               $"\nRSVP Email: {_email}";
    }
}
