using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public sealed record ResolvedObjectNode(
    string? KeyExpression,
    string? Name,
    string TypeName,
    bool IsBindingObjectNode,
    string? FactoryExpression,
    ResolvedValueRequirements FactoryValueRequirements,
    bool UseServiceProviderConstructor,
    bool UseTopDownInitialization,
    ImmutableArray<ResolvedPropertyAssignment> PropertyAssignments,
    ImmutableArray<ResolvedPropertyElementAssignment> PropertyElementAssignments,
    ImmutableArray<ResolvedEventSubscription> EventSubscriptions,
    ImmutableArray<ResolvedObjectNode> Children,
    ResolvedChildAttachmentMode ChildAttachmentMode,
    string? ContentPropertyName,
    int Line,
    int Column,
    ConditionalXamlExpression? Condition = null,
    ImmutableArray<ResolvedCollectionAddInstruction> ChildAddInstructions = default,
    ResolvedObjectNodeSemanticFlags SemanticFlags = ResolvedObjectNodeSemanticFlags.None,
    string? ContentPropertyTypeName = null)
{
    /// <summary>Optional framework-owned assignment metadata for the resolved scalar content property; null preserves the framework's default content assignment policy.</summary>
    public ResolvedFrameworkPropertyPayload? ContentPropertyPayload { get; init; }

    /// <summary>The access modifier for a generated named-object field; null uses the framework default.</summary>
    public string? FieldModifier { get; init; }

    public bool HasSemantic(ResolvedObjectNodeSemanticFlags semanticFlag)
    {
        return (SemanticFlags & semanticFlag) == semanticFlag;
    }
}
