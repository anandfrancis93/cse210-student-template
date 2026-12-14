using System;

class Program
{
    static void Main(string[] args)
    {
        Planner planner = new Planner();
        FileManager fileManager = new FileManager("planner.txt");
        Menu menu = new Menu(planner, fileManager);

        menu.Run();
    }
}