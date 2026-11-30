using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity()
    {
        SetNameAndDescription(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can.");
        _count = 0;
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are personal strengths of yours?",
            "Who have you helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"
        };
    }

    public override void Run()
    {
        DisplayStartingMessage();
        GetRandomPrompt();
        List<string> items = GetListFromUser();

        _count = items.Count;
        Console.WriteLine($"\nYou listed {_count} items.");
        DisplayEndingMessage();
    }

    public void GetRandomPrompt()
    {
        Console.WriteLine("\nList as many responses as you can to the following prompt:");
        Console.WriteLine(_prompts[Random.Shared.Next(_prompts.Count)]);
        ShowCountDown(5);
    }

    public List<string> GetListFromUser()
    {
        Console.WriteLine("\nBegin listing now.");
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        List<string> items = new List<string>();

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string item = Console.ReadLine();
            if (item == null)
            {
                throw new InvalidOperationException("Input ended before the listing activity finished.");
            }

            if (!string.IsNullOrWhiteSpace(item))
            {
                items.Add(item);
            }
        }

        _count = items.Count;
        return items;
    }
}
