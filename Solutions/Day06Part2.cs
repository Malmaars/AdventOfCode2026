namespace AdventOfCode2026.Solutions;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

public static class Day06Part2
{
    public static Dictionary<int, HashSet<int>> lightsAndConnections = new Dictionary<int, HashSet<int>>();
    public static int[][] gridOfLights = new int[0][];
    public static HashSet<int> addedLights = new HashSet<int>();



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

        //now I need to transform this data into an actual grid, so we can rotate it on a pivot
        //to do so, I'll start at the first corner I find, and move along the outside, touching all corners, to continue moving inside

        gridOfLights = new int[41][];
        
        //this list is to check lights we've already added

        for(int i = 0;i < gridOfLights.Length; i++)
        {
            gridOfLights[i] = new int[41];
        }

        //now that we've created the appropriately sized grid, continue to filling it in
        AddAllLightsToGrid();

        //We don't need to rotate the grid, we just need to know the distance that 2026 is from 1, and calculate that. I can do that in my head
        //also, I only need two of the positions
        Vector2 positionOf1 = FindNumberPosition(1);
        Vector2 offset = new Vector2(47 - positionOf1.x, 30 - positionOf1.y);
        Vector2 positionOf2 = FindNumberPosition(2);
        Vector2 positionOf3 = FindNumberPosition(3);
        Vector2 positionOf2026 = FindNumberPosition(2026);

        Vector2 offset2 = new Vector2((positionOf1.x - positionOf2.x), (positionOf1.y - positionOf2.y));
        Vector2 offset3 = new Vector2((positionOf1.x - positionOf3.x), (positionOf1.y - positionOf3.y));
        Vector2 offset2026 = new Vector2((positionOf1.x - positionOf2026.x), (positionOf1.y - positionOf2026.y));

        positionOf1 = new Vector2(positionOf1.x + offset.x, positionOf1.y + offset.y);

        positionOf2 = new Vector2(positionOf1.x + offset2.y, positionOf1.y + offset2.x);
        positionOf3 = new Vector2(positionOf1.x + offset3.y, positionOf1.y + offset3.x);
        positionOf2026 = new Vector2(positionOf1.x + offset2026.y, positionOf1.y + offset2026.x);

