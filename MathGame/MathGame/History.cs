using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame;

internal class History
{
    public List<string> Records { get; set; } = new List<string>();

    public void ShowHistory()
    {
        Console.Clear();
        Console.WriteLine("Game History:");
        if (Records.Count == 0)
        {
            Console.WriteLine("No history available.");
        }
        else
        {
            foreach (var record in Records)
            {
                Console.WriteLine(record);
            }
        }
        Console.WriteLine("\nPress any key to return to the main menu...");
        Console.ReadKey();
    }

}
