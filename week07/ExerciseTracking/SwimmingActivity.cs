using System.Diagnostics;

public class SwimmingActivity : Activity
{
    private double _laps;
    public SwimmingActivity(string date, string activityName, double minutes, double laps) : base(date, activityName, minutes)
    {
        _laps = laps;
    }

    public double GetLaps()
    {
        return _laps;
    }

    public void SetLaps(double laps)
    {
        _laps = laps;
    }

    public override double GetDistance()
    {
        return _laps * 50 / 1000 * 0.62;
    }

    public override double GetSpeed()
    {
        return GetDistance() / _minutes * 60;
    }
    
    public override double GetPace()
    {
        return _minutes / GetDistance();
    }
    
}