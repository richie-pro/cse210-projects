class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>
        {
            new Running(new DateTime(2026, 12, 1), 30, 5.0),
            new Cycling(new DateTime(2026, 12, 3), 45, 20.0),
            new Swimming(new DateTime(2026, 12, 5), 40, 40)
        };

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
