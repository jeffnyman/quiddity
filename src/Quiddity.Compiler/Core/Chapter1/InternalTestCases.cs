// Ported from Inform 7, core module: Chapter 1/Internal Test Cases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

/// <summary>Upstream's <c>internal_test_case</c>.</summary>
public sealed class InternalTestCase : Allocated
{
    public InternalTest? WhichMethod;
    public Wording TextSupplyingTheCase;
    public ParseNode? ItcDefinedAt;
}

/// <summary>Upstream's <c>internal_test</c>.</summary>
public sealed class InternalTest : Allocated
{
    public Wording TestName;
    public Action<CompilerModule, TextStream?, InternalTestCase?>? Perform;
    public int ViaLog;
    public int AtStage;
}

public sealed partial class CoreModule
{
    public const int SizeOfGrabBag = 11; // SIZE_OF_GRAB_BAG

    public Filename? InternalTestOutputFile; // internal_test_output_file
}

public static partial class InternalTests
{
    public static InternalTestCase? New(CompilerModule cm, InternalTest? it, Wording W)
    {
        var itc = cm.Foundation.Memory.Create<InternalTestCase>();
        itc.WhichMethod = it;
        itc.TextSupplyingTheCase = W;
        itc.ItcDefinedAt = cm.Syntax.CurrentSentence;
        return itc;
    }

    public static void MakeTestAvailable(CompilerModule cm, TextStream? name, Action<CompilerModule, TextStream?, InternalTestCase?>? perform, int log)
    {
        var it = cm.Foundation.Memory.Create<InternalTest>();
        it.TestName = cm.Words.Feeds.FeedText(name);
        it.Perform = perform;
        it.ViaLog = log;
        it.AtStage = 1;
    }

    public static void MakeLateTestAvailable(CompilerModule cm, TextStream? name, Action<CompilerModule, TextStream?, InternalTestCase?>? perform, int log)
    {
        var it = cm.Foundation.Memory.Create<InternalTest>();
        it.TestName = cm.Words.Feeds.FeedText(name);
        it.Perform = perform;
        it.ViaLog = log;
        it.AtStage = 2;
    }

    public static InternalTest? ByName(CompilerModule cm, Wording W)
    {
        foreach (var it in cm.Foundation.Memory.LoopOver<InternalTest>())
            if (cm.Words.Wordings.Match(W, it.TestName))
                return it;
        return null;
    }

    public static void SetFile(CompilerModule cm, Filename? F) => cm.Core.InternalTestOutputFile = F;

    public static int Run(CompilerModule cm, int stage)
    {
        var f = cm.Foundation;
        var L = new List<InternalTestCase>();
        foreach (var itc in f.Memory.LoopOver<InternalTestCase>())
            if ((itc.WhichMethod is null && stage == 1) ||
                (itc.WhichMethod is not null && itc.WhichMethod.AtStage == stage))
                L.Add(itc);

        if (L.Count == 0) return 0;
        TextStream? OUT = null;
        if (cm.Core.InternalTestOutputFile is not null)
        {
            OUT = Streams.OpenToFile(cm.Foundation, cm.Core.InternalTestOutputFile, TextEncoding.Utf8);
            if (OUT is null)
                Quiddity.Problems.Problems.FatalOnFile(cm.Problems, "Can't open file to write internal test results to",
                    cm.Core.InternalTestOutputFile);
        }
        else
        {
            InternalErrorException.Raise("internal test cases can only be used with -test-output set", "inform7/core-module/Chapter 1/Internal Test Cases.w", 131);
        }

        int noInGroup = 0, noRun = 0;
        foreach (var itc in L)
        {
            noInGroup++;
            if (itc.WhichMethod is null)
            {
                noInGroup = 0;
                f.WriteTo(OUT, "\n%+W\n", itc.TextSupplyingTheCase);
            }
            else
            {
                f.WriteTo(OUT, "%d. %+W\n", noInGroup, itc.TextSupplyingTheCase);
                // Perform an internal test
                var itcSaveDL = f.DebugLog;
                cm.Syntax.CurrentSentence = itc.ItcDefinedAt;
                if (itc.WhichMethod.ViaLog != 0)
                {
                    f.DebugLog = OUT;
                    Streams.EnableDebugging(f.DebugLog);
                    Streams.EnableI6Escapes(f.DebugLog);
                }
                if (itc.WhichMethod.Perform is not null)
                    itc.WhichMethod.Perform(cm, OUT, itc);
                else
                    InternalErrorException.Raise("no test performance function", "inform7/core-module/Chapter 1/Internal Test Cases.w", 168);
                if (itc.WhichMethod.ViaLog != 0)
                {
                    Streams.DisableI6Escapes(f.DebugLog);
                    Streams.DisableDebugging(f.DebugLog);
                    f.DebugLog = itcSaveDL;
                }
                f.WriteTo(OUT, "\n");
            }
            noRun++;
        }
        Streams.Close(OUT);
        return noRun;
    }

