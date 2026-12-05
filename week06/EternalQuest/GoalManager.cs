using System;
using System.Collections.Generic;

namespace EternalQuest;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;
    private int _dailyGoalIndex = -1;
    private Random _random = new Random();

    public void Start()
    {
        SetDailyGoal();
        bool quit = false;
        while (!quit)
        {
            Console.WriteLine($"\nYou have {_score} points.");
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. View Personal Profile");
            Console.WriteLine(" 7. Quit");
            Console.Write("Select a choice from the menu: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": CreateGoal(); SetDailyGoal(); break;
                case "2": ListGoalDetails(); break;
                case "5": RecordEvent(); break;
                case "6": ViewProfile(); break;
                case "7": quit = true; break;
                default: Console.WriteLine("Invalid option."); break;
            }
        }
    }

    private void SetDailyGoal()
    {
        if (_goals.Count > 0)
        {
            _dailyGoalIndex = _random.Next(_goals.Count);
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine(" 1. Simple Goal");
        Console.WriteLine(" 2. Eternal Goal");
        Console.WriteLine(" 3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();
        
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string desc = Console.ReadLine();
        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1") _goals.Add(new SimpleGoal(name, desc, points));
        else if (type == "2") _goals.Add(new EternalGoal(name, desc, points));
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, desc, points, target, bonus));
        }
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            string dailyMark = (i == _dailyGoalIndex) ? " [★ Daily Special - 2x Multiplier! ★]" : "";
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}{dailyMark}");
        }
    }

    private void RecordEvent()
    {
        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;
        
        if (index >= 0 && index < _goals.Count)
        {
            int pointsEarned = _goals[index].RecordEvent();
            if (index == _dailyGoalIndex)
            {
                pointsEarned *= 2;
                Console.WriteLine("Congratulations! You completed the Daily Special. Multiplier applied!");
            }
            _score += pointsEarned;
        }
        else
        {
            Console.WriteLine("Invalid goal selection.");
        }
    }

    private void ListGoalNames()
    {
        Console.WriteLine("\nThe goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString().Split(' ')[1]}"); 
        }
    }

    private void ViewProfile()
    {
        Console.WriteLine("\n--- Personal Profile ---");
        Console.WriteLine($"Total Score: {_score}");
        Console.WriteLine($"Goals Completed: {_goals.FindAll(g => g.IsComplete()).Count} / {_goals.Count}");
    }
}