namespace AdvancedCSharp;

// ============================================================
// TOPIC: Enum
//
// An enum defines a fixed set of named values. It makes code
// much more readable than using plain numbers or strings for
// things like statuses or categories.
//
// Real-world example: OrderStatus
// ============================================================
public enum OrderStatus
{
    Pending,     // 0
    Processing,  // 1
    Shipped,     // 2
    Delivered,   // 3
    Cancelled    // 4
}

public static class EnumExample
{
    public static void Run()
    {
        OrderStatus currentStatus = OrderStatus.Processing;

        Console.WriteLine($"Current order status: {currentStatus}");

        // Enums work great with switch statements
        string message = currentStatus switch
        {
            OrderStatus.Pending => "Your order has been received.",
            OrderStatus.Processing => "We're preparing your order.",
            OrderStatus.Shipped => "Your order is on its way!",
            OrderStatus.Delivered => "Your order has arrived.",
            OrderStatus.Cancelled => "This order was cancelled.",
            _ => "Unknown status."
        };
        Console.WriteLine(message);

        // Enums are backed by integers under the hood
        Console.WriteLine($"Numeric value of Shipped: {(int)OrderStatus.Shipped}");

        // Converting a string back into an enum value
        OrderStatus parsedStatus = Enum.Parse<OrderStatus>("Delivered");
        Console.WriteLine($"Parsed status: {parsedStatus}");
    }
}
