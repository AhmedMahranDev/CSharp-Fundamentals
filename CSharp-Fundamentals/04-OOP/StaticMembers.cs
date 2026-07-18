namespace OOP;

// ============================================================
// TOPIC: Static Members
//
// "static" fields/methods belong to the CLASS itself, not to
// any single object. All objects of that class share the exact
// same static data. Useful for counters, shared settings, or
// utility methods that don't need object data.
//
// Real-world example: Student (with a shared enrollment counter)
// ============================================================
public class Student
{
    // Instance field - each Student object gets its own copy
    public string Name;

    // Static field - shared by ALL Student objects
    public static int TotalStudentsEnrolled = 0;

    public Student(string name)
    {
        Name = name;
        TotalStudentsEnrolled++; // every new student increases the shared counter
    }

    // Static method - called on the class itself, not on an object
    public static void PrintEnrollmentReport()
    {
        Console.WriteLine($"Total students enrolled so far: {TotalStudentsEnrolled}");
    }
}

// A fully static class - can never be instantiated, used purely
// as a container for reusable utility methods.
public static class MathHelper
{
    public static int Double(int number)
    {
        return number * 2;
    }

    public static bool IsPositive(int number)
    {
        return number > 0;
    }
}

public static class StaticMembers
{
    public static void Run()
    {
        Student student1 = new Student("Ahmed");
        Student student2 = new Student("Sara");
        Student student3 = new Student("Omar");

        // Notice: I access TotalStudentsEnrolled through the CLASS name,
        // not through student1/student2/student3.
        Student.PrintEnrollmentReport();

        // Using a static utility class
        Console.WriteLine($"MathHelper.Double(21) = {MathHelper.Double(21)}");
        Console.WriteLine($"MathHelper.IsPositive(-5) = {MathHelper.IsPositive(-5)}");
    }
}
