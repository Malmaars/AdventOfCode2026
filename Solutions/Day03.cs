namespace AdventOfCode2026.Solutions;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day03
{
    public static void Solve()
    {
        string[] line = File.ReadAllLines("Inputs/Day03.txt");

        //to check all squares, we only really need to account for the upper left corner and calculate if that is part of a whole square

        //the left corner first need to check for all the trees to the right, and continue checking by distance
        //we can also ignore the last line

        char[][] treesAsChar = new char[line.Length][];

        for(int i = 0; i < line.Length; i++)
            treesAsChar[i] = line[i].ToCharArray();

        int totalSquares = 0;

        for(int i = 0; i < line.Length - 1; i++)
        {
            char[] currentLine = treesAsChar[i];

            for(int k =  0; k < currentLine.Length - 1; k++)
            {
                //here we check every char in a line, except for the last character (can't form a square)
                if (currentLine[k] == '.')
                    continue;

                //now we check for every tree to the right, record its length, and check if there are trees at the relative distances
                for(int p = k + 1; p < currentLine.Length; p++)
                {
                    if (currentLine[p] == '.')
                        continue;
                    int distance = p - k;

                    //check for the other two trees
                    if (i + distance < treesAsChar.Length && treesAsChar[i + distance][k] == '#' && treesAsChar[i + distance][p] == '#')
                        totalSquares++;
                }
            }
        }

        Console.WriteLine(totalSquares);
    }
}