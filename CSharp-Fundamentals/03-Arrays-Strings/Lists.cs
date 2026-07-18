namespace ArraysAndStrings;

// ============================================================
// TOPIC: Lists
//
// List<T> is like an array, but it can grow or shrink at
// runtime. It comes from System.Collections.Generic and is
// one of the most commonly used collections in C#.
// ============================================================
public static class Lists
{
    public static void Run()
    {
        // Creating a list of strings
        List<string> shoppingCart = new List<string>();

        // Adding items
        shoppingCart.Add("Laptop");
        shoppingCart.Add("Mouse");
        shoppingCart.Add("Keyboard");

        Console.WriteLine("Shopping cart:");
        foreach (string item in shoppingCart)
        {
            Console.WriteLine($"  - {item}");
        }

        // Lists can also be created with initial values right away
        List<int> favoriteNumbers = new List<int> { 7, 13, 21, 42 };

        // Removing an item
        shoppingCart.Remove("Mouse");
        Console.WriteLine($"\nCart after removing 'Mouse': {string.Join(", ", shoppingCart)}");

        // Checking if something exists
        bool hasKeyboard = shoppingCart.Contains("Keyboard");
        Console.WriteLine($"Cart contains 'Keyboard'? {hasKeyboard}");

        // Count and indexing work just like arrays
        Console.WriteLine($"Number of items in cart: {shoppingCart.Count}");
        Console.WriteLine($"First favorite number: {favoriteNumbers[0]}");

        // Sorting
        favoriteNumbers.Sort();
        Console.WriteLine($"Sorted favorite numbers: {string.Join(", ", favoriteNumbers)}");

        // A small practical example: filtering a list with LINQ
        List<int> allScores = new List<int> { 55, 88, 92, 40, 76, 63 };
        List<int> passingScores = allScores.Where(score => score >= 60).ToList();
        Console.WriteLine($"Passing scores (>= 60): {string.Join(", ", passingScores)}");
    }
}
