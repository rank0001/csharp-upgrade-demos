@echo off
echo ============================================
echo   .NET Performance Benchmark Suite
echo   Comparing .NET Core 3.1 vs .NET 8 vs .NET 10
echo ============================================
echo.

cd /d "%~dp0DotNetBenchmarks"

echo Select benchmark to run:
echo   1. JSON Serialization (Recommended - Most visible difference)
echo   2. LINQ Operations
echo   3. String Operations
echo   4. Collections
echo   5. Async/Await
echo   6. ALL Benchmarks (Takes 15-20 minutes)
echo   7. Exit
echo.

set /p choice=Enter your choice (1-7): 

if "%choice%"=="1" (
    echo.
    echo Running JSON Serialization Benchmark...
    echo This will take 3-5 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0 -- --filter "*Json*"
) else if "%choice%"=="2" (
    echo.
    echo Running LINQ Benchmark...
    echo This will take 3-5 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0 -- --filter "*Linq*"
) else if "%choice%"=="3" (
    echo.
    echo Running String Operations Benchmark...
    echo This will take 3-5 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0 -- --filter "*String*"
) else if "%choice%"=="4" (
    echo.
    echo Running Collections Benchmark...
    echo This will take 3-5 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0 -- --filter "*Collections*"
) else if "%choice%"=="5" (
    echo.
    echo Running Async/Await Benchmark...
    echo This will take 3-5 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0 -- --filter "*Async*"
) else if "%choice%"=="6" (
    echo.
    echo Running ALL Benchmarks...
    echo This will take 15-20 minutes. Please wait...
    echo.
    dotnet run -c Release -f net10.0
) else if "%choice%"=="7" (
    exit /b 0
) else (
    echo Invalid choice. Please run again.
    pause
    exit /b 1
)

echo.
echo ============================================
echo   Benchmark complete!
echo   Results saved in: BenchmarkDotNet.Artifacts folder
echo ============================================
pause
