namespace OOP;

// ============================================================
// TOPIC: Encapsulation
//
// Encapsulation means hiding an object's internal data (making
// it "private") and only allowing controlled access through
// public methods or properties. This protects the object from
// being put into an invalid state from the outside.
//
// Real-world example: BankAccount (a safer version)
// ============================================================
public class SecureBankAccount
{
    // Private fields - can't be accessed directly from outside this class
    private double _balance;
    private readonly string _accountNumber;

    public string AccountNumber => _accountNumber;
    public double Balance => _balance; // read-only from the outside

    public SecureBankAccount(string accountNumber, double initialBalance)
    {
        _accountNumber = accountNumber;
        _balance = initialBalance >= 0 ? initialBalance : 0;
    }

    // The only way to change the balance is through these controlled methods
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be positive.");
            return;
        }

        _balance += amount;
        Console.WriteLine($"Deposited {amount} EGP. Balance is now {_balance} EGP.");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdrawal amount must be positive.");
            return;
        }

        if (amount > _balance)
        {
            Console.WriteLine("Insufficient funds.");
            return;
        }

        _balance -= amount;
        Console.WriteLine($"Withdrew {amount} EGP. Balance is now {_balance} EGP.");
    }
}

public static class Encapsulation
{
    public static void Run()
    {
        SecureBankAccount account = new SecureBankAccount("EG-99871", 1000);

        // I can't do "account._balance = 999999999;" from here - it's private.
        // I have to go through the methods that protect the account's rules.
        account.Deposit(500);
        account.Withdraw(200);
        account.Withdraw(10000); // will be rejected - not enough funds

        Console.WriteLine($"Final balance: {account.Balance} EGP");
    }
}
