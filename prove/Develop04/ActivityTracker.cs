public class ActivityTracker
{
    private int _breathingCount = 0;
    private int _reflectionCount = 0;
    private int _listingCount = 0;
    private int _totalSeconds = 0;

    public void RecordActivity(string name, int duration)
    {
        if (name == "Breathing")
        {
            _breathingCount++;
        }
        else if (name == "Reflection")
        {
            _reflectionCount++;
        }
        else if (name == "Listing")
        {
            _listingCount++;
        }

        _totalSeconds += duration;
    }

    public void DisplayStats()
    {
        Console.WriteLine();
        Console.WriteLine("===== Activity Statistics =====");
        Console.WriteLine($"Breathing activities: {_breathingCount}");
        Console.WriteLine($"Reflection activities: {_reflectionCount}");
        Console.WriteLine($"Listing activities: {_listingCount}");
        Console.WriteLine($"Total time spent: {_totalSeconds} seconds");
        Console.WriteLine("===============================");
    }
}