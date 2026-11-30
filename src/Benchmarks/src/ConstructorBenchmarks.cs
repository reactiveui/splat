// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Jobs;

namespace Splat.Benchmarks;

/// <summary>
/// Benchmarks for constructor-based bulk registration patterns.
/// These benchmarks measure the cost of resolver construction + bulk registration + disposal.
/// </summary>
[SimpleJob(RuntimeMoniker.Net462)]
[SimpleJob(RuntimeMoniker.Net80)]
[SimpleJob(RuntimeMoniker.Net10_0)]
[SimpleJob(RuntimeMoniker.NativeAot10_0, id: nameof(RuntimeMoniker.NativeAot10_0))]
[MemoryDiagnoser]
[MarkdownExporterAttribute.GitHub]
public class ConstructorBenchmarks
{
    /// <summary>Gets or sets the resolver used by the benchmark.</summary>
    [ParamsAllValues]
    public ResolverType Resolver { get; set; }

    /// <summary>Gets or sets the registration count used by the benchmark.</summary>
    [Params(BenchmarkConstants.MediumMutationCount, BenchmarkConstants.LargeMutationCount)]
    public int RegistrationCount { get; set; }

    /// <summary>Disposes the resolver after the benchmark runs.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [IterationCleanup]
    public void Cleanup() => GlobalGenericFirstDependencyResolver.Clear();

    /// <summary>Measures the bulk register constructor scenario.</summary>
    /// <exception cref="InvalidOperationException">Thrown when the resolver type is unknown.</exception>
    [Benchmark]
    [BenchmarkCategory("BulkRegister", "Constructor")]
    public void BulkRegisterConstructor()
    {
        IDependencyResolver resolver = Resolver switch
        {
            ResolverType.Global => new GlobalGenericFirstDependencyResolver(r =>
            {
                for (var i = 0; i < RegistrationCount; i++)
                {
                    r.Register(static () => new ViewModel());
                }
            }),
            ResolverType.Instance => new InstanceGenericFirstDependencyResolver(r =>
            {
                for (var i = 0; i < RegistrationCount; i++)
                {
                    r.Register(static () => new ViewModel());
                }
            }),
            ResolverType.Modern => new ModernDependencyResolver(),
            _ => throw new InvalidOperationException($"Unknown resolver type: {Resolver}"),
        };

        resolver.Dispose();
    }
}
