namespace MethodsSection;

// ============================================================
// TOPIC: Return Values
//
// A method can send a result back to whoever called it using
// the "return" keyword. The return type in the method signature
// must match the type of the value being returned.
// ============================================================
public static class ReturnValues
{
    public static void Run()
    {
        int square = Square(6);
        Console.WriteLine($"Square(6) = {square}");

        bool isEven = IsEven(9);
        Console.WriteLine($"IsEven(9) = {isEven}");

        string fullName = BuildFullName("Ahmed", "Mostafa");
        Console.WriteLine($"Full name: {fullName}");

        // A method can also return multiple values using a tuple
        (int min, int max) result = FindMinAndMax(new int[] { 4, 9, 1, 7, 3 });
        Console.WriteLine($"Min: {result.min}, Max: {result.max}");

        // Small practical example: converting a grade to a letter
        Console.WriteLine($"Score 85 -> Grade {GetLetterGrade(85)}");
    }

    private static int Square(int number)
    {
        return number * number;
    }

    private static bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    private static string BuildFullName(string firstName, string lastName)
    {
        return $"{firstName} {lastName}";
    }

    // Returning a tuple - handy when I need to send back more than one value
    // without creating a whole new class just for that.
    private static (int min, int max) FindMinAndMax(int[] numbers)
    {
        int min = numbers[0];
        int max = numbers[0];

        foreach (int number in numbers)
        {
            if (number < min) min = number;
            if (number > max) max = number;
        }

        return (min, max);
    }

    private static char GetLetterGrade(int score)
    {
        if (score >= 90) return 'A';
        if (score >= 80) return 'B';
        if (score >= 70) return 'C';
        return 'F';
    }
}
