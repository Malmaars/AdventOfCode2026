namespace AdventOfCode2026.Solutions;

using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;

public static class Day03Part2
{
    public static void Solve()
    {
        string[] line = File.ReadAllLines("Inputs/Day03.txt");

        //in order to check all squares in all rotations, each "upper left" tree should take in account all trees to the right, regardless of the line
        //Then, calculate how many steps to the right, and how many steps down we've taken, and translate that to the other two trees.

        char[][] treesAsChar = new char[line.Length][];

        for(int i = 0; i < line.Length; i++)
            treesAsChar[i] = line[i].ToCharArray();

        int totalSquares = 0;

        //we skip the last line, since there is no way it can form a square if there is no trees below it
        for(int i = 0; i < line.Length - 1; i++)
        {
            char[] currentLine = treesAsChar[i];

            for(int k =  0; k < currentLine.Length; k++)
            {
                //here we check every char in a line, except for the last character (can't form a square)
                if (currentLine[k] == '.')
                    continue;

                for (int q = i; q < line.Length; q++)
                {
                    for (int p = k + 1; p < currentLine.Length; p++)
                    {

                        if (treesAsChar[q][p] == '.')
                            continue;
                        int distanceToRight = p - k;
                        int distanceDown = q - i; 

                        //note:
                        //      p = second tree x pos
                        //      q = second tree y pos
                        //      k = first tree x pos
                        //      i = first tree y pos


                        if (i + distanceToRight >= treesAsChar.Length || q + distanceToRight >= treesAsChar.Length || 
                            p - distanceDown >= treesAsChar[0].Length || p - distanceDown < 0 ||
                            k - distanceDown >= treesAsChar[0].Length || k - distanceDown < 0)
                            continue;

                        //check for the other two trees
                        bool thirdTree = (treesAsChar[q + distanceToRight][p - distanceDown] == '#');
                        bool fourthTree = (treesAsChar[i + distanceToRight][k - distanceDown] == '#');

                        if (thirdTree && fourthTree)
                            totalSquares++;
                    }
                }
            }
        }

        Console.WriteLine(totalSquares);
    }
}