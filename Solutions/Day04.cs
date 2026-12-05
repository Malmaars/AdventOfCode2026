namespace AdventOfCode2026.Solutions;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day04
{
    public static void Solve()
    {
        string[] lines = File.ReadAllLines("Inputs/Day04.txt");

        int totalInstructions = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            char[] characters = lines[i].ToCharArray();

            //check for path with length, fill in the certainty of letters once you reach them
            for (int k = 1; k <= characters.Length; k++)
            {
                if (CheckPath(k, characters))
                {
                    totalInstructions += k;
                    break;
                }
            }
        }

            Console.WriteLine(totalInstructions);
    }

    public static bool CheckPath(int pathLength, char[] _barcode)
    {
        char[] newPath = new char[pathLength];
        int currentPathIndex = 0;

        for (int i = 0; i < newPath.Length; i++)
            newPath[i] = '?';

        for (int i = 0; i < _barcode.Length; i++)
        {
            if (_barcode[i] != '?')
            {
                //either assign it, or return false if it's not the same
                if (newPath[currentPathIndex] != '?' && newPath[currentPathIndex] != _barcode[i])
                    return false;
                else if (newPath[currentPathIndex] == '?')
                    newPath[currentPathIndex] = _barcode[i];
            }

            if (i == _barcode.Length - 1)
                return true;

            currentPathIndex++;
            if (currentPathIndex >= newPath.Length)
                currentPathIndex = 0;
        }

        return true;
    }
}