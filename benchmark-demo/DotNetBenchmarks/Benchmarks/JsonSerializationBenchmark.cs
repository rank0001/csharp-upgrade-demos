using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using System.Text.Json;
using DotNetBenchmarks.Models;

namespace DotNetBenchmarks.Benchmarks;

/// <summary>
/// JSON Serialization Benchmark
/// 

/// EXPECTED RESULTS:
/// - .NET 8 is ~2-3x faster than .NET Core 3.1
/// - .NET 10 is ~10-20% faster than .NET 8
/// </summary>
[MemoryDiagnoser]
[RankColumn]
[SimpleJob(RuntimeMoniker.NetCoreApp31, baseline: true)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)] // Use .NET 9 as proxy if .NET 10 not available
public class JsonSerializationBenchmark
{
    private Customer _customer = null!;
    private List<Customer> _customers = null!;
    private string _customerJson = null!;
    private string _customersJson = null!;
    private JsonSerializerOptions _options = null!;

    [GlobalSetup]
    public void Setup()
    {
        _customer = SampleDataFactory.CreateSampleCustomer();
        _customers = SampleDataFactory.CreateCustomerList(100);
        _customerJson = JsonSerializer.Serialize(_customer);
        _customersJson = JsonSerializer.Serialize(_customers);
        _options = new JsonSerializerOptions 
        { 
            PropertyNameCaseInsensitive = true,
            WriteIndented = false
        };
    }

    [Benchmark(Description = "Serialize Single Object")]
    public string SerializeSingleObject()
    {
        return JsonSerializer.Serialize(_customer);
    }

    [Benchmark(Description = "Deserialize Single Object")]
    public Customer? DeserializeSingleObject()
    {
        return JsonSerializer.Deserialize<Customer>(_customerJson);
    }

    [Benchmark(Description = "Serialize 100 Objects")]
    public string SerializeList()
    {
        return JsonSerializer.Serialize(_customers);
    }

    [Benchmark(Description = "Deserialize 100 Objects")]
    public List<Customer>? DeserializeList()
    {
        return JsonSerializer.Deserialize<List<Customer>>(_customersJson);
    }

    [Benchmark(Description = "Round-trip (Serialize + Deserialize)")]
    public Customer? RoundTrip()
    {
        var json = JsonSerializer.Serialize(_customer);
        return JsonSerializer.Deserialize<Customer>(json);
    }
}
