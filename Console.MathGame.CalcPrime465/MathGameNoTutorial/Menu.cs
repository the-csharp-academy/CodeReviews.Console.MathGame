using MathGameNoTutorial.Models;

namespace MathGameNoTutorial;

internal class Menu
{
    GameEngine engine = new();
    GameQuestions gameQuestions = new();

    internal void StartMenu()
    {
        bool isGameActive = true;
        do
        {
            Console.Clear();
            Console.WriteLine(@"Welcome to Math Game! Select one of the following options:
S - Start Game
V - View Previous Games
Q - Quit");

            var input = Console.ReadLine();
            switch (input?.Trim().ToLower())
            {
                case "s":
                    ViewGameOptions();
                    break;
                case "v":
                    PrintPreviousGames();
                    break;
                case "q":
                    isGameActive = false;
                    break;
                default:
                    break;
            }
        } while (isGameActive);
    }

    private void PrintPreviousGames()
    {
        Console.Clear();
        Console.WriteLine("Previous games:");
        foreach (var game in GameEngine.Games)
        {
            Console.WriteLine($"{game.Difficulty} {game.Type} game on {game.Date}: {game.Score} points");
            Console.WriteLine($"Time taken: {game.TimeTaken}\n");
        }
        Console.ReadLine();
    }

    private void ViewGameOptions()
    {
        GameType gameType = GameType.Addition;
        DifficultyLevel difficulty = DifficultyLevel.Easy;
        Func<DifficultyLevel, bool> question = gameQuestions.AdditionQuestion;

        bool isValidInput = true;
        do
        {
            Console.Clear();
            Console.WriteLine(@"Select game type:
A - Addition
S - Subtraction
M - Multiplication
D - Division
R - Random");

            var input = Console.ReadLine()?.Trim().ToLower();

            switch (input)
            {
                case "a":
                    gameType = GameType.Addition;
                    question = gameQuestions.AdditionQuestion;
                    isValidInput = true;
                    break;
                case "s":
                    gameType = GameType.Subtraction;
                    question = gameQuestions.SubtractionQuestion;
                    isValidInput = true;
                    break;
                case "m":
                    gameType = GameType.Multiplication;
                    question = gameQuestions.MultiplicationQuestion;
                    isValidInput = true;
                    break;
                case "d":
                    gameType = GameType.Division;
                    question = gameQuestions.DivisionQuestion;
                    isValidInput = true;
                    break;
                case "r":
                    gameType = GameType.Random;
                    question = gameQuestions.RandomQuestion;
                    isValidInput = true;
                    break;
                default:
                    isValidInput = false;
                    Console.WriteLine("Invalid Input");
                    Console.ReadKey();
                    break;
            }
        } while (!isValidInput);
        do
        {
            Console.Clear();
            Console.WriteLine(@"Select the difficulty:
1 - Easy
2 - Normal
3 - Hard");

            var input = Console.ReadLine()?.Trim();

            switch (input)
            {
                case "1":
                    difficulty = DifficultyLevel.Easy;
                    isValidInput = true;
                    break;
                case "2":
                    difficulty = DifficultyLevel.Normal;
                    isValidInput = true;
                    break;
                case "3":
                    difficulty = DifficultyLevel.Hard;
                    isValidInput = true;
                    break;
                default:
                    isValidInput = false;
                    Console.WriteLine("Invalid Input");
                    Console.ReadKey();
                    break;
            }
        } while (!isValidInput);

        engine.StartGame(question, gameType, difficulty);
    }
}