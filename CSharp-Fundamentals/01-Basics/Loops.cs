namespace Basics;

// ============================================================
// TOPIC: Loops
//
// for       -> when I know how many times to repeat
// while     -> repeats while a condition stays true
// do-while  -> like while, but always runs at least once
// foreach   -> loops through every item in a collection
// ============================================================
public static class Loops
{
    public static void Run()
    {
        // for loop
        Console.WriteLine("for loop (1 to 5):");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"  i = {i}");
        }

        // while loop
        Console.WriteLine("while loop (countdown from 3):");
        int countdown = 3;
        while (countdown > 0)
        {
            Console.WriteLine($"  {countdown}...");
            countdown--;
        }
        Console.WriteLine("  Liftoff!");

        // do-while loop - runs the body first, checks the condition after
        Console.WriteLine("do-while loop:");
        int attempts = 0;
        do
        {
            attempts++;
            Console.WriteLine($"  Attempt #{attempts}");
        } while (attempts < 2);

        // foreach loop - the easiest way to go through a collection
        Console.WriteLine("foreach loop over an array:");
        string[] students = { "Ahmed", "Sara", "Omar" };
        foreach (string student in students)
        {
            Console.WriteLine($"  Student: {student}");
        }

        // break and continue
        Console.WriteLine("Using break and continue (1 to 10):");
        for (int i = 1; i <= 10; i++)
        {
            if (i == 7)
            {
                break; // stop the loop completely once we hit 7
            }

            if (i % 2 == 0)
            {
                continue; // skip even numbers, go to the next iteration
            }

            Console.WriteLine($"  Odd number: {i}");
        }

        // Small practical example: sum of numbers from 1 to 100
        int sum = 0;
        for (int i = 1; i <= 100; i++)
        {
            sum += i;
        }
        Console.WriteLine($"Sum of 1 to 100 = {sum}");
    }
}
