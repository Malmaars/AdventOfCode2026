namespace AdventOfCode2026.Solutions;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day02
{
    public static void Solve()
    {
        string line = File.ReadAllText("Inputs/Day02.txt");
        char[] chars = line.ToCharArray();

        char[] distanceArray = new char[] {'r', 'o', 'y', 'g', 'b', 'v'};

        char currentPosition = 'r';

        int totalDistance = 0;

        for(int i  = 0; i < chars.Length; i++)
        {
            //instead of doing a for loop through the distance array, take the index of each element, subtract the current char, and tweak it a little
            //so we have a formula instead of a repeating for loop
            char currentChar = chars[i];
            int currentCharIndex = Array.IndexOf(distanceArray, currentChar);
            int currentPositionIndex = Array.IndexOf(distanceArray, currentPosition);

            int distance = currentCharIndex - currentPositionIndex;
            if (distance <= 0)
                distance += distanceArray.Length;
            
            Console.WriteLine( currentPosition + " moving to " + currentChar + " is a distance of " + distance);


            totalDistance += distance;

            currentPosition = currentChar;
        }

        Console.WriteLine(totalDistance);

    }
}