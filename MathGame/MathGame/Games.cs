using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame;

internal class Games
{
    public History history { get; set; } = new History();
    public void AdditionGame()
    {
        Random random = new();
        int score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine("Addition Game:");

            int num1 = random.Next(1, 10);
            int num2 = random.Next(1, 10);

            Console.WriteLine($"{num1} + {num2} = ");

            if (!int.TryParse(Console.ReadLine(), out int answer))
            {
                Console.WriteLine("Incorrect Answer. That was not a valid integer.");
            }
            else
            {
                if (answer == num1 + num2)
                {
                    Console.WriteLine("Correct Answer.!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect Answer.");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        GameOver(score);
        AddToHistory("Addition", score);
    }

    public void SubtractionGame()
    {

        Random random = new();
        int score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine("Subtraction Game:");

            int num1 = random.Next(1, 10);
            int num2 = random.Next(1, 10);

            Console.WriteLine($"{num1} - {num2} = ");

            if (!int.TryParse(Console.ReadLine(), out int answer))
            {
                Console.WriteLine("Incorrect Answer. That was not a valid integer.");
            }
            else
            {
                if (answer == num1 - num2)
                {
                    Console.WriteLine("Correct Answer.!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect Answer.");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        GameOver(score);
        AddToHistory("Subtraction", score);
    }

    public void MultiplicationGame()
    {
        Random random = new();
        int score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine("Multiplication Game:");

            int num1 = random.Next(1, 10);
            int num2 = random.Next(1, 10);

            Console.WriteLine($"{num1} * {num2} = ");

            if (!int.TryParse(Console.ReadLine(), out int answer))
            {
                Console.WriteLine("Incorrect Answer. That was not a valid integer.");
            }
            else
            {
                if (answer == num1 * num2)
                {
                    Console.WriteLine("Correct Answer.!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect Answer.");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        GameOver(score);
        AddToHistory("Multiplication", score);
    }

    // Division game is not done yet, need to check if int division is not in decimal
    public void DivisionGame()
    {
        Random random = new();
        int score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine("Division Game:");

            int[] divisionNumbers = DivisionNumbers();
            int num1 = divisionNumbers[0];
            int num2 = divisionNumbers[1];

            Console.WriteLine($"{num1} / {num2} = ");

            if (!int.TryParse(Console.ReadLine(), out int answer))
            {
                Console.WriteLine("Incorrect Answer. That was not a valid integer.");
            }
            else
            {
                if (answer == num1 / num2)
                {
                    Console.WriteLine("Correct Answer.!");
                    score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect Answer.");
                }
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        GameOver(score);
        AddToHistory("Division", score);
    }

    private int[] DivisionNumbers()
    {
        Random random = new();
        int num1 = random.Next(1, 100);
        int num2 = random.Next(1, 100);

        while (num1 % num2 != 0)
        {
            num1 = random.Next(1, 100);
            num2 = random.Next(1, 100);
        }

        return new int[] { num1, num2 };
    }

    private void GameOver(int score)
    {
        Console.Clear();
        Console.WriteLine($"Game Over! Your score is: {score}/5\n");
        Console.WriteLine("Press any key to return to the main menu...");
        Console.ReadKey();
    }

    private void AddToHistory(string gameType, int score)
    {
        string record = $"{DateTime.Now}: {gameType} - Score: {score}/5";
        history.Records.Add(record);
    }
}
