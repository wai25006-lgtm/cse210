using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are things that make you happy?",
        "What are personal strengths you are grateful for?",
        "Who are people you have helped recently?",
        "What are things you enjoy doing?"
    };

    private Random _random = new Random();

    public ListingActivity()
        : base("Listing", "This activity will help you recognize the good things in your life by listing them.")
    {
    }

    public void Run()
    {
        StartingMessage();

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");

        int promptIndex = _random.Next(_prompts.Count);
        Console.WriteLine($"--- {_prompts[promptIndex]} ---");

        Console.WriteLine();
        Console.WriteLine("You will have time to list as many responses as you can.");
        Console.Write("Get ready...");
        ShowSpinner(3);

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        int count = 0;

        Console.WriteLine();
        Console.WriteLine("Start listing:");

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string answer = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(answer))
            {
                count++;
            }
        }

        Console.WriteLine($"You listed {count} items!");

        EndingMessage();
    }
}