using CsharpChangesDemo;

public record Person(string FirstName, string LastName);
public record struct Point(int X, int Y);
public readonly record struct Vector(double X, double Y);

public static class StringExtension
{
    extension(string value)
    {
        // Now we can have a property
        public bool IsEmpty => string.IsNullOrEmpty(value);

        // And regular methods still work
        public string Truncate(int len) => value[..Math.Min(len, value.Length)];
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== .NET / C# Upgrade Demos ===\n");

        DemoRecords();
        DemoInitOnlySetters();
        DemoRecordStructs();
        DemoListPatterns();
        DemoNewLockType();
        DemoExtensionMemebers();
        DemoFieldKeyword();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static void DemoRecords()
    {
        Console.WriteLine("---- C# 9 Records Demo ----\n");

        var p1 = new Person("John", "Doe");
        var p2 = new Person("John", "Doe");
        var p3 = p1 with { FirstName = "Jane" };

        // Value-based equality
        Console.WriteLine("Value-based equality:");
        Console.WriteLine($"p1 == p2 : {p1 == p2}");
        Console.WriteLine($"ReferenceEquals(p1, p2): {ReferenceEquals(p1, p2)}\n");

        // Immutability
        Console.WriteLine("Immutability:");
        Console.WriteLine($"Original p1: {p1}");
        Console.WriteLine($"Copied p3 using 'with': {p3}\n");

        // Built-in ToString()
        Console.WriteLine("Auto-generated ToString():");
        Console.WriteLine(p1 + "\n");

        // Deconstruction
        Console.WriteLine("Deconstruction:");
        var (firstName, lastName) = p1;
        Console.WriteLine($"FirstName: {firstName}, LastName: {lastName}\n");

        Console.WriteLine("----------------------------\n");
    }

    static void DemoInitOnlySetters()
    {
        Console.WriteLine("---- C# 9 Init-only Setters Demo ----\n");

        // BEFORE (traditional setter)
        var oldPerson = new PersonWithSetter
        {
            Name = "John"
        };

        Console.WriteLine("Before (set):");
        Console.WriteLine($"Initial Name: {oldPerson.Name}");

        // This is allowed 
        oldPerson.Name = "Hacker";
        Console.WriteLine($"Modified Name later: {oldPerson.Name}\n");

        // AFTER (init-only setter)
        var newPerson = new PersonWithInit
        {
            Name = "John"
        };

        Console.WriteLine("After (init):");
        Console.WriteLine($"Initial Name: {newPerson.Name}");

        //This line will NOT compile — intentionally commented
        // newPerson.Name = "Jane";

        Console.WriteLine("Attempting to modify Name later results in a compile-time error.");

        Console.WriteLine("\n-----------------------------------\n");
    }

    static void DemoListPatterns()
    {
        Console.WriteLine("---- C# 11 List Patterns Demo ----\n");
        List<int> numbers = [1, 2, 3, 4, 5];

        var result = numbers switch
        {
            [1, 2, .., 5]
                => "Starts with 1, 2 and ends with 5",

            [var first, _, _, _, var last]
                => $"First: {first}, Last: {last}",

            [_, _]
                => "Exactly two elements",

            [] => "Empty",

            [..]
                => "At least one element",
            _
                => "Something else"
        };

        Console.WriteLine($"Array: [{string.Join(", ", numbers)}]");
        Console.WriteLine($"Pattern match result: {result}");

        Console.WriteLine("\nPattern explanations:");
        Console.WriteLine("[1, 2, .., 5]  -> Exact start & end match");
        Console.WriteLine("var x          -> Captures a value");
        Console.WriteLine("_              -> Discards a single element");
        Console.WriteLine("..             -> Slice (zero or more elements)");

        Console.WriteLine("\n---------------------------------\n");
    }

    static void DemoNewLockType()
    {
        Console.WriteLine("---- C# 13 New Lock Type Demo ----\n");

        // Simulate a shared resource (like a counter)
        int sharedCounter = 0;

        // old way 
        object oldLock = new object();
        lock (oldLock)
        {
            sharedCounter++;
            Console.WriteLine($"   Example: Counter incremented safely: {sharedCounter}");
        }

        Console.WriteLine();

        //new way
        Lock newLock = new Lock();
        lock (newLock)
        {
            sharedCounter++;
            Console.WriteLine($"   Example: Counter incremented safely: {sharedCounter}");
        }

        Console.WriteLine();

        // Real-world example: Thread-safe counter
        Console.WriteLine("📊 Real-world Example: Thread-Safe Counter");
        var counter = new ThreadSafeCounter();

        // Simulate multiple threads accessing the counter
        var tasks = new List<Task>();
        for (int i = 0; i < 5; i++)
        {
            tasks.Add(Task.Run(() =>
            {
                for (int j = 0; j < 10; j++)
                {
                    counter.Increment();
                }
            }));
        }

        Task.WaitAll(tasks.ToList());
        Console.WriteLine($"   Final counter value: {counter.Value} (expected: 50)"); ;

        Console.WriteLine("\n---------------------------------\n");
    }

    static void DemoExtensionMemebers()
    {
        string name = "Hello";
        if (!name.IsEmpty) Console.WriteLine(name.Truncate(3));
    }

    static void DemoFieldKeyword()
    {
        Console.WriteLine("---- C# 14 'field' Keyword Demo ----\n");

        var person = new Student();

        Console.WriteLine($"Before setting: {person.Nickname}");

        person.Nickname = "Johnny";

        Console.WriteLine($"After setting: {person.Nickname}");
        Console.WriteLine("\n----------------------------------------");
    }

    static void DemoRecordStructs()
    {
        Console.WriteLine("---- C# 10 Record Structs Demo ----\n");

        // record struct = value type
        var p1 = new Point(10, 20);
        var p2 = new Point(10, 20);

        Console.WriteLine("Value-based equality (like records):");
        Console.WriteLine($"p1 == p2 : {p1 == p2}");
        Console.WriteLine($"Equals(p1, p2): {p1.Equals(p2)}\n");

        // Copy with 'with' expression (still works!)
        var p3 = p1 with { X = 99 };

        Console.WriteLine("Copy using 'with':");
        Console.WriteLine($"Original p1: {p1}");
        Console.WriteLine($"Copied  p3: {p3}\n");

        // Stack allocation demo (conceptual)
        Console.WriteLine("Value type behavior:");
        ModifyPoint(p1);
        Console.WriteLine($"After method call, p1 unchanged: {p1}\n");

        // Readonly record struct
        Console.WriteLine("Readonly record struct:");
        var v1 = new Vector(3.5, 4.5);
        Console.WriteLine($"Vector: {v1}");

        // This will NOT compile (immutability)
        // v1.X = 10;

        Console.WriteLine("Readonly ensures immutability + performance\n");

        Console.WriteLine("------------------------------------\n");
    }

    private static void ModifyPoint(Point p)
    {
        p.X = 500; // modifies local copy only
        Console.WriteLine($"Inside method (copy): {p}");
    }

}

