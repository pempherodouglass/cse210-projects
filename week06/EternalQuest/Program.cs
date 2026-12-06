using System;

// To exceed requirements, I added a leveling system that gives the user a new rank
// every 500 points (like Apprentice, Adventurer, Champion, Master). I also added a
// NegativeGoal class for bad habits where recording it subtracts points from the
// user's score, and a streak counter that gives 25 bonus points every 3 goals in a row.

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the EternalQuest Project.");

        GoalManager manager = new GoalManager();
        manager.Start();
    }
}

