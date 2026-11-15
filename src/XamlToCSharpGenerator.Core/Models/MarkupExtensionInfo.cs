using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public readonly record struct MarkupExtensionArgument(
    string? Name,
    string Value,
    bool IsNamed,
    int Position)
{
    /// <summary>The trimmed lexical value before markup escape normalization; null for arguments constructed without source tokens.</summary>
    public string? RawValue { get; init; }
}

public readonly record struct MarkupExtensionInfo(
    string Name,
    ImmutableArray<string> PositionalArguments,
    ImmutableDictionary<string, string> NamedArguments,
    ImmutableArray<MarkupExtensionArgument> Arguments);
