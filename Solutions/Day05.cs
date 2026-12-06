namespace AdventOfCode2026.Solutions;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public static class Day05
{
    public static HashSet<int> possibleNumbers = new HashSet<int>();
    public static void Solve()
    {
        //I _could_ read the input as a string or something, but there's so few things in the input, I guess I'll just add them by hand
        possibleNumbers = new HashSet<int>();

        //now go through each possible option
        CheckAllOptions(3, 0);

        int totalSum = 0;


        foreach (int number in possibleNumbers)
        {
            totalSum += number;
        }

        //we do the + 1 because we also include the original zero
        Console.WriteLine(totalSum);
    }

    static void CheckAllOptions(int amountOfLoops, int currentNumber)
    {
        if (amountOfLoops <= 0)
            return;

        int newNumber = AddNumber(currentNumber, 9);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);
        
        newNumber = AddNumber(currentNumber, 2);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);

        newNumber = Multiply(currentNumber, 9);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);
        
        newNumber = Multiply(currentNumber, 8);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);

        newNumber = Divide(currentNumber, 3);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);

        newNumber = Replace(currentNumber, 1, 9);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);
        
        newNumber = Replace(currentNumber, 0, 6);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);

        newNumber = Octal(currentNumber);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);

        newNumber = Backspace(currentNumber);
        AddToHashSet(newNumber);
        CheckAllOptions(amountOfLoops - 1, newNumber);
    }

    static void AddToHashSet(int number)
    {
        if (possibleNumbers.Add(number))
            Console.WriteLine(number);
    }

    static int CheckIfUnderZero(int _input)
    {
        if (_input < 0) return 0;
        return _input;
    }

    static int AddNumber(int _input, int _toAdd)
    {
        string inputString = _input.ToString();
        inputString += _toAdd.ToString();
        int newInt = Int32.Parse(inputString);
        return newInt;
    }
    
    static int Multiply(int _input, int multiplyBy)
    {
        return _input * multiplyBy;
    }

    static int Divide(int _input, int _divideBy)
    {
        float dividedFloat = ((float)(_input / _divideBy));
        return (int)Math.Floor(dividedFloat);
    }

    static int Replace(int _input, int _replaced, int _replaceWith)
    {
        string inputString = _input.ToString();
        char[] charArray = inputString.ToCharArray();

        for(int i = 0; i < charArray.Length; i++)
        {
            if (charArray[i] == (char)('0' + _replaced))
                charArray[i] = (char)('0' + _replaceWith);
        }

        return Int32.Parse(new string(charArray));
    }

    static int Backspace(int _input)
    {
        string inputString = _input.ToString();
        string newInputString = inputString.Remove(inputString.Length - 1);
        if (newInputString.Length == 0)
            return 0;

        return Convert.ToInt32(newInputString);
    }

    static int Octal(int _input)
    {
        //I really don't know what to call these variables
        return Convert.ToInt32(Convert.ToString(_input, 8));
    }

}