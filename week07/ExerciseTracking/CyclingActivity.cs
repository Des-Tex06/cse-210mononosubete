using System.Diagnostics;

public class CyclingActivity : Activity
{
    private double _miles;
    private double _speed;
    
    public CyclingActivity(string date, string activityName, double minutes, double miles) : base(date, activityName, minutes)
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

    public double GetSpeedAttribute()
    {
        return _speed;
    }

    public void SetSpeedAttribute(double speed)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed = GetDistance() / _minutes * 60;
    }

    public override double GetPace()
    {
        return _minutes / GetDistance();
    }
    
}