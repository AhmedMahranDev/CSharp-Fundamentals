// ============================================================
// 01 - Basics
// This is the entry point for the "Basics" section.
// Each concept lives in its own file so it's easier to study
// and review one topic at a time (instead of one giant file).
// ============================================================

namespace Basics;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 01: Basics");
        Console.WriteLine("=================================================\n");

        // I'm calling each topic one by one so I can see all of them
        // run together, but I can also comment lines out and focus
        // on a single topic while I'm studying it.

        Console.WriteLine(">>> Variables");
        Variables.Run();

        Console.WriteLine("\n>>> DataTypes");
        DataTypes.Run();

        Console.WriteLine("\n>>> Operators");
        Operators.Run();

        Console.WriteLine("\n>>> Conditions");
        Conditions.Run();

        Console.WriteLine("\n>>> Loops");
        Loops.Run();

        Console.WriteLine("\n>>> InputOutput");
        Console.WriteLine("(InputOutput.Run() reads from the console, so it's commented out");
        Console.WriteLine(" by default. Uncomment the line below to try it yourself.)");
        // InputOutput.Run();

        Console.WriteLine("\nDone with Section 01!");
    }
}
