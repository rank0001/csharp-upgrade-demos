# .NET Framework Upgrade Presentation Kit

A comprehensive toolkit for advocating and demonstrating the benefits of upgrading from .NET Core 3.1 to modern .NET versions (8 and 10). This repository contains PowerPoint presentations, performance benchmarks, and hands-on C# language feature demos.

---

## Overview

This project helps you make a compelling case for .NET upgrades through:

- **Data-driven performance comparisons** using BenchmarkDotNet
- **Professional PowerPoint presentations** analyzing framework evolution
- **Live C# code demos** showcasing new language features
- **Ready-to-run benchmarks** that prove performance improvements

---

## Repository Structure

```
dot net upgrades presentation/
├── README.md                                    # This file
├── dotnet_framework_upgrade_analysis.pptx       # Comprehensive upgrade analysis presentation
├── dotnet-10-vs-3.1-csharp-evolution.pptx      # C# language evolution (.NET 3.1 → 10)
├── dotnet-8-vs-3.1-csharp-evolution.pptx       # C# language evolution (.NET 3.1 → 8)
├── benchmark-demo/                              # Performance benchmarking suite
│   ├── README.md                                # Detailed benchmark documentation
│   ├── DotNetBenchmarks.sln                     # Visual Studio solution
│   ├── run-benchmark.bat                        # Windows runner script
│   ├── run-benchmark.sh                         # Unix/Mac runner script
│   └── DotNetBenchmarks/                        # Benchmark project
│       ├── Program.cs
│       ├── DotNetBenchmarks.csproj
│       ├── Models/
│       └── Benchmarks/
│           ├── JsonSerializationBenchmark.cs
│           ├── LinqBenchmark.cs
│           ├── StringBenchmark.cs
│           ├── CollectionsBenchmark.cs
│           └── AsyncBenchmark.cs
└── new-changes-in-C#/                           # C# language features demo
    ├── NewChangesInCCharp.slnx
    └── CsharpChangesDemo/
        ├── CsharpChangesDemo.csproj
        ├── Program.cs                           # Main demo program
        ├── AliasDemo.cs
        ├── PersonWithInit.cs
        ├── PersonWithSetter.cs
        ├── Student.cs
        └── ThreadSafeCounter.cs
```

---

## Components

### 1. PowerPoint Presentations

Located in the root directory. Three presentation decks ready for use:

#### `dotnet_framework_upgrade_analysis.pptx`
Comprehensive analysis of upgrading from .NET Core 3.1 to modern .NET versions. Covers:
- Performance improvements
- Cost-benefit analysis
- Migration strategies
- Risk assessment

#### `dotnet-10-vs-3.1-csharp-evolution.pptx`
Detailed comparison of C# language features from .NET Core 3.1 to .NET 10:
- New language syntax
- Pattern matching enhancements
- Record types
- Init-only properties
- File-scoped namespaces
- And more...

#### `dotnet-8-vs-3.1-csharp-evolution.pptx`
Similar to above but focused on .NET 8 features and evolution.

---

### 2. Performance Benchmark Suite

Located in `benchmark-demo/`

A complete BenchmarkDotNet-based performance testing suite that compares .NET Core 3.1 vs .NET 8 vs .NET 10.

#### What It Tests:
- **JSON Serialization**: API performance (~2-3x faster in .NET 8/10)
- **LINQ Operations**: Query performance (20-50% improvement)
- **String Operations**: String manipulation efficiency
- **Collections**: List, Dictionary, HashSet operations
- **Async/Await**: Asynchronous programming overhead

#### How to Run:

```bash
cd benchmark-demo/DotNetBenchmarks

# Run all benchmarks
dotnet run -c Release

# Run specific category (faster)
dotnet run -c Release -- --filter "*Json*"
dotnet run -c Release -- --filter "*Linq*"

# Generate HTML report
dotnet run -c Release -- --filter "*Json*" --exporters html
```

#### Benchmark Results Location

**IMPORTANT**: After running benchmarks, results are saved in:

