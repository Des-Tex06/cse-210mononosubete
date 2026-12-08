using System.Diagnostics;

public class RunningActivity : Activity
{
    private double _miles;
    
    public RunningActivity(string date, string activityName, double minutes, double miles) : base(date, activityName, minutes)
    {
        _miles = miles;
    }

    public override double GetDistance()
    {
        return _miles;
    }

    public void SetMiles(double miles)
    {
        _miles = miles;
    }

    public override double GetSpeed()
    {
        return _miles / _minutes * 60;
    }

    public override double GetPace()
    {
        return _minutes / _miles;
    }

}