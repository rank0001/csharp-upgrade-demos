using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using System.Collections.Concurrent;

namespace DotNetBenchmarks.Benchmarks;

/// <summary>
/// Collections Benchmark
/// 

/// EXPECTED RESULTS:
/// - Dictionary and HashSet operations improved
/// - List operations slightly faster
/// </summary>
[MemoryDiagnoser]
[RankColumn]
[SimpleJob(RuntimeMoniker.NetCoreApp31, baseline: true)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)]
public class CollectionsBenchmark
{
    private List<int> _sourceList = null!;
    private Dictionary<int, string> _sourceDictionary = null!;
    private int[] _searchKeys = null!;

    [GlobalSetup]
    public void Setup()
    {
        _sourceList = Enumerable.Range(1, 10000).ToList();
        _sourceDictionary = _sourceList.ToDictionary(x => x, x => $"Value_{x}");
        
        var random = new Random(42);
        _searchKeys = Enumerable.Range(1, 1000).Select(_ => random.Next(1, 10000)).ToArray();
    }

    [Benchmark(Description = "List<T>.Add (10000 items)")]
    public List<int> ListAdd()
    {
        var list = new List<int>();
        for (int i = 0; i < 10000; i++)
        {
            list.Add(i);
        }
        return list;
    }

    [Benchmark(Description = "List<T>.Contains (1000 searches)")]
    public int ListContains()
    {
        int found = 0;
        foreach (var key in _searchKeys)
        {
            if (_sourceList.Contains(key))
                found++;
        }
        return found;
    }

    [Benchmark(Description = "Dictionary<K,V>.Add (10000 items)")]
    public Dictionary<int, string> DictionaryAdd()
    {
        var dict = new Dictionary<int, string>();
        for (int i = 0; i < 10000; i++)
        {
            dict.Add(i, $"Value_{i}");
        }
        return dict;
    }

    [Benchmark(Description = "Dictionary<K,V>.TryGetValue (1000 lookups)")]
    public int DictionaryLookup()
    {
        int found = 0;
        foreach (var key in _searchKeys)
        {
            if (_sourceDictionary.TryGetValue(key, out _))
                found++;
        }
        return found;
    }

    [Benchmark(Description = "HashSet<T>.Add (10000 items)")]
    public HashSet<int> HashSetAdd()
    {
        var set = new HashSet<int>();
        for (int i = 0; i < 10000; i++)
        {
            set.Add(i);
        }
        return set;
    }

    [Benchmark(Description = "HashSet<T>.Contains (1000 searches)")]
    public int HashSetContains()
    {
        var set = new HashSet<int>(_sourceList);
        int found = 0;
        foreach (var key in _searchKeys)
        {
            if (set.Contains(key))
                found++;
        }
        return found;
    }

    [Benchmark(Description = "Array Copy")]
    public int[] ArrayCopy()
    {
        var source = _sourceList.ToArray();
        var dest = new int[source.Length];
        Array.Copy(source, dest, source.Length);
        return dest;
    }

    [Benchmark(Description = "Span<T> Operations")]
    public int SpanOperations()
    {
        var array = _sourceList.ToArray();
        var span = array.AsSpan();
        
        int sum = 0;
        foreach (var item in span)
        {
            sum += item;
        }
        return sum;
    }
}
