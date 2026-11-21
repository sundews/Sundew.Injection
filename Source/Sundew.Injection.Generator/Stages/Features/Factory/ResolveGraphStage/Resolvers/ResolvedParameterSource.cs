// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ResolvedParameterSource.cs" company="Sundews">
// Copyright (c) Sundews. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Sundew.Injection.Generator.Stages.Features.Factory.ResolveGraphStage.Resolvers;

using Sundew.Base.Collections.Immutable;
using Sundew.DiscriminatedUnions;
using Sundew.Injection.Generator.Stages.InjectionDefinitionStage;
using Sundew.Injection.Generator.TypeSystem;

/// <summary>
/// The result of resolving a parameter source. It is a struct union, because it is returned and consumed at once:
/// the two cases that are the rule are structs, so resolving allocates nothing, and the rare one stays a class, which keeps the union at four words.
/// </summary>
internal readonly partial struct ResolvedParameterSource
    : ICase<ResolvedParameterSource.Found>,
      ICase<ResolvedParameterSource.NotFound>,
      ICase<ResolvedParameterSource.NoExactMatch>
{
    internal readonly record struct Found(ParameterSource ParameterSource);

    internal readonly record struct NotFound(ParameterSource ProposedParameterSource);

    internal sealed record NoExactMatch(Type Type, string Name, ValueArray<ParameterSource> ParameterSources);
}