public class Activity
{
    private string _date;
    private int _minutes;

    public Activity(string date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    public int GetDuration()
    {
        return _minutes;
    }

    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        if (_minutes == 0)
        {
            return 0;
        }

        return GetDistance() / _minutes * 60;
    }

    public virtual double GetPace()
    {
        if (GetDistance() == 0)
        {
            return 0;
        }

        return _minutes / GetDistance();
    }

    public virtual string GetActivityType()
    {
        return "Activity";
    }

    public string GetSummary()
    {
        return $"{_date} {GetActivityType()} " +
               $"({GetDuration()} min): " +
               $"{GetDistance():F2} miles, " +
               $"{GetSpeed():F2} mph, " +
               $"{GetPace():F2} min per mile";
    }
}
