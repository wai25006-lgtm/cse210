using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        // Creative feature: The ActivityTracker records how many times
        // each activity is completed and the total time spent across
        // all mindfulness activities.

        ActivityTracker tracker = new ActivityTracker();

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Mindfulness Program");
            Console.WriteLine();
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. View Activity Statistics");
            Console.WriteLine("5. Quit");
            Console.WriteLine();
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new Breathing();
                    break;

                case "2":
                    activity = new ReflectionActivity();
                    break;

                case "3":
                    activity = new ListingActivity();
                    break;

                case "4":
                    tracker.DisplayStats();
                    Console.WriteLine();
                    Console.Write("Press Enter to return to the menu.");
                    Console.ReadLine();
                    break;

                case "5":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Please choose a valid option.");
                    Thread.Sleep(1500);
                    break;
            }

            if (activity != null)
            {
                if (choice == "1")
                {
                    ((Breathing)activity).Run();
                }
                else if (choice == "2")
                {
                    ((ReflectionActivity)activity).Run();
                }
                else if (choice == "3")
                {
                    ((ListingActivity)activity).Run();
                }

                tracker.RecordActivity(
                    activity.GetName(),
                    activity.GetDuration()
                );

                Console.WriteLine();
                Console.Write("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }

        Console.WriteLine("Thank you for using the Mindfulness Program!");
    }
}