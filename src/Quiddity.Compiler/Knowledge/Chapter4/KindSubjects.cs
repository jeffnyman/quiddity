// Ported from Inform 7, knowledge module: Chapter 4/Kind Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? KindsFamily; // kinds_family
}

public static partial class KindSubjects
{
    public static InferenceSubjectFamily? Family(CompilerModule cm)
    {
        if (cm.Knowledge.KindsFamily is null)
        {
            var f = InferenceSubjects.NewFamily(cm)!;
            cm.Knowledge.KindsFamily = f;
            f.Methods!.Add(KnowledgeModule.GetDefaultCertaintyInfsMtid, (InfsGetDefaultCertaintyMethod)Certainty);
            f.Methods.Add(KnowledgeModule.GetNameTextInfsMtid, (InfsGetNameTextMethod)GetNameText);
            f.Methods.Add(KnowledgeModule.MakeAdjConstDomainInfsMtid, (InfsMakeAdjConstDomainMethod)MakeAdjConstDomain);
            f.Methods.Add(KnowledgeModule.NewPermissionGrantedInfsMtid, (InfsNewPermissionGrantedMethod)NewPermissionGranted);
            f.Methods.Add(KnowledgeModule.EmitElementInfsMtid, (InfsEmitElementMethod)RTKindIDs.EmitElementOfCondition);
        }
        return cm.Knowledge.KindsFamily;
    }

    public static InferenceSubject? New(CompilerModule cm, KindConstructor? con)
    {
        if (con != cm.Kinds.ConKindVariable && con != cm.Kinds.ConIntermediate && con!.ConstructorArity == 0)
        {
            var infs = InferenceSubjects.New(cm, cm.Knowledge.GlobalConstants, Family(cm), con, null);
            con.BaseAsInfs = infs;
            return infs;
        }
        return null;
    }

    public static InferenceSubject? FromKind(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        return (InferenceSubject?)K.Construct!.BaseAsInfs;
    }

    public static Kind? ToKind(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null && infs.InfsFamily == cm.Knowledge.KindsFamily)
            return KindsK.BaseConstruction(cm.Kinds, (KindConstructor?)infs.Represents);
        return null;
    }

    public static Kind? ToNonobjectKind(CompilerModule cm, InferenceSubject? infs)
    {
        var K = ToKind(cm, infs);
        if (K is not null && KindsBehaviour.IsSubkindOfObject(cm.Kinds, K)) return null;
        return K;
    }

    public static void Renew(CompilerModule cm, Kind? K, Kind? super, Wording W)
    {
        InferenceSubject? revised = null;
        if (Wordings.Nonempty(W)) PluginCalls.NameToEarlyInfs(cm, W, ref revised);
        if (revised is not null)
        {
            InferenceSubjects.InfsInitialise(cm, revised, K!.Construct, Family(cm), FromKind(cm, super), null);
            K.Construct!.BaseAsInfs = revised;
        }
    }

    public static int HasProperties(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) return 1;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) return 1;
        return 0;
    }

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? from, PropertyPermission? pp)
    {
        var K = ToKind(cm, from);
        if (RTKindConstructors.IsNonstandardEnumeration(cm, K) != 0)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("Untestable", "Chapter 4/Kind Subjects.w", 118),
                "this kind cannot have properties",
                "since it is an enumeration provided by a kit.");
        RTPropertyPermissions.NewStorage(cm, pp);
    }

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs, Instance? I, Property? prn)
    {
        var K = ToKind(cm, infs);
        InstanceAdjectives.MakeAdjectival(cm, I, prn, K, null);
    }

    public static void GetNameText(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W)
    {
        var K = ToKind(cm, from);
        W = KindsBehaviour.GetName(cm.Kinds, K, false);
    }

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        Linguistics.Certainty.LikelyCe;

    public static Kind? Super(CompilerModule cm, Kind? K)
    {
        var infs = FromKind(cm, K);
        return ToKind(cm, InferenceSubjects.NarrowestBroaderSubject(cm, infs));
    }

    public static void MoveWithin(CompilerModule cm, Kind? sub, Kind? super)
    {
        if (KindsBehaviour.IsObject(cm.Kinds, super))
            InferenceSubjects.FallsWithin(cm, FromKind(cm, sub), FromKind(cm, super));
    }

    public static int AllowSometimes(CompilerModule cm, Kind? from)
    {
        while (from is not null)
        {
            if (KindsK.Eq(from, cm.Kinds.KObject)) return 1;
            from = Latticework.Super(cm.Kinds, from);
        }
        return 0;
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? K, Kind? super, TextStream? d, Wording W)
    {
        Renew(cm, K, super, W);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, W) != 0)
        {
            var P = (Property?)cm.Words.Nonterminals.MostRecentResultP;
            ValueProperties.SetKind(cm, P, K);
            Instances.MakeKindCoincident(cm, K, P);
        }
        PluginCalls.NewBaseKindNotify(cm, K, super, d, W);
        return 0;
    }

    public static int SetSubkindNotify(CompilerModule cm, Kind? sub, Kind? super)
    {
        if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, sub)) return 1;
        return PluginCalls.SetSubkindNotify(cm, sub, super);
    }
}