    public static void Begin(CompilerModule cm)
    {
        MakeTestAvailable(cm, Str.Literal("adjective"), PerformAdjectiveInternalTest, 0);
        MakeTestAvailable(cm, Str.Literal("dimensions"), PerformDimensionsInternalTest, 1);
        MakeTestAvailable(cm, Str.Literal("kind"), PerformKindInternalTest, 1);
        MakeTestAvailable(cm, Str.Literal("participle"), PerformIngInternalTest, 0);
        MakeTestAvailable(cm, Str.Literal("verb"), PerformVerbInternalTest, 0);
        MakeLateTestAvailable(cm, Str.Literal("index"), PerformIndexInternalTest, 0);
        MakeLateTestAvailable(cm, Str.Literal("eps"), PerformEPSMapInternalTest, 0);
    }

    public static void PerformDimensionsInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        KindsDimensions.LogUnitAnalysis(cm.Kinds);

    public static void PerformVerbInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        Conjugation.Test(cm.Inflections, OUT, itc!.TextSupplyingTheCase, Projects.GetLanguageOfPlay(Task.Project(cm)));

    public static void PerformAdjectiveInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        Adjectives.TestAdjective(cm.Linguistics, OUT, itc!.TextSupplyingTheCase);

    public static void PerformIngInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        Conjugation.TestParticiple(cm.Inflections, OUT, itc!.TextSupplyingTheCase);

