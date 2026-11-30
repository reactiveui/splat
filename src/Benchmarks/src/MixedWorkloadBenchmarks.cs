// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>Benchmarks for mixed workload and edge case scenarios. Tests realistic usage patterns and boundary conditions.</summary>
[SimpleJob(RuntimeMoniker.Net462)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[SimpleJob(RuntimeMoniker.NativeAot10_0, id: nameof(RuntimeMoniker.NativeAot10_0))]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
public class MixedWorkloadBenchmarks
{
    /// <summary>The resolver under test.</summary>
    private IDependencyResolver _resolver = null!;

    /// <summary>Gets or sets the resolver used by the benchmark.</summary>
    [ParamsAllValues]
    public ResolverType Resolver { get; set; }

    /// <summary>Creates the resolver and registers the services before the benchmark runs.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the resolver type is unknown.</exception>
    [IterationSetup]
    public void Setup() => _resolver = Resolver switch
        {
            ResolverType.Global => new GlobalGenericFirstDependencyResolver(),
            ResolverType.Instance => new InstanceGenericFirstDependencyResolver(),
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

    /// <summary>Measures the mixed workload realistic scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("Mixed", "Realistic")]
    public void MixedWorkloadRealistic()
    {
        // Register various types
        for (var i = 0; i < BenchmarkConstants.MediumIterations; i++)
        {
            _resolver.Register(static () => new ViewModel());
            _resolver.Register(static () => new ViewModel(), BenchmarkConstants.Contract1);
            _resolver.RegisterConstant(new ViewModel());
            _resolver.RegisterLazySingleton(static () => new ViewModel());
        }

        // Resolve services
        for (var i = 0; i < BenchmarkConstants.ResolveIterations; i++)
        {
            _ = _resolver.GetService<ViewModel>();
            _ = _resolver.GetService<ViewModel>(BenchmarkConstants.Contract1);
            _ = _resolver.HasRegistration<ViewModel>();
        }

        // Enumerate all services
        for (var i = 0; i < BenchmarkConstants.MediumIterations; i++)
        {
            foreach (var _ in _resolver.GetServices<ViewModel>())
            {
                // Enumerate
            }
        }
    }
}
