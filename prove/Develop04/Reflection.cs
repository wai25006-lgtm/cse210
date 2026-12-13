using System;
using System.Collections.Generic;
using System.Threading;

public class ReflectionActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you accomplished something meaningful."
    };

    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "How did you feel during this experience?",
        "What did you learn from this experience?",
        "What made this experience difficult?",
        "How have you changed because of this experience?",
        "What can you learn from this experience?"
    };

    private Random _random = new Random();

    public ReflectionActivity()
        : base("Reflection", "This activity will help you reflect on meaningful experiences in your life.")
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
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            int questionIndex = _random.Next(_questions.Count);

            Console.WriteLine();
            Console.WriteLine(_questions[questionIndex]);

            ShowSpinner(5);
        }

        EndingMessage();
    }
}