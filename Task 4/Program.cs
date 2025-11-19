using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. Object using default constructor
        Player p1 = new Player();
        Console.WriteLine("Player 1 Name: " + p1.playerName);
        Console.WriteLine("Player 1 Level: " + p1.level);
        Console.WriteLine("Player 1 Health: " + p1.health);
        Console.WriteLine("--------------------------------");

        // 2. Object using parameterized constructor
        Player p2 = new Player("Arjun", 5, 100);
        Console.WriteLine("Player 2 Name: " + p2.playerName);
        Console.WriteLine("Player 2 Level: " + p2.level);
        Console.WriteLine("Player 2 Health: " + p2.health);
    }
}