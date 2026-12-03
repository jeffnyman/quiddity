// Ported from Inform 7, assertions module: Chapter 8/Adjective Meanings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>
/// Upstream's <c>adjective_task_data</c>. The two schemas are held by value upstream:
/// <see cref="AdjectiveMeanings.CopySchema"/> copies one as upstream's assignment does.
/// </summary>
public sealed class AdjectiveTaskData
{
    public int TaskMode;
    public I6Schema? CallToSupportFunction;
    public I6Schema? CodeToPerform;
}

/// <summary>Upstream's <c>adjective_meaning</c>.</summary>
public sealed class AdjectiveMeaning : Allocated
{
    public Adjective? OwningAdjective;
    public AdjectiveDomainData Domain = new();
    public AdjectiveMeaningFamily? Family;
    public object? FamilySpecificData;
    public AdjectiveMeaning? NegatedFrom;
    public Wording IndexingText;
    public ParseNode? DefinedAt;
    public int SchemasPrepared;
    public AdjectiveTaskData[] TaskData = CArrays.New<AdjectiveTaskData>(4);
    public int HasBeenCompiledInSupportFunction;
}

/// <summary>Upstream's <c>adjective_meaning_family</c>.</summary>
public sealed class AdjectiveMeaningFamily : Allocated
{
    public MethodSet? Methods;
    public int DefinitionClaimPriority;
}

/// <summary>Upstream's <c>CLAIM_DEFINITION_SENTENCE_ADJM_MTID</c> method.</summary>
public delegate int AdjmClaimDefinition(CompilerModule cm, AdjectiveMeaningFamily? f, ref AdjectiveMeaning? result,
    ParseNode? q, int sense, Wording AW, Wording DNW, Wording CONW, Wording CALLW);

/// <summary>Upstream's <c>ASSERT_ADJM_MTID</c> method.</summary>
public delegate int AdjmAssert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am,
    InferenceSubject? infsToAssertOn, int parity);

/// <summary>Upstream's <c>PREPARE_SCHEMAS_ADJM_MTID</c> method.</summary>
public delegate void AdjmPrepareSchemas(CompilerModule cm, AdjectiveMeaningFamily? family, AdjectiveMeaning? am, int T);

/// <summary>Upstream's <c>GENERATE_IN_SUPPORT_FUNCTION_ADJM_MTID</c> method.</summary>
public delegate int AdjmGenerateInSupportFunction(CompilerModule cm, AdjectiveMeaningFamily? family,
    AdjectiveMeaning? am, int T, int emitFlag, StackFrame? frame);

/// <summary>Upstream's <c>INDEX_ADJM_MTID</c> method.</summary>
public delegate int AdjmIndex(CompilerModule cm, AdjectiveMeaningFamily? f, TextStream? OUT, AdjectiveMeaning? am);

public sealed partial class AssertionsModule
{
    public const int NoTaskmode = 1; // NO_TASKMODE
    public const int DirectTaskmode = 2; // DIRECT_TASKMODE
    public const int ViaSupportFunctionTaskmode = 3; // VIA_SUPPORT_FUNCTION_TASKMODE
    public const int ClaimDefinitionSentenceAdjmMtid = 86; // CLAIM_DEFINITION_SENTENCE_ADJM_MTID
    public const int AssertAdjmMtid = 87; // ASSERT_ADJM_MTID
    public const int PrepareSchemasAdjmMtid = 88; // PREPARE_SCHEMAS_ADJM_MTID
    public const int GenerateInSupportFunctionAdjmMtid = 89; // GENERATE_IN_SUPPORT_FUNCTION_ADJM_MTID
    public const int IndexAdjmMtid = 90; // INDEX_ADJM_MTID
    public const int NoDefinedTaskmodeValues = 3; // NO_DEFINED_TASKMODE_VALUES
}

/// <summary>
/// One meaning of an adjective, and the families of meanings, which supply its
/// behavior (upstream's <c>AdjectiveMeanings::</c>).
/// </summary>
public static partial class AdjectiveMeanings
{
    public static AdjectiveMeaning? New(CompilerModule cm, AdjectiveMeaningFamily? family, object? details, Wording W)
    {
        var am = cm.Foundation.Memory.Create<AdjectiveMeaning>();
        am.DefinedAt = cm.Syntax.CurrentSentence;
        am.IndexingText = W;
        am.OwningAdjective = null;
        am.Domain = AdjectiveMeaningDomains.NewFromText(cm, Wordings.EmptyWording)!;
        am.Family = family;
        am.FamilySpecificData = details;
        am.HasBeenCompiledInSupportFunction = 0;
        am.SchemasPrepared = 0;
        am.NegatedFrom = null;
        InitialiseAllTaskData(cm, am);
        return am;
    }

