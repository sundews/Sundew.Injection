// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ModuleInitializer.cs" company="Sundews">
// Copyright (c) Sundews. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project root for full license information.
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace Sundew.Injection.IntegrationTests.Distinct;

using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using VerifyTests;

internal static class ModuleInitializer
{
    private static readonly Regex GeneratorVersionRegex = new("(?<prefix>\"Sundew\\.Injection\\.Generator\", \")[^\"]*\"", RegexOptions.Compiled);

    [ModuleInitializer]
    public static void Init()
    {
        VerifySourceGenerators.Initialize();

        // The generator writes its assembly version into GeneratedCodeAttribute, and CI builds it with the package version,
        // so the snapshots use a placeholder instead of the version.
        VerifierSettings.ScrubLinesWithReplace(line => GeneratorVersionRegex.Replace(line, "${prefix}{GeneratorVersion}\""));
    }
}