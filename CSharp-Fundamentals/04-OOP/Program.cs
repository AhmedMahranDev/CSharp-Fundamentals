// ============================================================
// 04 - Object-Oriented Programming (OOP)
// Entry point for the "OOP" section.
//
// This is the biggest section in the repo because OOP is the
// core of how C# programs are usually built. Each pillar of
// OOP (Encapsulation, Inheritance, Polymorphism, Abstraction)
// gets its own file with a real-world example.
// ============================================================

namespace OOP;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=================================================");
        Console.WriteLine(" C# FUNDAMENTALS - Section 04: OOP");
        Console.WriteLine("=================================================\n");

        Console.WriteLine(">>> ClassesObjects");
        ClassesObjects.Run();

        Console.WriteLine("\n>>> Constructors");
        Constructors.Run();

        Console.WriteLine("\n>>> Properties");
        Properties.Run();

        Console.WriteLine("\n>>> Encapsulation");
        Encapsulation.Run();

        Console.WriteLine("\n>>> Inheritance");
        Inheritance.Run();

        Console.WriteLine("\n>>> VirtualOverride");
        VirtualOverride.Run();

        Console.WriteLine("\n>>> Polymorphism");
        Polymorphism.Run();

        Console.WriteLine("\n>>> AbstractClasses");
        AbstractClasses.Run();

        Console.WriteLine("\n>>> Interfaces");
        Interfaces.Run();

        Console.WriteLine("\n>>> StaticMembers");
        StaticMembers.Run();

        Console.WriteLine("\nDone with Section 04!");
    }
}
