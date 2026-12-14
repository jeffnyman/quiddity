// Ported from Inform 7, runtime module: Chapter 5/Kind IDs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>runtime_kind_structure</c>.</summary>
public sealed class RuntimeKindStructure : Allocated
{
    public Kind? KindDescribed;
    public ParseNode? DefaultRequestedHere;
    public int MakeDefault;
    public PackageRequest? RksPackage;
    public InterName? RksIname;
    public int DefaultCreated;
    public InterName? RksDvIname;
}

/// <summary>Weak and strong kind IDs at runtime (upstream's <c>RTKindIDs::</c>).</summary>
public static partial class RTKindIDs
{
    public static TextStream? IdentifierForWeakID(CompilerModule cm, KindConstructor? kc)
    {
        if (Str.Len(kc!.ExplicitIdentifier) > 0) return kc.ExplicitIdentifier;
        var invented = Str.New();
        cm.Foundation.WriteTo(invented, "WEAK_ID_%d", kc.AllocationId);
        return invented;
    }

    public static InterName? WeakIname(CompilerModule cm, Kind? K)
    {
        if (K is null) return RTKindConstructors.WeakIDIname(cm, cm.Kinds.ConUnknown);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K)) K = cm.Kinds.KObject;
        var con = KindsOps.GetConstruct(K);
        var iname = RTKindConstructors.WeakIDIname(cm, con);
        if (iname is not null) return iname;
        cm.Foundation.Log("%u has no weak ID iname\n", K);
        InternalErrorException.Raise("kind has no weak ID iname", "inform7/runtime-module/Chapter 5/Kind IDs.w", 51);
        return null;
    }

    public static InterName? WeakInameOfConstructor(CompilerModule cm, KindConstructor? kc)
    {
        if (kc is null) return RTKindConstructors.WeakIDIname(cm, cm.Kinds.ConUnknown);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, KindsOps.BaseConstruction(cm.Kinds, kc)))
            return WeakIname(cm, cm.Kinds.KObject);
        return RTKindConstructors.WeakIDIname(cm, kc);
    }

    public static void WriteWeakIdentifier(CompilerModule cm, TextStream? OUT, Kind? K) =>
        cm.Foundation.WriteTo(OUT, "%n", WeakIname(cm, K));

    public static void EmitWeakIDAsVal(CompilerModule cm, Kind? K) =>
        EmitCode.ValIname(cm, cm.Kinds.KValue, WeakIname(cm, K));

    public static void StrongIDArrayEntry(CompilerModule cm, Kind? K)
    {
        var rks = GetRks(cm, K);
        if (rks is not null) EmitArrays.InameEntry(cm, rks.RksIname);
        else EmitArrays.InameEntry(cm, WeakIname(cm, K));
    }

    public static void EmitStrongIDAsVal(CompilerModule cm, Kind? K)
    {
        var rks = GetRks(cm, K);
        if (rks is not null) EmitCode.ValIname(cm, cm.Kinds.KValue, rks.RksIname);
        else EmitWeakIDAsVal(cm, K);
    }

    public static void DefineConstantAsStrongId(CompilerModule cm, InterName? iname, Kind? K)
    {
        var rks = GetRks(cm, K);
        if (rks is not null)
        {
            Emit.InameConstant(cm, iname, cm.Kinds.KValue, rks.RksIname);
            return;
        }
        Emit.InameConstant(cm, iname, cm.Kinds.KValue, WeakIname(cm, K));
    }

    public static RuntimeKindStructure? GetRks(CompilerModule cm, Kind? K)
    {
        RuntimeKindStructure? rks = null;
        if (K is not null)
        {
            var arity = KindsOps.ArityOfConstructor(K);
            if (arity > 0)
            {
                if (KindsOps.GetConstruct(K) != cm.Kinds.ConTupleEntry)
                {
                    foreach (var r in cm.Foundation.Memory.LoopOver<RuntimeKindStructure>())
                        if (KindsOps.Eq(K, r.KindDescribed))
                        {
                            rks = r;
                            break;
                        }
                    if (rks is null)
                    {
                        rks = cm.Foundation.Memory.Create<RuntimeKindStructure>();
                        rks.KindDescribed = K;
                        rks.MakeDefault = 0;
                        rks.DefaultRequestedHere = null;
                        rks.RksPackage = Hierarchy.LocalPackage(cm, DerivedKindHap);
                        var TEMP = Str.New();
                        KindsTextual.Write(cm.Kinds, TEMP, K);
                        var W = cm.Words.Feeds.FeedText(TEMP);
                        rks.RksIname = Hierarchy.MakeInameWithMemo(cm, DkKindHl, rks.RksPackage, W);
                        rks.DefaultCreated = 0;
                        rks.RksDvIname = null;
                    }
                }
                switch (arity)
                {
                    case 1:
                        GetRks(cm, KindsOps.UnaryConstructionMaterial(K));
                        break;
                    case 2:
                        KindsOps.BinaryConstructionMaterial(K, out var k, out var l);
                        GetRks(cm, k);
                        GetRks(cm, l);
                        break;
                }
            }
        }
        return rks;
    }

    public static InterName? DefaultValueFromRks(CompilerModule cm, RuntimeKindStructure? rks)
    {
        if (rks is not null)
        {
            rks.MakeDefault = 1;
            rks.DefaultRequestedHere ??= cm.Syntax.CurrentSentence;
            rks.RksDvIname ??= Hierarchy.MakeInameIn(cm, DkDefaultValueHl, rks.RksPackage);
            return rks.RksDvIname;
        }
        return null;
    }

    public static void CompileStructures(CompilerModule cm)
    {
        var km = cm.Kinds;
        foreach (var rks in cm.Foundation.Memory.LoopOver<RuntimeKindStructure>())
        {
            var K = rks.KindDescribed;
            var save = EmitArrays.BeginWord(cm, rks.RksIname, km.KValue);
            EmitArrays.InameEntry(cm, WeakIname(cm, K));
            var arity = KindsOps.ArityOfConstructor(K);
            if (KindsOps.GetConstruct(K) == km.ConPhrase)
            {
                arity--;
                KindsOps.BinaryConstructionMaterial(K, out var X, out var result);
                CompileTupleEntries(cm, K, X, arity);
                StrongIDArrayEntry(cm, result);
            }
            else if (KindsOps.GetConstruct(K) == km.ConCombination)
            {
                arity--;
                var X = KindsOps.UnaryConstructionMaterial(K);
                CompileTupleEntries(cm, K, X, arity);
            }
            else
            {
                EmitArrays.NumericEntry(cm, (uint)arity);
                switch (arity)
                {
                    case 1:
                        StrongIDArrayEntry(cm, KindsOps.UnaryConstructionMaterial(K));
                        break;
                    case 2:
                        KindsOps.BinaryConstructionMaterial(K, out var X, out var Y);
                        StrongIDArrayEntry(cm, X);
                        StrongIDArrayEntry(cm, Y);
                        break;
                }
            }
            EmitArrays.End(cm, save);
        }
        foreach (var rks in cm.Foundation.Memory.LoopOver<RuntimeKindStructure>())
        {
            var mdIname = Hierarchy.MakeInameIn(cm, DkNeededMdHl, rks.RksPackage);
            if (rks.MakeDefault != 0) Emit.NumericConstant(cm, mdIname, 1);
            else Emit.NumericConstant(cm, mdIname, 0);
            Emit.InameConstant(cm, Hierarchy.MakeInameIn(cm, DkStrongIdHl, rks.RksPackage),
                km.KValue, rks.RksIname);
        }
    }

    /// <summary>
    /// The arity of a tuple, then the strong IDs of its entries. As upstream does,
    /// the count starts from <c>arity</c> and walks the tuple once to finish it, and
    /// then again, taking the first tuple from the kind's unary construction material.
    /// </summary>
    private static void CompileTupleEntries(CompilerModule cm, Kind? K, Kind? X, int arity)
    {
        var km = cm.Kinds;
        while (KindsOps.GetConstruct(X) == km.ConTupleEntry)
        {
            arity++;
            KindsOps.BinaryConstructionMaterial(X, out _, out X);
        }
        EmitArrays.NumericEntry(cm, (uint)arity);
        X = KindsOps.UnaryConstructionMaterial(K);
        while (KindsOps.GetConstruct(X) == km.ConTupleEntry)
        {
            KindsOps.BinaryConstructionMaterial(X, out var term, out X);
            StrongIDArrayEntry(cm, term);
        }
    }

    public static int EmitElementOfCondition(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? subj, InterSymbol? t0S)
    {
        var K = KindSubjects.ToKind(cm, subj);
        if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            EmitCode.Inv(cm, OfclassBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, t0S);
            EmitCode.ValIname(cm, cm.Kinds.KValue, RTKindDeclarations.Iname(cm, K));
            EmitCode.Up(cm);
            return 1;
        }
        if (KindsOps.Eq(K, cm.Kinds.KObject))
        {
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, t0S);
            return 1;
        }
        return 0;
    }
}
