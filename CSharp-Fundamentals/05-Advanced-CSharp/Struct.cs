namespace AdvancedCSharp;

// ============================================================
// TOPIC: Struct
//
// A struct looks similar to a class, but it's a "value type"
// instead of a "reference type". That means when I copy a
// struct, I get an independent copy - not a shared reference.
// Structs are best for small, simple pieces of data.
//
// Real-world example: Point / Coordinates
// ============================================================
public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public double DistanceFromOrigin()
    {
        return Math.Sqrt(X * X + Y * Y);
    }
}

public static class StructExample
{
    public static void Run()
    {
        Point pointA = new Point(3, 4);
        Console.WriteLine($"Point A: ({pointA.X}, {pointA.Y})");
        Console.WriteLine($"Distance from origin: {pointA.DistanceFromOrigin()}");

        // Copying a struct creates a completely independent copy
        Point pointB = pointA;
        pointB.X = 100;

        Console.WriteLine($"Point A after copying to B and changing B.X: ({pointA.X}, {pointA.Y})");
        Console.WriteLine($"Point B: ({pointB.X}, {pointB.Y})");
        Console.WriteLine("Notice Point A did NOT change - structs copy by value, not by reference.");
    }
}