    public static AdjectiveMeaning? Negate(CompilerModule cm, AdjectiveMeaning? other)
    {
        if (other!.NegatedFrom is not null) InternalErrorException.Raise("cannot negate an already negated AM");
        var am = cm.Foundation.Memory.Create<AdjectiveMeaning>();
        am.DefinedAt = cm.Syntax.CurrentSentence;
        am.IndexingText = other.IndexingText;
        am.OwningAdjective = null;
        am.Domain = CopyDomain(other.Domain);
        am.Family = other.Family;
        am.FamilySpecificData = other.FamilySpecificData;
        am.HasBeenCompiledInSupportFunction = 0;
        am.SchemasPrepared = 0;
        am.NegatedFrom = other;
        NegateTaskData(cm, am, other);
        for (var i = 1; i <= BinaryPredicateFamilies.NoAtomTasks; i++)
        {
            var j = i;
            if (i == BinaryPredicateFamilies.NowAtomTrueTask) j = BinaryPredicateFamilies.NowAtomFalseTask;
            if (i == BinaryPredicateFamilies.NowAtomFalseTask) j = BinaryPredicateFamilies.NowAtomTrueTask;
            CopyTaskData(cm, am.TaskData[j], other.TaskData[i]);
            Schemas.Modify(cm.Calculus, am.TaskData[j].CallToSupportFunction!, "");
        }
        return am;
    }

    /// <summary>A copy of a domain, as upstream's assignment of the structure makes.</summary>
    public static AdjectiveDomainData CopyDomain(AdjectiveDomainData from) => new()
    {
        DomainText = from.DomainText,
        DomainInfs = from.DomainInfs,
        DomainKind = from.DomainKind,
        CurrentlyDetermining = from.CurrentlyDetermining,
        ProblemsThrown = from.ProblemsThrown,
    };

    /// <summary>
    /// A copy of a schema, as upstream's assignment of the structure makes: the
    /// prototype text is shared, and the quoted Inter names are copied.
    /// </summary>
    public static I6Schema? CopySchema(I6Schema? from)
    {
        if (from is null) return null;
        var sch = new I6Schema
        {
            Prototype = from.Prototype,
            NoQuotedInames = from.NoQuotedInames,
            Compiled = from.Compiled,
        };
        for (var i = 0; i < sch.QuotedInames.Length; i++) sch.QuotedInames[i] = from.QuotedInames[i];
        return sch;
    }

    public static void InitialiseTaskData(CompilerModule cm, AdjectiveTaskData? atd)
    {
        atd!.TaskMode = AssertionsModule.NoTaskmode;
        atd.CodeToPerform ??= new I6Schema();
        atd.CallToSupportFunction ??= new I6Schema();
        Schemas.Modify(cm.Calculus, atd.CodeToPerform, "");
        Schemas.Modify(cm.Calculus, atd.CallToSupportFunction, "");
    }

    public static void CopyTaskData(CompilerModule cm, AdjectiveTaskData? to, AdjectiveTaskData? from)
    {
        to!.TaskMode = from!.TaskMode;
        to.CodeToPerform = CopySchema(from.CodeToPerform);
        to.CallToSupportFunction = CopySchema(from.CallToSupportFunction);
    }

    public static void InitialiseAllTaskData(CompilerModule cm, AdjectiveMeaning? am)
    {
        for (var i = 1; i <= BinaryPredicateFamilies.NoAtomTasks; i++)
            InitialiseTaskData(cm, am!.TaskData[i]);
    }

    public static void NegateTaskData(CompilerModule cm, AdjectiveMeaning? am, AdjectiveMeaning? other)
    {
        for (var i = 1; i <= BinaryPredicateFamilies.NoAtomTasks; i++)
        {
            var j = i;
            if (i == BinaryPredicateFamilies.NowAtomTrueTask) j = BinaryPredicateFamilies.NowAtomFalseTask;
            if (i == BinaryPredicateFamilies.NowAtomFalseTask) j = BinaryPredicateFamilies.NowAtomTrueTask;
            CopyTaskData(cm, am!.TaskData[j], other!.TaskData[i]);
            Schemas.Modify(cm.Calculus, am.TaskData[j].CallToSupportFunction!, "");
        }
    }

