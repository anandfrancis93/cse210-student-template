using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        // BaseGoal myGoal = new BaseGoal("BaseGoal");
        // Console.WriteLine(myGoal.GetConsoleString());

        SimpleGoal mySimpleGoal = new SimpleGoal();
        Console.WriteLine(mySimpleGoal.GetConsoleString());
    }
}