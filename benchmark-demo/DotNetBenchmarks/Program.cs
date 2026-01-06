using BenchmarkDotNet.Running;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Reports;
using DotNetBenchmarks.Benchmarks;

namespace DotNetBenchmarks;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("  .NET Performance Benchmark Suite");
        Console.WriteLine("  Comparing .NET Core 3.1 vs .NET 8 vs .NET 10");
        Console.WriteLine("==============================================");
        Console.WriteLine();

        // Run all benchmarks with a nice configuration
        var config = DefaultConfig.Instance
            .WithSummaryStyle(SummaryStyle.Default.WithRatioStyle(BenchmarkDotNet.Columns.RatioStyle.Percentage));

        // You can run specific benchmarks or all of them
        if (args.Length > 0 && args[0] == "--quick")
        {
            // Quick demo - just JSON benchmark
            BenchmarkRunner.Run<JsonSerializationBenchmark>(config);
        }
        else
        {
            // Full benchmark suite
            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
        }
    }
}
