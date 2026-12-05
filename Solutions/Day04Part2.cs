namespace AdventOfCode2026.Solutions;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day04Part2
{
    public static void Solve()
    {
        string lines = File.ReadAllText("Inputs/Day04.txt");

        char[] chars = lines.ToCharArray();
        List<char> charList = chars.ToList();

        for(int i = charList.Count - 1; i >= 0; i--) 
        {
            if (charList[i] != '?' &&
                charList[i] != 'r' &&
                charList[i] != 'o' &&
                charList[i] != 'y' &&
                charList[i] != 'g' &&
                charList[i] != 'b' &&
                charList[i] != 'v') 
            {
                charList.RemoveAt(i);
            }
        }

        chars = charList.ToArray();

        for (int i = 1; i <= chars.Length; i++)
        {
            if (CheckPath(i, chars))
            {
                Console.WriteLine(i);
                return;
            }
        }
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