    /// <summary>Upstream's <c>IndexStage::index_session_for</c>, as the inform7 build defines it.</summary>
    private static IndexSession IndexSessionFor(CompilerModule cm, InterTree I, InformProject? project)
    {
        var E = Quiddity.Supervisor.Languages.FindFor(cm.Supervisor, Str.Literal("English"), Projects.NestList(project));
        var L = Projects.GetLanguageOfIndex(project);
        Filename? englishText = null;
        if (E != L) englishText = Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(E!), Str.Literal("Index.txt"));
        return IndexStage.IndexSessionFor(cm.Index, I, englishText,
            Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(L!), Str.Literal("Index.txt")));
    }

    public static void PerformIndexInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        var session = IndexSessionFor(cm, Emit.Tree(cm)!, Task.Project(cm));
        var elt = Str.New();
        // Upstream passes the wording, which Elements::test_card writes with %+W.
        cm.Foundation.WriteTo(elt, "%+W", itc!.TextSupplyingTheCase);
        Indexing.GenerateOneElement(session, OUT, elt);
        Indexing.CloseSession(session);
    }

    public static void PerformEPSMapInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc)
    {
        var session = IndexSessionFor(cm, Emit.Tree(cm)!, Task.Project(cm));
        Indexing.GenerateEpsMap(session, null, OUT);
        Indexing.CloseSession(session);
    }

    public static void PerformKindInternalTest(CompilerModule cm, TextStream? OUT, InternalTestCase? itc) =>
        LogPoset(cm,
            Vocabulary.GetLiteralNumberValue(
                cm.Words.Lexer.Word(Wordings.FirstWn(itc!.TextSupplyingTheCase))!));

    public static void LogPoset(CompilerModule cm, int n)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var bases = Quiddity.Kinds.Kinds.LoopOverBaseKinds(km).ToList();
        switch (n)
        {
            case 1:
                f.Log("The subkind relation on (base) kinds:\n");
                foreach (var A in bases)
                {
                    var c = 0;
                    foreach (var B in bases)
                    {
                        if (Quiddity.Kinds.Kinds.ConformsTo(km, A, B) && !Quiddity.Kinds.Kinds.Eq(A, B))
                        {
                            if (c++ == 0) f.Log("%u <= ", A); else f.Log(", ");
                            f.Log("%u", B);
                        }
                    }
                    if (c > 0) f.Log("\n");
                }
                break;
            case 2:
                f.Log("The (always) compatibility relation on (base) kinds, where it differs from <=:\n");
                foreach (var A in bases)
                {
                    var c = 0;
                    foreach (var B in bases)
                    {
                        if (Quiddity.Kinds.Kinds.Compatible(km, A, B) == Quiddity.Kinds.Kinds.AlwaysMatch &&
                            !Quiddity.Kinds.Kinds.ConformsTo(km, A, B) &&
                            !Quiddity.Kinds.Kinds.Eq(A, km.KValue))
                        {
                            if (c++ == 0) f.Log("%u --> ", A); else f.Log(", ");
                            f.Log("%u", B);
                        }
                    }
                    if (c > 0) f.Log("\n");
                }
                break;
            case 3:
                f.Log("The superkind function applied to base kinds:\n");
                foreach (var A in bases)
                {
                    for (var B = A; B is not null; B = Latticework.Super(km, B))
                        f.Log("%u -> ", B);
                    f.Log("\n");
                }
                break;
            case 4:
                f.Log("Looking for partially ordered set violations.\n");
                foreach (var A in bases)
                    if (!Quiddity.Kinds.Kinds.ConformsTo(km, A, A))
                        f.Log("Reflexivity violated: %u\n", A);
                foreach (var A in bases)
                    foreach (var B in bases)
                        if (Quiddity.Kinds.Kinds.ConformsTo(km, A, B) && Quiddity.Kinds.Kinds.ConformsTo(km, B, A) &&
                            !Quiddity.Kinds.Kinds.Eq(A, B))
                            f.Log("Antisymmetry violated: %u, %u\n", A, B);
                foreach (var A in bases)
                    foreach (var B in bases)
                        foreach (var C in bases)
                            if (Quiddity.Kinds.Kinds.ConformsTo(km, A, B) && Quiddity.Kinds.Kinds.ConformsTo(km, B, C) &&
                                !Quiddity.Kinds.Kinds.ConformsTo(km, A, C))
                                f.Log("Transitivity violated: %u, %u, %u\n", A, B, C);
                break;
            case 5:
                f.Log("Looking for maximum violations.\n");
                foreach (var A in bases)
                    foreach (var B in bases)
                        if (!Quiddity.Kinds.Kinds.Eq(Latticework.Join(km, A, B), Latticework.Join(km, B, A)))
                            f.Log("Fail symmetry: max(%u, %u) = %u, but max(%u, %u) = %u\n",
                                A, B, Latticework.Join(km, A, B), B, A, Latticework.Join(km, B, A));
                foreach (var A in bases)
                    foreach (var B in bases)
                        if (!Quiddity.Kinds.Kinds.ConformsTo(km, A, Latticework.Join(km, A, B)))
                            f.Log("Fail maximality(A): max(%u, %u) = %u\n", A, B, Latticework.Join(km, A, B));
                foreach (var A in bases)
                    foreach (var B in bases)
                        if (!Quiddity.Kinds.Kinds.ConformsTo(km, B, Latticework.Join(km, A, B)))
                            f.Log("Fail maximality(B): max(%u, %u) = %u\n", A, B, Latticework.Join(km, A, B));
                foreach (var A in bases)
                    if (!Quiddity.Kinds.Kinds.Eq(Latticework.Join(km, A, A), A))
                        f.Log("Fail: max(%u, %u) = %u\n", A, A, Latticework.Join(km, A, A));
                break;
            case 6:
                {
                    var tests = new Kind?[CoreModule.SizeOfGrabBag];
                    var tv = Quiddity.Kinds.Kinds.BinaryCon(km, km.ConTupleEntry!, cm.If.KDoor, km.KVoid);
                    tests[0] = km.KNumber;
                    tests[1] = cm.If.KContainer;
                    tests[2] = cm.If.KDoor;
                    tests[3] = cm.If.KThing;
                    tests[4] = Quiddity.Kinds.Kinds.UnaryCon(km, km.ConListOf!, cm.If.KContainer);
                    tests[5] = Quiddity.Kinds.Kinds.UnaryCon(km, km.ConListOf!, cm.If.KDoor);
                    tests[6] = Quiddity.Kinds.Kinds.UnaryCon(km, km.ConListOf!, cm.If.KPerson);
                    tests[7] = Quiddity.Kinds.Kinds.UnaryCon(km, km.ConListOf!, cm.If.KThing);
                    tests[8] = Quiddity.Kinds.Kinds.BinaryCon(km, km.ConPhrase!, tv, km.KObject);
                    tests[9] = Quiddity.Kinds.Kinds.BinaryCon(km, km.ConPhrase!,
                        Quiddity.Kinds.Kinds.BinaryCon(km, km.ConTupleEntry!, km.KObject, km.KVoid), cm.If.KDoor);
                    tests[10] = Quiddity.Kinds.Kinds.BinaryCon(km, km.ConPhrase!,
                        Quiddity.Kinds.Kinds.BinaryCon(km, km.ConTupleEntry!, km.KObject, km.KVoid), km.KObject);
                    for (var i = 0; i < CoreModule.SizeOfGrabBag; i++)
                        for (var j = i + 1; j < CoreModule.SizeOfGrabBag; j++)
                        {
                            if (Quiddity.Kinds.Kinds.ConformsTo(km, tests[i], tests[j])) f.Log("%u <= %u\n", tests[i], tests[j]);
                            if (Quiddity.Kinds.Kinds.ConformsTo(km, tests[j], tests[i])) f.Log("%u <= %u\n", tests[j], tests[i]);
                            var M = Latticework.Join(km, tests[i], tests[j]);
                            if (!Quiddity.Kinds.Kinds.Eq(M, km.KValue)) f.Log("max(%u, %u) = %u\n", tests[i], tests[j], M);
                        }
                    break;
                }
        }
    }
}
