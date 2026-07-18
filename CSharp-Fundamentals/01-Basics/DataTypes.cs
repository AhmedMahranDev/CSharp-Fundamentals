namespace Basics;

// ============================================================
// TOPIC: Data Types
//
// C# has "value types" (stored directly, like numbers and bool)
// and "reference types" (store a reference to the data, like
// string and arrays). Here are the ones I use the most.
// ============================================================
public static class DataTypes
{
    public static void Run()
    {
        // Whole numbers
        int wholeNumber = 42;          // 32-bit integer, most common for counting
        long bigNumber = 9_000_000_000; // for numbers bigger than int can hold

        // Decimal / fractional numbers
        double preciseNumber = 3.14159;   // most common for general math
        float lessPreciseNumber = 3.14f;  // smaller, less precise than double
        decimal money = 199.99m;          // best for money - very precise

        // Text and characters
        char letter = 'A';
        string sentence = "I'm learning C# step by step.";

        // True/false
        bool isRaining = false;

        Console.WriteLine($"int: {wholeNumber}");
        Console.WriteLine($"long: {bigNumber}");
        Console.WriteLine($"double: {preciseNumber}");
        Console.WriteLine($"float: {lessPreciseNumber}");
        Console.WriteLine($"decimal: {money}");
        Console.WriteLine($"char: {letter}");
        Console.WriteLine($"string: {sentence}");
        Console.WriteLine($"bool: {isRaining}");

        // Type conversion (casting)
        // Implicit: safe conversions the compiler does automatically
        int smallNumber = 10;
        double convertedAutomatically = smallNumber; // int -> double, no data lost

        // Explicit: I have to ask for it because data could be lost
        double priceWithCents = 19.75;
        int convertedManually = (int)priceWithCents; // 19 (cents are cut off)

        Console.WriteLine($"Implicit conversion (int -> double): {convertedAutomatically}");
        Console.WriteLine($"Explicit conversion (double -> int): {convertedManually}");

        // Parsing a string into a number - useful when reading user input
        string priceAsText = "150";
        int parsedPrice = int.Parse(priceAsText);
        Console.WriteLine($"Parsed \"150\" into an int: {parsedPrice}");
    }
}
