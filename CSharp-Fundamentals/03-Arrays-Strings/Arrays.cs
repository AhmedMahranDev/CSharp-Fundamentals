namespace ArraysAndStrings;

// ============================================================
// TOPIC: Arrays
//
// An array stores a fixed number of values of the same type,
// one after another in memory. Once created, its size can't
// change - if I need a resizable collection, I use a List
// instead (see Lists.cs).
// ============================================================
public static class Arrays
{
    public static void Run()
    {
        // Declaring and filling an array in one line
        int[] examScores = { 88, 92, 76, 65, 99 };

        // Declaring first, then assigning values one by one
        string[] dayNames = new string[3];
        dayNames[0] = "Saturday";
        dayNames[1] = "Sunday";
        dayNames[2] = "Monday";

        // Arrays are zero-indexed: the first item is at index 0
        Console.WriteLine($"First exam score: {examScores[0]}");
        Console.WriteLine($"Last exam score: {examScores[examScores.Length - 1]}");

        // Looping through an array
        Console.WriteLine("All exam scores:");
        for (int i = 0; i < examScores.Length; i++)
        {
            Console.WriteLine($"  Score {i + 1}: {examScores[i]}");
        }

        Console.WriteLine("All day names (foreach):");
        foreach (string day in dayNames)
        {
            Console.WriteLine($"  {day}");
        }

        // Modifying an existing element
        examScores[2] = 80; // fixing the 76 to an 80
        Console.WriteLine($"Updated 3rd score: {examScores[2]}");

        // Some useful built-in helpers
        Array.Sort(examScores);
        Console.WriteLine("Sorted scores: " + string.Join(", ", examScores));

        int highestScore = examScores.Max();
        int lowestScore = examScores.Min();
        double averageScore = examScores.Average();
        Console.WriteLine($"Highest: {highestScore}, Lowest: {lowestScore}, Average: {averageScore:F2}");
    }
}
