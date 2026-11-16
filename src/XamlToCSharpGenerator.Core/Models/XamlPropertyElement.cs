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
    /// <summary>Ordered XML-decoded text and CDATA runs; default identifies synthetic or legacy nodes without text-run metadata.</summary>
    public ImmutableArray<string> TextSegments { get; init; }

    /// <summary>Whether the nearest xml:space declaration selects preserve; false includes an explicit default reset.</summary>
    public bool PreserveWhitespace { get; init; }

    /// <summary>Whether the wrapper lexically declares any XML namespace, including a redundant declaration.</summary>
    public bool HasNamespaceDeclarations { get; init; }

    /// <summary>Wrapper attributes with source locations, excluding namespace declarations and ignored namespaces; default identifies nodes without this metadata.</summary>
    public ImmutableArray<XamlPropertyAssignment> Attributes { get; init; }

    /// <summary>XML namespace bindings in scope at this element; null for synthetic nodes without scope metadata.</summary>
    public ImmutableDictionary<string, string>? XmlNamespaces { get; init; }
}
