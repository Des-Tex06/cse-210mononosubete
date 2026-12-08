using System;

class Program
{
    static void Main(string[] args)
    {
        RunningActivity runact = new RunningActivity("07 Dec 2026", "Running", 30, 3);
        CyclingActivity cycact = new CyclingActivity("07 Dec 2026", "Cycling", 15, 1.5);
        SwimmingActivity swimact = new SwimmingActivity("07 Dec 2026", "Swimming", 30, 16);

        List<Activity> activities = new List<Activity>();

        activities.Add(runact);
        activities.Add(cycact);
        activities.Add(swimact);

        Console.WriteLine("Activity Log: ");
        Console.WriteLine();
        foreach (Activity activity in activities)
        {
            activity.GetSummuary();
        }

    }
}