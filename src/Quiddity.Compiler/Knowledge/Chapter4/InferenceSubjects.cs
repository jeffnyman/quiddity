// Ported from Inform 7, knowledge module: Chapter 4/Inference Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>inference_subject_family</c>.</summary>
public sealed class InferenceSubjectFamily : Allocated
{
    public MethodSet? Methods;
}

/// <summary>Upstream's <c>inference_subject</c>.</summary>
public sealed class InferenceSubject : Allocated
{
    public InferenceSubject? BroaderThan;
    public InferenceSubjectFamily? InfsFamily;
    public object? Represents;
    public object?[] AdditionalDataForFeatures = new object?[32];
    public List<Inference>? InfList;
    public List<Implication>? ImpList;
    public List<PropertyPermission>? PermissionsList;
    public AssembliesData Assemblies = new();
    public NonlocalVariable? AliasVariable;
    public ParseNode? InfsCreatedAt;
    public string? InfsNameInLog;
}

// The methods of an inference subject family (upstream's GET_NAME_TEXT_INFS_MTID and so on).
// Each takes the compilation first, as every function of the compiler group does.
public delegate void InfsGetNameTextMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs, ref Wording W);
public delegate int InfsGetDefaultCertaintyMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs);
public delegate void InfsNewPermissionGrantedMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs, PropertyPermission? pp);
public delegate void InfsMakeAdjConstDomainMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs, Instance? nc, Property? prn);
public delegate void InfsCompleteModelMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs);
public delegate void InfsCheckModelMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs);
public delegate int InfsEmitElementMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs, InterSymbol? t0S);
public delegate int InfsEmitAllMethod(CompilerModule cm, InferenceSubjectFamily? f, int ignored);
public delegate void InfsEmitOneMethod(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs);

public sealed partial class KnowledgeModule
{
    public const int GetNameTextInfsMtid = 91; // GET_NAME_TEXT_INFS_MTID
    public const int GetDefaultCertaintyInfsMtid = 92; // GET_DEFAULT_CERTAINTY_INFS_MTID
    public const int NewPermissionGrantedInfsMtid = 93; // NEW_PERMISSION_GRANTED_INFS_MTID
    public const int MakeAdjConstDomainInfsMtid = 94; // MAKE_ADJ_CONST_DOMAIN_INFS_MTID
    public const int CompleteModelInfsMtid = 95; // COMPLETE_MODEL_INFS_MTID
    public const int CheckModelInfsMtid = 96; // CHECK_MODEL_INFS_MTID
    public const int EmitElementInfsMtid = 97; // EMIT_ELEMENT_INFS_MTID
    public const int EmitAllInfsMtid = 98; // EMIT_ALL_INFS_MTID
    public const int EmitOneInfsMtid = 99; // EMIT_ONE_INFS_MTID

    public InferenceSubject? ModelWorld; // model_world
    public InferenceSubject? GlobalVariables; // global_variables
    public InferenceSubject? GlobalConstants; // global_constants
    public InferenceSubject? Relations; // relations
    public InferenceSubjectFamily? FundamentalsFamily; // fundamentals_family
    public int NoRoots; // no_roots
}

public static partial class InferenceSubjects
{
    public static InferenceSubjectFamily? NewFamily(CompilerModule cm)
    {
        var f = cm.Foundation.Memory.Create<InferenceSubjectFamily>();
        f.Methods = new MethodSet();
        return f;
    }

    public static InferenceSubjectFamily? Fundamentals(CompilerModule cm)
    {
        if (cm.Knowledge.FundamentalsFamily is null)
        {
            cm.Knowledge.FundamentalsFamily = NewFamily(cm);
            cm.Knowledge.FundamentalsFamily!.Methods!.Add(KnowledgeModule.GetDefaultCertaintyInfsMtid,
                (InfsGetDefaultCertaintyMethod)FundamentalCertainty);
        }
        return cm.Knowledge.FundamentalsFamily;
    }

    public static int FundamentalCertainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        Certainty.LikelyCe;

    public static InferenceSubject? NewFundamental(CompilerModule cm, InferenceSubject? from, string? logName) =>
        New(cm, from, Fundamentals(cm), null, logName);

