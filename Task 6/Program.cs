using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total: ");
        int.TryParse(Console.ReadLine(), out int total);

        // BREAKPOINT 1 → set here
        double percentage = marks / total * 100;   // <-- BUG happens here

        // BREAKPOINT 2 → set here
        Console.WriteLine("Percentage: " + percentage);
    }
}