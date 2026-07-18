// ============================================================
// 03 - Arrays & Strings
// Entry point for the "Arrays-Strings" section.
// ============================================================

namespace ArraysAndStrings;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 03: Arrays & Strings");
        Console.WriteLine("=================================================\n");

        Console.WriteLine(">>> Arrays");
        Arrays.Run();

        Console.WriteLine("\n>>> MultidimensionalArrays");
        MultidimensionalArrays.Run();

        Console.WriteLine("\n>>> Lists");
        Lists.Run();

        Console.WriteLine("\n>>> StringMethods");
        StringMethods.Run();

        Console.WriteLine("\nDone with Section 03!");
    }
}
