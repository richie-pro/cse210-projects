using System;

class Program
{
    static void Main(string[] args)
    {
        // The added grounding activity extends the core set with a guided five-senses exercise.
        while (true)
        {
            Console.WriteLine("\nMindfulness Activities");
            Console.WriteLine("  1. Breathing Activity");
            Console.WriteLine("  2. Listing Activity");
            Console.WriteLine("  3. Reflecting Activity");
            Console.WriteLine("  4. Grounding Activity");
            Console.WriteLine("  5. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            if (choice == null || choice == "5")
            {
                break;
            }

            Activity activity;
            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;
                case "2":
                    activity = new ListingActivity();
                    break;
                case "3":
                    activity = new ReflectingActivity();
                    break;
                case "4":
                    activity = new GroundingActivity();
                    break;
                default:
                    Console.WriteLine("Please select a valid option.");
                    continue;
            }

            activity.Run();
        }
    }
}