```
benchmark-demo/DotNetBenchmarks/BenchmarkDotNet.Artifacts/results/
```

This folder contains:
- HTML reports (if exported with `--exporters html`)
- Markdown summaries
- CSV data files
- Performance comparison charts

Refer to the detailed [benchmark-demo/README.md](benchmark-demo/README.md) for more information.

---

### 3. C# Language Features Demo

Located in `new-changes-in-C#/`

Live, runnable code examples demonstrating modern C# features:

#### Features Demonstrated:
- **Init-only properties** (`PersonWithInit.cs`)
- **Record types** (`Student.cs`)
- **Using aliases for types** (`AliasDemo.cs`)
- **Lock object improvements** (`ThreadSafeCounter.cs`)
- **Pattern matching**
- **File-scoped namespaces**
- And more in `Program.cs`

#### How to Run:

```bash
cd new-changes-in-C#/CsharpChangesDemo
dotnet run
```

The program will output examples of each language feature in action.

---

## Prerequisites

To run all components, you need:

### Required SDKs:
- .NET Core 3.1 SDK
- .NET 8 SDK
- .NET 10 SDK

Check installed SDKs:
```bash
dotnet --list-sdks
```

### Installation:

**Windows (winget):**
```powershell
winget install Microsoft.DotNet.SDK.3.1
winget install Microsoft.DotNet.SDK.8
winget install Microsoft.DotNet.SDK.10
```

**macOS (Homebrew):**
```bash
brew install dotnet@3.1
brew install dotnet@8
brew install dotnet@10
```

**Linux:**
See [Microsoft's .NET installation guide](https://learn.microsoft.com/en-us/dotnet/core/install/linux)

---

## Quick Start Guide

### For a Complete Presentation Demo:

1. **Start with the PowerPoint**
   - Open `dotnet_framework_upgrade_analysis.pptx`
   - Present the business case and technical benefits

2. **Run Live Benchmarks**
   ```bash
   cd benchmark-demo/DotNetBenchmarks
   dotnet run -c Release -- --filter "*Json*"
   ```
   - Show real-time performance comparisons
   - Point out the "Ratio" column (how much faster)
   - Highlight memory allocation improvements

3. **Demo C# Language Features**
   ```bash
   cd new-changes-in-C#/CsharpChangesDemo
   dotnet run
   ```
   - Show how code becomes cleaner and more maintainable
   - Open `Program.cs` to walk through examples

4. **Show Benchmark Results**
   - Navigate to `benchmark-demo/DotNetBenchmarks/BenchmarkDotNet.Artifacts/results/`
   - Open HTML reports to show detailed analysis

---

## Key Talking Points

### For Management:
- **Zero code changes needed** - Just upgrade the framework
- **2-3x faster performance** - Proven by industry-standard benchmarks
- **Lower cloud costs** - Faster code = fewer servers needed
- **Better developer experience** - Modern language features
- **Long-term support** - .NET Core 3.1 is EOL (End of Life)

### Technical Benefits:
- Significant performance improvements across all operations
- Reduced memory allocations
- Modern C# language features (records, init properties, pattern matching)
- Better async/await performance
- Improved JSON serialization (System.Text.Json)
- Span<T> and Memory<T> for high-performance scenarios

---

## Contributing

This is a presentation toolkit. Feel free to:
- Add more benchmark scenarios
- Include additional C# feature demos
- Update presentations with your organization's specific data
- Add your own performance measurements

---

## Resources

- [BenchmarkDotNet Documentation](https://benchmarkdotnet.org/)
- [.NET Performance Blog](https://devblogs.microsoft.com/dotnet/category/performance/)
- [What's New in .NET 8](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [What's New in .NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10)
- [C# Language Features](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/)

---

## License

This is a presentation and demonstration toolkit. Use freely for advocacy and educational purposes.

---

## Notes

- Always run benchmarks in **Release mode** (`-c Release`)
- Close other applications during benchmarking for accurate results
- Benchmark results vary by hardware, but ratios should be consistent
- The first benchmark run takes longer due to warmup iterations
