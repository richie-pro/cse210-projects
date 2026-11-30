using System;
using System.Threading;

public abstract class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity()
    {
        _name = string.Empty;
        _description = string.Empty;
        _duration = 0;
    }

    protected void SetNameAndDescription(string name, string description)
    {
        _name = name;
        _description = description;
    }

    protected int GetDuration()
    {
        return _duration;
    }

    protected void DisplayStartingMessage()
    {
        Console.WriteLine($"\nWelcome to the {_name}.");
        Console.WriteLine(_description);
        Console.Write("How long, in seconds, would you like for your session? ");

        while (true)
        {
            string input = Console.ReadLine();
            if (input == null)
            {
                throw new InvalidOperationException("No duration was provided.");
            }

            if (int.TryParse(input, out int duration) && duration > 0)
            {
                _duration = duration;
                break;
            }

            Console.Write("Please enter a positive number of seconds: ");
        }

        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    protected void DisplayEndingMessage()
    {
        Console.WriteLine("\nGood job!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed {_duration} seconds of the {_name}.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        DateTime endTime = DateTime.Now.AddSeconds(Math.Max(0, seconds));
        char[] spinner = { '|', '/', '-', '\\' };
        int index = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(spinner[index % spinner.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            index++;
        }
    }

    protected void ShowCountDown(int seconds)
    {
        DateTime endTime = DateTime.Now.AddSeconds(Math.Max(0, seconds));
        int count = Math.Max(0, seconds);

        while (count > 0 && DateTime.Now < endTime)
        {
            Console.Write(count--);
            DateTime countEndTime = DateTime.Now.AddSeconds(1);
            while (DateTime.Now < countEndTime && DateTime.Now < endTime)
            {
                Thread.Sleep(100);
            }

            Console.Write("\b \b");
        }
    }

    public abstract void Run();
}