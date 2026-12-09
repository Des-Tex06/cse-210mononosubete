using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine();
        Console.WriteLine("Eternal Quest");
        Console.WriteLine();
        Console.WriteLine("-Main Menu-");
        Console.WriteLine();
        GoalManager pts = new GoalManager(0);
        pts.DisplayScore();
        Console.WriteLine();
        Console.WriteLine("1. Create New Goal");
        Console.WriteLine("2. List Goal(s)");
        Console.WriteLine("3. Save Goal(s)");
        Console.WriteLine("4. Load Goal(s)");
        Console.WriteLine("5. Record Event");
        Console.WriteLine("6. Exit");
        Console.WriteLine("Please select an option: ");
        int option = int.Parse(Console.ReadLine());
        while (option != 6)
        {
            if (option == 1)
            {
                Console.WriteLine();
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. CheckList Goal");
                Console.WriteLine("Select a type of goal from the following options:");
                int goalType = int.Parse(Console.ReadLine());
                if (goalType == 1)
                {   
                    SimpleGoal goalType1 = new SimpleGoal("name", "description", "50");
                }
                else if (goalType == 2)
                {}
                else if (goalType == 3)
                {}
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Eternal Quest");
                Console.WriteLine();
                Console.WriteLine("-Main Menu-");
                Console.WriteLine();
                Console.WriteLine("1. Create New Goal");
                Console.WriteLine("2. List Goal(s)");
                Console.WriteLine("3. Save Goal(s)");
                Console.WriteLine("4. Load Goal(s)");
                Console.WriteLine("5. Record Event");
                Console.WriteLine("6. Exit");
                Console.WriteLine("Please select an option: ");
                option = int.Parse(Console.ReadLine());
            }
            else if (option == 2)
            {}
            else if (option == 3)
            {}
            else if (option == 4)
            {}
            else if (option == 5)
            {}
        }
        Console.WriteLine();
        Console.WriteLine("Come again soon!");

    }
}
    
