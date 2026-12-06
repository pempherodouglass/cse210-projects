using System;

public abstract class Activity
{
    private string _date;
    private int _minutes;
    private string _name;

    public Activity(string date, int minutes, string name)
    {
        _date = date;
        _minutes = minutes;
        _name = name;
    }

    public int GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public string GetSummary()
    {
        double distance = Math.Round(GetDistance(), 1);
        double speed = Math.Round(GetSpeed(), 1);
        double pace = Math.Round(GetPace(), 2);

        return $"{_date} {_name} ({_minutes} min): Distance {distance} km, Speed: {speed} kph, Pace: {pace} min per km";
    }
}
