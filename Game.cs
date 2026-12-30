using System;
using System.Diagnostics;
using FindTheAnswer.enums;

namespace FindTheAnswer.Interfaces;

public class Game
{
    private readonly IOutputUI _outputUi;
    private readonly IInputUI _inputUi;
    IMatches match = new Match();

    public Game(IOutputUI output, IInputUI input)
    {
        _outputUi = output;
        _inputUi = input;
    }

    private EnumOperation GetOperation(string input)
    {
        return input.Trim() switch
        {
            "+" => EnumOperation.Addition,
            "-" => EnumOperation.Subtraction,
            "*" => EnumOperation.Multiplication,
            "/" => EnumOperation.Division,
            _ => throw new ArgumentException("Invalid operation!")
        };
    }

    private static EnumOperation GetRandomOperation()
    {
        EnumOperation[] operations = Enum.GetValues<EnumOperation>();

        return operations[Random.Shared.Next(operations.Length)];
    }

    private EnumLevel GetLevel(string input)
    {
        return input.Trim().ToLowerInvariant() switch
        {
            "e" => EnumLevel.Easy,
            "m" => EnumLevel.Medium,
            "h" => EnumLevel.hard,
            _ => throw new ArgumentException("Invalid level!")
        };
    }

    private static int GetAnswer(string input)
    {
        if (!int.TryParse(input.Trim(), out int answer))
        {
            throw new ArgumentException("Invalid answer. Please enter a number!");
        }

        return answer;
    }

    public void Start()
    {
        _outputUi.Welcome();

        int totalMatches = 0;
        int totalPoints = 0;
        bool playAgain;

        do
        {
            _outputUi.SeeList();
            string? input = _inputUi.GetAnswer()?.Trim().ToUpperInvariant();
            if (input == "L")
            {
                match.ShowList();
            }

            int counterPoints = 0;

            _outputUi.Level();
            EnumLevel selectedLevel = ReadUntilValid(GetLevel);

            _outputUi.ShowMessage("\nRandom operations? (Y/N)");
            bool isRandom = ReadUntilValid(GetYesNo);

            EnumOperation? selectedOperation = null;

            if (!isRandom)
            {
                _outputUi.ShowMessage("\nSelect an operation (+, -, *, /):");
                selectedOperation = ReadUntilValid(GetOperation);
            }

            _outputUi.ShowMessage("");
            Stopwatch stopwatch = Stopwatch.StartNew();

            for (int i = 0; i < 5; i++)
            {
                EnumOperation operation = selectedOperation ?? GetRandomOperation();
                var question = Question.GenerateQuestion(operation, selectedLevel);

                _outputUi.ShowMessage(question.ToString());
                int answer = ReadUntilValid(GetAnswer);

                if (question.IsCorrect(answer))
                {
                    _outputUi.ShowMessage("Correct!");
                    counterPoints++;
                }
                else
                {
                    _outputUi.ShowMessage($"Wrong! The correct answer is {question.Result}.");
                }
            }

            stopwatch.Stop();
            match.Save(counterPoints);

            totalMatches++;
            totalPoints += counterPoints;

            _outputUi.ShowMessage($"\nRound finished! Score: {counterPoints}/5");
            _outputUi.ShowMessage($"Your time: {stopwatch.Elapsed.TotalSeconds:F2}s");

            _outputUi.ShowMessage("\nDo you want to play again? (Y/N)");
            playAgain = ReadUntilValid(GetYesNo);

        } while (playAgain);

        _outputUi.ShowMessage($"\nTotal matches: {totalMatches} | Total points: {totalPoints}");
        match.ShowList();
    }

    private static bool GetYesNo(string input)
    {
        return input.Trim().ToUpperInvariant() switch
        {
            "Y" => true,
            "N" => false,
            _ => throw new ArgumentException("Invalid answer!")
        };
    }

    private T ReadUntilValid<T>(Func<string, T> parse)
    {
        while (true)
        {
            try
            {
                return parse(_inputUi.GetAnswer());
            }
            catch (ArgumentException ex)
            {
                _outputUi.ShowMessage($"{ex.Message} Try again:");
            }
        }
    }
}