using System;
//One thing I used as an enhancement was including a message telling the user 
// that they are returning to the main menu each time they finish an activity. 
// This same message also includes a spinner animation to prepare the user to return to the main menu.
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Mindfulness");
        Console.WriteLine();
        Console.WriteLine("Activity Options: ");
        Console.WriteLine();
        Console.WriteLine("1. Breathing Activity");
        Console.WriteLine("2. Listing Activity");
        Console.WriteLine("3. Reflecting Activity");
        Console.WriteLine("4. Exit");
        Console.Write("Please Select an Activity: ");
        int option = int.Parse(Console.ReadLine());
        while (option != 4)
        {
            if (option == 1)
            {
                Console.WriteLine();
                BreathingActivity activ1 = new BreathingActivity("Breathing", "In this activity, you will clear your mind and relax to the rhythm of breathing in and out slowly.");
                activ1.Run();
                //Console.WriteLine("Please enter the duration of the exercise in seconds: ");
                //act1.ShowCountDown(5);
                //act1.ShowSpinner(5);
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Mindfulness");
                Console.WriteLine();
                Console.WriteLine("Activity Options: ");
                Console.WriteLine();
                Console.WriteLine("1. Breathing Activity");
                Console.WriteLine("2. Listing Activity");
                Console.WriteLine("3. Reflecting Activity");
                Console.WriteLine("4. Exit");
                Console.Write("Please Select an Activity: ");
                option = int.Parse(Console.ReadLine());
            }
            else if (option == 2)
            {
                Console.WriteLine();
                ListingActivity activ2 = new ListingActivity("Listing", "This activity will help you count your blessings by listing the good things in your life in particular aspects.", 5);
                activ2.Run();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Mindfulness");
                Console.WriteLine();
                Console.WriteLine("Activity Options: ");
                Console.WriteLine();
                Console.WriteLine("1. Breathing Activity");
                Console.WriteLine("2. Listing Activity");
                Console.WriteLine("3. Reflecting Activity");
                Console.WriteLine("4. Exit");
                Console.Write("Please Select an Activity: ");
                option = int.Parse(Console.ReadLine());
            }
            else if (option == 3)
            {
                Console.WriteLine();
                ReflectingActivity activ3 = new ReflectingActivity("Reflecting", "In this activity, you will ponder and reflect upon times when you have demonstrated strength, courage and perseverance.");
                activ3.Run();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("Mindfulness");
                Console.WriteLine();
                Console.WriteLine("Activity Options: ");
                Console.WriteLine();
                Console.WriteLine("1. Breathing Activity");
                Console.WriteLine("2. Listing Activity");
                Console.WriteLine("3. Reflecting Activity");
                Console.WriteLine("4. Exit");
                Console.Write("Please Select an Activity: ");
                option = int.Parse(Console.ReadLine());
            }
        }
        Console.WriteLine();
        Console.WriteLine("Please come back soon.");
    }
}