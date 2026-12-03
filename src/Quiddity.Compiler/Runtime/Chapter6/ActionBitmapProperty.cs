// Ported from Inform 7, runtime module: Chapter 6/Action Bitmap Property.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTActionBitmaps
{
    public static ParseNode? CompileActionBitmapProperty(CompilerModule cm, InferenceSubject? subj)
    {
        var R = RTPropertyPermissions.Home(cm, subj);
        InterName? N;
        var I = InstanceSubjects.ToInstance(cm, subj);
        if (I is not null)
        {
            var PR = Hierarchy.PackageWithin(cm, RuntimeModule.InlinePropertiesHap, R);
            N = Hierarchy.MakeInameIn(cm, RuntimeModule.InlinePropertyHl, PR);
        }
        else
        {
            var PR = Hierarchy.PackageWithin(cm, RuntimeModule.KindInlinePropertiesHap, R);
            N = Hierarchy.MakeInameIn(cm, RuntimeModule.KindInlinePropertyHl, PR);
        }
        var save = EmitArrays.BeginInline(cm, N, cm.Kinds.KNumber);
        for (var i = 0; i <= cm.Foundation.Memory.NumberCreated<ActionName>() / 16; i++) EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return Rvalues.FromIname(cm, N);
    }
}
