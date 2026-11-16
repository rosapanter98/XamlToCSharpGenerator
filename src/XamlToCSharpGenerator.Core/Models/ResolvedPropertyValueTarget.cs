namespace XamlToCSharpGenerator.Core.Models;

/// <summary>The bound assignment mechanism for a scalar object value.</summary>
public enum ResolvedPropertyValueTargetKind
{
    /// <summary>An instance CLR property with an accessible setter.</summary>
    ClrProperty = 0,

    /// <summary>An attached-property static setter with an exact two-parameter signature.</summary>
    StaticSetter = 1,

    /// <summary>A framework property assigned through its bound framework payload.</summary>
    FrameworkProperty = 2
}

/// <summary>Compile-time member identity for a scalar object assignment; framework adapters own its runtime projection.</summary>
/// <param name="Kind">The bound assignment mechanism.</param>
/// <param name="LookupTypeName">The schema lookup type, retaining the authored owner when qualified.</param>
/// <param name="DeclaringTypeName">The actual member's declaring type, used for an exact call or cast.</param>
/// <param name="MemberName">The instance property name or actual static setter method name.</param>
/// <param name="ValueTypeName">The bound property or setter value-parameter type.</param>
/// <param name="SetterTargetTypeName">The exact first parameter type; required only for StaticSetter.</param>
/// <param name="FrameworkPayload">The exact framework property owner and field; required only for FrameworkProperty.</param>
public sealed record ResolvedPropertyValueTarget(
    ResolvedPropertyValueTargetKind Kind,
    string LookupTypeName,
    string DeclaringTypeName,
    string MemberName,
    string ValueTypeName,
    string? SetterTargetTypeName = null,
    ResolvedFrameworkPropertyPayload? FrameworkPayload = null);