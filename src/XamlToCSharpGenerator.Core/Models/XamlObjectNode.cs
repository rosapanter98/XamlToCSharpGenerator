using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public sealed record XamlObjectNode(
    string XmlNamespace,
    string XmlTypeName,
    string? Key,
    string? Name,
    string? FieldModifier,
    string? DataType,
    bool? CompileBindings,
    string? FactoryMethod,
    ImmutableArray<string> TypeArguments,
    string? ArrayItemType,
    ImmutableArray<XamlObjectNode> ConstructorArguments,
    string? TextContent,
    ImmutableArray<XamlPropertyAssignment> PropertyAssignments,
    ImmutableArray<XamlObjectNode> ChildObjects,
    ImmutableArray<XamlPropertyElement> PropertyElements,
    int Line,
    int Column,
    ConditionalXamlExpression? Condition = null,
    string? RawTextContent = null,
    bool? IsShared = null)
{
    /// <summary>Whether the nearest xml:space declaration selects preserve; false includes an explicit default reset.</summary>
    public bool PreserveWhitespace { get; init; }

    /// <summary>Lexical name origin and location; null for unnamed or synthetic nodes. Name retains its legacy merged value.</summary>
    public XamlNameDeclaration? NameDeclaration { get; init; }

    /// <summary>XML namespace bindings in scope at this element; null for synthetic nodes without scope metadata.</summary>
    public ImmutableDictionary<string, string>? XmlNamespaces { get; init; }
}
