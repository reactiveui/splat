// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;

namespace Splat.Common.Test;

/// <summary>View Model Two.</summary>
[ExcludeFromCodeCoverage]
[SuppressMessage("Design", "SST1436:Add members to the type or remove it", Justification = "Distinct empty view-model type used as a DI registration/resolution target in tests.")]
public class ViewModelTwo;
