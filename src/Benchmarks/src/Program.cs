// Copyright (c) 2019-2026 ReactiveUI Association Incorporated. All rights reserved.
// ReactiveUI Association Incorporated licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using BenchmarkDotNet.Running;

namespace Splat.Benchmarks;

/// <summary>Class which hosts the main entry point into the application.</summary>
public static class Program
{
    /// <summary>The main entry point into the benchmarking application.</summary>
    /// <param name="args">Arguments from the command line.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
}
