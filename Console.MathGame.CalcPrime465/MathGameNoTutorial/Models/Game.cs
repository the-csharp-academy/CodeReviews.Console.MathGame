namespace MathGameNoTutorial.Models;

internal class Game
{
    public DateTime Date { get; set; }
    public int Score { get; set; }
    public GameType Type { get; set; }
    public DifficultyLevel Difficulty { get; set; }
    public TimeSpan TimeTaken { get; set; }
}

internal enum GameType
{
    Random,
    Addition,
    Subtraction,
    Multiplication,
    Division
}

internal enum DifficultyLevel
{
    Easy,
    Normal,
    Hard
}