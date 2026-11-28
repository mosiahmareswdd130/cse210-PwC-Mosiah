using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        Reflection reflection = new Reflection();
        ListActivity listing = new ListActivity();

        Dictionary<string, int> activityLog = new Dictionary<string, int>
        {
            { "Breathing Activity", 0 },
            { "Reflection Activity", 0 },
            { "Listing Activity", 0 }
        };

        string choice = "";

        while (choice != "4")
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    breathing.BreatheTime();
                    activityLog["Breathing Activity"]++;
                    break;
                case "2":
                    reflection.ListQuestions();
                    activityLog["Reflection Activity"]++;
                    break;
                case "3":
                    listing.CountItems();
                    activityLog["Listing Activity"]++;
                    break;
                case "4":
                    Console.WriteLine("\nSession Summary:");
                    foreach (var entry in activityLog)
                    {
                        Console.WriteLine($"  - {entry.Key}: completed {entry.Value} time(s)");
                    }
                    Console.WriteLine("\nThank you for using the Mindfulness Program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose 1-4.");
                    System.Threading.Thread.Sleep(1500);
                    break;
            }
        }
    }
}