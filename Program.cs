using System.Diagnostics;
using System.Timers;

var AdditionQuestionsEasy = new (string Question, int Answer)[]
{
    ("What is 2 + 2?", 4),
    ("What is 5 + 3?", 8),
    ("What is 10 + 15?", 25),
    ("What is 7 + 6?", 13),
    ("What is 12 + 8?", 20)
};
var SubtractionQuestionsEasy = new (string Question, int Answer)[]
{
    ("What is 10 - 4?", 6),
    ("What is 15 - 7?", 8),
    ("What is 20 - 5?", 15),
    ("What is 9 - 3?", 6),
    ("What is 18 - 9?", 9)
};
var MultiplicationQuestionsEasy = new (string Question, int Answer)[]
{
    ("What is 3 * 4?", 12),
    ("What is 5 * 6?", 30),
    ("What is 7 * 8?", 56),
    ("What is 9 * 2?", 18),
    ("What is 10 * 10?", 100)
};
var DivisionQuestionsEasy = new (string Question, int Answer)[]
{
    ("What is 12 / 4?", 3),
    ("What is 20 / 5?", 4),
    ("What is 15 / 3?", 5),
    ("What is 18 / 6?", 3),
    ("What is 100 / 10?", 10)
};
var AdditionQuestionsMedium = new (string Question, int Answer)[]
{
    ("What is 25 + 38?", 63),
    ("What is 47 + 29?", 76),
    ("What is 86 + 57?", 143),
    ("What is 134 + 78?", 212),
    ("What is 256 + 144?", 400)
};
var SubtractionQuestionsMedium = new (string Question, int Answer)[]
{
    ("What is 63 - 28?", 35),
    ("What is 82 - 47?", 35),
    ("What is 150 - 68?", 82),
    ("What is 243 - 129?", 114),
    ("What is 400 - 175?", 225)
};
var MultiplicationQuestionsMedium = new (string Question, int Answer)[]
{
    ("What is 12 * 7?", 84),
    ("What is 15 * 6?", 90),
    ("What is 24 * 8?", 192),
    ("What is 25 * 12?", 300),
    ("What is 32 * 11?", 352)
};
var DivisionQuestionsMedium = new (string Question, int Answer)[]
{
    ("What is 48 / 6?", 8),
    ("What is 56 / 7?", 8),
    ("What is 72 / 8?", 9),
    ("What is 84 / 12?", 7),
    ("What is 90 / 10?", 9)
};
var AdditionQuestionsHard = new (string Question, int Answer)[]
{
    ("What is 1248 + 3679?", 4927),
    ("What is 5736 + 2895?", 8631),
    ("What is 8419 + 7684?", 16103),
    ("What is 12345 + 23456?", 35801),
    ("What is 48765 + 51234?", 99999)
};
var SubtractionQuestionsHard = new (string Question, int Answer)[]
{
    ("What is 4927 - 1248?", 3679),
    ("What is 8631 - 2895?", 5736),
    ("What is 16103 - 7684?", 8419),
    ("What is 35801 - 12345?", 23456),
    ("What is 99999 - 51234?", 48765)
};
var MultiplicationQuestionsHard = new (string Question, int Answer)[]
{
    ("What is 48 * 37?", 1776),
    ("What is 125 * 16?", 2000),
    ("What is 73 * 64?", 4672),
    ("What is 256 * 32?", 8192),
    ("What is 999 * 99?", 98901)
};
var DivisionQuestionsHard = new (string Question, int Answer)[]
{
    ("What is 100 / 4?", 25),
    ("What is 99 / 11?", 9),
    ("What is 96 / 8?", 12),
    ("What is 98 / 14?", 7),
    ("What is 100 / 20?", 5)
};
var RandomQuestionArray = new (string Question, int Answer)[5];
List<string> LoggedGames = new List<string>();
int gameNumber = 0;
bool playerWantsToContinue = true;
int difficultyLevel = 1; // Default difficulty level
Stopwatch stopwatch = new Stopwatch();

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
    (string Question, int Answer)[] questions = (operation, difficultyLevel) switch
    {
        ("Addition", 1) => AdditionQuestionsEasy,
        ("Addition", 2) => AdditionQuestionsMedium,
        ("Addition", 3) => AdditionQuestionsHard,
        ("Subtraction", 1) => SubtractionQuestionsEasy,
        ("Subtraction", 2) => SubtractionQuestionsMedium,
        ("Subtraction", 3) => SubtractionQuestionsHard,
        ("Multiplication", 1) => MultiplicationQuestionsEasy,
        ("Multiplication", 2) => MultiplicationQuestionsMedium,
        ("Multiplication", 3) => MultiplicationQuestionsHard,
        ("Division", 1) => DivisionQuestionsEasy,
        ("Division", 2) => DivisionQuestionsMedium,
        ("Division", 3) => DivisionQuestionsHard,
        _ => AdditionQuestionsEasy
    };

    PlayGame(questions, gameNumber);
}

void RandomGameSetup()
{
    for (int i = 0; i < RandomQuestionArray.Length; i++)
    {
        Random rand = new Random();
        int ChooseOperand = rand.Next(1, 12);
        int ChooseQuestion = rand.Next(0, 4);

        switch (ChooseOperand)
        {
            case 1:
                RandomQuestionArray[i] = AdditionQuestionsEasy[ChooseQuestion];
                break;
            case 2:
                RandomQuestionArray[i] = SubtractionQuestionsEasy[ChooseQuestion];
                break;
            case 3:
                RandomQuestionArray[i] = MultiplicationQuestionsEasy[ChooseQuestion];
                break;
            case 4:
                RandomQuestionArray[i] = DivisionQuestionsEasy[ChooseQuestion];
                break;
            case 5:
                RandomQuestionArray[i] = AdditionQuestionsMedium[ChooseQuestion];
                break;
            case 6:
                RandomQuestionArray[i] = SubtractionQuestionsMedium[ChooseQuestion];
                break;
            case 7:
                RandomQuestionArray[i] = MultiplicationQuestionsMedium[ChooseQuestion];
                break;
            case 8:
                RandomQuestionArray[i] = DivisionQuestionsMedium[ChooseQuestion];
                break;
            case 9:
                RandomQuestionArray[i] = AdditionQuestionsHard[ChooseQuestion];
                break;
            case 10:
                RandomQuestionArray[i] = SubtractionQuestionsHard[ChooseQuestion];
                break;
            case 11:
                RandomQuestionArray[i] = MultiplicationQuestionsHard[ChooseQuestion];
                break;
            case 12:
                RandomQuestionArray[i] = DivisionQuestionsHard[ChooseQuestion];
                break;
        }
    }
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
    switch (choice)
    {
        case "1":
            SetupGame("Addition");
            break;
        case "2":
            SetupGame("Subtraction");
            break;
        case "3":
            SetupGame("Multiplication");
            break;
        case "4":
            SetupGame("Division");
            break;
        case "5":
            Console.WriteLine("Random Game!");
            RandomGameSetup();
            PlayGame(RandomQuestionArray, gameNumber);
            break;
        case "6":
            Console.WriteLine("Viewing logged games.");
            foreach (var logEntry in LoggedGames)
            {
                Console.WriteLine(logEntry);
            }
            break;
        case "7":
            Console.WriteLine("Change Difficulty");
            ChooseDifficultyLevel();
            break;
        case "8":
            Console.WriteLine("Exiting the game.");
            playerWantsToContinue = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please select a valid option.");
            continue;
    }

}
while (playerWantsToContinue);