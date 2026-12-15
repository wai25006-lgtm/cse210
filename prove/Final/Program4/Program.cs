using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create activities
        Running running = new Running(
            "December 10, 2026",
            30,
            3.0
        );

        Cycling cycling = new Cycling(
            "December 11, 2026",
            45,
            15.0
        );

        Swimming swimming = new Swimming(
            "December 12, 2026",
            40,
            40
        );

        // Put all activities into one list
        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display each activity's summary
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
