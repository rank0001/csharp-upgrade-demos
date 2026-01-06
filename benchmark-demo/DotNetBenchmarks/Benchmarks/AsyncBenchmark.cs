using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace DotNetBenchmarks.Benchmarks;

/// <summary>
/// Async/Await Benchmark
/// 

/// EXPECTED RESULTS:
/// - .NET 8/10 have reduced async overhead
/// - ValueTask is more efficient
/// </summary>
[MemoryDiagnoser]
[RankColumn]
[SimpleJob(RuntimeMoniker.NetCoreApp31, baseline: true)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net90)]
public class AsyncBenchmark
{
    [Benchmark(Description = "Simple async/await")]
    public async Task<int> SimpleAsync()
    {
        return await ComputeAsync(42);
    }

    [Benchmark(Description = "ValueTask (sync completion)")]
    public async ValueTask<int> ValueTaskSync()
    {
        return await ComputeValueTaskSync(42);
    }

    [Benchmark(Description = "Multiple awaits in sequence")]
    public async Task<int> MultipleAwaits()
    {
        var a = await ComputeAsync(10);
        var b = await ComputeAsync(20);
        var c = await ComputeAsync(30);
        return a + b + c;
    }

    [Benchmark(Description = "Task.WhenAll (parallel)")]
    public async Task<int> ParallelAwaits()
    {
        var tasks = new[]
        {
            ComputeAsync(10),
            ComputeAsync(20),
            ComputeAsync(30),
            ComputeAsync(40),
            ComputeAsync(50)
        };
        
        var results = await Task.WhenAll(tasks);
        return results.Sum();
    }

    [Benchmark(Description = "Async enumerable iteration")]
    public async Task<int> AsyncEnumerable()
    {
        int sum = 0;
        await foreach (var item in GenerateNumbersAsync(100))
        {
            sum += item;
        }
        return sum;
    }

    // Helper methods
    private static Task<int> ComputeAsync(int input)
    {
        return Task.FromResult(input * 2);
    }

    private static ValueTask<int> ComputeValueTaskSync(int input)
    {
        return new ValueTask<int>(input * 2);
    }

    private static async IAsyncEnumerable<int> GenerateNumbersAsync(int count)
    {
        for (int i = 0; i < count; i++)
        {
            yield return i;
        }
        await Task.CompletedTask;
    }
}
