namespace MethodsSection;

// ============================================================
// TOPIC: Recursion
//
// A recursive method is a method that calls itself to solve a
// smaller version of the same problem. Every recursive method
// needs:
//   1) A base case - where it stops calling itself.
//   2) A recursive case - where it calls itself with a smaller input.
//
// Without a base case, it would call itself forever and crash
// with a StackOverflowException.
// ============================================================
public static class Recursion
{
    public static void Run()
    {
        int number = 5;
        long factorial = Factorial(number);
        Console.WriteLine($"Factorial of {number} = {factorial}");

        int position = 7;
        long fibonacciValue = Fibonacci(position);
        Console.WriteLine($"Fibonacci number at position {position} = {fibonacciValue}");

        // Small practical example: counting down using recursion
        Console.WriteLine("Recursive countdown from 5:");
        CountDown(5);
    }

    // factorial(n) = n * (n-1) * (n-2) * ... * 1
    private static long Factorial(int n)
    {
        if (n <= 1)
        {
            return 1; // base case
        }

        return n * Factorial(n - 1); // recursive case
    }

    // Each Fibonacci number is the sum of the two before it: 0, 1, 1, 2, 3, 5, 8...
    private static long Fibonacci(int position)
    {
        if (position <= 1)
        {
            return position; // base case
        }

        return Fibonacci(position - 1) + Fibonacci(position - 2); // recursive case
    }

    private static void CountDown(int from)
    {
        if (from <= 0)
        {
            Console.WriteLine("  Done!");
            return; // base case
        }

        Console.WriteLine($"  {from}");
        CountDown(from - 1); // recursive case
    }
}
