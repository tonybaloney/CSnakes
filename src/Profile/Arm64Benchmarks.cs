using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Environments;
using BenchmarkDotNet.Jobs;
using CSnakes.Runtime;
using CSnakes.Runtime.Python;
using System.Runtime.InteropServices;

namespace Profile;

/// <summary>
/// Arm64-specific performance benchmarks for Windows Arm64 Python interop.
/// These benchmarks validate performance characteristics and compare Arm64 vs x64 behavior.
/// </summary>
[MemoryDiagnoser]
[SimpleJob(RuntimeMoniker.Net10_0)]
[Config(typeof(Net11JobConfig))]
public class Arm64Benchmarks : BaseBenchmark
{
    private IArm64Benchmarks? mod;

    [GlobalSetup]
    public void Setup()
    {
        mod = Env.Arm64Benchmarks();
    }

    /// <summary>
    /// Benchmark Arm64 architecture detection performance
    /// </summary>
    [Benchmark]
    public string DetectArchitecture()
    {
        return mod!.DetectArchitecture();
    }

    /// <summary>
    /// Benchmark platform information retrieval on Arm64
    /// </summary>
    [Benchmark]
    public string GetPlatformInfo()
    {
        return mod!.GetPlatformInfo();
    }

    /// <summary>
    /// Test mathematical operations performance on Arm64
    /// </summary>
    [Benchmark]
    public double MathOperationsArm64()
    {
        return mod!.MathOperationsArm64();
    }

    /// <summary>
    /// Benchmark large data marshalling on Arm64
    /// </summary>
    [Benchmark]
    public int LargeDataMarshalling()
    {
        return (int)mod!.LargeDataMarshalling();
    }

    /// <summary>
    /// Test string processing performance on Arm64
    /// </summary>
    [Benchmark]
    public int StringProcessingArm64()
    {
        return (int)mod!.StringProcessingArm64();
    }

    /// <summary>
    /// Benchmark environment variable access on Arm64
    /// </summary>
    [Benchmark]
    public string EnvironmentAccess()
    {
        return mod!.EnvironmentAccess();
    }

    /// <summary>
    /// Test native module import performance (if available)
    /// </summary>
    [Benchmark]
    public string NativeModulePerformance()
    {
        return mod!.NativeModulePerformance();
    }

    /// <summary>
    /// Benchmark Python function call overhead on Arm64
    /// </summary>
    [Benchmark]
    public double FunctionCallOverhead()
    {
        return mod!.FunctionCallOverhead();
    }

    /// <summary>
    /// Test complex object creation and manipulation on Arm64
    /// </summary>
    [Benchmark]
    public int ComplexObjectManipulation()
    {
        return (int)mod!.ComplexObjectManipulation();
    }

    /// <summary>
    /// Benchmark runtime architecture detection
    /// </summary>
    [Benchmark]
    public string RuntimeArchitectureDetection()
    {
        var dotnetArch = RuntimeInformation.ProcessArchitecture.ToString();
        var osArch = RuntimeInformation.OSArchitecture.ToString();
        var pythonArch = mod!.RuntimeArchitectureDetection();

        return $"{dotnetArch}-{pythonArch}-{osArch}";
    }

    /// <summary>
    /// Test exception handling performance on Arm64
    /// </summary>
    [Benchmark]
    public int ExceptionHandlingPerformance()
    {
        return (int)mod!.ExceptionHandlingPerformance();
    }

    /// <summary>
    /// Test Arm64-specific optimizations and native performance
    /// </summary>
    [Benchmark]
    public string Arm64NativePerformance()
    {
        return mod!.Arm64NativePerformance();
    }
}

// BenchmarkDotNet 0.15.8 has no .NET 11 RuntimeMoniker; built-in support is planned for 0.16.0:
// - https://github.com/dotnet/BenchmarkDotNet/pull/2911
// - https://github.com/dotnet/BenchmarkDotNet/issues/3017
// TODO: Use the built-in .NET 11 RuntimeMoniker when upgrading to BenchmarkDotNet 0.16.0.
public class Net11JobConfig : ManualConfig
{
    public Net11JobConfig() =>
        AddJob(Job.Default.WithRuntime(CoreRuntime.CreateForNewVersion("net11.0", ".NET 11.0")));
}

/// <summary>
/// Arm64-specific configuration for benchmarks
/// </summary>
public class Arm64BenchmarkConfig : ManualConfig
{
    public Arm64BenchmarkConfig()
    {
        AddJob(Job.Default
            .WithRuntime(CoreRuntime.Core10_0)
            .WithPlatform(Platform.Arm64)
            .WithId("NET10-Arm64"));

        AddJob(Job.Default
            .WithRuntime(CoreRuntime.CreateForNewVersion("net11.0", ".NET 11.0"))
            .WithPlatform(Platform.Arm64)
            .WithId("NET11-Arm64"));
    }
}
