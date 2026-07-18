namespace OOP;

// ============================================================
// TOPIC: Constructors
//
// A constructor is a special method that runs automatically
// when an object is created with "new". It's the perfect place
// to set up the initial state of an object so it's never left
// half-configured.
//
// Real-world example: BankAccount
// ============================================================
public class BankAccount
{
    public string OwnerName;
    public string AccountNumber;
    public double Balance;

    // Default constructor - used when I don't have all the details yet
    public BankAccount()
    {
        OwnerName = "Unknown";
        AccountNumber = "0000-0000";
        Balance = 0;
    }

    // Parameterized constructor - the one I actually use most of the time,
    // because it forces every account to start with real values.
    public BankAccount(string ownerName, string accountNumber, double initialDeposit)
    {
        OwnerName = ownerName;
        AccountNumber = accountNumber;
        Balance = initialDeposit;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposited {amount} EGP. New balance: {Balance} EGP.");
    }
}

public static class Constructors
{
    public static void Run()
    {
        // Using the default constructor
        BankAccount emptyAccount = new BankAccount();
        Console.WriteLine($"Empty account owner: {emptyAccount.OwnerName}, balance: {emptyAccount.Balance}");

        // Using the parameterized constructor
        BankAccount ahmedAccount = new BankAccount("Ahmed", "EG-10023", 500);
        Console.WriteLine($"{ahmedAccount.OwnerName}'s starting balance: {ahmedAccount.Balance} EGP");

        ahmedAccount.Deposit(250);
    }
}
