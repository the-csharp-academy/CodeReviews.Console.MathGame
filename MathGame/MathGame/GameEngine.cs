using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame;

internal class GameEngine
{
    Games games = new Games();
    public void run()
    {
        while (true)
        {
            Console.Clear();
            WelcomeMessage();
            string choice = Console.ReadLine()?.ToUpper();
            switch (choice)
            {
                case "H":
                    games.history.ShowHistory();
                    break;
                case "A":
                    games.AdditionGame();
                    break;
                case "S":
                    games.SubtractionGame();
                    break;
                case "M":
                    games.MultiplicationGame();
                    break;
                case "D":
                    games.DivisionGame();
                    break;
                case "Q":
                    Console.WriteLine("\nThank you for playing!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }

    private void WelcomeMessage()
    {
        Console.WriteLine(@"Choose your game:
Show History,       Enter H
For Addition,       Enter A
For Subtraction,    Enter S
For Multiplication, Enter M
For Division,       Enter D
To Quit,            Enter Q
---------------------------");
    }
}

