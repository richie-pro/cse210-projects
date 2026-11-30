using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Queue<string> _questionQueue;
    private string _lastQuestion;

    public ReflectingActivity()
    {
        SetNameAndDescription(
            "Reflecting Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience.");
        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was complete?",
            "What made this time different than other times?",
            "What is your favorite thing about this experience?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
        _questionQueue = new Queue<string>();
        _lastQuestion = string.Empty;
        RefillQuestionQueue();
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DisplayPrompt();
        DisplayQuestions();
        DisplayEndingMessage();
    }

    public string GetRandomPrompt()
    {
        return _prompts[Random.Shared.Next(_prompts.Count)];
    }

    public string GetRandomQuestion()
    {
        if (_questionQueue.Count == 0)
        {
            RefillQuestionQueue();
        }

        _lastQuestion = _questionQueue.Dequeue();
        return _lastQuestion;
    }

    private void RefillQuestionQueue()
    {
        List<string> shuffledQuestions = new List<string>(_questions);

        for (int i = shuffledQuestions.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Shared.Next(i + 1);
            (shuffledQuestions[i], shuffledQuestions[randomIndex]) =
                (shuffledQuestions[randomIndex], shuffledQuestions[i]);
        }

        if (shuffledQuestions.Count > 1 &&
            shuffledQuestions[0] == _lastQuestion)
        {
            (shuffledQuestions[0], shuffledQuestions[1]) =
                (shuffledQuestions[1], shuffledQuestions[0]);
        }

        foreach (string question in shuffledQuestions)
        {
            _questionQueue.Enqueue(question);
        }
    }

    public void DisplayPrompt()
    {
        Console.WriteLine("\nConsider the following prompt:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.WriteLine("When you have something in mind, press Enter to continue.");
        Console.ReadLine();
        ShowSpinner(3);
    }

    public void DisplayQuestions()
    {
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            Console.WriteLine($"\n{GetRandomQuestion()}");
            ShowSpinner(Math.Min(5, remainingSeconds));
        }
    }
}