    public static void MakeBuiltIn(CompilerModule cm)
    {
        var k = cm.Knowledge;
        k.ModelWorld = NewFundamental(cm, null, "model-world");
        k.GlobalVariables = NewFundamental(cm, k.ModelWorld, "global-variables");
        k.GlobalConstants = NewFundamental(cm, k.ModelWorld, "global-constants");
        k.Relations = NewFundamental(cm, k.ModelWorld, "relations");
        PluginCalls.CreateInferenceSubjects(cm);
    }

    public static InferenceSubject? New(CompilerModule cm, InferenceSubject? from, InferenceSubjectFamily? family, object? gp, string? logName)
    {
        var infs = cm.Foundation.Memory.Create<InferenceSubject>();
        InfsInitialise(cm, infs, gp, family, from, logName);
        return infs;
    }

    public static void InfsInitialise(CompilerModule cm, InferenceSubject? infs, object? gp, InferenceSubjectFamily? family, InferenceSubject? from, string? logName)
    {
        if (from is null && ++cm.Knowledge.NoRoots > 1)
        {
            LogInfsHierarchy(cm);
            InternalErrorException.Raise("subject tree now disconnected", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 149);
        }
        if (from == infs) InternalErrorException.Raise("made sub-subject of itself", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 151);
        infs!.InfsCreatedAt = cm.Syntax.CurrentSentence;
        infs.Represents = gp;
        infs.InfsFamily = family;
        infs.InfList = [];
        infs.ImpList = [];
        infs.BroaderThan = from;
        infs.PermissionsList = [];
        infs.InfsNameInLog = logName;
        infs.AliasVariable = null;
        AssertionsAssemblies.InitialiseAssembliesData(cm, infs.Assemblies);
        for (var i = 0; i < infs.AdditionalDataForFeatures.Length; i++) infs.AdditionalDataForFeatures[i] = null;
        PluginCalls.NewSubjectNotify(cm, infs);
    }

    public static void AliasToNonlocalVariable(CompilerModule cm, InferenceSubject? infs, NonlocalVariable? q) =>
        infs!.AliasVariable = q;

