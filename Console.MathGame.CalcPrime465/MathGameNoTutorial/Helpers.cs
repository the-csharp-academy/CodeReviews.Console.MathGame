namespace MathGameNoTutorial;

internal class Helpers
{
    internal static int ValidateIntInput()
    {
        int output;
        string? input = Console.ReadLine();

        while (!int.TryParse(input, out output))
        {
            Console.WriteLine("Invalid input. Try again.");
            input = Console.ReadLine();
        }
        return output;
    }
}