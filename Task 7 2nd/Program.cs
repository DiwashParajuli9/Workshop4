using System;

public class Login
{
    private string password;

    public Login(string pass)
    {
        password = pass;
    }

    public bool Validate(string input)
    {
        return input == password;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Create a Login object with a password
        Login user = new Login("mypassword");

        // Ask the user to enter password
        Console.Write("Enter password: ");
        string input = Console.ReadLine();

        // Validate password
        if (user.Validate(input))
        {
            Console.WriteLine("Login successful!");
        }
        else
        {
            Console.WriteLine("Invalid password.");
        }
    }
}