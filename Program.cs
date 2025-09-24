using System;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Please enter your name: ");
        string userName = Console.ReadLine();

        Console.WriteLine("\nStarting countdown...");

        for (int i = 5; i >= 0; i--)
        {
            Console.WriteLine(i);

            if (i == 5)
            {
                Thread.Sleep(500);
            }
            else if (i > 0)
            {
                Thread.Sleep(1000);
            }
        }
        Console.WriteLine($"\nWelcome {userName}!");
    }
}
