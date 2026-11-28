using System;

public class Activity
{
    private string _name;
    private string _starting_message;
    private string _ending_message;
    protected int _duration;
    protected int _howOften;
    protected List<string> _prompts;
    private List<string> _unusedPrompts;
    private Random _random = new Random();

    public Activity(string name, string description, int duration, int howOften)
    {
        _name = name;
        _starting_message = $"Welcome to the {_name}.\n\n{description}";
        _ending_message = "Well done!!";
        _duration = duration;
        _howOften = howOften;
        _prompts = new List<string>();
        _unusedPrompts = new List<string>();
    }

    public Activity(string name, string description, int duration, int howOften, List<string> prompts)
        : this(name, description, duration, howOften)
    {
        _prompts = prompts;
        _unusedPrompts = new List<string>(prompts);
    }

    public void DisplayStartMessage()
    {
        Console.Clear();
        Console.WriteLine(_starting_message);
        Console.Write("\nHow long, in seconds, would you like for your session? ");
        if (int.TryParse(Console.ReadLine(), out int userDuration) && userDuration > 0)
        {
            _duration = userDuration;
        }

        Console.Clear();
        Console.WriteLine("Get ready...");
        Wait(4);
    }

    public void DisplayEndMessage()
    {
        Console.WriteLine($"\n{_ending_message}");
        Wait(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name}.");
        Wait(4);
    }

    public void DisplayCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public void Wait(int numberOfSeconds)
    {
        List<string> spinner = new List<string> { "|", "/", "-", "\\" };
        DateTime endTime = TrackTime(numberOfSeconds);
        int i = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(spinner[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i = (i + 1) % spinner.Count;
        }
    }

    protected DateTime TrackTime(int seconds)
    {
        return DateTime.Now.AddSeconds(seconds);
    }

    protected string SelectRandomPrompt()
    {
        if (_prompts == null || _prompts.Count == 0)
            return "";

        if (_unusedPrompts.Count == 0)
        {
            _unusedPrompts = new List<string>(_prompts);
        }

        int index = _random.Next(_unusedPrompts.Count);
        string chosen = _unusedPrompts[index];
        _unusedPrompts.RemoveAt(index);
        return chosen;
    }
}