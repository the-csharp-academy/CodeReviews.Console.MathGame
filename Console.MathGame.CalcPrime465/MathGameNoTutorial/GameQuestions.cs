using MathGameNoTutorial.Models;

namespace MathGameNoTutorial;

internal class GameQuestions
{
    readonly Random random = new();

    internal bool RandomQuestion(DifficultyLevel difficulty)
    {
        int question = random.Next(0, 4);
        return difficulty switch
        {
            DifficultyLevel.Easy => question switch
            {
                0 => AdditionQuestion(difficulty),
                1 => SubtractionQuestion(difficulty),
                2 => MultiplicationQuestion(difficulty),
                3 => DivisionQuestion(difficulty),
                _ => false,
            },
            DifficultyLevel.Normal => question switch
            {
                0 => AdditionQuestion(difficulty),
                1 => SubtractionQuestion(difficulty),
                2 => MultiplicationQuestion(difficulty),
                3 => DivisionQuestion(difficulty),
                _ => false,
            },
            DifficultyLevel.Hard => question switch
            {
                0 => AdditionQuestion(difficulty),
                1 => SubtractionQuestion(difficulty),
                2 => MultiplicationQuestion(difficulty),
                3 => DivisionQuestion(difficulty),
                _ => false,
            },
            _ => false,
        };
    }
    internal bool AdditionQuestion(DifficultyLevel difficulty)
    {
        Console.Clear();
        (int num1, int num2) = GetRandomNumbers(difficulty, GameType.Addition);

        Console.WriteLine($"{num1} + {num2}");

        var input = Helpers.ValidateIntInput();

        return input == num1 + num2;
    }

    internal bool SubtractionQuestion(DifficultyLevel difficulty)
    {
        Console.Clear();

        (int num1, int num2) = GetRandomNumbers(difficulty, GameType.Subtraction);

        Console.WriteLine($"{num1} - {num2}");

        var input = Helpers.ValidateIntInput();

        return input == num1 - num2;
    }

    internal bool MultiplicationQuestion(DifficultyLevel difficulty)
    {
        Console.Clear();

        (int num1, int num2) = GetRandomNumbers(difficulty, GameType.Multiplication);

        Console.WriteLine($"{num1} * {num2}");

        var input = Helpers.ValidateIntInput();

        return input == num1 * num2;
    }

    internal bool DivisionQuestion(DifficultyLevel difficulty)
    {
        Console.Clear();

        int num1;
        int num2;
        do
        {
            (num1, num2) = GetRandomNumbers(difficulty, GameType.Division);
        } 
        while (num1 % num2 != 0);

        Console.WriteLine($"{num1} / {num2}");

        var input = Helpers.ValidateIntInput();

        return input == num1 / num2;
    }

    internal (int, int) GetRandomNumbers(DifficultyLevel difficulty, GameType type)
    {
        return type switch
        {
            GameType.Addition => difficulty switch
            {
                DifficultyLevel.Easy => (random.Next(1, 11), random.Next(1, 11)),
                DifficultyLevel.Normal => (random.Next(1, 51), random.Next(1, 51)),
                DifficultyLevel.Hard => (random.Next(1, 101), random.Next(1, 101)),
                _ => (0, 0)
            },
            GameType.Subtraction => difficulty switch
            {
                DifficultyLevel.Easy => (random.Next(1, 11), random.Next(1, 11)),
                DifficultyLevel.Normal => (random.Next(1, 51), random.Next(1, 51)),
                DifficultyLevel.Hard => (random.Next(1, 101), random.Next(1, 101)),
                _ => (0, 0)
            },
            GameType.Multiplication => difficulty switch
            {
                DifficultyLevel.Easy => (random.Next(1, 6), random.Next(1, 6)),
                DifficultyLevel.Normal => (random.Next(1, 51), random.Next(1, 11)),
                DifficultyLevel.Hard => (random.Next(1, 101), random.Next(1, 21)),
                _ => (0, 0)
            },
            GameType.Division => difficulty switch
            {
                DifficultyLevel.Easy => (random.Next(1, 6), random.Next(1, 6)),
                DifficultyLevel.Normal => (random.Next(1, 51), random.Next(1, 11)),
                DifficultyLevel.Hard => (random.Next(1, 101), random.Next(1, 21)),
                _ => (0, 0)
            },
            _ => throw new Exception("How did this happen?")
        };
    }
}


