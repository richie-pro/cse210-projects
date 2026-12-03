using System;
using System.Globalization;

class ChecklistGoal : Goal
{
    private readonly int _targetCount;
    private readonly int _bonusPoints;
    private int _completedCount;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonusPoints)
        : this(name, description, points, targetCount, bonusPoints, 0)
    {
    }

    internal ChecklistGoal(
        string name,
        string description,
        int points,
        int targetCount,
        int bonusPoints,
        int completedCount)
        : base(name, description, points)
    {
        if (targetCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetCount), "The target count must be greater than zero.");
        }

        if (bonusPoints < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bonusPoints), "Bonus points cannot be negative.");
        }

        if (completedCount < 0 || completedCount > targetCount)
        {
            throw new ArgumentOutOfRangeException(nameof(completedCount), "The completed count must be within the target.");
        }

        _targetCount = targetCount;
        _bonusPoints = bonusPoints;
        _completedCount = completedCount;
    }

    public int TargetCount => _targetCount;
    public int CompletedCount => _completedCount;
    public int BonusPoints => _bonusPoints;
    public override bool IsComplete => _completedCount >= _targetCount;

    public override bool TryRecordEvent(out int pointsEarned)
    {
        if (IsComplete)
        {
            pointsEarned = 0;
            return false;
        }

        _completedCount++;
        pointsEarned = Points;
        if (IsComplete)
        {
            pointsEarned += _bonusPoints;
        }

        return true;
    }

    public override string GetDisplayText()
    {
        string status = IsComplete ? "[X]" : "[ ]";
        return $"{status} {Name} ({Description}) -- Completed {_completedCount}/{_targetCount} times";
    }

    public override string GetStringRepresentation()
    {
        return $"{nameof(ChecklistGoal)}|{EscapeField(Name)}|{EscapeField(Description)}|{Points.ToString(CultureInfo.InvariantCulture)}|{_bonusPoints.ToString(CultureInfo.InvariantCulture)}|{_targetCount.ToString(CultureInfo.InvariantCulture)}|{_completedCount.ToString(CultureInfo.InvariantCulture)}";
    }
}
