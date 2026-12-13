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