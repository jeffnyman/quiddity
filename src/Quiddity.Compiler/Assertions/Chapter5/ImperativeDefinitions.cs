// Ported from Inform 7, assertions module: Chapter 5/Imperative Definitions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>imperative_defn</c>.</summary>
public sealed class ImperativeDefn : Allocated
{
    public ImperativeDefnFamily? Family;
    public object? FamilySpecificData;
    public ParseNode? At;
    public IdBody? BodyOfDefn;
    public Wording LogText;
}

/// <summary>Upstream's <c>id_body</c>.</summary>
public sealed class IdBody : Allocated
{
    public ImperativeDefn? HeadOfDefn;
    public IdTypeData TypeData = new();
    public IdRuntimeContextData RuntimeContextData = new();
    public IdCompilationData CompilationData = new();
}

public sealed partial class AssertionsModule
{
    public const int MaxInlineDefnLength = 1024; // MAX_INLINE_DEFN_LENGTH

    public int TotalPhrasesToCompile; // total_phrases_to_compile
    public int TotalPhrasesCompiled; // total_phrases_compiled
}

public sealed partial class AssertionsNonterminals
{
    private int InlinePhraseDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.DecidesNothingMor; break;
            case 1: x = AssertionsModule.DecidesConditionMor; break;
            case 2: x = AssertionsModule.DecidesValueMor; break;
            case 3: x = AssertionsModule.DontKnowMor; break;
            case 4:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    ImperativeDefinitions.P("PM_TailAfterInline", 239),
                    "some unexpected text appears after the tail of an inline definition",
                    "placed within '(-' and '-)' markers to indicate that it is written in " +
                    "Inform 6. Here, there seems to be something extra after the '-)'.");
                return 0;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class ImperativeDefinitions
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/Imperative Definitions.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static ImperativeDefn? New(CompilerModule cm, ParseNode? p)
    {
        var id = cm.Foundation.Memory.Create<ImperativeDefn>();
        id.At = p;
        id.BodyOfDefn = null;
        id.Family = null;
        id.FamilySpecificData = null;
        id.LogText = Node.GetText(p);
        cm.Foundation.LogIf(ImperativeModule.PhraseCreationsDa, "Creating imperative definition: <%W>\n", id.LogText);
        cm.Syntax.CurrentSentence = p;
        ImperativeDefinitionFamilies.Identify(cm, id);
        return id;
    }

    public static void WriteCommentDescribing(CompilerModule cm, ImperativeDefn? id)
    {
        var C = Str.New();
        cm.Foundation.WriteTo(C, "%~W:", id!.LogText);
        EmitCode.Comment(cm, C);
    }

    public static void AssessAll(CompilerModule cm)
    {
        var initialProblemCount = cm.Foundation.Errors.ProblemCount;
        var mem = cm.Foundation.Memory;
        {
            var total = mem.NumberCreated<ImperativeDefn>();
            var created = 0;
            foreach (var id in mem.LoopOver<ImperativeDefn>())
            {
                created++;
                if ((created % 10) == 0)
                    ProgressBar.Update(cm, 3, (float)created / (float)total);
                cm.Syntax.CurrentSentence = id.At;
                ImperativeDefinitionFamilies.Assess(cm, id);
                if ((!Node.Is(id.At!.Next, (uint)CoreModule.DefnContNt)) && (id.At.Down is null) &&
                    (ImperativeDefinitionFamilies.AllowsEmpty(cm, id) == 0))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_Undefined", 96),
                        "there doesn't seem to be any definition here",
                        "so I can't see what this rule or phrase would do.");
                }
                else
                {
                    id.BodyOfDefn = NewBody(cm, id);
                    DetectInline(cm, id);
                    ImperativeDefinitionFamilies.GivenBody(cm, id);
                    CompileImperativeDefn.InitialiseStackFrame(cm, id.BodyOfDefn);
                }
            }
            if (initialProblemCount < cm.Foundation.Errors.ProblemCount) return;
        }
        foreach (var idf in mem.LoopOver<ImperativeDefnFamily>())
        {
            ImperativeDefinitionFamilies.Register(cm, idf);
            if (initialProblemCount < cm.Foundation.Errors.ProblemCount) return;
        }
        foreach (var id in mem.LoopOver<ImperativeDefn>())
            id.BodyOfDefn!.RuntimeContextData = ImperativeDefinitionFamilies.ToPhrcd(cm, id)!;
        if (initialProblemCount < cm.Foundation.Errors.ProblemCount) return;
        foreach (var idf in mem.LoopOver<ImperativeDefnFamily>())
        {
            ImperativeDefinitionFamilies.AssessmentComplete(cm, idf);
            if (initialProblemCount < cm.Foundation.Errors.ProblemCount) return;
        }
    }

    public static void CompileFirstBlock(CompilerModule cm)
    {
        var a = cm.Assertions;
        var mem = cm.Foundation.Memory;
        a.TotalPhrasesCompiled = 0;
        foreach (var idb in mem.LoopOver<IdBody>())
            if (idb.CompilationData.AtLeastOneCompiledFormNeeded != 0)
                a.TotalPhrasesToCompile++;
        foreach (var idf in mem.LoopOver<ImperativeDefnFamily>())
            if (idf.CompileLast == 0)
                ImperativeDefinitionFamilies.Compile(cm, idf, ref a.TotalPhrasesCompiled, a.TotalPhrasesToCompile);
        foreach (var idf in mem.LoopOver<ImperativeDefnFamily>())
            if (idf.CompileLast != 0)
                ImperativeDefinitionFamilies.Compile(cm, idf, ref a.TotalPhrasesCompiled, a.TotalPhrasesToCompile);
    }

    public static IdBody? NewBody(CompilerModule cm, ImperativeDefn? id)
    {
        cm.Foundation.LogIf(ImperativeModule.PhraseCreationsDa, "Creating body: <%W>\n", id!.LogText);
        var body = cm.Foundation.Memory.Create<IdBody>();
        body.HeadOfDefn = id;
        body.RuntimeContextData = RuntimeContextData.New(cm)!;
        body.TypeData = IDTypeData.New(cm)!;
        body.CompilationData = CompileImperativeDefn.NewData(cm, id.At)!;
        return body;
    }

    public static void DetectInline(CompilerModule cm, ImperativeDefn? id)
    {
        var p = id!.At!;
        int inlineWn = -1, mor = AssertionsModule.DontKnowMor;
        var nt = cm.Assertions.Nonterminals.InlinePhraseDefinition;
        if ((p.Down is not null) && (p.Down.Down is not null) && (p.Down.Down.Next is null) &&
            (cm.Words.Preform.ParseNtAgainstWordRange(nt, Node.GetText(p.Down.Down)) != 0))
        {
            inlineWn = Wordings.FirstWn(nt.GetRW(1));
            mor = cm.Words.Nonterminals.MostRecentResult;
        }
        if (inlineWn >= 0)
        {
            if (Wide.Len(cm.Words.Lexer.WordText(inlineWn).AsSpan()) >= AssertionsModule.MaxInlineDefnLength)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_InlineTooLong", 278),
                    "the inline definition of this 'to...' phrase is too long",
                    "using a quantity of Inform 6 code which exceeds the fairly small limit allowed. You " +
                    "will need either to write the phrase definition in Inform 7, or to call an I6 routine " +
                    "which you define elsewhere with an 'Include ...'.");
            if (ImperativeDefinitionFamilies.AllowsInline(cm, id) == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_InlineRule", 266),
                    "only 'to...' phrases can be given inline Inform 6 definitions",
                    "and in particular rules and adjective definitions can't.");
            var idb = id.BodyOfDefn!;
            IDTypeData.MakeInline(cm, idb.TypeData);
            CompileImperativeDefn.MakeInline(cm, idb, inlineWn, mor);
        }
    }

    public static void LogBody(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) { cm.Foundation.Log("RULE:NULL"); return; }
        cm.Foundation.Log("%n", CompileImperativeDefn.Iname(cm, idb));
    }

    public static void LogBodyFuller(CompilerModule cm, IdBody? idb) =>
        IDTypeData.LogBriefly(cm, idb!.TypeData);

    public static void WriteHTMLRepresentation(CompilerModule cm, TextStream? OUT, IdBody? idb, int format) =>
        IDTypeData.WriteHTMLRepresentation(cm, OUT, idb!.TypeData, format, null);

    public static ParseNode? HeaderAt(CompilerModule cm, ImperativeDefn? id)
    {
        if (id is null) return null;
        return id.At;
    }

    public static ParseNode? BodyAt(CompilerModule cm, IdBody? idb) => idb!.HeadOfDefn!.At;
}
