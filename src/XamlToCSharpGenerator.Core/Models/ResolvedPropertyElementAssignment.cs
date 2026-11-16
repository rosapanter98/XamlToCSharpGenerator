using System.Collections.Immutable;

namespace XamlToCSharpGenerator.Core.Models;

public sealed record ResolvedPropertyElementAssignment(
    string PropertyName,
    string? ClrPropertyOwnerTypeName,
    string? ClrPropertyTypeName,
    bool IsCollectionAdd,
    bool IsDictionaryMerge,
    ImmutableArray<ResolvedObjectNode> ObjectValues,
    int Line,
    int Column,
    ConditionalXamlExpression? Condition = null,
    ResolvedFrameworkPropertyPayload? FrameworkPayload = null,
    bool PreserveBindingValue = false,
    ImmutableArray<ResolvedCollectionAddInstruction> CollectionAddInstructions = default)
{
    /// <summary>Whether this wrapper has validated scalar text semantics instead of object-value semantics; false preserves the existing object path.</summary>
    public bool IsScalarText { get; init; }

    /// <summary>The typed scalar value; null with IsScalarText true represents a validated wrapper that makes no assignment.</summary>
    public ResolvedValueConversionResult? ScalarValue { get; init; }

    /// <summary>Whether the framework assigns a scalar property's ordinary object value before that value's initialization completes.</summary>
    public bool UseTopDownInitialization { get; init; }

    /// <summary>The CLR receiver type needed to access the selected member past a hiding declaration; null preserves ordinary receiver access.</summary>
    public string? ClrPropertyAccessTypeName { get; init; }

    /// <summary>The bound target for an admitted scalar object value; null preserves the existing object-value assignment policy.</summary>
    public ResolvedPropertyValueTarget? ScalarObjectTarget { get; init; }

    // Compatibility constructor retained while Avalonia call sites migrate.
    public ResolvedPropertyElementAssignment(
        string PropertyName,
        string? AvaloniaPropertyOwnerTypeName,
        string? AvaloniaPropertyFieldName,
        string? ClrPropertyOwnerTypeName,
        string? ClrPropertyTypeName,
        string? BindingPriorityExpression,
        bool IsCollectionAdd,
        bool IsDictionaryMerge,
        ImmutableArray<ResolvedObjectNode> ObjectValues,
        int Line,
        int Column,
        ConditionalXamlExpression? Condition = null,
        bool PreserveBindingValue = false,
        ImmutableArray<ResolvedCollectionAddInstruction> CollectionAddInstructions = default)
        : this(
            PropertyName,
            ClrPropertyOwnerTypeName,
            ClrPropertyTypeName,
            IsCollectionAdd,
            IsDictionaryMerge,
            ObjectValues,
            Line,
            Column,
            Condition,
            CreateCompatibilityPayload(
                AvaloniaPropertyOwnerTypeName,
                AvaloniaPropertyFieldName,
                BindingPriorityExpression),
            PreserveBindingValue,
            CollectionAddInstructions)
    {
    }

    public string? AvaloniaPropertyOwnerTypeName =>
        GetFrameworkPropertyOwnerTypeName(FrameworkProfileIds.Avalonia);

    public string? AvaloniaPropertyFieldName =>
        GetFrameworkPropertyFieldName(FrameworkProfileIds.Avalonia);

    public string? BindingPriorityExpression =>
        GetFrameworkValuePriorityExpression(FrameworkProfileIds.Avalonia);

    public string? GetFrameworkPropertyOwnerTypeName(string frameworkId)
    {
        if (FrameworkPayload is null || !FrameworkPayload.IsFramework(frameworkId))
        {
            return null;
        }

        return FrameworkPayload.PropertyOwnerTypeName;
    }

    public string? GetFrameworkPropertyFieldName(string frameworkId)
    {
        if (FrameworkPayload is null || !FrameworkPayload.IsFramework(frameworkId))
        {
            return null;
        }

        return FrameworkPayload.PropertyFieldName;
    }

    public string? GetFrameworkValuePriorityExpression(string frameworkId)
    {
        if (FrameworkPayload is null || !FrameworkPayload.IsFramework(frameworkId))
        {
            return null;
        }

        return FrameworkPayload.ValuePriorityExpression;
    }

    private static ResolvedFrameworkPropertyPayload? CreateCompatibilityPayload(
        string? propertyOwnerTypeName,
        string? propertyFieldName,
        string? valuePriorityExpression)
    {
        if (string.IsNullOrWhiteSpace(propertyOwnerTypeName) &&
            string.IsNullOrWhiteSpace(propertyFieldName) &&
            string.IsNullOrWhiteSpace(valuePriorityExpression))
        {
            return null;
        }

        return new ResolvedFrameworkPropertyPayload(
            FrameworkProfileIds.Avalonia,
            propertyOwnerTypeName,
            propertyFieldName,
            valuePriorityExpression);
    }
}
