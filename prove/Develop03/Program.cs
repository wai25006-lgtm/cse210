using System;

class Program
{
    static void Main(string[] args)
    {
        // Creative feature: After every round, the program displays
        // how many words are still visible in the scripture.

        Reference reference = new Reference("Proverbs", 3, 5, 6);

        string text = "Trust in the Lord with all thine heart; and lean not unto thine own understanding. In all thy ways acknowledge him, and he shall direct thy paths.";

        Scripture scripture = new Scripture(reference, text);

        while (!scripture.IsCompletelyHidden())
        {
            Console.Clear();

            Console.WriteLine(scripture.GetDisplayText());

            Console.WriteLine();
            Console.WriteLine(
                $"Words remaining: {scripture.GetRemainingWordCount()}"
            );

            Console.WriteLine();
            Console.Write("Press Enter to hide more words, or type quit: ");

            string input = Console.ReadLine() ?? "";

            if (input.Trim().ToLower() == "quit")
            {
                return;
            }

            scripture.HideRandomWords(3);
        }

        Console.Clear();

        Console.WriteLine(scripture.GetDisplayText());
        Console.WriteLine();
        Console.WriteLine("Congratulations! You memorized the scripture!");
        Console.WriteLine("Words remaining: 0");
    }
}
