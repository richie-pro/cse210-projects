using System.Globalization;

class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override bool IsComplete => false;

    public override bool TryRecordEvent(out int pointsEarned)
    {
        pointsEarned = Points;
        return true;
    }

    public override string GetDisplayText()
    {
        return $"[ ] {Name} ({Description})";
    }

    public override string GetStringRepresentation()
    {
        return $"{nameof(EternalGoal)}|{EscapeField(Name)}|{EscapeField(Description)}|{Points.ToString(CultureInfo.InvariantCulture)}";
    }
}
