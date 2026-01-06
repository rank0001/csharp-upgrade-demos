# .NET Performance Benchmark Suite
## Comparing .NET Core 3.1 vs .NET 8 vs .NET 10

This benchmark suite demonstrates real-world performance differences between .NET versions using [BenchmarkDotNet](https://benchmarkdotnet.org/).

---

## 📋 Prerequisites

You need all three .NET SDKs installed:

```bash
# Check installed SDKs
dotnet --list-sdks

# Install if needed (Windows - winget)
winget install Microsoft.DotNet.SDK.3.1
winget install Microsoft.DotNet.SDK.8
winget install Microsoft.DotNet.SDK.10

# Install if needed (macOS - brew)
brew install dotnet@3.1
brew install dotnet@8
brew install dotnet@10

# Install if needed (Linux - Ubuntu/Debian)
# See: https://learn.microsoft.com/en-us/dotnet/core/install/linux
```

---

## 🚀 Quick Start

### Option 1: Run All Benchmarks (Full Demo - ~15-20 minutes)
```bash
cd DotNetBenchmarks
dotnet run -c Release
# Then select which benchmark to run (0 for all)
```

### Option 2: Run Specific Benchmark (Faster)
```bash
# JSON Serialization (most impressive results)
dotnet run -c Release -- --filter "*Json*"

# LINQ Operations
dotnet run -c Release -- --filter "*Linq*"

# String Operations  
dotnet run -c Release -- --filter "*String*"

# Collections
dotnet run -c Release -- --filter "*Collections*"

# Async/Await
dotnet run -c Release -- --filter "*Async*"
```

### Option 3: Export Results to HTML Report
```bash
dotnet run -c Release -- --filter "*Json*" --exporters html
# Results will be in BenchmarkDotNet.Artifacts/results/
```

---

## 📊 What Each Benchmark Tests

### 1. JSON Serialization (`JsonSerializationBenchmark`)
**Why it matters:** Every API serializes/deserializes JSON. Faster JSON = faster API responses.

| Test | Description |
|------|-------------|
| Serialize Single Object | Convert one customer object to JSON |
| Deserialize Single Object | Parse JSON back to object |
| Serialize 100 Objects | Bulk serialization |
| Deserialize 100 Objects | Bulk deserialization |
| Round-trip | Serialize then deserialize |

**Expected improvement:** .NET 8 is ~2-3x faster than .NET 3.1

---

### 2. LINQ Operations (`LinqBenchmark`)
**Why it matters:** LINQ is used everywhere - filtering, sorting, grouping data.

| Test | Description |
|------|-------------|
| Where + Select | Filter and transform data |
| OrderBy + Take | Sort and get top N items |
| GroupBy + Aggregate | Group data and calculate averages |
| Complex Query | Real-world multi-step query |
| Any + FirstOrDefault | Check existence and find item |

**Expected improvement:** 20-50% faster in .NET 8/10

---

### 3. String Operations (`StringBenchmark`)
**Why it matters:** String operations are everywhere - logs, formatting, parsing.

| Test | Description |
|------|-------------|
| String Concatenation | The slow way (+ operator) |
| StringBuilder | The proper way |
| String.Join | Joining arrays |
| String Interpolation | Modern $"..." syntax |
| Contains/Replace/Split | Common string methods |

**Expected improvement:** 10-30% faster, less memory allocation

---

### 4. Collections (`CollectionsBenchmark`)
**Why it matters:** Lists, Dictionaries, HashSets are the backbone of any app.

| Test | Description |
|------|-------------|
| List.Add | Adding items to a list |
| Dictionary.TryGetValue | Looking up values |
| HashSet.Contains | Checking if item exists |
| Array.Copy | Copying arrays |
| Span<T> Operations | Modern memory-efficient operations |

**Expected improvement:** 15-40% faster

---

### 5. Async/Await (`AsyncBenchmark`)
**Why it matters:** All modern APIs use async - database, HTTP, file I/O.

| Test | Description |
|------|-------------|
| Simple async/await | Basic async operation |
| ValueTask | Optimized for sync completion |
| Multiple awaits | Sequential async calls |
| Task.WhenAll | Parallel async operations |

**Expected improvement:** Reduced overhead in .NET 8/10

---

## 📈 Sample Results (What to Expect)

```
BenchmarkDotNet v0.14.0

| Method                    | Runtime       |      Mean | Ratio | Allocated |
|-------------------------- |-------------- |----------:|------:|----------:|
| Serialize Single Object   | .NET Core 3.1 |  1,245 ns |  1.00 |     856 B |
| Serialize Single Object   | .NET 8.0      |    489 ns |  0.39 |     424 B |
| Serialize Single Object   | .NET 10.0     |    412 ns |  0.33 |     392 B |
|                           |               |           |       |           |
| Deserialize Single Object | .NET Core 3.1 |  1,892 ns |  1.00 |   1,240 B |
| Deserialize Single Object | .NET 8.0      |    756 ns |  0.40 |     648 B |
| Deserialize Single Object | .NET 10.0     |    623 ns |  0.33 |     592 B |
```

**Reading the results:**
- **Mean**: Average time per operation (lower is better)
- **Ratio**: Compared to baseline (0.39 = 61% faster)
- **Allocated**: Memory used (lower is better)

---

## 🎯 Tips for Manager Presentation

### Key Talking Points:

1. **"Zero code changes required"**
   - These improvements come just from upgrading the .NET version
   - Your existing code automatically runs faster

2. **"Real-world operations"**
   - JSON: Every API call
   - LINQ: Every database query
   - Collections: Every data operation

3. **"Lower cloud costs"**
   - Faster = fewer server resources needed
   - Less memory = smaller containers
   - Quicker startup = better autoscaling

4. **"Industry-standard benchmarking"**
   - BenchmarkDotNet is used by Microsoft themselves
   - Results are statistically valid and reproducible

### Demo Script:
```bash
# 1. Show the benchmark running
dotnet run -c Release -- --filter "*Json*"

# 2. Point out the Ratio column
#    "See how .NET 8 is 2.5x faster? And .NET 10 is even better"

# 3. Point out the Allocated column
#    "We're also using 50% less memory"

# 4. Connect to business value
#    "This means our APIs respond faster and we need fewer servers"
```

---

## 📁 Project Structure

```
DotNetBenchmarks/
├── Program.cs                    # Entry point
├── DotNetBenchmarks.csproj      # Multi-target project file
├── Models/
│   └── Customer.cs              # Sample data models
└── Benchmarks/
    ├── JsonSerializationBenchmark.cs
    ├── LinqBenchmark.cs
    ├── StringBenchmark.cs
    ├── CollectionsBenchmark.cs
    └── AsyncBenchmark.cs
```

---

## ⚠️ Notes

1. **Always run in Release mode** (`-c Release`)
   - Debug mode doesn't represent real performance

2. **Close other applications** during benchmarking
   - Background apps can affect results

3. **Results vary by hardware**
   - Your numbers will differ, but ratios should be similar

4. **First run takes longer**
   - BenchmarkDotNet does warmup iterations

---

## 📚 Resources

- [BenchmarkDotNet Documentation](https://benchmarkdotnet.org/articles/overview.html)
- [.NET Performance Improvements Blog](https://devblogs.microsoft.com/dotnet/category/performance/)
- [What's New in .NET 8](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [What's New in .NET 10](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10)
