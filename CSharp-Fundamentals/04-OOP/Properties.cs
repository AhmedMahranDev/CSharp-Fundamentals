namespace OOP;

// ============================================================
// TOPIC: Properties
//
// Properties look like fields from the outside, but they let
// me add logic when reading (get) or writing (set) a value.
// This is the standard C# way to expose an object's data safely.
//
// Real-world example: Product
// ============================================================
public class Product
{
    // Auto-property: C# generates the backing field for me.
    // Simple and common when there's no extra logic needed.
    public string Name { get; set; }

    // A property with validation logic in the setter.
    // Price can never be set to a negative number.
    private double _price;
    public double Price
    {
        get { return _price; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Price can't be negative. Setting it to 0 instead.");
                _price = 0;
            }
            else
            {
                _price = value;
            }
        }
    }

    // A read-only computed property - it doesn't store data itself,
    // it calculates a value every time it's read.
    public double PriceWithTax => Price * 1.14; // assuming 14% VAT

    public Product(string name, double price)
    {
        Name = name;
        Price = price; // this goes through the setter above, so validation applies
    }
}

public static class Properties
{
    public static void Run()
    {
        Product laptop = new Product("Laptop", 25000);
        Console.WriteLine($"{laptop.Name} price: {laptop.Price} EGP");
        Console.WriteLine($"{laptop.Name} price with tax: {laptop.PriceWithTax} EGP");

        // Trying to set an invalid price - the setter logic protects the object
        laptop.Price = -100;
        Console.WriteLine($"Price after trying to set -100: {laptop.Price}");
    }
}
