using System;

namespace FindTheAnswer;

public class Calculator
{
    public enum EnumOperation
    {
        Addition,
        Subtraction,
        Multiplication,
        Division
    }
    public Calculator(string selectedEnumOperation)
    {
        Console.WriteLine(selectedEnumOperation);
    }
}
