namespace DataStructures;

// ============================================================
// TOPIC: Dictionary
//
// A Dictionary<TKey, TValue> stores data as key-value pairs.
// Instead of finding an item by its position (like an array),
// I find it instantly by its unique key. Great for lookups.
//
// Real-world example: Storing product prices by product name
// ============================================================
public static class DictionaryExample
{
    public static void Run()
    {
        Dictionary<string, double> productPrices = new Dictionary<string, double>
        {
            { "Laptop", 25000 },
            { "Mouse", 350 },
            { "Keyboard", 700 }
        };

        // Adding a new key-value pair
        productPrices.Add("Monitor", 6000);

        // Accessing a value by its key
        Console.WriteLine($"Price of Laptop: {productPrices["Laptop"]} EGP");

        // Safely checking if a key exists before using it
        // (avoids a KeyNotFoundException crash)
        if (productPrices.TryGetValue("Headphones", out double headphonesPrice))
        {
            Console.WriteLine($"Price of Headphones: {headphonesPrice} EGP");
        }
        else
        {
            Console.WriteLine("Headphones are not in the price list.");
        }

        // Updating an existing value
        productPrices["Mouse"] = 300; // price dropped
        Console.WriteLine($"Updated Mouse price: {productPrices["Mouse"]} EGP");

        // Removing a key-value pair
        productPrices.Remove("Keyboard");

        // Looping through all key-value pairs
        Console.WriteLine("Full price list:");
        foreach (KeyValuePair<string, double> product in productPrices)
        {
            Console.WriteLine($"  {product.Key}: {product.Value} EGP");
        }

        Console.WriteLine($"Total number of products: {productPrices.Count}");
    }
}
