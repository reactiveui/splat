// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>
/// Benchmarks for retrieval operations on an empty container.
/// These benchmarks measure the "fast path" performance when no registrations exist.
/// </summary>
[SimpleJob(RuntimeMoniker.Net462)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[SimpleJob(RuntimeMoniker.NativeAot10_0, id: nameof(RuntimeMoniker.NativeAot10_0))]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
public class EmptyRetrievalBenchmarks
{
    /// <summary>The resolver under test.</summary>
    private IDependencyResolver _resolver = null!;

    /// <summary>Gets or sets the resolver used by the benchmark.</summary>
    [ParamsAllValues]
    public ResolverType Resolver { get; set; }

    /// <summary>Gets or sets the iterations used by the benchmark.</summary>
    [Params(BenchmarkConstants.SmallIterations, BenchmarkConstants.MediumIterations, BenchmarkConstants.LargeIterations)]
    public int Iterations { get; set; }

    /// <summary>Creates the resolver and registers the services before the benchmark runs.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the resolver type is unknown.</exception>
    [IterationSetup]
    public void Setup() => _resolver = Resolver switch
        {
            ResolverType.Global => new GlobalGenericFirstDependencyResolver(),
            ResolverType.Instance => new InstanceGenericFirstDependencyResolver(),

            // ModernDependencyResolver needs to be instantiated.
            ResolverType.Modern => new ModernDependencyResolver(),
            _ => throw new InvalidOperationException($"Unknown resolver type: {Resolver}"),
        };

    /// <summary>Disposes the resolver after the benchmark runs.</summary>
    [IterationCleanup]
    public void Cleanup()
    {
        _resolver?.Dispose();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Measures the get service empty miss scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("Empty", "Miss")]
    public void GetServiceEmptyMiss()
    {
        // Because the container is empty, this hits the fast path (e.g. HasAnyRegistrations check)
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService<ViewModel>();
        }
    }
}
