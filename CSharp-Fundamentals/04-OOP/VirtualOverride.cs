namespace OOP;

// ============================================================
// TOPIC: Virtual / Override
//
// "virtual" on a base class method means "child classes are
// allowed to replace this behavior if they want to".
// "override" in the child class is how they actually replace it.
//
// Real-world example: Employee -> Manager (different bonus rules)
// ============================================================
public class Worker
{
    public string Name;
    public double BaseSalary;

    public Worker(string name, double baseSalary)
    {
        Name = name;
        BaseSalary = baseSalary;
    }

    // "virtual" means this method CAN be overridden by a derived class
    public virtual double CalculateBonus()
    {
        return BaseSalary * 0.05; // regular workers get a 5% bonus
    }
}

public class Manager : Worker
{
    public int TeamSize;

    public Manager(string name, double baseSalary, int teamSize) : base(name, baseSalary)
    {
        TeamSize = teamSize;
    }

    // "override" replaces the base class version with this one
    public override double CalculateBonus()
    {
        // Managers get a 10% bonus, plus a small amount per team member
        return (BaseSalary * 0.10) + (TeamSize * 100);
    }
}

public static class VirtualOverride
{
    public static void Run()
    {
        Worker regularWorker = new Worker("Ahmed", 10000);
        Manager teamManager = new Manager("Sara", 15000, 6);

        Console.WriteLine($"{regularWorker.Name}'s bonus: {regularWorker.CalculateBonus()} EGP");
        Console.WriteLine($"{teamManager.Name}'s bonus: {teamManager.CalculateBonus()} EGP");
    }
}
