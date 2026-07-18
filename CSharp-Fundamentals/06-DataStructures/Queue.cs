namespace DataStructures;

// ============================================================
// TOPIC: Queue
//
// A Queue is "First In, First Out" (FIFO) - the first item I add
// is the first one that comes out. Think of people waiting in a
// real-world line: whoever arrived first gets served first.
//
// Real-world example: Customer support ticket queue
// ============================================================
public static class QueueExample
{
    public static void Run()
    {
        Queue<string> supportTickets = new Queue<string>();

        // Enqueue: add an item to the back of the queue
        supportTickets.Enqueue("Ticket #1 - Login issue");
        supportTickets.Enqueue("Ticket #2 - Payment failed");
        supportTickets.Enqueue("Ticket #3 - App crashing");

        Console.WriteLine($"Tickets waiting: {supportTickets.Count}");

        // Peek: check the next item WITHOUT removing it
        Console.WriteLine($"Next ticket to handle (peek): {supportTickets.Peek()}");

        // Dequeue: remove and return the item at the front of the queue
        string handledTicket = supportTickets.Dequeue();
        Console.WriteLine($"Now handling: {handledTicket}");

        Console.WriteLine("Remaining tickets in queue:");
        foreach (string ticket in supportTickets)
        {
            Console.WriteLine($"  - {ticket}");
        }
    }
}
