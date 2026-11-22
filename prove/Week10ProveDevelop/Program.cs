using System;

// Eternal Quest Program
//
// Exceeding requirements:
// I added a leveling system. Every 1000 points is one level.
// The player's level shows with the score at the top of the menu.
// When a recorded event pushes the score into a new level,
// the program prints a "LEVEL UP!" message.
// The program also checks for invalid menu choices, out-of-range goal numbers,
// and missing save files.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}