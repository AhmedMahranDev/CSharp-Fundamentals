namespace Basics;

// ============================================================
// TOPIC: Input / Output
//
// Console.WriteLine()  -> prints a line and moves to the next line
// Console.Write()      -> prints without moving to a new line
// Console.ReadLine()   -> reads a full line of text typed by the user
//
// This file actually reads from the console, so it's not called
// automatically from Program.cs (I left it commented out there).
// Uncomment it if you want to try it interactively.
// ============================================================
public static class InputOutput
{
    public static void Run()
    {
        Console.Write("Enter your name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter your age: ");
        string? ageInput = Console.ReadLine();

        // Console.ReadLine() always returns a string, so if I want
        // a number I need to convert it first.
        int age = int.Parse(ageInput ?? "0");

        Console.WriteLine();
        Console.WriteLine($"Hello, {name}! In 5 years you'll be {age + 5}.");

        // Formatted output examples
        double price = 49.999;
        Console.WriteLine($"Price rounded to 2 decimals: {price:F2}");
        Console.WriteLine($"Today's date: {DateTime.Now:yyyy-MM-dd}");
    }
}
