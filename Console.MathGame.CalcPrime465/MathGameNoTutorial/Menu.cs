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
                    Environment.Exit(0);
                    break;
                default:
                    isGameActive = false;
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
        Console.Clear();
        Console.WriteLine(@"Select game type:
A - Addition
S - Subtraction
M - Multiplication
D - Division
R - Random");

        var input = Console.ReadLine();
        Console.Clear();
        Console.WriteLine(@"Select the difficulty:
1 - Easy
2 - Normal
3 - Hard");
        var difficultyInput = Console.ReadLine();
        var difficulty = (difficultyInput?.Trim().ToLower()) switch
        {
            "1" => DifficultyLevel.Easy,
            "2" => DifficultyLevel.Normal,
            "3" => DifficultyLevel.Hard,
            _ => DifficultyLevel.Normal,
        };

        switch (input?.Trim().ToLower())
        {
            case "a":
                engine.StartGame(gameQuestions.AdditionQuestion, GameType.Addition, difficulty);
                break;
            case "s":
                engine.StartGame(gameQuestions.SubtractionQuestion, GameType.Subtraction, difficulty);
                break;
            case "m":
                engine.StartGame(gameQuestions.MultiplicationQuestion, GameType.Multiplication, difficulty);
                break;
            case "d":
                engine.StartGame(gameQuestions.DivisionQuestion, GameType.Division, difficulty);
                break;
            case "r":
                engine.StartGame(gameQuestions.RandomQuestion, GameType.Random, difficulty, 10);
                break;
            default:
                break;
        }
    }
}