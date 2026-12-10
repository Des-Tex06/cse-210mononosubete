public class CheckListGoal : Goal
{
    private int _amountCompleted;
    public int _target;
    public int _bonus;

    public CheckListGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {}
    public bool IsComplete()
    {
        return true;
    }
    public string GetDetailsString()
    {
        return "";
    }
    
    public override string GetStringRepresentation()
    {
        return "";
    }
}