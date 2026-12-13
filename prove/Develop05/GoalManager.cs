using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public int GetLevel()
    {
        return (_score / 500) + 1;
    }

    public int GetScore()
    {
        return _score;
    }

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayGoals()
    {
        Console.WriteLine("\nYour Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Goal goal = _goals[i];
            Console.WriteLine($"{i + 1}. {goal.GetStatus()} {goal.GetName()} ({goal.GetDescription()})");
        }
    }

    public void RecordGoal()
    {
        DisplayGoals();

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals to record.");
            return;
        }

        Console.Write("Which goal did you accomplish? ");
        if (!int.TryParse(Console.ReadLine(), out int choice)
            || choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        int oldLevel = GetLevel();

        int earned = _goals[choice - 1].RecordEvent();
        _score += earned;

        Console.WriteLine($"You earned {earned} points!");
        Console.WriteLine($"Your total score is now {_score} points.");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"Congratulations! You've leveled up to Level {GetLevel()}!");
        }
    }

    public void SaveGoals()
    {
        using (StreamWriter writer = new StreamWriter("goals.txt"))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetSaveString());
            }
        }

        Console.WriteLine("Goals saved successfully.");
    }

    public void LoadGoals()
    {
        if (!File.Exists("goals.txt"))
        {
            Console.WriteLine("No saved goals were found.");
            return;
        }

        string[] lines = File.ReadAllLines("goals.txt");

        if (lines.Length == 0 || !int.TryParse(lines[0], out int savedScore))
        {
            Console.WriteLine("Invalid score in the save file.");
            return;
        }

        List<Goal> loadedGoals = new List<Goal>();

        try
        {
            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split('|');

                string type = parts[0];
                string name = parts[1];
                string description = parts[2];
                int points = int.Parse(parts[3]);

                if (type == "SimpleGoal")
                {
                    bool isComplete = bool.Parse(parts[4]);
                    loadedGoals.Add(new SimpleGoal(name, description, points, isComplete));
                }
                else if (type == "Eternal")
                {
                    loadedGoals.Add(new EternalGoal(name, description, points));
                }
                else if (type == "Checklist")
                {
                    int target = int.Parse(parts[4]);
                    int bonusPoints = int.Parse(parts[5]);
                    int current = int.Parse(parts[6]);
                    loadedGoals.Add(new ChecklistGoal(name, description, points, target, bonusPoints, current));
                }
                else
                {
                    throw new FormatException();
                }
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid format in the save file.");
            return;
        }

        _goals = loadedGoals;
        _score = savedScore;

        Console.WriteLine("Goals loaded successfully.");
    }
}