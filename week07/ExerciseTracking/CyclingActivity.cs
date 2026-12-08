using System.Diagnostics;

public class CyclingActivity : Activity
{
    private double _miles;
    public CyclingActivity(string date, string activityName, double minutes, double miles) : base(date, activityName, minutes)
    {
        _miles = miles;
    }
    public double GetMiles()
    {
        return _miles;
    }
    public void SetMiles(double miles)
    {
        _miles = miles;
    }
    public override double GetDistance()
    {
        return _miles;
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