using System;

public class BreathingActivity : Activity
{
    public BreathingActivity(int duration = 30, int howOften = 5)
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.",
            duration,
            howOften)
    {
    }

    public void BreatheTime()
    {
        DisplayStartMessage();

        DateTime endTime = TrackTime(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("\nBreathe in...");
            DisplayCountdown(_howOften);

            if (DateTime.Now >= endTime) break;

            Console.Write("\nBreathe out...");
            DisplayCountdown(_howOften);
            Console.WriteLine();
        }

        DisplayEndMessage();
    }
}