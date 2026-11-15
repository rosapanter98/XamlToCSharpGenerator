using Microsoft.CodeAnalysis;

namespace XamlToCSharpGenerator.Framework.Abstractions;

/// <summary>
/// Optional framework-owned catalog for diagnostics not defined by the shared compiler.
/// </summary>
/// <remarks>
/// Existing shared diagnostic IDs take precedence. Returning null retains the
/// compiler's unknown-diagnostic fallback; profiles need not implement this capability.
/// </remarks>
public interface IXamlFrameworkDiagnosticProvider
{
    /// <summary>
    /// Returns the descriptor for the requested ID, or null when it is not owned
    /// by this provider. Its message format must accept the diagnostic message
    /// as argument zero. Existing severity and location policies remain host-owned.
    /// </summary>
    DiagnosticDescriptor? GetDiagnosticDescriptor(string diagnosticId);
}
