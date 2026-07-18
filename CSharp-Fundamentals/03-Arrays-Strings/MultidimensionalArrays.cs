namespace ArraysAndStrings;

// ============================================================
// TOPIC: Multidimensional Arrays
//
// A 2D array is like a grid (rows and columns) - useful for
// things like tables, matrices, or a tic-tac-toe board.
// C# also has "jagged arrays" (an array of arrays), which is
// useful when each row needs a different length.
// ============================================================
public static class MultidimensionalArrays
{
    public static void Run()
    {
        // A 2D array: 3 rows x 3 columns, representing seat numbers in a classroom
        int[,] classroomSeats = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

        Console.WriteLine("Classroom seating chart:");
        for (int row = 0; row < classroomSeats.GetLength(0); row++)
        {
            for (int col = 0; col < classroomSeats.GetLength(1); col++)
            {
                Console.Write($"{classroomSeats[row, col]:D2} ");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"Seat at row 1, col 2: {classroomSeats[1, 2]}");

        // A jagged array: each student can have a different number of grades
        int[][] studentGrades = new int[3][];
        studentGrades[0] = new int[] { 85, 90 };
        studentGrades[1] = new int[] { 70, 75, 80 };
        studentGrades[2] = new int[] { 95 };

        Console.WriteLine("\nStudent grades (jagged array):");
        for (int student = 0; student < studentGrades.Length; student++)
        {
            Console.Write($"  Student {student + 1}: ");
            Console.WriteLine(string.Join(", ", studentGrades[student]));
        }
    }
}
