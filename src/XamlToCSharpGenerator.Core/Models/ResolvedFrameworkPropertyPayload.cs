using System;
using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

/// <param name="BindingKind">Optional framework-owned lowering kind for preserved binding values.</param>
/// <param name="ProvidedMarkupArguments">Optional already-provided argument values, matched to original markup argument ordinal paths.</param>
public sealed record ResolvedFrameworkPropertyPayload(
    string FrameworkId,
    string? PropertyOwnerTypeName,
    string? PropertyFieldName,
    string? ValuePriorityExpression = null,
    string? BindingKind = null,
    ImmutableArray<ResolvedProvidedMarkupArgument> ProvidedMarkupArguments = default)
{
    /// <summary>Whether the framework adapter should assign through the bound property field instead of a CLR or attached setter; false retains its existing assignment policy.</summary>
    public bool UsePropertyFieldForAssignment { get; init; }

    /// <summary>The framework property's effective value type, independently of a CLR wrapper; null retains existing conversion metadata.</summary>
    public string? PropertyValueTypeName { get; init; }

    public bool IsFramework(string frameworkId)
    {
        return string.Equals(FrameworkId, frameworkId, StringComparison.Ordinal);
    }
}
