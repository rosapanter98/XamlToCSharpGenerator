namespace XamlToCSharpGenerator.Core.Models;

public enum ResolvedValueKind
{
    Unknown = 0,
    Literal = 1,
    Binding = 2,
    TemplateBinding = 3,
    DynamicResourceBinding = 4,
    MarkupExtension = 5,
    RuntimeXamlFallback = 6,
    /// <summary>An already-provided value; do not parse, convert, or invoke it as another markup extension.</summary>
    ProvidedValue = 7,
    /// <summary>Text classified as literal; convert to the target type without interpreting markup.</summary>
    LiteralText = 8
}
