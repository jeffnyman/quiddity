// Ported from Inform 7, runtime module: Chapter 6/Mapping Hints.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTMappingHints
{
    public static void Compile(CompilerModule cm)
    {
        foreach (var hint in cm.Foundation.Memory.LoopOver<MappingHint>())
        {
            var P = Hierarchy.CompletionPackage(cm, RuntimeModule.MappingHintsHap);
            if (hint.Dir is not null && hint.AsDir is not null)
            {
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhDirHl,
                    RTInstances.ValueIname(cm, hint.Dir));
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhAsDirHl,
                    RTInstances.ValueIname(cm, hint.AsDir));
            }
            else if (hint.From is not null && hint.Dir is not null)
            {
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhFromHl,
                    RTInstances.ValueIname(cm, hint.From));
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhToHl,
                    RTInstances.ValueIname(cm, hint.To));
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhDirHl,
                    RTInstances.ValueIname(cm, hint.Dir));
            }
            else if (!hint.Name.IsNull)
            {
                ApplyMetadataFromWideString(cm, P, RuntimeModule.MhNameHl, hint.Name);
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuntimeModule.MhScopeLevelHl,
                    unchecked((uint)hint.ScopeLevel));
                if (hint.ScopeI is not null)
                    Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhScopeInstanceHl,
                        RTInstances.ValueIname(cm, hint.ScopeI));
                ApplyMetadataFromWideString(cm, P, RuntimeModule.MhTextHl, hint.PutString);
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuntimeModule.MhNumberHl,
                    unchecked((uint)hint.PutInteger));
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuntimeModule.MhIsNumberHl,
                    unchecked((uint)hint.IsInteger));
            }
            else if (!hint.Annotation.IsNull)
            {
                ApplyMetadataFromWideString(cm, P, RuntimeModule.MhAnnotationHl, hint.Annotation);
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuntimeModule.MhPointSizeHl,
                    unchecked((uint)hint.PointSize));
                ApplyMetadataFromWideString(cm, P, RuntimeModule.MhFontHl, hint.Font);
                ApplyMetadataFromWideString(cm, P, RuntimeModule.MhColourHl, hint.Colour);
                Hierarchy.ApplyMetadataFromNumber(cm, P, RuntimeModule.MhOffsetHl,
                    unchecked((uint)hint.AtOffset));
                Hierarchy.ApplyMetadataFromIname(cm, P, RuntimeModule.MhOffsetFromHl,
                    RTInstances.ValueIname(cm, hint.OffsetFrom));
            }
        }
    }

    public static void ApplyMetadataFromWideString(CompilerModule cm, PackageRequest? P, int hl, WideText wide)
    {
        var S = Str.New();
        if (!wide.IsNull) cm.Foundation.WriteTo(S, "%w", wide);
        Hierarchy.ApplyMetadata(cm, P, hl, S);
    }
}
