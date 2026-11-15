using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using XamlToCSharpGenerator.Core.Models;

namespace XamlToCSharpGenerator.Framework.Abstractions;

/// <summary>
/// Optional framework hook that makes XAML-declared type information available
/// in a semantic compilation before binding any document in the input snapshot.
/// </summary>
/// <remarks>
/// Added syntax is for semantic analysis only: the framework emitter remains
/// responsible for the actual generated declarations. Implementations must be
/// deterministic and retain the caller's syntax-tree options and references.
/// </remarks>
public interface IXamlCompilationAugmenter
{
    /// <summary>Returns the compilation used for semantic binding of this document set.</summary>
    Compilation PrepareCompilation(Compilation compilation, ImmutableArray<XamlDocumentModel> documents,
        CancellationToken cancellationToken);
}