    public static int AliasedButDiverted(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null && infs.AliasVariable is not null)
        {
            var vs = Instances.AsSubject(cm,
                Rvalues.ToObjectInstance(cm,
                    VariableSubjects.GetInitialValue(cm, infs.AliasVariable)));
            if (vs is not null && vs != infs) return 1;
        }
        return 0;
    }

    public static InferenceSubject? Divert(CompilerModule cm, InferenceSubject? infs)
    {
        if (World.CurrentBuildingStage(cm) == 0)
            if (infs is not null && infs.AliasVariable is not null)
            {
                var val = VariableSubjects.GetInitialValue(cm, infs.AliasVariable);
                var divert = FromSpecification(cm, val);
                if (divert is not null) return divert;
            }
        return infs;
    }

    public static int IsWithin(CompilerModule cm, InferenceSubject? smaller, InferenceSubject? larger)
    {
        while (smaller is not null)
        {
            if (smaller == larger) return 1;
            smaller = smaller.BroaderThan;
        }
        return 0;
    }

    public static int IsStrictlyWithin(CompilerModule cm, InferenceSubject? subj, InferenceSubject? larger)
    {
        if (subj is null) return 0;
        return IsWithin(cm, subj.BroaderThan, larger);
    }

    public static InferenceSubject? NarrowestBroaderSubject(CompilerModule cm, InferenceSubject? narrow) =>
        narrow?.BroaderThan;

    public static void FallsWithin(CompilerModule cm, InferenceSubject? narrow, InferenceSubject? broad)
    {
        if (IsWithin(cm, broad, narrow!.BroaderThan) == 0)
            InternalErrorException.Raise("subject breadth change leads to inconsistency", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 239);
        narrow.BroaderThan = broad;
    }

    public static ParseNode? WhereCreated(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 247);
        return infs!.InfsCreatedAt;
    }

    public static AssembliesData? GetAssembliesData(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is null) InternalErrorException.Raise("tried to fetch assembly data for null subject", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 252);
        return infs!.Assemblies;
    }

    public static List<Inference>? GetInferences(CompilerModule cm, InferenceSubject? infs) => infs?.InfList;

    public static List<Implication>? GetImplications(CompilerModule cm, InferenceSubject? infs) => infs!.ImpList;

    public static List<PropertyPermission>? GetPermissions(CompilerModule cm, InferenceSubject? infs) => infs!.PermissionsList;

    public static InferenceSubject? FromSpecification(CompilerModule cm, ParseNode? spec)
    {
        InferenceSubject? infs = null;
        if (Specifications.IsKindLike(cm, spec) != 0)
        {
            var K = Specifications.ToKind(cm, spec);
            infs = KindSubjects.FromKind(cm, K);
        }
        else
        {
            var nc = Rvalues.ToInstance(cm, spec);
            if (nc is not null) infs = Instances.AsSubject(cm, nc);
        }
        return infs;
    }

    public static ParseNode? AsConstant(CompilerModule cm, InferenceSubject? infs)
    {
        var K = KindSubjects.ToKind(cm, infs);
        if (K is not null) return Specifications.FromKind(cm, K);
        var nc = InstanceSubjects.ToInstance(cm, infs);
        if (nc is not null) return Rvalues.FromInstance(cm, nc);
        return null;
    }

    public static int IsAnObject(CompilerModule cm, InferenceSubject? infs) =>
        InstanceSubjects.ToObjectInstance(cm, infs) is not null ? 1 : 0;

    public static int IsAKindOfObject(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null)
        {
            var K = KindSubjects.ToKind(cm, infs);
            if (K is not null && KindsBehaviour.IsSubkindOfObject(cm.Kinds, K)) return 1;
        }
        return 0;
    }

    /// <summary>Upstream's <c>InferenceSubjects::log</c>, the <c>$j</c> logger: writes to the debugging log.</summary>
    public static void Log(CompilerModule cm, InferenceSubject? infs) => LogTo(cm, cm.Foundation.DebugLog, infs);

    /// <summary><c>$j</c> written to a given stream, as upstream's logger writes when called by <c>WRITE_TO</c>.</summary>
    public static void LogTo(CompilerModule cm, TextStream? OUT, InferenceSubject? infs)
    {
        var f = cm.Foundation;
        if (infs is null) { f.WriteTo(OUT, "<null infs>"); return; }
        if (infs.InfsNameInLog is not null) { f.WriteTo(OUT, "infs<%s>", infs.InfsNameInLog); return; }

        var W = GetNameText(cm, infs);
        var K = KindSubjects.ToNonobjectKind(cm, infs);
        if (K is not null) { f.WriteTo(OUT, "infs'%u'-k", K); return; }

        if (Wordings.Nonempty(W)) { f.WriteTo(OUT, "infs'%W'", W); return; }

        var bp = RelationSubjects.ToBp(cm, infs);
        if (bp is not null) f.WriteTo(OUT, "infs'%S'", BinaryPredicates.GetLogName(bp));

        f.WriteTo(OUT, "infs%d", infs.AllocationId);
    }

    public static void LogKnowledgeAbout(CompilerModule cm, InferenceSubject? infs)
    {
        var f = cm.Foundation;
        f.Log("Inferences drawn about $j:\n", infs);
        Streams.Indent(f.DebugLog);
        var list = GetInferences(cm, infs);
        if (list is not null)
            foreach (var inf in list) f.Log("$I\n", inf);
        Streams.Outdent(f.DebugLog);
    }

    public static void LogInfsHierarchy(CompilerModule cm)
    {
        cm.Foundation.Log("Subjects hierarchy:\n");
        LogSubjectsHierarchically(cm, null, 0);
    }

    public static void LogSubjectsHierarchically(CompilerModule cm, InferenceSubject? infs, int count)
    {
        var f = cm.Foundation;
        if (count > 20) { f.Log("*** Pruning: too deep ***\n"); return; }
        if (infs is not null) f.Log("$j\n", infs);
        foreach (var narrower in f.Memory.LoopOver<InferenceSubject>())
            if (narrower.BroaderThan == infs)
            {
                Streams.Indent(f.DebugLog);
                LogSubjectsHierarchically(cm, narrower, count + 1);
                Streams.Outdent(f.DebugLog);
            }
    }

    public static Wording GetNameText(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 375);
        var W = Wordings.EmptyWording;
        var fam = infs!.InfsFamily;
        fam?.Methods?.VoidCall<InfsGetNameTextMethod>(KnowledgeModule.GetNameTextInfsMtid,
            fn => fn(cm, fam, infs, ref W));
        var strokeV = cm.Words.Vocabulary.StrokeV;
        if (Wordings.Nonempty(W))
            for (var i = W.First; i <= W.Last; i++)
                if (cm.Words.Lexer.Word(i) == strokeV)
                {
                    W = Wordings.UpTo(W, i - 1);
                    break;
                }
        return W;
    }

    public static int GetDefaultCertainty(CompilerModule cm, InferenceSubject? infs)
    {
        var fam = infs!.InfsFamily;
        // INT_METHOD_CALL sets its result to false before trying the methods
        return fam?.Methods?.IntCall<InfsGetDefaultCertaintyMethod>(KnowledgeModule.GetDefaultCertaintyInfsMtid,
            fn => fn(cm, fam, infs)) ?? 0;
    }

    public static void NewPermissionGranted(CompilerModule cm, InferenceSubject? infs, PropertyPermission? pp)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 416);
        var fam = infs!.InfsFamily;
        fam?.Methods?.VoidCall<InfsNewPermissionGrantedMethod>(KnowledgeModule.NewPermissionGrantedInfsMtid,
            fn => fn(cm, fam, infs, pp));
    }

    public static void MakeAdjConstDomain(CompilerModule cm, InferenceSubject? infs, Instance? nc, Property? prn)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 433);
        var fam = infs!.InfsFamily;
        fam?.Methods?.VoidCall<InfsMakeAdjConstDomainMethod>(KnowledgeModule.MakeAdjConstDomainInfsMtid,
            fn => fn(cm, fam, infs, nc, prn));
    }

    public static void CompleteModel(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 447);
        var fam = infs!.InfsFamily;
        fam?.Methods?.VoidCall<InfsCompleteModelMethod>(KnowledgeModule.CompleteModelInfsMtid,
            fn => fn(cm, fam, infs));
    }

    public static void CheckModel(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 460);
        var fam = infs!.InfsFamily;
        fam?.Methods?.VoidCall<InfsCheckModelMethod>(KnowledgeModule.CheckModelInfsMtid,
            fn => fn(cm, fam, infs));
    }

    public static void EmitElementOfCondition(CompilerModule cm, InferenceSubject? infs, InterSymbol? t0S)
    {
        if (infs is null) InternalErrorException.Raise("null INFS", "inform7/knowledge-module/Chapter 4/Inference Subjects.w", 480);
        var fam = infs!.InfsFamily;
        var written = fam?.Methods?.IntCall<InfsEmitElementMethod>(KnowledgeModule.EmitElementInfsMtid,
            fn => fn(cm, fam, infs, t0S)) ?? 0;
        if (written == 0) EmitCode.ValTrue(cm);
    }

    public static void EmitAll(CompilerModule cm)
    {
        var mem = cm.Foundation.Memory;
        foreach (var infs in mem.LoopOver<InferenceSubject>())
            PropertyInferences.VerifyPropStates(cm, infs);

        foreach (var family in mem.LoopOver<InferenceSubjectFamily>())
        {
            var done = family.Methods?.IntCall<InfsEmitAllMethod>(KnowledgeModule.EmitAllInfsMtid,
                fn => fn(cm, family, 0)) ?? 0;
            if (done == 0)
            {
                foreach (var infs in mem.LoopOver<InferenceSubject>())
                    if (infs.InfsFamily == family)
                        family.Methods?.VoidCall<InfsEmitOneMethod>(KnowledgeModule.EmitOneInfsMtid,
                            fn => fn(cm, family, infs));
            }
        }
    }
}
