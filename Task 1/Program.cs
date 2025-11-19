using System;

class Program
{
    static void Main(string[] args)
    {
        // Creating first object
        Student s1 = new Student();
        s1.name = "Ram";
        s1.age = 20;
        s1.address = "Kathmandu";

        // Creating second object
        Student s2 = new Student();
        s2.name = "Sita";
        s2.age = 19;
        s2.address = "Pokhara";

        // Displaying values of first object
        Console.WriteLine("Student 1 Details:");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        // Displaying values of second object
        Console.WriteLine("\nStudent 2 Details:");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Printing the static field
        Console.WriteLine("\nSchool Name (Static Field): " + Student.schoolName);
    }
}