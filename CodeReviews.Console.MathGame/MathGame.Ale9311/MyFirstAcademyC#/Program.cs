using System.Diagnostics;

var data = DateTime.UtcNow;
string name = GetName();
List <string> ResultsGames = new List<string>();
Stopwatch stopwatch = new Stopwatch();
var random = new Random();
int level = 1;
int points = 0;
int[] numbers = new int[2];

Menu(name);

void Menu(string name)
{
    while (true)
    {
        Console.WriteLine($"Hello {name}. It's {data}. This is your math's game. That's you're working on improving yourself.");
        Console.WriteLine("-------------------------------------");
        Console.WriteLine(@$"What game would you like to play today? Choose from the options below:
       A - Addition
       S - Subtraction
       M - Multiplication
       D - Division
       R - Options random
       G - Show Results
       Q - Quit the game");
        Console.WriteLine("-------------------------------------");
        var gameSelected = Console.ReadLine()?.Trim().ToLower();

        if (!string.IsNullOrWhiteSpace(gameSelected))
        {
            if (gameSelected == "a"
                || gameSelected == "s"
                || gameSelected == "m"
                || gameSelected == "d")
            {
                LevelDifficulty();
            }

            switch (gameSelected)
            {
                case "a":
                    Games("a", level);
                    break;
                case "s":
                    Games("s", level);
                    break;
                case "m":
                    Games("m", level);
                    break;
                case "d":
                    Games("d", level);
                    break;
                case "r":
                    var random = new Random();
                    int randomGame = random.Next(1, 5);
                    switch (randomGame)
                    {
                        case 1:
                            Games("a", level);
                            break;
                        case 2:
                            Games("s", level);
                            break;
                        case 3:
                            Games("m", level);
                            break;
                        case 4:
                            Games("d", level);
                            break;
                    }
                    break;
                case "g":
                    ShowResults();
                    break;
                case "q":
                    Console.WriteLine("Quit the game selected");
                    return;
                    
                    
                default:
                    Console.WriteLine("Invalid selection. Please choose a valid option.");
                    Console.WriteLine("Press Enter to return to the main menu.");
                    Console.ReadLine();
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid selection. Please choose a valid option.");
            Console.WriteLine("Press Enter to return to the main menu.");
            Console.ReadLine();
        }
    }
}
void Games(string option, int levelDifficulty)
{   
    string optionGame = "";

    switch (option)
    {
        case "a":
            optionGame = "Addition Game";
            Console.WriteLine("Welcome to the Addition Game!");
            stopwatch.Start();
            Operations(levelDifficulty, "+", (a, b) => a + b);
            break;
        case "s":
            optionGame = "Subtraction Game";
            Console.WriteLine("Welcome to the Subtraction Game!");
            stopwatch.Start();
            Operations(levelDifficulty, "-", (a, b) => a - b);
            break;
        case "m":
            optionGame = "Multiplication Game";
            Console.WriteLine("Welcome to the Multiplication Game!");
            stopwatch.Start();
            Operations(levelDifficulty, "*", (a, b) => a * b);
            break;
        case "d":
            optionGame = "Division Game";
            Console.WriteLine("Welcome to the Division Game!");
            stopwatch.Start();
            Operations(levelDifficulty, "/", (a, b) => a / b);
            break;
        default:
            Console.WriteLine("Invalid selection. Please choose a valid option.");
            break;
    }

    stopwatch.Stop();
    string elapsedTime = stopwatch.Elapsed.ToString(@"mm\:ss");

    ResultsGames.Add($"{optionGame}: {points} points and {elapsedTime} elapsed time");
    points = 0;
    stopwatch.Reset();
    Console.WriteLine($"******************Game over! Your final score is: {points} points and {elapsedTime} elapsed time.**********************");
    Console.WriteLine("Press Enter to return to the main menu.");
}
int LevelDifficulty()
{
    while (true)
    {
        Console.WriteLine("Please select a difficulty level: Easy, Medium, or Hard.");
        Console.WriteLine(@$"Levels:
      E - Easy - Suitable for beginners
      M - Medium - A bit challenging
      H - Hard - For experts");
        var difficulty = Console.ReadLine()?.Trim().ToLower();

        if (!string.IsNullOrWhiteSpace(difficulty))
        {
            switch (difficulty)
            {
                case "e":
                    Console.WriteLine("Easy level selected.");
                    return level = 1;
                case "m":
                    Console.WriteLine("Medium level selected.");
                    return level = 2;
                case "h":
                    Console.WriteLine("Hard level selected.");
                    return level = 3;
                default:
                    Console.WriteLine("Invalid selection. Please choose a valid difficulty level.");
                    break;
            }
        }

    }
}
void Random(int levelDifficulty) 
{
    switch (levelDifficulty)
    {
        case 1:
            numbers[0] = random.Next(1, 35);
            numbers[1] = random.Next(1, 35);
            break;
        case 2:
            numbers[0] = random.Next(36, 70);
            numbers[1] = random.Next(36, 70);
            break;
        case 3:
            numbers[0] = random.Next(71, 100);
            numbers[1] = random.Next(71, 100);
            break;
    }
}
void RandomDivision(int levelDifficulty)
{
    switch (levelDifficulty)
    {
        case 1:
            numbers[0] = random.Next(1, 35);
            numbers[1] = random.Next(1, 35);
            break;
        case 2:
            numbers[0] = random.Next(1, 70);
            numbers[1] = random.Next(5, 30);
            break;
        case 3:
            numbers[0] = random.Next(30, 100);
            numbers[1] = random.Next(11, 50);
            break;
    }
}
string GetName()
{
    Console.WriteLine("Please enter your name:");
    var name = Console.ReadLine();
    if(!string.IsNullOrWhiteSpace(name))
        return name;
    else
    {
        Console.WriteLine("Name cannot be empty. Please enter a valid name.");
        return GetName();
    }   
}  
void ShowResults()
{
    Console.WriteLine("Here are your results from the games you played:");
    if (ResultsGames.Count == 0)
        Console.WriteLine("You haven't played any games yet.");
    else
    {
        foreach (var result in ResultsGames)
        {
            Console.WriteLine(result);
        }
    }
    Console.WriteLine("Press Enter to return to the main menu.");
    Console.ReadLine();
}
void Operations(int levelDifficulty, string operation, Func<int,int,int> calculate)
{
    for (int i = 0; i < 5; i++)
    {
        if(operation == "/") 
        {
            RandomDivision(levelDifficulty);
            while (numbers[0] % numbers[1] != 0)
                RandomDivision(levelDifficulty);
        }  
        else
            Random(levelDifficulty);

        int correctAnswer = calculate(numbers[0], numbers[1]);

        Console.WriteLine($"What is {numbers[0]} {operation} {numbers[1]}?");
        bool isValidInput = false;

        while (!isValidInput)
        {
            if (int.TryParse(Console.ReadLine(), out int result))
            {
                isValidInput = true;
                if (result == correctAnswer)
                {
                    points++;
                    Console.WriteLine("Correct!");
                }
                else
                {
                    points = Math.Max(0, points - 1);
                    Console.WriteLine($"Incorrect. The correct answer is {correctAnswer}.");
                }
            }
            else
                Console.WriteLine("Invalid input. Please enter a valid number.");
        }
        Console.WriteLine($"Your current score is: {points}");
    }
}
