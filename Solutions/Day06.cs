namespace AdventOfCode2026.Solutions;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

public static class Day06
{
    public static Dictionary<int, HashSet<int>> lightsAndConnections = new Dictionary<int, HashSet<int>>();

    public static void Solve()
    {
        string[] lines = File.ReadAllLines("Inputs/Day06.txt");
        lightsAndConnections.Clear();

        foreach(string line in lines)
        {
            //separate the string by parts
            string[] splitStrings = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
            int light = Convert.ToInt32(splitStrings[0]);

            AddLightToDictionary(light);

            string[] allConnections = splitStrings[1].Split(',', StringSplitOptions.RemoveEmptyEntries);

            for(int i = 0; i < allConnections.Length; i++)
            {
                int lightInt = Convert.ToInt32(allConnections[i]);
                AddLightToDictionary(lightInt);
                lightsAndConnections[light].Add(lightInt);
                lightsAndConnections[lightInt].Add(light);
            }
        }

        //now all of the connections are stored in a dictionary

        //the next step, I think, is to start removing lights from the sides and corners, until we reach the final light
        //the corners always only have 2 connections
        while(lightsAndConnections.Count > 1)
        {
            List<int> removedLights = new List<int>();

            foreach(int light in lightsAndConnections.Keys) 
            {
                if (lightsAndConnections[light].Count <= 2)
                {
                    removedLights.Add(light);
                }
            }

            foreach(int light in removedLights)
            {
                lightsAndConnections.Remove(light);
                foreach (int secondLight in lightsAndConnections.Keys)
                {
                    if (lightsAndConnections[secondLight].Contains(light))
                    {
                        lightsAndConnections[secondLight].Remove(light);
                    }
                }
            }
        }

        foreach (int light in lightsAndConnections.Keys)
            Console.WriteLine(light);
    }

    public static void AddLightToDictionary(int _light)
    {
        if (!lightsAndConnections.ContainsKey(_light))
        {
            lightsAndConnections.Add(_light, new HashSet<int>());
        }
    }
}