//My name is Benjamin Lopez Gonzalez and my features for this project was keeping a log of how many times activities were performed.
//Also to make sure no random prompts/questions are selected until they have all been used at least once in that session.
//And Adding Animations for the breathing, I added a bar that fills up while the user inhales and empties out when the user exhales. 

using System;
using System.Collections.Generic;


class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectingActivity reflectingActivity = new ReflectingActivity();
        ListingActivity listingActivity = new ListingActivity();
        
        Dictionary<string, int> activityCounts = new Dictionary<string, int>
        {
            {"Breathing Activity", 0},
            {"Reflecting Activity", 0},
            {"Listing Activity", 0}
        };

        string choice = "";

        while(choice != "5")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1.Start breathing activity");
            Console.WriteLine("2.Start reflecting activity");
            Console.WriteLine("3.Start listing activity");
            Console.WriteLine("4.View session log");
            Console.WriteLine("5.Quit");
            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                breathingActivity.Run();
                activityCounts["Breathing Activity"]++;
                break;
                case "2":
                reflectingActivity.Run();
                activityCounts["Reflecting Activity"]++;
                break;
                case "3":
                listingActivity.Run();
                activityCounts["Listing Activity"]++;
                break;
                case "4":
                Console.Clear();
                Console.WriteLine("Session Mindfulness Log:");
                foreach(var entry in activityCounts)
                    {
                        Console.WriteLine($"{entry.Key}: {entry.Value} time(s)");
                    }
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
                break;
                case "5":
                Console.WriteLine("Thank you for taking time to be mindful today!");
                break;
                default:
                Console.WriteLine("Invalid choice. Please select 1-5.");
                System.Threading.Thread.Sleep(1500);
                break;
            }
        }
    }
        
}