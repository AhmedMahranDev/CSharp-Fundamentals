namespace OOP;

// ============================================================
// TOPIC: Inheritance
//
// Inheritance lets a class (the "derived" or "child" class)
// reuse the fields and methods of another class (the "base" or
// "parent" class), and then add its own extra behavior on top.
//
// Real-world example: Vehicle -> Car / Motorcycle
// ============================================================
public class Vehicle
{
    public string Brand;
    public int Year;

    public Vehicle(string brand, int year)
    {
        Brand = brand;
        Year = year;
    }

    public void StartEngine()
    {
        Console.WriteLine($"{Brand} ({Year}): Engine started.");
    }
}

// Car inherits everything Vehicle has, and adds its own field/method
public class Car : Vehicle
{
    public int NumberOfDoors;

    // "base(...)" calls the Vehicle constructor to set up the shared fields
    public Car(string brand, int year, int numberOfDoors) : base(brand, year)
    {
        NumberOfDoors = numberOfDoors;
    }

    public void OpenTrunk()
    {
        Console.WriteLine($"{Brand}'s trunk is now open.");
    }
}

// Motorcycle also inherits from Vehicle, but adds different extra behavior
public class Motorcycle : Vehicle
{
    public bool HasSidecar;

    public Motorcycle(string brand, int year, bool hasSidecar) : base(brand, year)
    {
        HasSidecar = hasSidecar;
    }

    public void PopWheelie()
    {
        Console.WriteLine($"{Brand} pops a wheelie!");
    }
}

public static class Inheritance
{
    public static void Run()
    {
        Car car = new Car("Toyota", 2022, 4);
        Motorcycle motorcycle = new Motorcycle("Yamaha", 2021, false);

        // Both Car and Motorcycle inherited StartEngine() from Vehicle
        car.StartEngine();
        motorcycle.StartEngine();

        // But each one also has its own unique behavior
        car.OpenTrunk();
        motorcycle.PopWheelie();
    }
}