        Console.WriteLine(positionOf1.ConvertToString() + " - " + positionOf2.ConvertToString() + " - " + positionOf3.ConvertToString() + " - " + positionOf2026.ConvertToString());
    }

    public static void AddLightToDictionary(int _light)
    {
        if (!lightsAndConnections.ContainsKey(_light))
        {
            lightsAndConnections.Add(_light, new HashSet<int>());
        }
    }


    public static Dictionary<int, HashSet<int>> lightsAndConnectionsTemp = new Dictionary<int, HashSet<int>>();
    public static void AddAllLightsToGrid()
    {
        lightsAndConnectionsTemp = lightsAndConnections;
        //I know the grid is 41 by 41
        int amountOfRings = 20;

        int firstCorner = 0;
        foreach (int lightInt in lightsAndConnectionsTemp.Keys)
        {
            if (lightsAndConnectionsTemp[lightInt].Count <= 2)
            {
                firstCorner = lightInt;
                break;
            }
        }

        int[] allConnections = new int[2];
        int currentIndex = 0;
        foreach (int light in lightsAndConnectionsTemp[firstCorner])
        {
            allConnections[currentIndex] = light;
            currentIndex++;
        }

        int firstConnection = allConnections[0];
        int secondConnection = allConnections[1];

        for (int i = 0; i < amountOfRings; i++)
        {
            //now we have our first corner, both sides are on the outside of the grid
            //to continue to the side, I will check if the connections of a neighbour matches 3 or 2. if it has 4 connections, it is the light that goes towards the center.
            //After adding all sides, we remove the added lights from the dictionary completely, until we have gone through the entire dictionary

            addedLights = new HashSet<int>();

            //this code reruns until it has completed the entire edge
            AddToGrid(new Vector2(i, i), new Vector2(1, 0), firstCorner, true, firstConnection);

            int previousConnection = firstConnection;

            //find the only possible node that shares the two neighbours of the previous corner
            foreach (int light in lightsAndConnectionsTemp.Keys)
            {
                if (light != firstCorner && lightsAndConnectionsTemp[light].Contains(firstConnection) && lightsAndConnectionsTemp[light].Contains(secondConnection))
                {
                    firstCorner = light;
                    break;
                }
            }

            if (lightsAndConnectionsTemp.Count > 9)
            {

                //now we have the next corner, but we also need to identify the next direction

                //1: get the only neighbour of the previous connection that has 3 neighbours
                int connectionNeighbour = -1;
                foreach (int light in lightsAndConnectionsTemp[previousConnection])
                {
                    if (lightsAndConnectionsTemp[light].Count == 3)
                    {
                        connectionNeighbour = light;
                    }
                }

                //2: find the only neighbour that the new corner and the connection neighbour share (that isn't the previous connection)
                foreach (int light in lightsAndConnectionsTemp[connectionNeighbour])
                {
                    if (light == previousConnection)
                        continue;
                    if (lightsAndConnectionsTemp[firstCorner].Contains(light))
                        firstConnection = light;
                }
            }

            foreach (int light in addedLights)
            {
                lightsAndConnectionsTemp.Remove(light);
                foreach (int secondLight in lightsAndConnectionsTemp.Keys)
                {
                    if (lightsAndConnectionsTemp[secondLight].Contains(light))
                        lightsAndConnectionsTemp[secondLight].Remove(light);
                }
            }
            if (lightsAndConnectionsTemp.Count > 9)
            {

                //so this just picks a random neighbour from the two.
                //I need to make it so it picks the neighbour that goes in the same direction as before!!
                allConnections = new int[2];
                currentIndex = 0;
                foreach (int secondLight in lightsAndConnectionsTemp[firstCorner])
                {
                    allConnections[currentIndex] = secondLight;
                    currentIndex++;
                }

                secondConnection = (firstConnection == allConnections[0]) ? allConnections[1] : allConnections[0];
            }
        }

        //if i'm correct, the grid is finished now, well, with the sole exception of the center number
        foreach (int light in lightsAndConnectionsTemp.Keys)
        {
            gridOfLights[20][20] = light;
        }

        //now it's complete
    }

    //the direction determines which way we're moving. Direction shifts when a corner is reached
    public static void AddToGrid(Vector2 _currentPosition, Vector2 _direction, int currentLight, bool firstCornerCheck, int firstDirectionLight)
    {
        gridOfLights[_currentPosition.y][_currentPosition.x] = currentLight;
        addedLights.Add(currentLight);
        foreach (int light in lightsAndConnectionsTemp[currentLight])
        {
            if (addedLights.Contains(light))
                continue;
            if (lightsAndConnectionsTemp[light].Count > 3)
                continue;
            if (firstCornerCheck && light != firstDirectionLight)
                continue;

            //now it's a non picked piece of the side

            Vector2 newDirection = _direction;

            //if it's a corner, shift direction
            if (lightsAndConnectionsTemp[light].Count == 2)
                newDirection = new Vector2(-_direction.y, _direction.x);

            //add it to the grid at the appropriate location

            AddToGrid(new Vector2(_currentPosition.x + _direction.x, _currentPosition.y + _direction.y), newDirection, light, false, 0);

            //return to keep myself sane, and not branch two ways at once
            return;
        }
    }

    public static Vector2 FindNumberPosition(int _number)
    {
        for(int i = 0; i < gridOfLights.Length; i++) 
        {
            for(int k = 0; k < gridOfLights[i].Length; k++) 
            {
                if (gridOfLights[i][k] == _number)
                    return new Vector2(k, i);
            }
        }
        return null;
    }

    public class Vector2
    {
        public Vector2(int _x, int _y)
        {
            x = _x; 
            y = _y;
        }

        public string ConvertToString()
        {
            return new string("(" + x + ", " + y + ")");
        }
        public int x;
        public int y;
    }
}