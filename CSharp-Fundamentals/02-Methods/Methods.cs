namespace MethodsSection;

// ============================================================
// TOPIC: Methods
//
// A method is a named block of code that does one job.
// Instead of repeating the same code everywhere, I put it in
// a method once and call it whenever I need it.
//
// Basic syntax:
//     <access modifier> <return type> <name>(<parameters>)
//     {
//         // code
//     }
// ============================================================
public static class MethodsBasics
{
    public static void Run()
    {
        // Calling a method that just does something (no return value)
        PrintWelcomeMessage();

        // Calling it again - that's the whole point of methods!
        PrintWelcomeMessage();

        ShowStudentCard("Ahmed", 21);
    }

    // A simple method with no parameters and no return value.
    // "void" means "this method doesn't give anything back".
    private static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the C# Fundamentals course!");
    }

    // A small practical example: printing a formatted student card.
    private static void ShowStudentCard(string name, int age)
    {
        Console.WriteLine("----- Student Card -----");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age:  {age}");
        Console.WriteLine("-------------------------");
    }
}
