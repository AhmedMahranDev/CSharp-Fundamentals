namespace AdvancedCSharp;

// ============================================================
// TOPIC: LINQ Basics (Language Integrated Query)
//
// LINQ lets me query and transform collections (arrays, lists...)
// in a clean, readable way instead of writing manual loops for
// filtering, sorting, and projecting data.
// ============================================================
public class StudentRecord
{
    public string Name = string.Empty;
    public int Grade;
}

public static class LinqBasics
{
    public static void Run()
    {
        List<int> numbers = new List<int> { 5, 12, 8, 20, 3, 17, 9 };

        // Where: filtering
        var evenNumbers = numbers.Where(n => n % 2 == 0);
        Console.WriteLine($"Even numbers: {string.Join(", ", evenNumbers)}");

        // Select: transforming each item (projection)
        var doubledNumbers = numbers.Select(n => n * 2);
        Console.WriteLine($"Doubled numbers: {string.Join(", ", doubledNumbers)}");

        // OrderBy / OrderByDescending: sorting
        var sortedAscending = numbers.OrderBy(n => n);
        var sortedDescending = numbers.OrderByDescending(n => n);
        Console.WriteLine($"Sorted ascending: {string.Join(", ", sortedAscending)}");
        Console.WriteLine($"Sorted descending: {string.Join(", ", sortedDescending)}");

        // First / FirstOrDefault: getting a single matching item
        int firstOver10 = numbers.First(n => n > 10);
        Console.WriteLine($"First number over 10: {firstOver10}");

        // Any / All: checking conditions across the whole collection
        bool hasNumberOver100 = numbers.Any(n => n > 100);
        bool allPositive = numbers.All(n => n > 0);
        Console.WriteLine($"Has a number over 100? {hasNumberOver100}");
        Console.WriteLine($"Are all numbers positive? {allPositive}");

        // A more real-world example: querying a list of objects
        List<StudentRecord> students = new List<StudentRecord>
        {
            new StudentRecord { Name = "Ahmed", Grade = 88 },
            new StudentRecord { Name = "Sara", Grade = 95 },
            new StudentRecord { Name = "Omar", Grade = 62 },
            new StudentRecord { Name = "Laila", Grade = 74 }
        };

        var honorRollStudents = students
            .Where(s => s.Grade >= 85)
            .OrderByDescending(s => s.Grade)
            .Select(s => s.Name);

        Console.WriteLine($"Honor roll students: {string.Join(", ", honorRollStudents)}");

        double classAverage = students.Average(s => s.Grade);
        Console.WriteLine($"Class average grade: {classAverage:F1}");
    }
}
