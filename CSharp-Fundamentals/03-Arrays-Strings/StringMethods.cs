namespace ArraysAndStrings;

// ============================================================
// TOPIC: String Methods
//
// Strings in C# come with a lot of built-in methods that make
// working with text much easier. Here are the ones I use most.
// Note: strings are immutable - every method below RETURNS a
// new string instead of changing the original one.
// ============================================================
public static class StringMethods
{
    public static void Run()
    {
        string message = "  Hello, C# World!  ";

        Console.WriteLine($"Original: \"{message}\"");
        Console.WriteLine($"Trimmed:  \"{message.Trim()}\"");
        Console.WriteLine($"Upper:    {message.ToUpper()}");
        Console.WriteLine($"Lower:    {message.ToLower()}");
        Console.WriteLine($"Length:   {message.Length}");

        string cleanMessage = message.Trim();
        Console.WriteLine($"Contains 'World'? {cleanMessage.Contains("World")}");
        Console.WriteLine($"Starts with 'Hello'? {cleanMessage.StartsWith("Hello")}");
        Console.WriteLine($"Replaced: {cleanMessage.Replace("World", "Egypt")}");

        // Splitting a string into parts
        string fullName = "Ahmed Mostafa Ali";
        string[] nameParts = fullName.Split(' ');
        Console.WriteLine($"First name: {nameParts[0]}, Last name: {nameParts[^1]}");

        // Joining strings back together
        string rejoined = string.Join("-", nameParts);
        Console.WriteLine($"Joined with dashes: {rejoined}");

        // Substring - extracting part of a string
        string email = "ahmed.dev@example.com";
        int atIndex = email.IndexOf('@');
        string username = email.Substring(0, atIndex);
        Console.WriteLine($"Username from email: {username}");

        // String interpolation vs concatenation
        string firstName = "Ahmed";
        int age = 21;
        string interpolated = $"{firstName} is {age} years old.";      // preferred, cleaner
        string concatenated = firstName + " is " + age + " years old."; // works, but messier
        Console.WriteLine(interpolated);
        Console.WriteLine(concatenated);

        // Checking for empty strings safely
        string? userInput = "";
        bool isEmpty = string.IsNullOrWhiteSpace(userInput);
        Console.WriteLine($"Is the input empty? {isEmpty}");
    }
}
