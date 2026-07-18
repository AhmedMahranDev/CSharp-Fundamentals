namespace MethodsSection;

// ============================================================
// TOPIC: Method Overloading
//
// Overloading means having several methods with the SAME name
// but DIFFERENT parameters (different number or different types).
// C# picks the right one automatically based on how I call it.
// ============================================================
public static class MethodOverloading
{
    public static void Run()
    {
        // Each call below uses a different version of "Add"
        Console.WriteLine($"Add(2, 3) = {Add(2, 3)}");
        Console.WriteLine($"Add(2, 3, 4) = {Add(2, 3, 4)}");
        Console.WriteLine($"Add(2.5, 3.5) = {Add(2.5, 3.5)}");
        Console.WriteLine($"Add(\"Hello \", \"World\") = {Add("Hello ", "World")}");
    }

    // Version 1: two integers
    private static int Add(int firstNumber, int secondNumber)
    {
        return firstNumber + secondNumber;
    }

    // Version 2: three integers
    private static int Add(int firstNumber, int secondNumber, int thirdNumber)
    {
        return firstNumber + secondNumber + thirdNumber;
    }

    // Version 3: two decimals
    private static double Add(double firstNumber, double secondNumber)
    {
        return firstNumber + secondNumber;
    }

    // Version 4: two strings ("adding" here means joining them together)
    private static string Add(string firstText, string secondText)
    {
        return firstText + secondText;
    }
}
