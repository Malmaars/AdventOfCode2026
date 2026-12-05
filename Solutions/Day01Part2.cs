namespace AdventOfCode2026.Solutions;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day01Part2
{
    public static void Solve()
    {
        string[] lines = File.ReadAllLines("Inputs/Day01.txt");
        int[] sortedNumbers = Array.ConvertAll(lines, int.Parse);
        Array.Sort(sortedNumbers);
               

        //now all the numbers are sorted
        int currentNumber = sortedNumbers[0];
        int currentAmount = 0;
        int currentHighestAmount = 99;

        int numberOne = 0;
        int numberTwo = 0;
        int numberThree = 0;

        for (int i = 0; i < sortedNumbers.Length; i++)
        {
            if (sortedNumbers[i] == currentNumber)
            {
                currentAmount++;
            }
            else
            {
                if (currentAmount < currentHighestAmount)
                {
                    numberOne = currentNumber;
                    currentHighestAmount = currentAmount;
                }

                currentAmount = 1;
                currentNumber = sortedNumbers[i];
            }
        }

        currentHighestAmount = 99;


        for (int i = 0; i < sortedNumbers.Length; i++)
        {
            if (sortedNumbers[i] == currentNumber)
            {
                currentAmount++;
            }
            else
            {
                if (currentAmount < currentHighestAmount && currentNumber != numberOne) 
                { 
                    numberTwo = currentNumber;
                    currentHighestAmount = currentAmount;
                }

                currentAmount = 1;
                currentNumber = sortedNumbers[i];
            }
        }
        currentHighestAmount = 99;

        for (int i = 0; i < sortedNumbers.Length; i++)
        {
            if (sortedNumbers[i] == currentNumber)
            {
                currentAmount++;
            }
            else
            {
                if (currentAmount < currentHighestAmount && currentNumber != numberOne && currentNumber != numberTwo)
                {
                    numberThree = currentNumber;
                    currentHighestAmount = currentAmount;
                }

                currentAmount = 1;
                currentNumber = sortedNumbers[i];
            }
        }

        Console.WriteLine(numberOne * numberTwo * numberThree);
    }
}