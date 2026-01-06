using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace DotNetBenchmarks.Benchmarks;

/// <summary>
/// LINQ Operations Benchmark
/// 

/// EXPECTED RESULTS:
/// - .NET 8/10 have significantly optimized LINQ
/// - Especially noticeable with large collections
/// </summary>
[MemoryDiagnoser]
[RankColumn]
[SimpleJob(RuntimeMoniker.NetCoreApp31, baseline: true)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)]
public class LinqBenchmark
{
    private List<int> _numbers = null!;
    private List<Person> _people = null!;

    // Using class instead of record for .NET Core 3.1 compatibility
    public class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public string Department { get; set; } = "";
        public decimal Salary { get; set; }

        public Person(string name, int age, string department, decimal salary)
        {
            Name = name;
            Age = age;
            Department = department;
            Salary = salary;
        }
    }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42); // Fixed seed for reproducibility
        
        _numbers = Enumerable.Range(1, 10000).Select(x => random.Next(1, 1000)).ToList();
        
        var departments = new[] { "Engineering", "Sales", "Marketing", "HR", "Finance" };
        var names = new[] { "John", "Jane", "Bob", "Alice", "Charlie", "Diana", "Eve", "Frank" };
        
        _people = Enumerable.Range(1, 5000)
            .Select(i => new Person(
                names[random.Next(names.Length)] + i,
                random.Next(22, 65),
                departments[random.Next(departments.Length)],
                random.Next(40000, 150000)
            ))
            .ToList();
    }

    [Benchmark(Description = "Where + Select")]
    public List<int> WhereSelect()
    {
        return _numbers
            .Where(x => x > 500)
            .Select(x => x * 2)
            .ToList();
    }

    [Benchmark(Description = "OrderBy + Take")]
    public List<int> OrderByTake()
    {
        return _numbers
            .OrderByDescending(x => x)
            .Take(100)
            .ToList();
    }

    [Benchmark(Description = "GroupBy + Aggregate")]
    public Dictionary<string, decimal> GroupByAggregate()
    {
        return _people
            .GroupBy(p => p.Department)
            .ToDictionary(
                g => g.Key,
                g => g.Average(p => p.Salary)
            );
    }

    [Benchmark(Description = "Complex Query (Filter + Sort + Group + Project)")]
    public List<object> ComplexQuery()
    {
        return _people
            .Where(p => p.Age >= 30 && p.Salary > 60000)
            .OrderBy(p => p.Department)
            .ThenByDescending(p => p.Salary)
            .GroupBy(p => p.Department)
            .Select(g => new { 
                Department = g.Key, 
                Count = g.Count(), 
                AvgSalary = g.Average(p => p.Salary),
                TopEarner = g.First().Name
            })
            .Cast<object>()
            .ToList();
    }

    [Benchmark(Description = "Any + FirstOrDefault")]
    public Person? AnyAndFirst()
    {
        if (_people.Any(p => p.Department == "Engineering" && p.Salary > 100000))
        {
            return _people.FirstOrDefault(p => p.Department == "Engineering" && p.Salary > 100000);
        }
        return null;
    }

    [Benchmark(Description = "Distinct + Count")]
    public int DistinctCount()
    {
        return _numbers.Distinct().Count();
    }
}
