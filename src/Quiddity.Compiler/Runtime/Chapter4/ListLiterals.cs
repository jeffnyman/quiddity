// Ported from Inform 7, runtime module: Chapter 4/List Literals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

public static partial class ListLiterals
{
    public static PackagingState BeginLargeBlock(CompilerModule cm, InterName? iname, Kind? listKind, int noEntries)
    {
        var save = EmitArrays.BeginWord(cm, iname, cm.Kinds.KValue);
        TheHeap.EmitBlockValueHeader(cm, listKind, 1, noEntries + 2);
        RTKindIDs.StrongIDArrayEntry(cm, QKinds.UnaryConstructionMaterial(listKind));
        EmitArrays.NumericEntry(cm, unchecked((uint)noEntries));
        return save;
    }

    public static void EndLargeBlock(CompilerModule cm, PackagingState save) => EmitArrays.End(cm, save);

    public static InterName? SmallBlock(CompilerModule cm, InterName? largeBlock)
    {
        var N = Enclosures.NewSmallBlockForConstant(cm);
        var save = EmitArrays.BeginUnchecked(cm, N);
        EmitArrays.InameEntry(cm, largeBlock);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        return N;
    }

    public static void DefaultLargeBlock(CompilerModule cm, InterName? iname, Kind? listKind)
    {
        var save = BeginLargeBlock(cm, iname, listKind, 0);
        EndLargeBlock(cm, save);
    }

    public static InterName? CompileLiteralList(CompilerModule cm, LiteralList? ll)
    {
        Lists.KindOfLl(cm, ll, 0);
        return SmallBlock(cm, LargeBlockIname(cm, ll));
    }

    public static InterName? LargeBlockIname(CompilerModule cm, LiteralList? ll)
    {
        if (ll!.LlIname is null)
        {
            ll.LlIname = Enclosures.NewIname(cm, RuntimeModule.LiteralsHap, RuntimeModule.ListLiteralHl);
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "list literal '%W'", ll.UnbracedText);
            Sequence.QueueAt(cm, CompilationAgent, ll, desc, ll.ListText);
        }
        return ll.LlIname;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var ll = (LiteralList)t!.Data!;
        if (ll.LlIname is not null)
        {
            Lists.KindOfLl(cm, ll, 1);
            if (cm.Foundation.Errors.ProblemCount == 0)
            {
                // Compile the large block for this list literal
                var n = 0;
                for (var lle = ll.FirstLlistEntry; lle is not null; lle = lle.NextLlistEntry) n++;
                var save = BeginLargeBlock(cm, ll.LlIname, Lists.KindOfLl(cm, ll, 0), n);
                for (var lle = ll.FirstLlistEntry; lle is not null; lle = lle.NextLlistEntry)
                    CompileValues.ToArrayEntryOfKind(cm, lle.LlistEntryValue, ll.EntryKind);
                EndLargeBlock(cm, save);
            }
        }
    }

    public static int ExtentOfInstanceList(CompilerModule cm, Kind? K)
    {
        if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) return RTKindConstructors.EnumerationSize(cm, K);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K)) return Instances.Count(cm, K);
        return -1;
    }

    public static InterName? GetInstanceList(CompilerModule cm, Kind? K)
    {
        var N = ExtentOfInstanceList(cm, K);
        if (N < 0) return null;
        var largeBlockIname = RTKindConstructors.ListIname(cm, QKinds.GetConstruct(K));
        if (largeBlockIname is null)
        {
            largeBlockIname =
                Hierarchy.MakeInameIn(cm, RuntimeModule.InstanceListHl, RTKindConstructors.KindPackage(cm, K));
            var save = BeginLargeBlock(cm,
                largeBlockIname, QKinds.UnaryCon(cm.Kinds, cm.Kinds.ConListOf!, K), N);
            if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) RTKindConstructors.MakeEnumerationEntries(cm, K);
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
            {
                // Compile entries for a kind of object
                var I = InstanceCounting.NextInIKSequence(cm, null, K);
                while (I is not null)
                {
                    EmitArrays.InameEntry(cm, RTInstances.ValueIname(cm, I));
                    I = InstanceCounting.NextInIKSequence(cm, I, K);
                }
            }
            EndLargeBlock(cm, save);
            RTKindConstructors.SetListIname(cm, QKinds.GetConstruct(K), largeBlockIname);
        }
        return SmallBlock(cm, largeBlockIname);
    }
}
