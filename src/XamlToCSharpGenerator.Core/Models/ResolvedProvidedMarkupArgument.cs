using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

/// <summary>A semantically resolved, already-provided markup argument; no further literal conversion or extension evaluation is required.</summary>
/// <param name="Name">The named argument, or null for a positional constructor argument.</param>
/// <param name="ArgumentPath">The original argument ordinals from outermost to innermost markup, including named and positional arguments.</param>
/// <param name="ValueExpression">The strongly bound expression that supplies the argument value.</param>
public readonly record struct ResolvedProvidedMarkupArgument(
    string? Name,
    ImmutableArray<int> ArgumentPath,
    string ValueExpression);
