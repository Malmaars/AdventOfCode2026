namespace AdventOfCode2026.Solutions;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day02Part2
{
    public static void Solve()
    {
        string line = File.ReadAllText("Inputs/Day02.txt");
        char[] chars = line.ToCharArray();

        //we start at the distance between each color step in total, which should be 25
        int totalDistance = 25;

        //and then every remaining distance should just be the optimal distance: 6
        //we remove 5 to take into consideration each time we move 5 when switching between colors
        totalDistance += (chars.Length - 5) * 6;

        Console.WriteLine(totalDistance);

    }
}