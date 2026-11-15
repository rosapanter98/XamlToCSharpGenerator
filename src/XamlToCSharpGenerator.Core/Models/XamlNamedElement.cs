using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public sealed record XamlNamedElement(
    string Name,
    string XmlNamespace,
    string XmlTypeName,
    string? FieldModifier,
    int Line,
    int Column)
{
    /// <summary>XML namespace bindings used to resolve this named element's type arguments.</summary>
    public ImmutableDictionary<string, string>? XmlNamespaces { get; init; }

    /// <summary>Authored generic type arguments, resolved in the element's namespace scope.</summary>
    public ImmutableArray<string> TypeArguments { get; init; } = ImmutableArray<string>.Empty;
}
