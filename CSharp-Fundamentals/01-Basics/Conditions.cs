namespace Basics;

// ============================================================
// TOPIC: Conditions
//
// if / else if / else let the program make decisions.
// switch is useful when I'm comparing one variable against
// many possible fixed values.
// ============================================================
public static class Conditions
{
    public static void Run()
    {
        int examScore = 76;

        // if / else if / else
        if (examScore >= 90)
        {
            Console.WriteLine("Grade: A");
        }
        else if (examScore >= 80)
        {
            Console.WriteLine("Grade: B");
        }
        else if (examScore >= 70)
        {
            Console.WriteLine("Grade: C");
        }
        else
        {
            Console.WriteLine("Grade: Needs improvement");
        }

        // Ternary operator - a short way to write a simple if/else
        int age = 19;
        string category = age >= 18 ? "Adult" : "Minor";
        Console.WriteLine($"Category: {category}");

        // switch statement - good for a fixed set of options
        int dayNumber = 3;
        string dayName = dayNumber switch
        {
            1 => "Saturday",
            2 => "Sunday",
            3 => "Monday",
            4 => "Tuesday",
            5 => "Wednesday",
            6 => "Thursday",
            7 => "Friday",
            _ => "Invalid day" // default case
        };
        Console.WriteLine($"Day {dayNumber} is: {dayName}");

        // Small practical example: simple login check
        string correctPassword = "csharp123";
        string enteredPassword = "csharp123";

        if (enteredPassword == correctPassword)
        {
            Console.WriteLine("Access granted.");
        }
        else
        {
            Console.WriteLine("Access denied.");
        }
    }
}
