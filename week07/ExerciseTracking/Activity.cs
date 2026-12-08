using System.Runtime.InteropServices.Marshalling;

public abstract class Activity
{       
    private string _date;
    private string _activityName;
    protected double _minutes;

    public Activity(string date, string activityName, double minutes)
    {
        _date = date;
        _activityName = activityName;
        _minutes = minutes;

    }

    public string GetDate()
    {
        return _date;
    }

    public void SetDate(string date)
    {
        _date = date;
    }

    public string GetActivityName()
    {
        return _activityName;
    }

    public void SetActivityName(string activityName)
    {
        _activityName = activityName;
    }

    public double GetMinutes()
    {
        return _minutes;
    }

    public void SetMinutes(double minutes)
    {
        _minutes = minutes;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    
    public virtual void GetSummuary()
    {
        Console.WriteLine($"{_date} {_activityName} ({_minutes} min)- Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace: {GetPace()} min per mile");
    }
}