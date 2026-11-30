// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>
/// Benchmarks for the ambient service-location entry points that sit in front of every resolution:
/// <c>AppLocator.Current</c>, <c>AppLocator.CurrentMutable</c> and <c>AppLocator.GetLocator()</c>.
/// The "WithinScope" variants measure the same accessors while a <c>WithResolver</c> scope is installed.
/// </summary>
[SimpleJob(RuntimeMoniker.Net10_0)]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
public class AppLocatorAccessBenchmarks : IDisposable
{
    /// <summary>The resolver under test.</summary>
    private InstanceGenericFirstDependencyResolver _scopedResolver = null!;

    /// <summary>Gets or sets the iterations used by the benchmark.</summary>
    [Params(BenchmarkConstants.LargeIterations)]
    public int Iterations { get; set; }

    /// <summary>Creates the resolver and registers the services before the benchmark runs.</summary>
    [GlobalSetup]
    public void Setup()
    {
        AppLocator.CurrentMutable.Register(static () => new ViewModel());

        _scopedResolver = new();
        _scopedResolver.Register(static () => new ViewModel());
    }

    /// <summary>Disposes the resolver after the benchmark runs.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [GlobalCleanup]
    public void Cleanup() => Dispose();

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Measures the current scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("Current")]
    public int Current()
    {
        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.Current is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the current mutable scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("CurrentMutable")]
    public int CurrentMutable()
    {
        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.CurrentMutable is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the get locator scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("GetLocator")]
    public int GetLocator()
    {
        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.GetLocator() is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the get service scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("GetService")]
    public int GetService()
    {
        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.GetService<ViewModel>() is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the current within resolver scope scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("Current", "WithinScope")]
    public int CurrentWithinResolverScope()
    {
        using var scope = _scopedResolver.WithResolver();

        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.Current is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the get service within resolver scope scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("GetService", "WithinScope")]
    public int GetServiceWithinResolverScope()
    {
        using var scope = _scopedResolver.WithResolver();

        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            accumulator += AppLocator.GetService<ViewModel>() is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Measures the with resolver enter and exit scenario.</summary>
    /// <returns>A value that keeps the measured work observable.</returns>
    [Benchmark]
    [BenchmarkCategory("WithResolver")]
    public int WithResolverEnterAndExit()
    {
        var accumulator = 0;
        for (var i = 0; i < Iterations; i++)
        {
            using var scope = _scopedResolver.WithResolver();
            accumulator += AppLocator.Current is null ? 0 : 1;
        }

        return accumulator;
    }

    /// <summary>Releases the resources used by the benchmark.</summary>
    /// <param name="disposing">A value indicating whether managed resources should be released.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _scopedResolver.Dispose();
        }
    }
}
