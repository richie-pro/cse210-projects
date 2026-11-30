using System;

class Program
{
    static void Main(string[] args)
    {
        // The activities share validated duration input and reusable spinner/countdown helpers.
        while (true)
        {
            Console.WriteLine("\nMindfulness Activities");
            Console.WriteLine("  1. Breathing Activity");
            Console.WriteLine("  2. Listing Activity");
            Console.WriteLine("  3. Reflecting Activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();
            if (choice == null || choice == "4")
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
                default:
                    Console.WriteLine("Please select a valid option.");
                    continue;
            }

            activity.Run();
        }
    }
}