namespace Basics;

// ============================================================
// TOPIC: Operators
//
// Arithmetic:  +  -  *  /  %
// Comparison:  ==  !=  >  <  >=  <=
// Logical:     &&  ||  !
// Assignment:  =  +=  -=  *=  /=
// ============================================================
public static class Operators
{
    public static void Run()
    {
        int a = 10;
        int b = 3;

        // Arithmetic operators
        Console.WriteLine($"{a} + {b} = {a + b}");
        Console.WriteLine($"{a} - {b} = {a - b}");
        Console.WriteLine($"{a} * {b} = {a * b}");
        Console.WriteLine($"{a} / {b} = {a / b}");   // integer division -> 3 (decimals are dropped)
        Console.WriteLine($"{a} % {b} = {a % b}");   // remainder -> 1

        // Comparison operators (always return true/false)
        Console.WriteLine($"{a} > {b}  -> {a > b}");
        Console.WriteLine($"{a} == {b} -> {a == b}");
        Console.WriteLine($"{a} != {b} -> {a != b}");

        // Logical operators
        bool isAdult = true;
        bool hasId = false;
        Console.WriteLine($"isAdult && hasId -> {isAdult && hasId}"); // both must be true
        Console.WriteLine($"isAdult || hasId -> {isAdult || hasId}"); // at least one true
        Console.WriteLine($"!isAdult -> {!isAdult}");                 // flips the value

        // Assignment operators - shortcuts for updating a variable
        int score = 100;
        score += 20; // same as: score = score + 20
        Console.WriteLine($"score after += 20: {score}");
        score -= 30;
        Console.WriteLine($"score after -= 30: {score}");

        // Increment / decrement
        int counter = 0;
        counter++; // same as counter = counter + 1
        counter++;
        Console.WriteLine($"counter after two ++ : {counter}");

        // Small practical example: checking if a number is even
        int number = 17;
        bool isEven = number % 2 == 0;
        Console.WriteLine($"{number} is even? {isEven}");
    }
}
