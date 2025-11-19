using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object of Calculator class
        Calculator calc = new Calculator();

        // Call welcome method
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        // Call Multiply method with two parameters
        int product1 = calc.Multiply(5, 3);
        Console.WriteLine("Multiplication (5 * 3): " + product1);

        // Call Multiply method with only one parameter (default num2 = 1)
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * 1): " + product2);
    }
}