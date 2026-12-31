using MathGameNoTutorial.Models;

namespace MathGameNoTutorial;

internal class GameEngine
{
    public static List<Game> Games { get; private set; } = [];
    int score;

    internal void StartGame(Func<DifficultyLevel, bool> question, GameType gameType, DifficultyLevel difficulty, int questionCount = 5)
    {
        TimeOnly startTime = TimeOnly.FromDateTime(DateTime.Now);
        for (int i = 0; i < questionCount; i++)
        {
            if (question.Invoke(difficulty) == true)
            {
                score++;
                Console.WriteLine("Correct!");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Incorrect!");
                Console.ReadLine();
            }

            if (i == questionCount - 1)
            {
                TimeOnly endTime = TimeOnly.FromDateTime(DateTime.Now);
                TimeSpan totalTime = endTime - startTime;

                Console.Clear();
                Console.WriteLine($"Score: {score} / {questionCount} points");
                Console.WriteLine($"Time taken: {totalTime}");
                Console.ReadKey();

                Games.Add(new() { Date = DateTime.Now, Score = score, Type = gameType, Difficulty = difficulty, TimeTaken = totalTime });
            }
        }

        score = 0;
    }
}