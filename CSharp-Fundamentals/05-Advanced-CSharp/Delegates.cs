namespace AdvancedCSharp;

// ============================================================
// TOPIC: Delegates
//
// A delegate is a type that represents a reference to a method.
// It lets me pass methods around as if they were variables -
// storing them, passing them as parameters, or calling them
// later. This is the foundation that events (next file) build on.
// ============================================================

// Declaring a delegate type: any method matching this signature
// (takes an int, returns nothing) can be assigned to it.
public delegate void NotifyDelegate(string message);

public static class Delegates
{
    public static void Run()
    {
        // Assigning a method to a delegate variable
        NotifyDelegate notifier = SendEmailNotification;
        notifier("Your order has shipped!");

        // Delegates can be reassigned to a different method at any time
        notifier = SendSmsNotification;
        notifier("Your order has been delivered!");

        // "Multicast" delegate: combining more than one method with +=
        // Both methods will run when the delegate is called
        NotifyDelegate combinedNotifier = SendEmailNotification;
        combinedNotifier += SendSmsNotification;
        combinedNotifier("Reminder: your subscription renews tomorrow.");

        // Using Func<> and Action<> - built-in generic delegates,
        // so I don't always need to declare my own delegate type.
        Func<int, int, int> multiply = (a, b) => a * b;
        Console.WriteLine($"multiply(4, 5) = {multiply(4, 5)}");

        Action<string> printUpperCase = text => Console.WriteLine(text.ToUpper());
        printUpperCase("this will be shouted");
    }

    private static void SendEmailNotification(string message)
    {
        Console.WriteLine($"[Email] {message}");
    }

    private static void SendSmsNotification(string message)
    {
        Console.WriteLine($"[SMS] {message}");
    }
}
