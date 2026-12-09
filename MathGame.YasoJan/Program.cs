/*
Author: Yasin Zahir
Program: Math Game
Date: 11/24/2026
*/

using System;
using System.Collections.Generic;
using System.Security.Cryptography;

class MathGame
{
  public static int totalScore = 0;
   public static List<string> gamesUserWon = new List<string>();
  public static List<string> questionsAsked = new List<string>();
  public static void Main(string[] args)
  {
    const string BANNER = "----------------  MATH GAME  ----------------";

    Console.WriteLine(BANNER);
    PlayGame();
    Console.WriteLine(BANNER);

  }

  private static void DisplayMenu()
  {
    Console.WriteLine("---------  MENU  ---------");
    Console.WriteLine("1. ADD");
    Console.WriteLine("2. SUBTRACT");  
    Console.WriteLine("3. MULTIPLY");
    Console.WriteLine("4. DIVIDE");
    Console.WriteLine("---------  MENU  ---------");
  }


  private static int GetOperationChoice()
  {
    int choice = 0;
    bool isValidChoice = false;
    do
    {
      Console.Write("ENTER SELECTION: ");
      choice = Convert.ToInt32(Console.ReadLine());
      isValidChoice = (choice == 1) || (choice == 2) || (choice == 3) || (choice == 4);
      if(!isValidChoice)
        Console.WriteLine("ERROR! ENTER A VALID SELECTION!");
    }while (!isValidChoice);

    return choice;
  }
  private static string GenerateQuestion(int operationChoice)
  {
    var rand = new Random();

    // Generate two numbers between 0 - 100
  
      int num1 = rand.Next(0, 101);
      int num2 = rand.Next(0, 101);

    //int operationChoice = rand.Next(1, 5);
    char operation;
    bool canDivide = CanDivide(num1, num2);
    int result = int.MinValue;

    if(operationChoice == 4)
    {
      do
      {
        num1 = rand.Next(0, 101);
        num2 = rand.Next(0, 101);
        canDivide = CanDivide(num1, num2);
      }while(!canDivide);
    }
    switch (operationChoice)
    {
      case 1:
        operation = '+';
        result = num1 + num2; 
        break;

      case 2:
        operation = '-';
        result = num1 - num2;
        break;

      case 3:
        operation = '*';
        result = num1 * num2;
        break;

      case 4:
        operation = '/';
        result = (num1 / num2);
        break;
    
      default:
        throw new ArgumentOutOfRangeException("ERROR! SELECTION OUT OF RANGE (1-4)");
    }
    return $"{num1} {operation} {num2} = {result}";
  }
  private static bool CanDivide(int num1, int num2)
  {
    bool divideByZero = num2 == 0;

    if(divideByZero)
      return false;

    bool hasRemainder = num1 % num2 > 0;

    if(hasRemainder)
      return false;

    return true;
  }
  private static string ParseQuestion(string question)
  {
    string[] substr = question.Split(" = ");
    string expression = substr[0];
    return expression;
  }
  private static void DisplayQuestion(int i, string question)
  {
    string expression = ParseQuestion(question);
    Console.WriteLine($"{i}.) {expression}");
  }
  private static int GetUserAnswer()
  {
    int answer;
    bool isValidChoice;
    do
    {
      Console.Write("ENTER ANSWER: ");
      answer = Convert.ToInt32(Console.ReadLine());
      isValidChoice = answer % 1 == 0;
      if(!isValidChoice)
        Console.WriteLine("ERROR! ENTER AN INTEGER!");
    }while (!isValidChoice);

    return answer;
  }
  private static void NewLine()
  {
    Console.WriteLine("\n");
  }
  private static bool IsCorrect(string question, int userAnswer)
  {
    bool isCorrect = false;
    string expression = ParseQuestion(question);
    string userQuestion = $"{expression} = {userAnswer}";
    if(question == userQuestion)
      isCorrect = true;
    return isCorrect;
  }
  private static int UpdateScore(bool isCorrect)
  {
    if(isCorrect)
      totalScore++;
    return totalScore;
  }
  private static void DisplayAnswer(bool isCorrect)
  {
    if(isCorrect)
      Console.WriteLine("CORRECT");
    else
      Console.WriteLine("INCORRECT");
  }
  private static void PlayRound()
  {
    int operationChoice = int.MinValue;
    int userAnswer = int.MinValue;
    int totalScore = int.MinValue;
    string question = null;
    bool isCorrect = false;

    try
    {
      for(int i = 0; i < 5; i++)
      {
        DisplayMenu();
        NewLine();
        operationChoice = GetOperationChoice();
        question = GenerateQuestion(operationChoice);
        questionsAsked.Add(question);
        NewLine();
        DisplayQuestion(i+1, question);
        NewLine();
        userAnswer = GetUserAnswer();
        isCorrect = IsCorrect(question, userAnswer);
        totalScore = UpdateScore(isCorrect);
        NewLine();
        DisplayAnswer(isCorrect);
        NewLine();
      }
      if(totalScore >= 3)
        gamesUserWon.Add($"USER WON GAME #{gamesUserWon.Count + 1}");
      else
        gamesUserWon.Add($"USER LOST GAME #{gamesUserWon.Count + 1}");
      totalScore = 0;
      bool viewScore = ViewScore();
      if (viewScore)
        DisplayScore();
    }
    catch(Exception exc)
    {
      Console.WriteLine($"{exc} - {exc.Message}");
    }
  }
  private static void DisplayScore()
  {
    foreach(string log in gamesUserWon)
    {
      Console.WriteLine(log);
    }
  }
  private static bool ViewScore()
  {
    string choice = null;
    bool isValidChoice = false;
    do
    {
      Console.Write("VIEW SCORE? (Y/N): ");
      choice = Console.ReadLine();
      isValidChoice = choice.Contains('Y') || choice.Contains('y') || choice.Contains('n') || choice.Contains('N');
    }while(!isValidChoice);
    bool viewScore = choice.Contains('Y') || choice.Contains('y');
    return viewScore;
  }
  private static bool ContinueGame()
  {
    string choice = null;
    bool isValidChoice = false;
    do
    {
      Console.Write("CONTINUE GAME? (Y/N): ");
      choice = Console.ReadLine();
      isValidChoice = choice.Contains('Y') || choice.Contains('y') || choice.Contains('n') || choice.Contains('N');
    }while(!isValidChoice);
    bool continueGame = choice.Contains('Y') || choice.Contains('y');
    return continueGame;
  }
  private static void PlayGame()
  {
    //TODO: LOOP THE ROUND
    bool @continue = false;
    do
    {
      PlayRound();
      NewLine();
      @continue = ContinueGame();
    }while(@continue);
  }
}