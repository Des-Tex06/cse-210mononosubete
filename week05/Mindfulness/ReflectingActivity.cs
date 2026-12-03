using System.Diagnostics;

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>();
    private List<string> _questions = new List<string>();

    public ReflectingActivity(string name, string description) : base(name, description)
    {
        
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine();
        DisplayPrompt();
        ShowSpinner(15);
        DisplayQuestions();
        ShowSpinner(40);
        DisplayEndingMessage();
        Console.WriteLine();
        Console.Write("Returning to main menu...");
        ShowSpinner(10);

    }

    public string GetRandomPrompt()
    {
        _prompts.Add("Think of a time when you stood up for your faith.");
        _prompts.Add("Think of a time when you stood for truth.");
        _prompts.Add("Think of a time when you finished through a task, project, assignment.");
        _prompts.Add("Think of a time when you decided to serve someone.");
        _prompts.Add("Think of a time when you stood up for a friend of family member.");

        Random random = new ();
        int index = random.Next(0, _prompts.Count);
        Console.WriteLine(_prompts[index]);
        return "";
    }

    public string GetRandomQuestion()
    {
        _questions.Add("What was the most diffcult part of this experience?");
        _questions.Add("What lessons did you learn from this experience?");
        _questions.Add("How did you grow from this experience?");
        _questions.Add("How did you persevere through this time?");
        _questions.Add("How did you depend upon the LORD for help?");
        
        Random random = new ();
        int index = random.Next(0, _prompts.Count);
        Console.WriteLine(_questions[index]);
        return "";
    }

    public void DisplayPrompt()
    {
        Console.WriteLine(GetRandomPrompt());
    }

    public void DisplayQuestions()
    {
        Console.WriteLine(GetRandomQuestion());
    }
}