using FindTheAnswer.enums;

namespace FindTheAnswer;

public static class Question
{
    public record RQuestion(int A, int B, EnumOperation Operation, int Result)
    {
        public string Symbol => Operation switch
        {
            EnumOperation.Addition => "+",
            EnumOperation.Subtraction => "-",
            EnumOperation.Multiplication => "*",
            EnumOperation.Division => "/",
            _ => throw new ArgumentException("Invalid operation")
        };

        public override string ToString() => $"{A} {Symbol} {B} = ";

        public bool IsCorrect(int answer) => answer == Result;
    }

    private static int GenerateOperation(EnumOperation operation, int a, int b) => operation switch
    {
        EnumOperation.Addition => a + b,
        EnumOperation.Subtraction => a - b,
        EnumOperation.Multiplication => a * b,
        EnumOperation.Division => a / b,
        _ => throw new ArgumentException("Invalid operation")
    };

    public static RQuestion GenerateQuestion(EnumOperation operation, EnumLevel level)
    {
        int max = Convert.ToInt32(level);
        int a = Random.Shared.Next(1, max);
        int b = Random.Shared.Next(1, max);

        if (operation == EnumOperation.Division)
        {
            a = a * b;
        }

        int result = GenerateOperation(operation, a, b);

        return new RQuestion(a, b, operation, result);
    }
}