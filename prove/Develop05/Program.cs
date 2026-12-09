using System;
using System.Collections.Generic;
using System.IO;

public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public abstract string GetStatus();

    public abstract string GetSaveString();
}

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points, bool isComplete = false) : base(name, description, points)
    {
        _isComplete = isComplete;
    }
    public override int RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
            return GetPoints();
        }
        return 0;
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetStatus()
    {
        return _isComplete ? "[X]" : "[ ]";
    }

    public override string GetSaveString()
    {
        return $"SimpleGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{_isComplete}";
    }
}

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        return GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStatus()
    {
        return "[∞]";
    }

    public override string GetSaveString()
    {
        return $"Eternal|{GetName()}|{GetDescription()}|{GetPoints()}";
    }
}

public class ChecklistGoal : Goal
{
    private int _target;
    private int _current;
    private int _bonusPoints;

    public ChecklistGoal(string name, string description, int points, int target, int bonusPoints, int current = 0) : base(name, description, points)
    {
        _target = target;
        _bonusPoints = bonusPoints;
        _current = current;
    }

    public override int RecordEvent()
    {
        if (_current < _target)
        {
            _current++;
            int earned = GetPoints();

            if (_current == _target)
            {
                earned += _bonusPoints;
                Console.WriteLine($"Congratulations! You've completed the checklist and earned a bonus of {_bonusPoints} points!");
            }
            return earned;
        }
        return 0;
    }

    public override bool IsComplete()
    {
        return _current >= _target;
    }

    public override string GetStatus()
    {
        return $"Completed {_current}/{_target} times";
    }

    public override string GetSaveString()
    {
        return $"Checklist|{GetName()}|{GetDescription()}|{GetPoints()}|{_target}|{_bonusPoints}|{_current}";
    }
}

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


class Program
{
    static void Main(string[] args)
    {
        GoalManager goalManager = new GoalManager();

        bool running = true;

        while (running)
        {
            Console.WriteLine("\nMenu:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Record Event");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("6. Exit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(goalManager);
                    break;
                case "2":
                    goalManager.DisplayGoals();
                    break;
                case "3":
                    goalManager.RecordGoal();
                    break;
                case "4":
                    goalManager.SaveGoals();
                    break;
                case "5":
                    goalManager.LoadGoals();
                    break;
                case "6":
                    running = false;
                    Console.WriteLine("Good luck on your goals!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Choose: ");

        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid choice. Returning to main menu.");
            return;
        }

        Console.Write("Enter the goal name: ");
        string name = Console.ReadLine();

        Console.Write("Enter the goal description: ");
        string description = Console.ReadLine();

        Console.Write("How many points is this goal worth? ");
        if (!int.TryParse(Console.ReadLine(), out int points) || points < 0)
        {
            Console.WriteLine("Invalid points value. Returning to main menu.");
            return;
        }

        Goal goal;

        if (type == "1")
        {
            goal = new SimpleGoal(name, description, points);
        }
        else if (type == "2")
        {
            goal = new EternalGoal(name, description, points);
        }
        else // Checklist Goal
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            if (!int.TryParse(Console.ReadLine(), out int target) || target <= 0)
            {
                Console.WriteLine("Invalid target value. Returning to main menu.");
                return;
            }

            Console.Write("What is the bonus for accomplishing it that many times? ");
            if (!int.TryParse(Console.ReadLine(), out int bonusPoints) || bonusPoints < 0)
            {
                Console.WriteLine("Invalid bonus points value. Returning to main menu.");
                return;
            }

            goal = new ChecklistGoal(name, description, points, target, bonusPoints);

            manager.AddGoal(goal);
            Console.WriteLine("Goal created successfully!");
        }
    }
}