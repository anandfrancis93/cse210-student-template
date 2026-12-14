using System;

public class HelloWorld
{
    public static void Main(string[] args)
    {
        string[] names = ["Ada", "Grace", "Linus"];

        foreach (string name in names)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }
}