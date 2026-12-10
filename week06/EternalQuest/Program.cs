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
        Console.Write("Please select an option: ");
        int option = int.Parse(Console.ReadLine());
        while (option != 6)
        {
            if (option == 1)
            {
                Console.WriteLine();
                Console.WriteLine("1. Simple Goal");
                Console.WriteLine("2. Eternal Goal");
                Console.WriteLine("3. CheckList Goal");
                Console.Write("Select the type of goal you would like to make: ");
                int goalType = int.Parse(Console.ReadLine());
                Console.WriteLine();
                if (goalType == 1)
                {   
                    SimpleGoal goalType1 = new SimpleGoal("","","");
                    Console.Write("What is the name of the goal? ");
                    goalType1._shortName = Console.ReadLine();
                    Console.Write("Could you give a brief description of this goal? ");
                    goalType1._description = Console.ReadLine();
                    Console.Write("How many points would like to make this goal worth? ");
                    goalType1._points = Console.ReadLine();
                    GoalManager sg = new GoalManager(0);
                    sg._goals.Add(goalType1);
                }
                else if (goalType == 2)
                {
                    EternalGoal goalType2 = new EternalGoal("","","");
                    Console.Write("What is the name of the goal? ");
                    goalType2._shortName = Console.ReadLine();
                    Console.Write("Could you give a brief description of this goal? ");
                    goalType2._description = Console.ReadLine();
                    Console.Write("How many points would like to make this goal worth? ");
                    goalType2._points = Console.ReadLine();
                    GoalManager eg = new GoalManager(0);
                    eg._goals.Add(goalType2);
                }
                else if (goalType == 3)
                {
                    CheckListGoal goalType3 = new CheckListGoal("","","",0,0);
                    Console.Write("What is the name of the goal? ");
                    goalType3._shortName = Console.ReadLine();
                    Console.Write("Could you give a brief description of this goal? ");
                    goalType3._description = Console.ReadLine();
                    Console.Write("How many points would like to make this goal worth? ");
                    goalType3._points = Console.ReadLine();
                    Console.Write("How many times will this goal be accomplished for bonus points? ");
                    goalType3._target = int.Parse(Console.ReadLine());
                    Console.Write("What is the amount of bonus awarded when the goal is accomplished? ");
                    goalType3._bonus = int.Parse(Console.ReadLine());
                    GoalManager chklg = new GoalManager(0);
                    chklg._goals.Add(goalType3);
                }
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
                Console.Write("Please select an option: ");
                option = int.Parse(Console.ReadLine());
            }
            else if (option == 2)
            {
                GoalManager listgoal = new GoalManager(0);
            }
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
    
