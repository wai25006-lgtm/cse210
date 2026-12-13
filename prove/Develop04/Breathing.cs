using System;
using System.Threading;

public class Breathing : Activity
{
    public Breathing() : base("Breathing", "This activity will help you relax by walking you through breathing in and out slowly.")
    {
    }

    public void Run()
    {
        StartingMessage();
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.Write("Breathe in...");
            ShowCountDown(4);

            Console.WriteLine();

            if (DateTime.Now < endTime)
            {
                Console.Write("Breathe out...");
                ShowCountDown(4);
            }

            Console.WriteLine();
        }

        EndingMessage();
    }

    private void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }
}