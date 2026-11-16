using System;

namespace XamlToCSharpGenerator.Core.Models;

[Flags]
public enum ResolvedObjectNodeSemanticFlags
{
    None = 0,
    RequiresBaseUriConstructor = 1 << 0,
    IsResourceInclude = 1 << 1,
    IsStyleInclude = 1 << 2,
    StaticResourceMarkupExtension = 1 << 3,
    IsResourceDictionary = 1 << 4,
    CanBeDeferredResource = 1 << 5,
    IsNotSharedDeferredResource = 1 << 6,
    /// <summary>The factory expression supplies the final value; do not reinitialize or re-evaluate it.</summary>
    IsProvidedValue = 1 << 7,
    /// <summary>Descendants belong to a local namescope rather than the enclosing view's named fields.</summary>
    CreatesNameScope = 1 << 8,
    /// <summary>The node is a markup extension whose initialization must complete before its value is provided.</summary>
    IsMarkupExtension = 1 << 9
}
