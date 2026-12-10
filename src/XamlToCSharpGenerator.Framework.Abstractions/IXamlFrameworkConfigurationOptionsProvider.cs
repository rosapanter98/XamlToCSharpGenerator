using Microsoft.CodeAnalysis.Diagnostics;

namespace XamlToCSharpGenerator.Framework.Abstractions;

/// <summary>
/// Optional framework mapping for the global analyzer options consumed by shared compiler configuration.
/// </summary>
public interface IXamlFrameworkConfigurationOptionsProvider
{
    /// <summary>
    /// Maps global analyzer options before the shared compiler resolves MSBuild settings and configuration precedence.
    /// Per-file analyzer options are read directly from the original provider.
    /// </summary>
    AnalyzerConfigOptions MapGlobalOptions(AnalyzerConfigOptions options);
}
