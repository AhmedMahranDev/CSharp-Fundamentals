namespace AdvancedCSharp;

// ============================================================
// TOPIC: Generics
//
// Generics let me write a class or method that works with ANY
// type, decided when it's actually used - without writing the
// same logic over and over for int, string, double, etc.
// List<T> and Dictionary<TKey, TValue> are generics I already
// used earlier in this repo!
// ============================================================

// A generic class: works with whatever type T is chosen at usage time
public class Box<T>
{
    private T _item;

    public Box(T item)
    {
        _item = item;
    }

    public T GetItem()
    {
        return _item;
    }

    public void SetItem(T newItem)
    {
        _item = newItem;
    }
}

public static class Generics
{
    public static void Run()
    {
        // The same Box<T> class works for completely different types
        Box<int> intBox = new Box<int>(42);
        Box<string> stringBox = new Box<string>("Hello Generics");

        Console.WriteLine($"intBox contains: {intBox.GetItem()}");
        Console.WriteLine($"stringBox contains: {stringBox.GetItem()}");

        // A generic method - notice <T> right after the method name
        Console.WriteLine($"GetLastItem on int array: {GetLastItem(new int[] { 1, 2, 3 })}");
        Console.WriteLine($"GetLastItem on string array: {GetLastItem(new string[] { "a", "b", "c" })}");

        // Generic constraint example: T must be a value type (struct)
        Console.WriteLine($"AreEqual(5, 5): {AreEqual(5, 5)}");
        Console.WriteLine($"AreEqual(5, 9): {AreEqual(5, 9)}");
    }

    // A generic method that works with an array of any type T
    private static T GetLastItem<T>(T[] items)
    {
        return items[items.Length - 1];
    }

    // "where T : struct" restricts this method to value types only (int, double, bool...)
    private static bool AreEqual<T>(T first, T second) where T : struct
    {
        return first.Equals(second);
    }
}
