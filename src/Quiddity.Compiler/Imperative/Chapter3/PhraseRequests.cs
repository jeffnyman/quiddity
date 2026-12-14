// Ported from Inform 7, imperative module: Chapter 3/Phrase Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>to_phrase_request</c>.</summary>
public sealed class ToPhraseRequest : Allocated
{
    public IdBody? CompileFrom;
    public Kind? ReqKind;
    public Kind?[] KvInterpretation = new Kind?[27];
    public InterName? ReqIname;
    public InterName? MdIname;
}

public static partial class PhraseRequests
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Phrase Requests.w";

    public static InterName? SimpleRequest(CompilerModule cm, IdBody? idb, Kind? reqKind) =>
        ComplexRequest(cm, idb, reqKind, null, Wordings.EmptyWording);

    public static InterName? ComplexRequest(CompilerModule cm, IdBody? idb, Kind? reqKind, KindVariableDeclaration? kvd, Wording W)
    {
        if (IDTypeData.InvokedInline(cm, idb) != 0)
        {
            var identifier = Str.New();
            var p = CompileImperativeDefn.GetInlineDefinition(cm, idb);
            for (int i = 0; p[i] != 0; i++)
                if (Characters.IsAlpha(p[i]))
                {
                    int j = 0;
                    while ((Characters.IsAlpha(p[i]) || Characters.IsDigit(p[i]) || p[i] == '_') && (j++ < 31))
                        Streams.PutC(p[i++], identifier);
                    break;
                }
            if (Str.Len(identifier) == 0)
            {
                cm.Syntax.CurrentSentence = ImperativeDefinitions.BodyAt(cm, idb);
                var pm = cm.Problems;
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuotePhrase(cm, 2, idb);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_PhraseNamedI6Failed", SourceFile, 78));
                PM.IssueProblemSegment(pm,
                    "You wrote %1, defining the phrase '%2' with a piece of Inform 6 " +
                    "code, but also giving it a name as a function to be used in an " +
                    "equation, or in some functional programming context. That's only " +
                    "allowed if the I6 definition consists simply of a call to an " +
                    "I6 function - and this doesn't, so far as I can see.");
                PM.IssueProblemEnd(pm);
                cm.Foundation.WriteTo(identifier, "ErrorRecoverySymbol");
            }
            return HierarchyLocations.FindByName(Emit.Tree(cm), identifier);
        }
        var req = RequestInner(cm, idb, reqKind, kvd, W);
        return req!.ReqIname;
    }

    public static ToPhraseRequest? RequestInner(CompilerModule cm, IdBody? idb, Kind? K, KindVariableDeclaration? kvd, Wording W)
    {
        if (idb is null || K is null) InternalErrorException.Raise("bad request", "inform7/imperative-module/Chapter 3/Phrase Requests.w", 113);
        if (!KindsBehaviour.Semidefinite(cm.Kinds, K))
        {
            var pm = cm.Problems;
            cm.Foundation.Log("Kind K = %u\n", K);
            PM.QuoteSource(pm, 1, ImperativeDefinitions.BodyAt(cm, idb));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_UndeterminedKind", SourceFile, 117));
            if (Wordings.Empty(W))
            {
                PM.IssueProblemSegment(pm,
                    "The phrase %1 needs to be used in such a way that I know what kinds " +
                    "of values go into it.");
            }
            else
            {
                PM.QuoteWordingAsSource(pm, 2, W);
                PM.IssueProblemSegment(pm,
                    "The phrase %1 needs to be used in such a way that I know what kinds " +
                    "of values go into it; so I'm not sure how to make sense of it from %2.");
            }
            PM.IssueProblemEnd(pm);
        }

        foreach (var existing in cm.Foundation.Memory.LoopOver<ToPhraseRequest>())
            if (idb == existing.CompileFrom)
                if (Quiddity.Kinds.Kinds.Eq(K, existing.ReqKind))
                    return existing;

        var req = cm.Foundation.Memory.Create<ToPhraseRequest>();
        req.ReqKind = K;
        req.CompileFrom = idb;
        Latticework.UnpackKvd(req.KvInterpretation, kvd);
        var P = Hierarchy.PackageWithin(cm, RuntimeModule.RequestsHap,
            CompileImperativeDefn.RequestsPackage(cm, idb));
        req.ReqIname = Hierarchy.MakeInameIn(cm, RuntimeModule.PhraseFnHl, P);
        req.MdIname = Hierarchy.MakeInameIn(cm, RuntimeModule.PhraseSyntaxMdHl, P);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "phrase request (%u) for '%W'",
            K, Node.GetText(req.CompileFrom!.HeadOfDefn!.At));
        Sequence.Queue(cm, CompilationAgent, req, desc);
        return req;
    }

    public static Kind? KindOfRequest(CompilerModule cm, ToPhraseRequest? req)
    {
        if (req is null) InternalErrorException.Raise("null request", "inform7/imperative-module/Chapter 3/Phrase Requests.w", 158);
        return req!.ReqKind;
    }

    public static Kind?[]? KindVariablesForRequest(CompilerModule cm, ToPhraseRequest? req)
    {
        if (req is null) InternalErrorException.Raise("null request", "inform7/imperative-module/Chapter 3/Phrase Requests.w", 163);
        return req!.KvInterpretation;
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? task)
    {
        var req = (ToPhraseRequest)task!.Data!;
        CompileImperativeDefn.Go(cm, req.CompileFrom, null, req, null);
        int compiled = cm.Assertions.TotalPhrasesCompiled;
        CompileImperativeDefn.AdvanceProgressBar(cm, req.CompileFrom, ref compiled, cm.Assertions.TotalPhrasesToCompile);
        cm.Assertions.TotalPhrasesCompiled = compiled;
        req.CompileFrom!.CompilationData.AtLeastOneCompiledFormNeeded = 0;
    }

    public static void InvokeToBegin(CompilerModule cm)
    {
        if (Task.BeginExecutionAtToBegin(cm) != 0)
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.SubmainHl);
            var save = ImperativeFunctions.Begin(cm, iname);
            var beginner = ToPhraseFamily.ToBegin(cm);
            if (beginner is not null)
            {
                var beginFn = SimpleRequest(cm, beginner.BodyOfDefn,
                    Quiddity.Kinds.Kinds.FunctionKind(cm.Kinds, 0, [], cm.Kinds.KNil));
                EmitCode.Call(cm, beginFn);
            }
            ImperativeFunctions.End(cm, save);
            Hierarchy.MakeAvailable(cm, iname);
        }
    }
}