    public static I6Schema? MakeSchema(CompilerModule cm, AdjectiveMeaning? am, int T)
    {
        var K = AdjectiveMeaningDomains.GetKind(cm, am);
        if (K is null) K = cm.Kinds.KObject;
        var viaSupport = AssertionsModule.DirectTaskmode;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) viaSupport = AssertionsModule.ViaSupportFunctionTaskmode;
        am!.TaskData[T].TaskMode = viaSupport;
        return am.TaskData[T].CodeToPerform;
    }

    public static void PerformTaskViaFunction(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        am!.TaskData[T].TaskMode = AssertionsModule.ViaSupportFunctionTaskmode;

    public static I6Schema? GetSchema(CompilerModule cm, AdjectiveMeaning? am, int T)
    {
        PrepareSchemas(cm, am, T);
        switch (am!.TaskData[T].TaskMode)
        {
            case AssertionsModule.DirectTaskmode:
                return am.TaskData[T].CodeToPerform;
            case AssertionsModule.ViaSupportFunctionTaskmode:
                if (Schemas.Empty(am.TaskData[T].CallToSupportFunction))
                {
                    // Construct a schema for calling the support function
                    var task = T; var negationOperator = "";
                    var useAdj = am.OwningAdjective;
                    if (am.NegatedFrom is not null)
                    {
                        useAdj = am.NegatedFrom.OwningAdjective;
                        switch (T)
                        {
                            case BinaryPredicateFamilies.TestAtomTask: negationOperator = "~~"; break;
                            case BinaryPredicateFamilies.NowAtomTrueTask: task = BinaryPredicateFamilies.NowAtomFalseTask; break;
                            case BinaryPredicateFamilies.NowAtomFalseTask: task = BinaryPredicateFamilies.NowAtomTrueTask; break;
                        }
                    }
                    var iname = RTAdjectives.TaskFnIname(cm, useAdj, task,
                        AdjectiveMeaningDomains.GetKind(cm, am));
                    Schemas.Modify(cm.Calculus, am.TaskData[T].CallToSupportFunction!,
                        "*=-(%s%n(*1))", negationOperator, iname);
                }
                return am.TaskData[T].CallToSupportFunction;
        }
        return null;
    }

    public static I6Schema? GetSchemaWithoutCall(CompilerModule cm, AdjectiveMeaning? am, int T)
    {
        PrepareSchemas(cm, am, T);
        switch (am!.TaskData[T].TaskMode)
        {
            case AssertionsModule.DirectTaskmode:
            case AssertionsModule.ViaSupportFunctionTaskmode:
                return am.TaskData[T].CodeToPerform;
        }
        return null;
    }

    public static AdjectiveMeaningFamily? NewFamily(CompilerModule cm, int N)
    {
        var f = cm.Foundation.Memory.Create<AdjectiveMeaningFamily>();
        f.DefinitionClaimPriority = N;
        f.Methods = new MethodSet();
        return f;
    }

    public static AdjectiveMeaning? ClaimDefinition(CompilerModule cm, ParseNode? q, int sense, Wording AW, Wording DNW,
        Wording CONW, Wording CALLW)
    {
        for (var priority = 0; priority < 10; priority++)
        {
            foreach (var f in cm.Foundation.Memory.LoopOver<AdjectiveMeaningFamily>())
                if (f.DefinitionClaimPriority == priority)
                {
                    // Give this family a chance to claim the definition
                    AdjectiveMeaning? am = null;
                    var rv = f.Methods!.IntCall<AdjmClaimDefinition>(AssertionsModule.ClaimDefinitionSentenceAdjmMtid,
                        fn => fn(cm, f, ref am, q, sense, AW, DNW, CONW, CALLW));
                    if (rv != 0) return am;
                }
        }
        return null;
    }

    public static int Assert(CompilerModule cm, AdjectiveMeaning? am, InferenceSubject? subj, int parity)
    {
        if (am!.NegatedFrom is not null)
        {
            am = am.NegatedFrom; parity = (parity != 0) ? 0 : 1;
        }
        var meaning = am;
        return am.Family!.Methods!.IntCall<AdjmAssert>(AssertionsModule.AssertAdjmMtid,
            fn => fn(cm, meaning.Family, meaning, subj, parity));
    }

    public static void PrepareSchemas(CompilerModule cm, AdjectiveMeaning? am, int task)
    {
        am!.Family!.Methods!.VoidCall<AdjmPrepareSchemas>(AssertionsModule.PrepareSchemasAdjmMtid,
            fn => fn(cm, am.Family, am, task));
        am.SchemasPrepared = 1;
    }

    public static int GenerateInSupportFunction(CompilerModule cm, AdjectiveMeaning? am, int T, StackFrame? phsf)
    {
        var rv = NscgInner(cm, am, T, 1, phsf);
        am!.HasBeenCompiledInSupportFunction = 1;
        return rv;
    }

    public static int CanGenerateInSupportFunction(CompilerModule cm, AdjectiveMeaning? am, int T) =>
        NscgInner(cm, am, T, 0, null);

    public static int NscgInner(CompilerModule cm, AdjectiveMeaning? am, int T, int emitFlag, StackFrame? phsf)
    {
        PrepareSchemas(cm, am, T);
        // Use the I6 schema instead to compile the task, if one exists
        var sch = GetSchemaWithoutCall(cm, am, T);
        if (!Schemas.Empty(sch))
        {
            if (emitFlag != 0)
            {
                var itVar = Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording,
                    LocalVariables.ItVariable(cm));
                var itTerm = Terms.NewConstant(itVar);
                var noTerm = new PcalcTerm(); // upstream passes no second term (NULL)
                CompileSchemas.FromTermsInValContext(cm, sch, ref itTerm, ref noTerm);
            }
            return 1;
        }
        return am!.Family!.Methods!.IntCall<AdjmGenerateInSupportFunction>(
            AssertionsModule.GenerateInSupportFunctionAdjmMtid,
            fn => fn(cm, am.Family, am, T, emitFlag, phsf));
    }

    public static int NonstandardIndexEntry(CompilerModule cm, TextStream? OUT, AdjectiveMeaning? am) =>
        am!.Family!.Methods!.IntCall<AdjmIndex>(AssertionsModule.IndexAdjmMtid,
            fn => fn(cm, am.Family, OUT, am));
}
