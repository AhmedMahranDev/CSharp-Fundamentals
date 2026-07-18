namespace DataStructures;

// ============================================================
// TOPIC: Stack
//
// A Stack is "Last In, First Out" (LIFO) - the last item I add
// is the first one that comes out. Think of a stack of plates:
// I add plates on top, and I take plates off the top too.
//
// Real-world example: Undo history in a text editor
// ============================================================
public static class StackExample
{
    public static void Run()
    {
        Stack<string> undoHistory = new Stack<string>();

        // Push: add an item to the top of the stack
        undoHistory.Push("Typed 'Hello'");
        undoHistory.Push("Typed 'Hello World'");
        undoHistory.Push("Deleted 'World'");

        Console.WriteLine($"Stack has {undoHistory.Count} action(s) recorded.");

        // Peek: look at the top item WITHOUT removing it
        Console.WriteLine($"Last action (peek): {undoHistory.Peek()}");

        // Pop: remove and return the top item - simulating an "Undo"
        string lastAction = undoHistory.Pop();
        Console.WriteLine($"Undo -> reverting: \"{lastAction}\"");

        Console.WriteLine("Remaining actions in undo history:");
        foreach (string action in undoHistory)
        {
            Console.WriteLine($"  - {action}");
        }
    }
}
