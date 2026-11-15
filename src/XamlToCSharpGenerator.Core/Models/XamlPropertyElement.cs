using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public sealed record XamlPropertyElement(
    string PropertyName,
    string XmlNamespace,
    ImmutableArray<XamlObjectNode> ObjectValues,
    int Line,
    int Column,
    ConditionalXamlExpression? Condition = null,
    string? TextContent = null,
    string? RawTextContent = null)
{
    /// <summary>XML namespace bindings in scope at this element; null for synthetic nodes without scope metadata.</summary>
    public ImmutableDictionary<string, string>? XmlNamespaces { get; init; }
}
