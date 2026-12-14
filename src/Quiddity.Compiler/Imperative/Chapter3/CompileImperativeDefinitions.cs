// Ported from Inform 7, imperative module: Chapter 3/Compile Imperative Definitions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>id_compilation_data</c>.</summary>
public sealed class IdCompilationData
{
    public StackFrame IdStackFrame = new();
    public int AtLeastOneCompiledFormNeeded;
    public int InlineMor;
    public int InlineWn;
    public InterSchema? InlineFrontSchema;
    public InterSchema? InlineBackSchema;
    public int InterDefnConverted;
    public PackageRequest? RequestsPackage;
    public List<LabelNamespace>? LabelNamespaces;
    public int CompileWithRunTimeDebugging;
    public InterName? PhIname;
}

public static partial class CompileImperativeDefn
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w";

    public static void NotFromPhrase(CompilerModule cm, IdBody? idb, ref int i, int maxI, SharedVariableAccessList? legible, Rule? R)
    {
        if (idb!.CompilationData.AtLeastOneCompiledFormNeeded != 0)
        {
            Go(cm, idb, legible, null, R);
            AdvanceProgressBar(cm, idb, ref i, maxI);
            idb.CompilationData.AtLeastOneCompiledFormNeeded = 0;
        }
    }

    public static void AdvanceProgressBar(CompilerModule cm, IdBody? idb, ref int i, int maxI)
    {
        if (idb!.CompilationData.AtLeastOneCompiledFormNeeded != 0)
        {
            i++;
            ProgressBar.Update(cm, 4, (float)i / (float)maxI);
        }
    }

    public static void Go(CompilerModule cm, IdBody? idb, SharedVariableAccessList? legible, ToPhraseRequest? req, Rule? R)
    {
        var codeAt = ImperativeDefinitions.BodyAt(cm, idb);
        if (Node.Is(codeAt!.Next, (uint)CoreModule.DefnContNt)) codeAt = codeAt.Next;

        cm.Foundation.LogIf(ImperativeModule.PhraseCompilationDa, "Compiling phrase:\n$T", codeAt);

        cm.Syntax.CurrentSentence = codeAt;
        var frame = idb!.CompilationData.IdStackFrame;
        var iname = req is not null ? req.ReqIname : Iname(cm, idb);
        var mdIname = req?.MdIname;

        // Set up the stack frame for this compilation request
        var idtd = idb.TypeData;
        Kind? versionKind;
        if (req is not null) versionKind = PhraseRequests.KindOfRequest(cm, req);
        else versionKind = IDTypeData.Kind(cm, idtd);
        SetUpStackFrameForCompilation(cm, frame, idtd, versionKind, 0);

        if (req is not null) Frames.SetKindVariables(cm, frame, PhraseRequests.KindVariablesForRequest(cm, req));
        else Frames.SetKindVariables(cm, frame, null);

        Frames.SetSharedVariableAccessList(cm, frame, legible);

        LocalVariableSlates.DeallocateAll(cm, frame);
        PreformCache.WarnOfChanges(cm.Syntax);

        var save = ImperativeFunctions.BeginFromIdb(cm, iname, frame, idb);

        // Compile some commentary about the function to follow
        if (req is null)
        {
            EmitCode.Comment(cm, Str.Literal("No specific request"));
        }
        else
        {
            var C = Str.New();
            cm.Foundation.WriteTo(C, "Request %d: ", req.AllocationId);
            KindsTextual.Write(cm.Kinds, C, PhraseRequests.KindOfRequest(cm, req));
            EmitCode.Comment(cm, C);
        }
        ImperativeDefinitions.WriteCommentDescribing(cm, idb.HeadOfDefn);

        // Compile the body of the routine
        cm.Syntax.CurrentSentence = codeAt;
        if (RTRules.CompileTestHead(cm, idb, R) == 0)
        {
            if (codeAt is not null)
            {
                VerifyTree.VerifyStructureFrom(cm.Syntax, codeAt);
                CompileBlocksAndLines.FullDefinitionBody(cm, 1, codeAt.Down, 1);
                VerifyTree.VerifyStructureFrom(cm.Syntax, codeAt);
            }
            cm.Syntax.CurrentSentence = codeAt;
            RTRules.CompileTestTail(cm, idb, R);

            // Compile a terminal return statement
            EmitCode.Inv(cm, Primitives.ReturnBip);
            EmitCode.Down(cm);
            var K = Frames.GetKindReturned(cm);
            if (K is not null)
            {
                if (DefaultValues.Val(cm, K, Wordings.EmptyWording, "value decided by this phrase") != 1)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_DefaultDecideFails", SourceFile, 117),
                        "it's not possible to decide such a value",
                        "so this can't be allowed.");
                    EmitCode.ValNumber(cm, 0);
                }
            }
            else
            {
                EmitCode.ValNumber(cm, 0);
            }
            EmitCode.Up(cm);
        }
        ImperativeFunctions.End(cm, save);

        if (mdIname is not null)
        {
            var syn = Str.New();
            cm.Foundation.WriteTo(syn, "%W", idb.HeadOfDefn!.LogText);
            Emit.TextConstant(cm, mdIname, syn);
        }
        cm.Syntax.CurrentSentence = null;
    }

    public static IdCompilationData? NewData(CompilerModule cm, ParseNode? p) =>
        new()
        {
            IdStackFrame = Frames.New(cm)!,
            AtLeastOneCompiledFormNeeded = 1,
            InlineWn = -1,
            InlineFrontSchema = null,
            InlineBackSchema = null,
            InterDefnConverted = 0,
            InlineMor = AssertionsModule.DontKnowMor,
            PhIname = null,
            LabelNamespaces = new List<LabelNamespace>(),
            RequestsPackage = null,
            CompileWithRunTimeDebugging = 0,
        };

    public static void SetIname(CompilerModule cm, IdBody? idb, InterName? iname) =>
        idb!.CompilationData.PhIname = iname;

    public static InterName? Iname(CompilerModule cm, IdBody? idb) => idb!.CompilationData.PhIname;

    public static int IsInline(CompilerModule cm, IdBody? idb) =>
        idb!.CompilationData.InlineWn < 0 ? 0 : 1;

    public static void MakeInline(CompilerModule cm, IdBody? idb, int inlineWn, int mor)
    {
        idb!.CompilationData.InlineWn = inlineWn;
        idb.CompilationData.InlineMor = mor;
        idb.CompilationData.AtLeastOneCompiledFormNeeded = 0;
    }

    public static WideText GetInlineDefinition(CompilerModule cm, IdBody? idb)
    {
        if (idb!.CompilationData.InlineWn < 0)
            InternalErrorException.Raise("tried to access inline definition of non-inline phrase", "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w", 198);
        return cm.Words.Lexer.WordText(idb.CompilationData.InlineWn);
    }

    /// <summary>Converts the inline definition to schemas on first use.</summary>
    private static void EnsureSchemasConverted(CompilerModule cm, IdBody idb)
    {
        var cd = idb.CompilationData;
        if (cd.InterDefnConverted == 0)
        {
            if (cd.InlineWn >= 0)
            {
                cm.Building.Schemas.FromInlinePhraseDefinition(GetInlineDefinition(cm, idb),
                    out cd.InlineFrontSchema, out cd.InlineBackSchema, Provenance.Nowhere());
                IssueSchemaErrors(cm, cm.Syntax.CurrentSentence, cd.InlineFrontSchema, cd.InlineBackSchema);
            }
            cd.InterDefnConverted = 1;
        }
    }

    public static InterSchema? GetFrontSchema(CompilerModule cm, IdBody? idb)
    {
        EnsureSchemasConverted(cm, idb!);
        return idb!.CompilationData.InlineFrontSchema;
    }

    public static InterSchema? GetBackSchema(CompilerModule cm, IdBody? idb)
    {
        EnsureSchemasConverted(cm, idb!);
        return idb!.CompilationData.InlineBackSchema;
    }

    public static void IssueSchemaErrors(CompilerModule cm, ParseNode? from, InterSchema? sch1, InterSchema? sch2)
    {
        int E = sch1!.ParsingErrors?.Count ?? 0;
        if (sch2 is not null) E += sch2.ParsingErrors?.Count ?? 0;
        if (E > 0)
        {
            var pm = cm.Problems;
            PM.QuoteSource(pm, 1, from);
            PM.QuoteStream(pm, 4, sch1.ConvertedFrom);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_InlineSchemaErrors", SourceFile, 236));
            PM.IssueProblemSegment(pm,
                "In %1, syntax error(s) were found in the '(-' ... '-)' schema '%4':");
            int ec = 1;
            if (sch1.ParsingErrors is not null)
                foreach (var err in sch1.ParsingErrors)
                {
                    PM.QuoteNumber(pm, 2, ec);
                    PM.QuoteStream(pm, 3, err.Message);
                    PM.IssueProblemSegment(pm, "%P (%2). %3");
                    ec++;
                }
            if (sch2 is not null && sch2.ParsingErrors is not null)
                foreach (var err in sch2.ParsingErrors)
                {
                    PM.QuoteNumber(pm, 2, ec);
                    PM.QuoteStream(pm, 3, err.Message);
                    PM.IssueProblemSegment(pm, "%P (%2). %3");
                    ec++;
                }
            PM.IssueProblemEnd(pm);
        }
    }

    public static void PrepareForRequests(CompilerModule cm, IdBody? idb) =>
        idb!.CompilationData.RequestsPackage =
            Hierarchy.LocalPackageTo(cm, RuntimeModule.PhrasesHap, idb.HeadOfDefn!.At);

    public static PackageRequest? RequestsPackage(CompilerModule cm, IdBody? idb) =>
        idb!.CompilationData.RequestsPackage;

    public static void InitialiseStackFrame(CompilerModule cm, IdBody? body)
    {
        var frame = body!.CompilationData.IdStackFrame;
        SetUpStackFrameForCompilation(cm, frame, body.TypeData, IDTypeData.Kind(cm, body.TypeData), 1);
        if (PhraseOptions.AllowsOptions(cm, body) != 0)
            LocalVariables.OptionsParameterIsNeeded(cm, frame);
    }

    public static void SetUpStackFrameForCompilation(CompilerModule cm, StackFrame? frame, IdTypeData? idtd, Kind? kindInThisCompilation, int first)
    {
        var km = cm.Kinds;
        if (Quiddity.Kinds.Kinds.GetConstruct(kindInThisCompilation) != km.ConPhrase)
            InternalErrorException.Raise("not a function kind", "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w", 295);

        Quiddity.Kinds.Kinds.BinaryConstructionMaterial(kindInThisCompilation, out var args, out var ret);

        int N = IDTypeData.GetNoTokens(cm, idtd);
        for (int i = 0; i < N; i++)
        {
            if (Quiddity.Kinds.Kinds.GetConstruct(args) != km.ConTupleEntry) InternalErrorException.Raise("bad tupling", "inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w", 302);
            Quiddity.Kinds.Kinds.BinaryConstructionMaterial(args, out var K, out args);
            if (first != 0)
            {
                LocalVariables.NewCallParameter(cm, frame, idtd!.TokenSequence[i].TokenName, K);
            }
            else
            {
                var lvar = LocalVariables.GetIthParameter(cm, frame, i);
                if (lvar is not null) LocalVariables.SetKind(cm, lvar, K);
            }
        }

        if (Quiddity.Kinds.Kinds.Eq(ret, km.KNil)) Frames.SetKindReturned(cm, frame, null);
        else Frames.SetKindReturned(cm, frame, ret);
    }
}
