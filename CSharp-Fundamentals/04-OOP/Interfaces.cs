namespace OOP;

// ============================================================
// TOPIC: Interfaces
//
// An interface is a contract: it only lists WHAT methods/properties
// a class must have, not HOW they work. A class can implement
// multiple interfaces, which is something regular inheritance
// doesn't allow (a class can only have ONE base class).
//
// Real-world example: IPayable + Employee/Invoice
// ============================================================
public interface IPayable
{
    // No implementation here - just the contract
    double CalculatePayment();
}

public interface IPrintable
{
    void PrintDetails();
}

// SalariedEmployee implements BOTH interfaces
public class SalariedEmployee : IPayable, IPrintable
{
    public string Name;
    public double MonthlySalary;

    public SalariedEmployee(string name, double monthlySalary)
    {
        Name = name;
        MonthlySalary = monthlySalary;
    }

    public double CalculatePayment()
    {
        return MonthlySalary;
    }

    public void PrintDetails()
    {
        Console.WriteLine($"Employee: {Name}, Monthly Salary: {MonthlySalary} EGP");
    }
}

// Invoice also implements IPayable, but calculates payment very differently
public class Invoice : IPayable
{
    public string ClientName;
    public double Amount;
    public double TaxPercentage;

    public Invoice(string clientName, double amount, double taxPercentage)
    {
        ClientName = clientName;
        Amount = amount;
        TaxPercentage = taxPercentage;
    }

    public double CalculatePayment()
    {
        return Amount + (Amount * TaxPercentage / 100);
    }
}

public static class Interfaces
{
    public static void Run()
    {
        SalariedEmployee employee = new SalariedEmployee("Ahmed", 12000);
        Invoice invoice = new Invoice("Acme Corp", 5000, 14);

        // Because both classes implement IPayable, I can treat them
        // the same way here even though they're completely different classes.
        List<IPayable> paymentsToProcess = new List<IPayable> { employee, invoice };

        foreach (IPayable payment in paymentsToProcess)
        {
            Console.WriteLine($"Amount to pay: {payment.CalculatePayment()} EGP");
        }

        employee.PrintDetails();
    }
}
