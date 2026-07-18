namespace Basics;

// ============================================================
// TOPIC: Variables
//
// A variable is just a named box in memory that stores a value.
// In C# every variable has a type, and that type never changes
// once it's declared (C# is a "statically typed" language).
//
// Basic syntax:
//     <type> <name> = <value>;
// ============================================================
public static class Variables
{
    public static void Run()
    {
        // Declaring and initializing variables in one line
        string studentName = "Ahmed";
        int age = 21;
        double gpa = 3.8;
        bool isEnrolled = true;

        // You can also declare first and assign later
        int lessonsCompleted;
        lessonsCompleted = 12;

        // "var" lets the compiler figure out the type for you.
        // The type is still fixed at compile time - it's just
        // less typing. I only use it when the type is obvious.
        var country = "Egypt"; // inferred as string

        Console.WriteLine($"Name: {studentName}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"GPA: {gpa}");
        Console.WriteLine($"Enrolled: {isEnrolled}");
        Console.WriteLine($"Lessons completed: {lessonsCompleted}");
        Console.WriteLine($"Country: {country}");

        // Constants: values that can never change after they're set.
        // Good for things like Pi, max values, fixed settings, etc.
        const double PricePerLesson = 25.5;
        Console.WriteLine($"Price per lesson: {PricePerLesson}");

        // Simple practical example: calculating total cost
        double totalCost = lessonsCompleted * PricePerLesson;
        Console.WriteLine($"Total cost so far: {totalCost}");
    }
}
