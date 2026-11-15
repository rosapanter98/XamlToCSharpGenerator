namespace XamlToCSharpGenerator.Core.Models;

/// <summary>Preserves a lexical name candidate without deciding whether it is a framework runtime name.</summary>
/// <param name="Name">The authored x:Name or unqualified Name value.</param>
/// <param name="IsDirective">True for an explicit x:Name directive; false for an ordinary Name attribute.</param>
/// <param name="Line">The source line of the owning attribute.</param>
/// <param name="Column">The source column of the owning attribute.</param>
public sealed record XamlNameDeclaration(string Name, bool IsDirective, int Line, int Column);
