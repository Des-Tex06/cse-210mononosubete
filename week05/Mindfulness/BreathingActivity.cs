using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity(string name, string description) : base(name, description)
    {
        
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine();
        Console.Write("Prepare to relax...");
        ShowSpinner(13);
        Console.WriteLine();
        Console.WriteLine();
        Console.Write("Inhale...");
        ShowCountDown(3);
        Console.WriteLine();
        Console.Write("Exhale...");
        ShowCountDown(3);
        Console.WriteLine();
        Console.WriteLine();
        Console.Write("Inhale...");
        ShowCountDown(3);
        Console.WriteLine();
        Console.Write("Exhale...");
        ShowCountDown(3);
        Console.WriteLine();
        Console.WriteLine();
        DisplayEndingMessage();
        Console.WriteLine();
        Console.Write("Returning to main menu...");
        ShowSpinner(10);



    }
}