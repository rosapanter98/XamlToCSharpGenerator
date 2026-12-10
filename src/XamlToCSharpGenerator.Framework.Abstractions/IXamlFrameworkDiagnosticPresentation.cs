using Microsoft.CodeAnalysis;
using XamlToCSharpGenerator.Core.Configuration;

namespace XamlToCSharpGenerator.Framework.Abstractions;

/// <summary>Optionally presents shared compiler diagnostics under a framework's public diagnostic contract.</summary>
public interface IXamlFrameworkDiagnosticPresentation
{
    /// <summary>
    /// Maps the final descriptor after severity policy is applied. Preserve its effective severity,
    /// message format, and diagnostic tags so the original message arguments remain valid.
    /// </summary>
    DiagnosticDescriptor MapDiagnosticDescriptor(DiagnosticDescriptor descriptor);

    /// <summary>Maps the displayed configuration message before the compiler adds the source prefix.</summary>
    string MapConfigurationMessage(XamlSourceGenConfigurationIssue issue);
}
