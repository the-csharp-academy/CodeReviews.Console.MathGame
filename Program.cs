using System.Diagnostics;

List<string> LoggedGames = new List<string>();
int gameNumber = 0;
bool playerWantsToContinue = true;
int difficultyLevel = 1; // Default difficulty level
Stopwatch stopwatch = new Stopwatch();
Random random = new Random();

int GetRandomOperand(int difficultyLevel)
{
    var (minimum, maximum) = difficultyLevel switch
    {
        1 => (1, 13),
        2 => (10, 100),
        3 => (100, 10_000),
        _ => throw new ArgumentOutOfRangeException(nameof(difficultyLevel))
    };

    return random.Next(minimum, maximum);
}

(string Question, int Answer) CreateQuestion(string operation, int difficultyLevel)
{
    int left = GetRandomOperand(difficultyLevel);
    int right = GetRandomOperand(difficultyLevel);
    int answer;

    switch (operation)
    {
        case "Addition":
            answer = left + right;
            break;
        case "Subtraction":
            if (left < right)
            {
                (left, right) = (right, left);
            }
            answer = left - right;
            break;
        case "Multiplication":
            answer = left * right;
            break;
        case "Division":
            answer = left;
            left *= right;
            break;
        default:
            throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown operation.");
    }

    string symbol = operation switch
    {
        "Addition" => "+",
        "Subtraction" => "-",
        "Multiplication" => "*",
        "Division" => "/",
        _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, "Unknown operation.")
    };

    return ($"What is {left} {symbol} {right}?", answer);
}

void PlayGame((string Question, int Answer)[] questions, int gameNumber)
{
    int points = 0;
    foreach (var (Question, Answer) in questions)
    {
        stopwatch.Start();
        Console.WriteLine(Question);
        var userAnswer = Console.ReadLine();
        if (int.TryParse(userAnswer, out int userAnswerInt))
        {
            if (userAnswerInt == Answer)
            {
                Console.WriteLine("Correct!");
                points++;
            }
            else
            {
                Console.WriteLine($"Incorrect. The correct answer is {Answer}. {points}/5");
            }
            LogQuestion(Question, Answer.ToString(), gameNumber, points);
        }
        else
        {
            Console.WriteLine("Please enter a valid number.");
        }
    }
    stopwatch.Stop();
    Console.WriteLine($"You scored {points} out of {questions.Length} in {stopwatch.ElapsedMilliseconds / 1000}s.");
}

void LogQuestion(string Question, string Answer, int gameNumber, int points)
{
    string logEntry = $"Game {gameNumber}: {Question} Answer: {Answer} Points: {points}/5";
    LoggedGames.Add(logEntry);
}

void ChooseDifficultyLevel()
{
    Console.WriteLine("Select difficulty level:");
    Console.WriteLine("1. Easy");
    Console.WriteLine("2. Medium");
    Console.WriteLine("3. Hard");

    var difficultyChoice = Console.ReadLine();
    if (difficultyChoice == "1")
    {
        difficultyLevel = 1; // Easy
    }
    else if (difficultyChoice == "2")
    {
        difficultyLevel = 2; // Medium
    }
    else if (difficultyChoice == "3")
    {
        difficultyLevel = 3; // Hard
    }
    else
    {
        Console.WriteLine("Invalid choice. Defaulting to Easy.");
        difficultyLevel = 1; // Default to Easy
    }
}

void SetupGame(string operation)
{
    gameNumber++;
    var questions = new (string Question, int Answer)[5];
    for (int i = 0; i < questions.Length; i++)
    {
        questions[i] = CreateQuestion(operation, difficultyLevel);
    }

    PlayGame(questions, gameNumber);
}

(string Question, int Answer)[] CreateRandomGameQuestions()
{
    string[] operations = new string[] { "Addition", "Subtraction", "Multiplication", "Division" };
    var questions = new (string Question, int Answer)[5];

    for (int i = 0; i < questions.Length; i++)
    {
        int randomOperation = random.Next(0, operations.Length);
        string operation = operations[randomOperation];
        int randomDifficulty = random.Next(1, 4);
        questions[i] = CreateQuestion(operation, randomDifficulty);
    }

    return questions;
}

void RandomGameSetup()
{
    gameNumber++;
    var questions = CreateRandomGameQuestions();
    PlayGame(questions, gameNumber);
}

void ViewLoggedGames()
{
    Console.WriteLine("Viewing logged games.");
    foreach (var logEntry in LoggedGames)
    {
        Console.WriteLine(logEntry);
    }
}

void ExitGame()
{
    Console.WriteLine("Exiting the game.");
    playerWantsToContinue = false;
}

void ShowInvalidChoice()
{
    Console.WriteLine("Invalid choice. Please select a valid option.");
}

do
{
    Console.WriteLine("Select a game to play:");
    Console.WriteLine("1. Addition");
    Console.WriteLine("2. Subtraction");
    Console.WriteLine("3. Multiplication");
    Console.WriteLine("4. Division");
    Console.WriteLine("5. Random Game");
    Console.WriteLine("6. View Logged Games");
    Console.WriteLine("7. Change Difficulty");
    Console.WriteLine("8. Exit");

    var choice = Console.ReadLine();
    Action menuAction = choice switch
    {
        "1" => () => SetupGame("Addition"),
        "2" => () => SetupGame("Subtraction"),
        "3" => () => SetupGame("Multiplication"),
        "4" => () => SetupGame("Division"),
        "5" => () =>
        {
            Console.WriteLine("Random Game!");
            RandomGameSetup();
        },
        "6" => ViewLoggedGames,
        "7" => () =>
        {
            Console.WriteLine("Change Difficulty");
            ChooseDifficultyLevel();
        },
        "8" => ExitGame,
        _ => ShowInvalidChoice
    };
    menuAction();
}
while (playerWantsToContinue);