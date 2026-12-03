using System;

class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points)
        : this(name, description, points, false)
    {
    }

    internal SimpleGoal(string name, string description, int points, bool isComplete)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override bool IsComplete => _isComplete;

    public override bool TryRecordEvent(out int pointsEarned)
    {
        if (_isComplete)
        {
            pointsEarned = 0;
            return false;
        }

        _isComplete = true;
        pointsEarned = Points;
        return true;
    }

    public override string GetDisplayText()
    {
        string status = _isComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description})";
    }

    internal override GoalSaveData ToSaveData()
    {
        return new GoalSaveData
        {
            Type = "Simple",
            Name = Name,
            Description = Description,
            Points = Points,
            IsComplete = _isComplete
        };
    }
}
