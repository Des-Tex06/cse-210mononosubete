public class Activity
{
    private string _name;
    private string _description;
    protected int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine($"Welcome to the {_name} Activity. ");
        Console.WriteLine();
        Console.WriteLine(_description);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("You have done yourself a favor today!");
    }
    
    public void ShowSpinner(int seconds)
    {
        _duration = seconds;
        List <string> spinnerStrings = new List <string>();
        spinnerStrings.Add("|");
        spinnerStrings.Add("/");
        spinnerStrings.Add("-");
        spinnerStrings.Add("\\");
        spinnerStrings.Add("|");
        spinnerStrings.Add("/");
        spinnerStrings.Add("-");
        spinnerStrings.Add("\\");

        foreach (string littlestring in spinnerStrings)
        {
            Console.Write(littlestring);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public void ShowCountDown(int seconds)
    {
        _duration = seconds;
        for (_duration = 3; _duration > 0; _duration--)
        {
            Console.Write(_duration);
            Thread.Sleep(1000);
            Console.Write("\b \b");

        }
    }
}