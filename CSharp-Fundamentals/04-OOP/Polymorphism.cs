namespace OOP;

// ============================================================
// TOPIC: Polymorphism
//
// "Polymorphism" means "many forms". In practice, it means I
// can treat different objects (Circle, Rectangle, Triangle) as
// their common base type (Shape), and calling the same method
// name gives different results depending on the actual object.
//
// This works together with virtual/override from the previous file.
// ============================================================
public class Shape
{
    public virtual double CalculateArea()
    {
        return 0;
    }

    public virtual string GetDescription()
    {
        return "A generic shape";
    }
}

public class Circle : Shape
{
    public double Radius;

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override string GetDescription()
    {
        return $"A circle with radius {Radius}";
    }
}

public class Rectangle : Shape
{
    public double Width;
    public double Height;

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public override string GetDescription()
    {
        return $"A rectangle {Width}x{Height}";
    }
}

public static class Polymorphism
{
    public static void Run()
    {
        // A single list can hold different shape types, because
        // they all share the same base class: Shape.
        List<Shape> shapes = new List<Shape>
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Circle(2)
        };

        // Even though I'm calling the SAME two methods on every item,
        // each object runs ITS OWN version of CalculateArea/GetDescription.
        // That's polymorphism in action.
        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetDescription()} -> Area: {shape.CalculateArea():F2}");
        }
    }
}
