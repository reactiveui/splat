// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>
/// Benchmarks for retrieval operations: GetService, GetServices, HasRegistration.
/// These benchmarks use realistic pre-populated data to measure read performance.
/// </summary>
[SimpleJob(RuntimeMoniker.Net462)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[SimpleJob(RuntimeMoniker.NativeAot10_0, id: nameof(RuntimeMoniker.NativeAot10_0))]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2263:Prefer generic overload when type is known", Justification = "Benchmarking generic vs non-generic")]
public class RetrievalBenchmarks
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
            ResolverType.Global => new GlobalGenericFirstDependencyResolver(static r =>
            {
                for (var i = 0; i < BenchmarkConstants.DataSetSize; i++)
                {
                    r.Register(static () => new ViewModel());
                }

                r.Register(static () => new ViewModel(), BenchmarkConstants.Contract1);
            }),
            ResolverType.Instance => new InstanceGenericFirstDependencyResolver(static r =>
            {
                for (var i = 0; i < BenchmarkConstants.DataSetSize; i++)
                {
                    r.Register(static () => new ViewModel());
                }

                r.Register(static () => new ViewModel(), BenchmarkConstants.Contract1);
            }),
            ResolverType.Modern => CreateModernResolver(),
            _ => throw new InvalidOperationException($"Unknown resolver type: {Resolver}"),
        };

    /// <summary>Disposes the resolver after the benchmark runs.</summary>
    [IterationCleanup]
    public void Cleanup()
    {
        _resolver?.Dispose();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Measures the get service generic hit scenario.</summary>
    [Benchmark(Baseline = true)]
    [BenchmarkCategory("GetService", "Generic", "Hit")]
    public void GetServiceGenericHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService<ViewModel>();
        }
    }

    /// <summary>Measures the get service generic miss scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetService", "Generic", "Miss")]
    public void GetServiceGenericMiss()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService<string>();
        }
    }

    /// <summary>Measures the get service type hit scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetService", "Type", "Hit")]
    public void GetServiceTypeHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService(typeof(ViewModel));
        }
    }

    /// <summary>Measures the get service contract hit scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetService", "Contract", "Hit")]
    public void GetServiceContractHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService<ViewModel>(BenchmarkConstants.Contract1);
        }
    }

    /// <summary>Measures the get service contract miss scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetService", "Contract", "Miss")]
    public void GetServiceContractMiss()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.GetService<ViewModel>("NonExistent");
        }
    }

    /// <summary>Measures the get services generic scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetServices", "Generic")]
    public void GetServicesGeneric()
    {
        for (var i = 0; i < Iterations; i++)
        {
            foreach (var _ in _resolver.GetServices<ViewModel>())
            {
                // Enumerate all
            }
        }
    }

    /// <summary>Measures the get services materialized scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetServices", "Materialized")]
    public void GetServicesMaterialized()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = new List<ViewModel>(_resolver.GetServices<ViewModel>());
        }
    }

    /// <summary>Measures the get services type scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetServices", "Type")]
    public void GetServicesType()
    {
        for (var i = 0; i < Iterations; i++)
        {
            foreach (var _ in _resolver.GetServices(typeof(ViewModel)))
            {
                // Enumerate all
            }
        }
    }

    /// <summary>Measures the get services contract scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("GetServices", "Contract")]
    public void GetServicesContract()
    {
        for (var i = 0; i < Iterations; i++)
        {
            foreach (var _ in _resolver.GetServices<ViewModel>(BenchmarkConstants.Contract1))
            {
                // Enumerate all
            }
        }
    }

    /// <summary>Measures the has registration generic hit scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("HasRegistration", "Generic", "Hit")]
    public void HasRegistrationGenericHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.HasRegistration<ViewModel>();
        }
    }

    /// <summary>Measures the has registration generic miss scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("HasRegistration", "Generic", "Miss")]
    public void HasRegistrationGenericMiss()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.HasRegistration<string>();
        }
    }

    /// <summary>Measures the has registration type hit scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("HasRegistration", "Type", "Hit")]
    public void HasRegistrationTypeHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.HasRegistration(typeof(ViewModel));
        }
    }

    /// <summary>Measures the has registration contract hit scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("HasRegistration", "Contract", "Hit")]
    public void HasRegistrationContractHit()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.HasRegistration<ViewModel>(BenchmarkConstants.Contract1);
        }
    }

    /// <summary>Measures the has registration contract miss scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("HasRegistration", "Contract", "Miss")]
    public void HasRegistrationContractMiss()
    {
        for (var i = 0; i < Iterations; i++)
        {
            _ = _resolver.HasRegistration<ViewModel>("NonExistent");
        }
    }

    /// <summary>Creates a modern resolver populated with the benchmark data set.</summary>
    /// <returns>The populated resolver.</returns>
    private static ModernDependencyResolver CreateModernResolver()
    {
        var resolver = new ModernDependencyResolver();
        for (var i = 0; i < BenchmarkConstants.DataSetSize; i++)
        {
            resolver.Register(static () => new ViewModel());
        }

        resolver.Register(static () => new ViewModel(), BenchmarkConstants.Contract1);
        return resolver;
    }
}
