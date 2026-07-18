namespace MethodsSection;

// ============================================================
// TOPIC: Parameters
//
// Parameters let me pass data into a method so it can work
// with different values each time it's called.
// ============================================================
public static class Parameters
{
    public static void Run()
    {
        // Basic parameters
        Greet("Ahmed");
        Greet("Sara");

        // Multiple parameters
        int total = AddNumbers(5, 10);
        Console.WriteLine($"AddNumbers(5, 10) = {total}");

        // Optional parameters - if I don't pass a value, the default is used
        Greet2("Omar");
        Greet2("Omar", "Good morning");

        // Named arguments - useful when a method has several parameters
        // and I want to make the call clearer to read
        PrintOrderSummary(itemName: "Keyboard", quantity: 2, price: 350.0);

        // "params" lets me pass any number of arguments as an array
        double averageScore = CalculateAverage(85, 90, 78, 92);
        Console.WriteLine($"Average score: {averageScore}");
    }

    private static void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}!");
    }

    private static int AddNumbers(int firstNumber, int secondNumber)
    {
        return firstNumber + secondNumber;
    }

    // "greeting" has a default value, so it's optional when calling this method
    private static void Greet2(string name, string greeting = "Hello")
    {
        Console.WriteLine($"{greeting}, {name}!");
    }

    private static void PrintOrderSummary(string itemName, int quantity, double price)
    {
        double totalPrice = quantity * price;
        Console.WriteLine($"Order: {quantity}x {itemName} = {totalPrice} EGP");
    }

    // params double[] lets me call this with as many numbers as I want:
    // CalculateAverage(1, 2, 3) or CalculateAverage(1, 2, 3, 4, 5)
    private static double CalculateAverage(params double[] scores)
    {
        double sum = 0;
        foreach (double score in scores)
        {
            sum += score;
        }

        return sum / scores.Length;
    }
}
