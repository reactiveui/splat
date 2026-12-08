// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace Splat.Tests.ServiceLocation;

/// <summary>Property-based tests for <see cref="ModernDependencyResolver"/>.</summary>
[InheritsTests]
public sealed class ModernDependencyResolverPropertyTests : BaseDependencyResolverPropertyTests<ModernDependencyResolver>
{
    /// <summary>The operation code for registering a value.</summary>
    private const int RegisterOperation = 0;

    /// <summary>The operation code for removing the newest registration.</summary>
    private const int UnregisterCurrentOperation = 1;

    /// <summary>The operation code for removing every registration.</summary>
    private const int UnregisterAllOperation = 2;

    /// <summary>The number of distinct contracts, small enough that operations collide.</summary>
    private const int ContractCount = 3;

    /// <summary>The longest operation sequence generated.</summary>
    private const int LongestSequence = 25;

    /// <summary>Generates operation sequences as (operation, contract index) pairs.</summary>
    private static readonly Gen<(int Operation, int ContractIndex)[]> OperationsGen =
        Gen.Select(Gen.Int[RegisterOperation, UnregisterAllOperation], Gen.Int[0, ContractCount - 1]).Array[0, LongestSequence];

    /// <summary>Verifies a duplicate resolves what the original did at the moment of duplication, and later changes to either are invisible to the other.</summary>
    /// <param name="cancellationToken">A token that cancels the test.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task DuplicatesAreIndependentOfTheOriginal(CancellationToken cancellationToken) =>
        Gen.Select(OperationsGen, OperationsGen, OperationsGen).SampleAsync(async triple =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (before, afterOriginal, afterDuplicate) = triple;
            using var original = new ModernDependencyResolver();
            var originalModel = new List<string>?[ContractCount];
            ApplyAll(original, originalModel, before, 0);

            using var duplicate = original.Duplicate();
            var duplicateModel = originalModel.Select(static list => list is null ? null : new List<string>(list)).ToArray();
            await AssertMatchesAsync(duplicate, duplicateModel);

            ApplyAll(original, originalModel, afterOriginal, before.Length);
            ApplyAll(duplicate, duplicateModel, afterDuplicate, before.Length + afterOriginal.Length);

            await AssertMatchesAsync(original, originalModel);
            await AssertMatchesAsync(duplicate, duplicateModel);
        });

    /// <inheritdoc/>
    protected override ModernDependencyResolver GetDependencyResolver() => new();

    /// <summary>Applies the operations to the resolver and the model.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="model">The model, one list per contract.</param>
    /// <param name="operations">The operations.</param>
    /// <param name="firstId">The number used to label the first registered value.</param>
    private static void ApplyAll(ModernDependencyResolver resolver, List<string>?[] model, (int Operation, int ContractIndex)[] operations, int firstId)
    {
        for (var i = 0; i < operations.Length; i++)
        {
            var (operation, contractIndex) = operations[i];
            var contract = $"contract{contractIndex}";
            var list = model[contractIndex] ??= [];
            if (operation == RegisterOperation)
            {
                var value = $"value{firstId + i}";
                resolver.Register(() => value, contract);
                list.Add(value);
            }
            else if (operation == UnregisterCurrentOperation)
            {
                resolver.UnregisterCurrent<string>(contract);
                if (list.Count > 0)
                {
                    list.RemoveAt(list.Count - 1);
                }
            }
            else
            {
                resolver.UnregisterAll<string>(contract);
                list.Clear();
            }
        }
    }

    /// <summary>Asserts the resolver holds exactly what the model holds.</summary>
    /// <param name="resolver">The resolver.</param>
    /// <param name="model">The model, one list per contract.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    private static async Task AssertMatchesAsync(ModernDependencyResolver resolver, List<string>?[] model)
    {
        for (var contractIndex = 0; contractIndex < ContractCount; contractIndex++)
        {
            var expected = model[contractIndex] ?? [];
            var contract = $"contract{contractIndex}";
            await Assert.That(resolver.GetServices<string>(contract).SequenceEqual(expected)).IsTrue();
            await Assert.That(resolver.HasRegistration<string>(contract)).IsEqualTo(expected.Count > 0);
        }
    }
}
