namespace OOP;

// ============================================================
// TOPIC: Abstract Classes
//
// An abstract class can't be instantiated directly (I can never
// write "new Animal()"). It exists only to be a base class for
// other classes, and it can force its children to implement
// certain methods using "abstract" (no body - just a signature).
//
// Real-world example: Animal -> Dog / Cat
// ============================================================
public abstract class Animal
{
    public string Name;

    public Animal(string name)
    {
        Name = name;
    }

    // Abstract method: no implementation here. Every class that
    // inherits from Animal MUST provide its own version.
    public abstract void MakeSound();

    // Regular (non-abstract) methods can still exist and be shared as-is
    public void Sleep()
    {
        Console.WriteLine($"{Name} is sleeping.");
    }
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Woof woof!");
    }
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override void MakeSound()
    {
        Console.WriteLine($"{Name} says: Meow!");
    }
}

public static class AbstractClasses
{
    public static void Run()
    {
        // This line would NOT compile if uncommented, because Animal is abstract:
        // Animal genericAnimal = new Animal("Generic"); 

        List<Animal> animals = new List<Animal>
        {
            new Dog("Rex"),
            new Cat("Whiskers")
        };

        foreach (Animal animal in animals)
        {
            animal.MakeSound(); // each animal makes its own sound
            animal.Sleep();     // but they share the same Sleep() behavior
        }
    }
}
