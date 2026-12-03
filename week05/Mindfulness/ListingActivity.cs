using System.Diagnostics;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts = new List<string>();

    public ListingActivity(string name, string description, int count) : base(name, description)
    {
        _count = count;
    }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine();
        GetRandomPrompt();
        ShowSpinner(15);
        ShowCountDown(4);
        GetListFromUser();
        List<string> _userList = new List<string>();
        string _userEntry = Console.ReadLine();
        _userList.Add(_userEntry);
        Console.WriteLine();
        Console.WriteLine($"You have entered {_userList.Count()} items, {_userList.Count()} blessings.");
        DisplayEndingMessage();
        Console.WriteLine();
        Console.Write("Returning to main menu...");
        ShowSpinner(10);
    }

    public void GetRandomPrompt()
    {
        _prompts.Add("Which people have made your day?");
        _prompts.Add("What are your two most recent accomplishments?");
        _prompts.Add("Which blessings from the Lord have you been seeing in your life in the past year? ");
        _prompts.Add("What are the hobbies you enjoy doing?");
        _prompts.Add("What are your favorite types of food?");
        _prompts.Add("Which positive things can you say about yourself?");
        _prompts.Add("What are your favorite books of scripture?");

        Random random = new ();
        int index = random.Next(0, _prompts.Count);
        Console.WriteLine(_prompts[index]);
    }

    public List<string> GetListFromUser()
    {
        List<string> _userList = new List<string>();
        return _userList;
    }
}