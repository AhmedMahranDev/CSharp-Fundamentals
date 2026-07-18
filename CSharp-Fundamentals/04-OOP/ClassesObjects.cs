namespace OOP;

// ============================================================
// TOPIC: Classes & Objects
//
// A class is a blueprint that describes what data (fields) and
// behavior (methods) something has. An object is an actual
// "instance" created from that blueprint - each object has its
// own copy of the data.
//
// Real-world example: Employee
// ============================================================
public class Employee
{
    // Fields: the data every Employee object will hold
    public string Name;
    public string JobTitle;
    public double MonthlySalary;

    // A method that uses the object's own data
    public void PrintSummary()
    {
        Console.WriteLine($"{Name} works as a {JobTitle} and earns {MonthlySalary} EGP/month.");
    }

    public double CalculateYearlySalary()
    {
        return MonthlySalary * 12;
    }
}

public static class ClassesObjects
{
    public static void Run()
    {
        // Creating (instantiating) two separate Employee objects.
        // Each one has its own independent set of field values.
        Employee employee1 = new Employee();
        employee1.Name = "Ahmed";
        employee1.JobTitle = "Backend Developer";
        employee1.MonthlySalary = 15000;

        Employee employee2 = new Employee();
        employee2.Name = "Sara";
        employee2.JobTitle = "Frontend Developer";
        employee2.MonthlySalary = 14000;

        employee1.PrintSummary();
        employee2.PrintSummary();

        Console.WriteLine($"{employee1.Name}'s yearly salary: {employee1.CalculateYearlySalary()} EGP");
    }
}
