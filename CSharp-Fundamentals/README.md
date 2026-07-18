# C# Fundamentals

This repository is my personal learning log while I work through the fundamentals of C#, on my way toward becoming a Full Stack Developer (.NET + React).

I'm organizing everything here topic by topic — each concept has its own small, focused project so I can go back and review any single idea without digging through one giant messy file. The code is intentionally kept simple and readable, the way I actually write it while learning, not auto-generated or overly clever.

## What this repository contains

The repo is split into 6 numbered sections, going roughly in the order I learned them. Every topic lives in its **own `.cs` file**, and each section is its own runnable console project.

```
CSharp-Fundamentals/
│
├── 01-Basics/                 Variables, data types, input/output, operators, conditions, loops
├── 02-Methods/                Methods, parameters, return values, overloading, recursion
├── 03-Arrays-Strings/         Arrays, multidimensional arrays, lists, string methods
├── 04-OOP/                    Classes/objects, constructors, properties, encapsulation,
│                              inheritance, virtual/override, polymorphism, abstract classes,
│                              interfaces, static members
├── 05-Advanced-CSharp/        Structs, enums, exception handling, file handling, generics,
│                              delegates, events, LINQ basics
└── 06-DataStructures/         Stack, Queue, LinkedList, Dictionary
```

## Topics covered

| Section | Topics |
|---|---|
| **01 - Basics** | Variables, Data Types, Input/Output, Operators, Conditions, Loops |
| **02 - Methods** | Methods, Parameters, Return Values, Method Overloading, Recursion |
| **03 - Arrays & Strings** | Arrays, Multidimensional Arrays, Lists, String Methods |
| **04 - OOP** | Classes & Objects, Constructors, Properties, Encapsulation, Inheritance, Virtual/Override, Polymorphism, Abstract Classes, Interfaces, Static Members |
| **05 - Advanced C#** | Struct, Enum, Exception Handling, File Handling, Generics, Delegates, Events, LINQ Basics |
| **06 - Data Structures** | Stack, Queue, LinkedList, Dictionary |

The **OOP section** is where I spent the most time, since it's the core of how real C# applications are structured. I used real-world style examples on purpose instead of abstract `Foo`/`Bar` names, for example:

- `Employee`, `BankAccount`, `Product` — Classes, Objects, Constructors, Properties
- `SecureBankAccount` — Encapsulation
- `Vehicle` → `Car` / `Motorcycle` — Inheritance
- `Worker` → `Manager` — Virtual/Override
- `Shape` → `Circle` / `Rectangle` — Polymorphism
- `Animal` → `Dog` / `Cat` — Abstract Classes
- `IPayable`, `IPrintable` → `SalariedEmployee`, `Invoice` — Interfaces
- `Student` — Static Members

## How to run the examples

Each section is a separate console app, so you can run them independently. You'll need the [.NET SDK](https://dotnet.microsoft.com/download) (version 8.0 or later) installed.

**Run a single section:**

```bash
cd 01-Basics
dotnet run
```

Repeat the same steps inside any of the other section folders (`02-Methods`, `03-Arrays-Strings`, `04-OOP`, `05-Advanced-CSharp`, `06-DataStructures`).

**Or open the whole thing in an IDE:**

Open `CSharp-Fundamentals.sln` in Visual Studio, Rider, or VS Code, pick which project to run/set as the startup project, and hit Run.

Inside each `Program.cs`, every topic is called one after another so you can see the whole section run at once — but each topic also works as a standalone file. Feel free to comment lines in/out in `Program.cs` if you only want to focus on one topic at a time (this is exactly how I use it while studying).

## My learning progress

- [x] 01 - Basics
- [x] 02 - Methods
- [x] 03 - Arrays & Strings
- [x] 04 - OOP
- [x] 05 - Advanced C#
- [x] 06 - Data Structures
- [ ] Next up: ASP.NET Core Web API, Entity Framework Core, and building out full projects with a React front end

I'll keep updating this repo as I go through more advanced material. If you're learning C# too, feel free to fork it and use it as a reference or a checklist for your own journey.
