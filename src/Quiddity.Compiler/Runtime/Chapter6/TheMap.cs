// Ported from Inform 7, runtime module: Chapter 6/The Map.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTMap
{
    public static int CompileModelTables(CompilerModule cm)
    {
        var ndi = Hierarchy.Find(cm, RuntimeModule.NoDirectionsHl);
        Emit.NumericConstant(cm, ndi, unchecked((uint)Map.NumberOfDirections(cm)));
        Hierarchy.MakeAvailable(cm, ndi);
        foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            RTInstances.ValueIname(cm, I);
        var iname = Hierarchy.Find(cm, RuntimeModule.MapStorageHl);
        var save = EmitArrays.BeginWord(cm, iname, cm.Kinds.KObject);
        var wordsUsed = 0;
        if (Task.WrapsExistingStoryfile(cm) != 0)
        {
            EmitArrays.InameEntry(cm, null);
            EmitArrays.InameEntry(cm, null);
            EmitArrays.InameEntry(cm, null);
            EmitArrays.InameEntry(cm, null);
            wordsUsed = 4;
        }
        else
        {
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if (Spatial.ObjectIsARoom(cm, I) != 0)
                {
                    var N = Map.NumberOfDirections(cm);
                    for (var i = 0; i < N; i++)
                    {
                        var to = Map.Data(cm, I).Exits[i];
                        if (to is not null)
                            EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, to));
                        else
                            EmitArrays.NumericEntry(cm, 0);
                    }
                    wordsUsed++;
                }
        }
        EmitArrays.End(cm, save);
        Hierarchy.MakeAvailable(cm, iname);
        _ = wordsUsed;
        return 0;
    }

    public static void SetMapSchemas(CompilerModule cm, BinaryPredicate? bp, Instance? I)
    {
        var ident = RTInstances.ValueIname(cm, I);
        bp!.TaskFunctions[BinaryPredicateFamilies.TestAtomTask] =
            Quiddity.Calculus.Schemas.New(cm.Calculus, "(MapConnection(*2,%n) == *1)", ident);
        bp.TaskFunctions[BinaryPredicateFamilies.NowAtomTrueTask] =
            Quiddity.Calculus.Schemas.New(cm.Calculus, "AssertMapConnection(*2,%n,*1)", ident);
        bp.TaskFunctions[BinaryPredicateFamilies.NowAtomFalseTask] =
            Quiddity.Calculus.Schemas.New(cm.Calculus, "AssertMapUnconnection(*2,%n,*1)", ident);
    }
}
