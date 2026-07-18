namespace AdvancedCSharp;

// ============================================================
// TOPIC: Events
//
// An event is built on top of a delegate. It lets one class
// "announce" that something happened, and any other part of the
// program can "subscribe" to react to it - without the announcing
// class needing to know who's listening.
//
// Real-world example: OrderProcessor raising an OrderShipped event
// ============================================================
public class OrderProcessor
{
    // Declaring an event using the built-in EventHandler<T> delegate pattern
    public event EventHandler<string>? OrderShipped;

    public void ShipOrder(string orderId)
    {
        Console.WriteLine($"Processing order {orderId}...");

        // Raising ("firing") the event - this notifies every subscriber.
        // The "?." makes sure we don't crash if nobody subscribed.
        OrderShipped?.Invoke(this, orderId);
    }
}

public static class EventsExample
{
    public static void Run()
    {
        OrderProcessor processor = new OrderProcessor();

        // Subscribing to the event with two different handlers.
        // Both will run automatically when the event fires.
        processor.OrderShipped += NotifyCustomer;
        processor.OrderShipped += LogShipment;

        processor.ShipOrder("ORD-2024-001");
    }

    private static void NotifyCustomer(object? sender, string orderId)
    {
        Console.WriteLine($"[Customer Notification] Order {orderId} has shipped!");
    }

    private static void LogShipment(object? sender, string orderId)
    {
        Console.WriteLine($"[Log] Shipment recorded for order {orderId} at {DateTime.Now:HH:mm:ss}");
    }
}
