using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;
using System.Text;

namespace DotNetBenchmarks.Benchmarks;

/// <summary>
/// String Operations Benchmark
/// 

/// EXPECTED RESULTS:
/// - .NET 8/10 have optimized string handling
/// - StringBuilder and interpolation are faster
/// </summary>
[MemoryDiagnoser]
[RankColumn]
[SimpleJob(RuntimeMoniker.NetCoreApp31, baseline: true)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)]
public class StringBenchmark
{
    private string[] _words = null!;
    private string _longText = null!;
    private string _searchPattern = null!;

    [GlobalSetup]
    public void Setup()
    {
        _words = new[] { "Hello", "World", "This", "Is", "A", "Performance", "Test", "For", "String", "Operations" };
        _longText = string.Join(" ", Enumerable.Repeat("The quick brown fox jumps over the lazy dog.", 100));
        _searchPattern = "fox";
    }

    [Benchmark(Description = "String Concatenation (+ operator)")]
    public string StringConcatenation()
    {
        string result = "";
        foreach (var word in _words)
        {
            result = result + word + " ";
        }
        return result;
    }

    [Benchmark(Description = "StringBuilder")]
    public string StringBuilderConcat()
    {
        var sb = new StringBuilder();
        foreach (var word in _words)
        {
            sb.Append(word);
            sb.Append(' ');
        }
        return sb.ToString();
    }

    [Benchmark(Description = "String.Join")]
    public string StringJoin()
    {
        return string.Join(" ", _words);
    }

    [Benchmark(Description = "String Interpolation")]
    public string StringInterpolation()
    {
        var name = "John";
        var age = 30;
        var city = "New York";
        return $"Name: {name}, Age: {age}, City: {city}, Full: {name} is {age} years old and lives in {city}";
    }

    [Benchmark(Description = "String.Contains")]
    public bool StringContains()
    {
        return _longText.Contains(_searchPattern);
    }

    [Benchmark(Description = "String.Replace")]
    public string StringReplace()
    {
        return _longText.Replace("fox", "cat").Replace("dog", "mouse");
    }

    [Benchmark(Description = "String.Split + Process")]
    public int StringSplitProcess()
    {
        var words = _longText.Split(' ');
        return words.Count(w => w.Length > 3);
    }

    [Benchmark(Description = "String.ToLower + ToUpper")]
    public string StringCaseConversion()
    {
        return _longText.ToLower().ToUpper();
    }

    [Benchmark(Description = "String.Trim + Substring")]
    public string StringTrimSubstring()
    {
        var trimmed = _longText.Trim();
        return trimmed.Length > 100 ? trimmed.Substring(0, 100) : trimmed;
    }
}
