// ============================================================
// 06 - Data Structures
// Entry point for the "DataStructures" section.
// ============================================================

namespace DataStructures;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 06: Data Structures");
        Console.WriteLine("=================================================\n");

        Console.WriteLine(">>> StackExample");
        StackExample.Run();

        Console.WriteLine("\n>>> QueueExample");
        QueueExample.Run();

        Console.WriteLine("\n>>> LinkedListExample");
        LinkedListExample.Run();

        Console.WriteLine("\n>>> DictionaryExample");
        DictionaryExample.Run();

        Console.WriteLine("\nDone with Section 06!");
        Console.WriteLine("\nThat's the whole C# Fundamentals roadmap. On to the next project!");
    }
}
