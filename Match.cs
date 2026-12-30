using System;
using FindTheAnswer.Interfaces;

namespace FindTheAnswer;

public class Match : IMatches
{
    List<int> matches = new();
    public void ShowList()
    {
        int count = 1;
        foreach (int match in matches)
        {
            Console.WriteLine($"match {count} - {match} points");
            count++;
        }
    }

    public void Save(int match)
    {
        matches.Insert(0, match);
    }
}
