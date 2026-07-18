// ============================================================
// 05 - Advanced C#
// Entry point for the "Advanced-CSharp" section.
// ============================================================

namespace AdvancedCSharp;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 05: Advanced C#");
        Console.WriteLine("=================================================\n");

        Console.WriteLine(">>> StructExample");
        StructExample.Run();

        Console.WriteLine("\n>>> EnumExample");
        EnumExample.Run();

        Console.WriteLine("\n>>> ExceptionHandling");
        ExceptionHandling.Run();

        Console.WriteLine("\n>>> FileHandling");
        FileHandling.Run();

        Console.WriteLine("\n>>> Generics");
        Generics.Run();

        Console.WriteLine("\n>>> Delegates");
        Delegates.Run();

        Console.WriteLine("\n>>> Events");
        EventsExample.Run();

        Console.WriteLine("\n>>> LinqBasics");
        LinqBasics.Run();

        Console.WriteLine("\nDone with Section 05!");
    }
}
