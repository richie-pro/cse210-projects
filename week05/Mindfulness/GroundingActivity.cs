using System;
using System.Collections.Generic;

public class GroundingActivity : Activity
{
    private List<string> _steps;

    public GroundingActivity()
    {
        SetNameAndDescription(
            "Grounding Activity",
            "This activity guides you through noticing your surroundings to bring your attention to the present.");
        _steps = new List<string>
        {
            "Notice five things you can see.",
            "Notice four things you can feel.",
            "Notice three sounds you can hear.",
            "Notice two scents you can smell.",
            "Notice one taste or take a slow, mindful breath."
        };
    }

    public override void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("\nGently focus on each sense as you follow the prompts.");
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            foreach (string step in _steps)
            {
                int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
                if (remainingSeconds <= 0)
                {
                    break;
                }

                Console.WriteLine($"\n{step}");
                ShowSpinner(Math.Min(3, remainingSeconds));
            }
        }

        DisplayEndingMessage();
    }
}
