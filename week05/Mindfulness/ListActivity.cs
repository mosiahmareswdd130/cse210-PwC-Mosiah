using System;


public class ListActivity : Activity
{
    private int _numItems;

    public ListActivity(int duration = 30, int howOften = 5, List<string> prompts = null)
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.",
            duration,
            howOften,
            prompts ?? new List<string>
            {
                "Who are people that you appreciate?",
                "What are personal strengths of yours?",
                "Who are people that you have helped this week?",
                "When have you felt the Holy Ghost this month?",
                "Who are some of your personal heroes?"
            })
    {
        _numItems = 0;
    }

    public void CountItems()
    {
        DisplayStartMessage();
        _numItems = 0;

        Console.WriteLine("\nList as many responses you can to the following prompt:");
        Console.WriteLine($" --- {SelectRandomPrompt()} --- ");
        Console.Write("You may begin in: ");
        DisplayCountdown(_howOften);
        Console.WriteLine();

        DateTime endTime = TrackTime(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                _numItems++;
            }
        }

        Console.WriteLine($"You listed {_numItems} items!");
        DisplayEndMessage();
    }
}