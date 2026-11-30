public class BreathingActivity : Activity
{
    public BreathingActivity()
    {
        SetNameAndDescription(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.");
    }

    public override void Run()
    {
        DisplayStartingMessage();
        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());
        bool breatheIn = true;

        while (DateTime.Now < endTime)
        {
            int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);
            if (remainingSeconds <= 0)
            {
                break;
            }

            int phaseDuration = Math.Min(4, remainingSeconds);
            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");
            ShowCountDown(phaseDuration);
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}
