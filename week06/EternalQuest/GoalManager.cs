using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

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
        List<string> lines = new List<string>
        {
            _score.ToString(CultureInfo.InvariantCulture)
        };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetStringRepresentation());
        }

        File.WriteAllLines(path, lines);
    }

    public static GoalManager Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        if (lines.Length == 0)
        {
            throw new InvalidDataException("The save file is empty.");
        }

        if (!int.TryParse(lines[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int score))
        {
            throw new FormatException("Line 1 must contain the total score as a whole number.");
        }

        if (score < 0)
        {
            throw new InvalidDataException("The total score cannot be negative.");
        }

        GoalManager manager = new GoalManager
        {
            _score = score
        };

        for (int i = 1; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                throw new InvalidDataException($"Line {lineNumber} is empty; each line after the score must contain a goal.");
            }

            string[] fields = SplitRecord(lines[i], lineNumber);
            try
            {
                manager.AddGoal(CreateGoalFromFields(fields, lineNumber));
            }
            catch (ArgumentException exception)
            {
                throw new InvalidDataException($"Goal data on line {lineNumber} contains invalid values.", exception);
            }
        }

        return manager;
    }

    private static Goal CreateGoalFromFields(string[] fields, int lineNumber)
    {
        switch (fields[0])
        {
            case nameof(SimpleGoal):
                RequireFieldCount(fields, 5, lineNumber);
                return new SimpleGoal(
                    fields[1],
                    fields[2],
                    ParseInteger(fields[3], "points", lineNumber),
                    ParseBoolean(fields[4], "completion status", lineNumber));

            case nameof(EternalGoal):
                RequireFieldCount(fields, 4, lineNumber);
                return new EternalGoal(
                    fields[1],
                    fields[2],
                    ParseInteger(fields[3], "points", lineNumber));

            case nameof(ChecklistGoal):
                RequireFieldCount(fields, 7, lineNumber);
                return new ChecklistGoal(
                    fields[1],
                    fields[2],
                    ParseInteger(fields[3], "points", lineNumber),
                    ParseInteger(fields[5], "target count", lineNumber),
                    ParseInteger(fields[4], "bonus points", lineNumber),
                    ParseInteger(fields[6], "completed count", lineNumber));

            default:
                throw new InvalidDataException($"Line {lineNumber} has an unknown goal type '{fields[0]}'.");
        }
    }

    private static void RequireFieldCount(string[] fields, int expectedCount, int lineNumber)
    {
        if (fields.Length != expectedCount)
        {
            throw new InvalidDataException(
                $"Line {lineNumber} has {fields.Length} fields; expected {expectedCount} for {fields[0]}.");
        }
    }

    private static int ParseInteger(string value, string fieldName, int lineNumber)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int result))
        {
            throw new FormatException($"Line {lineNumber}: {fieldName} must be a whole number.");
        }

        return result;
    }

    private static bool ParseBoolean(string value, string fieldName, int lineNumber)
    {
        if (!bool.TryParse(value, out bool result))
        {
            throw new FormatException($"Line {lineNumber}: {fieldName} must be True or False.");
        }

        return result;
    }

    private static string[] SplitRecord(string line, int lineNumber)
    {
        List<string> fields = new List<string>();
        StringBuilder field = new StringBuilder();
        bool escaped = false;

        foreach (char character in line)
        {
            if (escaped)
            {
                switch (character)
                {
                    case '\\':
                        field.Append('\\');
                        break;
                    case '|':
                        field.Append('|');
                        break;
                    case 'r':
                        field.Append('\r');
                        break;
                    case 'n':
                        field.Append('\n');
                        break;
                    default:
                        throw new FormatException($"Line {lineNumber} contains an invalid escape sequence.");
                }

                escaped = false;
            }
            else if (character == '\\')
            {
                escaped = true;
            }
            else if (character == '|')
            {
                fields.Add(field.ToString());
                field.Clear();
            }
            else
            {
                field.Append(character);
            }
        }

        if (escaped)
        {
            throw new FormatException($"Line {lineNumber} ends with an incomplete escape sequence.");
        }

        fields.Add(field.ToString());
        return fields.ToArray();
    }
}
