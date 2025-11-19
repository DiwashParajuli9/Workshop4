using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object
        ParameterDemo demo = new ParameterDemo();

        // 1. Calling Increase(ref int)
        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("Value after increase: " + value);

        // 2. Calling GetFullName(out string)
        string fullname;
        demo.GetFullName(out fullname);
        Console.WriteLine("Full Name: " + fullname);

        // 3. Calling SumAll(params int[])
        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}