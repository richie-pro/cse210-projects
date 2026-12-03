using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

class GoalManager
{
    private readonly List<Goal> _goals = new List<Goal>();
    private int _score;

    public int Score => _score;
    public IReadOnlyList<Goal> Goals => _goals.AsReadOnly();

    public void AddGoal(Goal goal)
    {
        if (goal == null)
        {
            throw new ArgumentNullException(nameof(goal));
        }

        _goals.Add(goal);
    }

    public bool RecordEvent(int goalIndex, out int pointsEarned)
    {
        if (goalIndex < 0 || goalIndex >= _goals.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(goalIndex));
        }

        if (!_goals[goalIndex].TryRecordEvent(out pointsEarned))
        {
            return false;
        }

        _score += pointsEarned;
        return true;
    }

    public void Save(string path)
    {
        QuestSaveData data = new QuestSaveData
        {
            Score = _score,
            Goals = _goals.Select(goal => goal.ToSaveData()).ToList()
        };

        string json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(path, json);
    }

    public static GoalManager Load(string path)
    {
        string json = File.ReadAllText(path);
        QuestSaveData data = JsonSerializer.Deserialize<QuestSaveData>(json);
        if (data == null || data.Score < 0 || data.Goals == null)
        {
            throw new InvalidDataException("The save data is missing required values.");
        }

        GoalManager manager = new GoalManager();
        foreach (GoalSaveData goalData in data.Goals)
        {
            if (goalData == null)
            {
                throw new InvalidDataException("The save data contains an empty goal.");
            }

            manager.AddGoal(CreateGoalFromSaveData(goalData));
        }

        manager._score = data.Score;
        return manager;
    }

    private static Goal CreateGoalFromSaveData(GoalSaveData data)
    {
        try
        {
            return data.Type switch
            {
                "Simple" => new SimpleGoal(
                    data.Name,
                    data.Description,
                    data.Points,
                    data.IsComplete),
                "Eternal" => new EternalGoal(
                    data.Name,
                    data.Description,
                    data.Points),
                "Checklist" => new ChecklistGoal(
                    data.Name,
                    data.Description,
                    data.Points,
                    data.TargetCount,
                    data.BonusPoints,
                    data.CompletedCount),
                _ => throw new InvalidDataException($"Unknown goal type '{data.Type}'.")
            };
        }
        catch (ArgumentException exception)
        {
            throw new InvalidDataException($"Goal '{data.Name}' contains invalid values.", exception);
        }
    }
}

class QuestSaveData
{
    public int Score { get; set; }
    public List<GoalSaveData> Goals { get; set; } = new List<GoalSaveData>();
}

class GoalSaveData
{
    public string Type { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int Points { get; set; }
    public bool IsComplete { get; set; }
    public int CompletedCount { get; set; }
    public int TargetCount { get; set; }
    public int BonusPoints { get; set; }
}
