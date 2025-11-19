using System;

public class Student
{
    private int marks;

    public void SetMarks(int value)
    {
        if (value >= 0 && value <= 100)
            marks = value;
    }

    public int GetMarks()
    {
        return marks;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create a Student object
        Student s = new Student();

        // Set marks
        s.SetMarks(85);

        // Get marks
        Console.WriteLine("Student marks: " + s.GetMarks());
    }
}