using System.Globalization;

public abstract class Activity
{
    private readonly DateTime _date;
    private readonly int _minutes;

    protected Activity(DateTime date, int minutes)
    {
        _date = date;
        _minutes = minutes;
    }

    protected int Minutes => _minutes;

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public abstract string GetActivityName();

    public string GetSummary()
    {
        return FormattableString.Invariant(
            $"{_date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)} {GetActivityName()} ({_minutes} min): Distance {GetDistance():F1} km, Speed: {GetSpeed():F1} kph, Pace: {GetPace():F1} min per km");
    }
}
