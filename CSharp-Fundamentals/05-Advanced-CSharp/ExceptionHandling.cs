namespace AdvancedCSharp;

// ============================================================
// TOPIC: Exception Handling
//
// try/catch lets the program deal with errors gracefully
// instead of crashing. "finally" always runs, whether an
// exception happened or not - great for cleanup code.
//
// Real-world example: dividing numbers and reading user-entered values
// ============================================================
public static class ExceptionHandling
{
    public static void Run()
    {
        // Basic try/catch
        try
        {
            int result = DivideNumbers(10, 0);
            Console.WriteLine($"Result: {result}");
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine($"Caught an error: {ex.Message}");
        }

        // Catching a more general exception, plus finally
        try
        {
            string? input = "abc"; // pretend this came from Console.ReadLine()
            int number = int.Parse(input);
            Console.WriteLine($"Parsed number: {number}");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"That wasn't a valid number: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("This 'finally' block always runs, error or not.");
        }

        // Throwing my own custom exception
        try
        {
            ValidateAge(-5);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Validation failed: {ex.Message}");
        }
    }

    private static int DivideNumbers(int a, int b)
    {
        return a / b; // this will throw a DivideByZeroException if b is 0
    }

    private static void ValidateAge(int age)
    {
        if (age < 0)
        {
            throw new ArgumentException("Age cannot be negative.");
        }

        Console.WriteLine($"Age {age} is valid.");
    }
}
