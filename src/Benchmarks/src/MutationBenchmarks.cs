// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>
/// Benchmarks for mutation operations: Register, RegisterConstant, RegisterLazySingleton.
/// These benchmarks create clean resolvers for each iteration to measure pure mutation cost.
/// </summary>
[SimpleJob(RuntimeMoniker.Net462)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[SimpleJob(RuntimeMoniker.NativeAot10_0, id: nameof(RuntimeMoniker.NativeAot10_0))]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
public class MutationBenchmarks
{
    /// <summary>The resolver under test.</summary>
    private IMutableDependencyResolver _resolver = null!;

    /// <summary>Gets or sets the resolver used by the benchmark.</summary>
    [ParamsAllValues]
    public ResolverType Resolver { get; set; }

    /// <summary>Gets or sets the mutation count used by the benchmark.</summary>
    [Params(BenchmarkConstants.SmallMutationCount, BenchmarkConstants.MediumMutationCount, BenchmarkConstants.LargeMutationCount)]
    public int MutationCount { get; set; }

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
        (_resolver as IDisposable)?.Dispose();
        GlobalGenericFirstDependencyResolver.Clear();
    }

    /// <summary>Measures the register generic scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("Register", "Generic")]
    public void RegisterGeneric()
    {
        for (var i = 0; i < MutationCount; i++)
        {
            _resolver.Register(static () => new ViewModel());
        }
    }

    /// <summary>Measures the register type scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("Register", "Type")]
    public void RegisterType()
    {
        for (var i = 0; i < MutationCount; i++)
        {
            _resolver.Register(static () => new ViewModel(), typeof(ViewModel));
        }
    }

    /// <summary>Measures the register with contract scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("Register", "WithContract")]
    public void RegisterWithContract()
    {
        for (var i = 0; i < MutationCount; i++)
        {
            _resolver.Register(static () => new ViewModel(), BenchmarkConstants.Contract1);
        }
    }

    /// <summary>Measures the register constant scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("RegisterConstant")]
    public void RegisterConstant()
    {
        for (var i = 0; i < MutationCount; i++)
        {
            _resolver.RegisterConstant(new ViewModel());
        }
    }

    /// <summary>Measures the register lazy singleton scenario.</summary>
    [Benchmark]
    [BenchmarkCategory("RegisterLazySingleton")]
    public void RegisterLazySingleton()
    {
        for (var i = 0; i < MutationCount; i++)
        {
            _resolver.RegisterLazySingleton(static () => new ViewModel());
        }
    }
}
