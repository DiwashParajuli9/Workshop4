using System;

public enum DayType
{
    Weekday,
    Weekend
}

public record Book(string title, string author, double price);

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a day: ");
        string day = Console.ReadLine().ToLower();

        DayType type;

        if (day == "friday" || day == "saturday")
        {
            type = DayType.Weekend;
        }
        else
        {
            type = DayType.Weekday;
        }

        Console.WriteLine("It is: " + type);

        Book b1 = new Book("The Alchemist", "Paulo Coelho", 550);
        Book b2 = b1 with { title = "Rich Dad Poor Dad", price = 800 };

        Console.WriteLine($"First Book: {b1.title}, {b1.author}, {b1.price}");

        var (t, a, p) = b2;
        Console.WriteLine($"Second Book: {t}, {a}, {p}");
    }
}