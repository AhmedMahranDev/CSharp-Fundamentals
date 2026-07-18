// ============================================================
// 02 - Methods
// Entry point for the "Methods" section.
// ============================================================

namespace MethodsSection;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 02: Methods");
        Console.WriteLine("=================================================\n");

        Console.WriteLine(">>> Methods");
        MethodsBasics.Run();

        Console.WriteLine("\n>>> Parameters");
        Parameters.Run();

        Console.WriteLine("\n>>> ReturnValues");
        ReturnValues.Run();

        Console.WriteLine("\n>>> MethodOverloading");
        MethodOverloading.Run();

        Console.WriteLine("\n>>> Recursion");
        Recursion.Run();

        Console.WriteLine("\nDone with Section 02!");
    }
}
