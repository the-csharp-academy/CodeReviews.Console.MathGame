using System;
using FindTheAnswer.Interfaces;

namespace FindTheAnswer;

public class OutputUI : IOutputUI
{
    public void Welcome()
    {
        Console.WriteLine("Welcome to the MathGame, pick on operator to play");
    }

    public void DisplayPrompt(string prompt)
    {
        Console.WriteLine(prompt);
    }

    public void Level()
    {
        Console.WriteLine("Select the level:");
        Console.WriteLine("digit e for easy");
        Console.WriteLine("digit m for medium");
        Console.WriteLine("digit h for hard");
    }
    public void ShowMessage(string message) => Console.WriteLine(message);

    public void SeeList()
    {
        Console.WriteLine("digit 'L' to see the list of privious matches or press ENTER to skip");
    }
}

public class InputUI : IInputUI
{
    public string GetAnswer()
    {
        return Console.ReadLine() ?? string.Empty;
    }
}

