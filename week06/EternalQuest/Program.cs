using System;
using System.IO;
using System.Text.Json;

// Extra gamification: the menu displays a rank based on the user's score.
// Ranks advance at 500, 1,500, 3,000, and 5,000 points to celebrate progress
// without changing how goals award points.
class Program
{
    private const string DefaultSavePath = "goals.json";

    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"You have {manager.Score} points.");
            Console.WriteLine($"Quest rank: {GetQuestRank(manager.Score)}");
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Record Goal Event");
            Console.WriteLine("  4. Save Goals");
            Console.WriteLine("  5. Load Goals");
            Console.WriteLine("  6. Quit");
            Console.Write("Select an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateGoal(manager);
                    break;
                case "2":
                    ListGoals(manager);
                    break;
                case "3":
                    RecordGoalEvent(manager);
                    break;
                case "4":
                    SaveGoals(manager);
                    break;
                case "5":
                    LoadGoals(ref manager);
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose an option from 1 to 6.");
                    break;
            }
        }
    }

    private static string GetQuestRank(int score)
    {
        if (score >= 5000)
        {
            return "Eternal Champion";
        }

        if (score >= 3000)
        {
            return "Steadfast Guardian";
        }

        if (score >= 1500)
        {
            return "Quest Pathfinder";
        }

        if (score >= 500)
        {
            return "Hopeful Seeker";
        }

        return "New Adventurer";
    }

    private static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("Goal types:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int type = ReadInteger("Which type of goal would you like to create? ", 1, 3);

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadInteger("How many points is this goal worth? ", 1);

        Goal goal;
        switch (type)
        {
            case 1:
                goal = new SimpleGoal(name, description, points);
                break;
            case 2:
                goal = new EternalGoal(name, description, points);
                break;
            default:
                int targetCount = ReadInteger("How many times must you complete it? ", 1);
                int bonusPoints = ReadInteger("How many bonus points are awarded on completion? ", 0);
                goal = new ChecklistGoal(name, description, points, targetCount, bonusPoints);
                break;
        }

        manager.AddGoal(goal);
        Console.WriteLine("Goal created.");
    }

    private static void ListGoals(GoalManager manager)
    {
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < manager.Goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {manager.Goals[i].GetDisplayText()}");
        }
    }

    private static void RecordGoalEvent(GoalManager manager)
    {
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        ListGoals(manager);
        int index = ReadInteger("Which goal did you accomplish? ", 1, manager.Goals.Count) - 1;
        if (manager.RecordEvent(index, out int pointsEarned))
        {
            Console.WriteLine($"Congratulations! You earned {pointsEarned} points.");
            Console.WriteLine($"Your total score is now {manager.Score} points.");
        }
        else
        {
            Console.WriteLine("That goal is already complete and cannot be recorded again.");
        }
    }

    private static void SaveGoals(GoalManager manager)
    {
        string path = ReadFilePath();
        try
        {
            manager.Save(path);
            Console.WriteLine($"Goals and score saved to {path}.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not save your goals: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not save your goals: {exception.Message}");
        }
    }

    private static void LoadGoals(ref GoalManager manager)
    {
        string path = ReadFilePath();
        try
        {
            manager = GoalManager.Load(path);
            Console.WriteLine($"Goals loaded from {path}. Your score is {manager.Score} points.");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Could not load your goals: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Could not load your goals: {exception.Message}");
        }
        catch (JsonException exception)
        {
            Console.WriteLine($"The save file is not valid JSON: {exception.Message}");
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"The save file contains invalid goal data: {exception.Message}");
        }
    }

    private static string ReadFilePath()
    {
        Console.Write($"File path (press Enter for {DefaultSavePath}): ");
        string path = Console.ReadLine();
        return string.IsNullOrWhiteSpace(path) ? DefaultSavePath : path.Trim();
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadInteger(string prompt, int minimum, int? maximum = null)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value)
                && value >= minimum
                && (!maximum.HasValue || value <= maximum.Value))
            {
                return value;
            }

            string range = maximum.HasValue
                ? $"between {minimum} and {maximum.Value}"
                : $"at least {minimum}";
            Console.WriteLine($"Please enter a whole number {range}.");
        }
    }
}
