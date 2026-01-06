#!/bin/bash

echo "============================================"
echo "  .NET Performance Benchmark Suite"
echo "  Comparing .NET Core 3.1 vs .NET 8 vs .NET 10"
echo "============================================"
echo ""

cd DotNetBenchmarks

echo "Select benchmark to run:"
echo "  1. JSON Serialization (Recommended - Most visible difference)"
echo "  2. LINQ Operations"
echo "  3. String Operations"
echo "  4. Collections"
echo "  5. Async/Await"
echo "  6. ALL Benchmarks (Takes 15-20 minutes)"
echo "  7. Exit"
echo ""

read -p "Enter your choice (1-7): " choice

case $choice in
    1)
        echo "Running JSON Serialization Benchmark..."
        dotnet run -c Release -- --filter "*Json*"
        ;;
    2)
        echo "Running LINQ Benchmark..."
        dotnet run -c Release -- --filter "*Linq*"
        ;;
    3)
        echo "Running String Operations Benchmark..."
        dotnet run -c Release -- --filter "*String*"
        ;;
    4)
        echo "Running Collections Benchmark..."
        dotnet run -c Release -- --filter "*Collections*"
        ;;
    5)
        echo "Running Async/Await Benchmark..."
        dotnet run -c Release -- --filter "*Async*"
        ;;
    6)
        echo "Running ALL Benchmarks (this will take a while)..."
        dotnet run -c Release
        ;;
    7)
        exit 0
        ;;
    *)
        echo "Invalid choice. Please run again."
        ;;
esac

echo ""
echo "Benchmark complete! Results are in BenchmarkDotNet.Artifacts folder."
