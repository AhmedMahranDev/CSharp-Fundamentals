namespace AdvancedCSharp;

// ============================================================
// TOPIC: File Handling
//
// System.IO gives me simple ways to read from and write to
// files on disk. Wrapping file operations in try/catch is
// important because a lot can go wrong (missing file, no
// permission, disk full, etc.).
// ============================================================
public static class FileHandling
{
    public static void Run()
    {
        // Using a temp folder path so this example works on any machine
        string filePath = Path.Combine(Path.GetTempPath(), "student_notes.txt");

        try
        {
            // Writing text to a file (this creates the file if it doesn't exist,
            // or overwrites it if it does)
            File.WriteAllText(filePath, "Day 1: Learned about variables and data types.\n");

            // Appending more text without erasing what's already there
            File.AppendAllText(filePath, "Day 2: Learned about loops and conditions.\n");

            Console.WriteLine($"Wrote notes to: {filePath}");

            // Reading the whole file back
            string fileContent = File.ReadAllText(filePath);
            Console.WriteLine("File content:");
            Console.WriteLine(fileContent);

            // Reading line by line
            string[] lines = File.ReadAllLines(filePath);
            Console.WriteLine($"The file has {lines.Length} line(s).");

            // Checking if a file exists before working with it
            if (File.Exists(filePath))
            {
                Console.WriteLine("Confirmed: the file exists on disk.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Something went wrong with the file: {ex.Message}");
        }
        finally
        {
            // Cleaning up the temp file so I don't leave junk on the disk
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("Cleaned up the temp file.");
            }
        }
    }
}
