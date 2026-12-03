// Ported from Inform 7, assertions module: Chapter 5/Phrase Options.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>id_options_data</c>.</summary>
public sealed class IdOptionsData
{
    public PhraseOption?[] OptionsPermitted = new PhraseOption?[16];
    public int NoOptionsPermitted;
    public Wording OptionsDeclaration;
    public int MultipleOptionsPermitted;
}

/// <summary>Upstream's <c>phrase_option</c>.</summary>
public sealed class PhraseOption
{
    public Wording Name;
}

public sealed partial class AssertionsModule
{
    public const int MaxOptionsPerPhrase = 16; // MAX_OPTIONS_PER_PHRASE

    public int PmTooManyPhraseOptionsIssued; // PM_TooManyPhraseOptions_issued
    public IdOptionsData? PhodBeingParsed; // phod_being_parsed
    public IdBody? IdbBeingParsed; // idb_being_parsed
    public int PhodBeingParsedSilently; // phod_being_parsed_silently
}

public sealed partial class AssertionsNonterminals
{
    private int PhraseOptionR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var bitmap = PhraseOptions.ParsePhod(cm, cm.Assertions.PhodBeingParsed, w);
        if (bitmap == -1) return 0;
        x = bitmap;
        return 1;
    }

    private int PhraseOptionDeclListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = r[2]; xp = rp[2]; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseOptionDeclTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = 1; break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseOptionDeclSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = null; return cm.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1:
                PhraseOptions.PhodAddPhraseOption(cm, cm.Assertions.PhodBeingParsed, w);
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseOptionListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            case 1: x = r[1] | r[2]; break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseOptionTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseOptionSettingEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var a = cm.Assertions;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                if ((!cm.Words.Preform.PreformLookaheadMode) && (a.PhodBeingParsedSilently == 0))
                {
                    Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Pb.QuoteWording(cm.Problems, 2, w);
                    CoreProblems.QuotePhrase(cm, 3, a.IdbBeingParsed);
                    Pb.QuoteWording(cm.Problems, 4, a.PhodBeingParsed!.OptionsDeclaration);
                    if (a.PhodBeingParsed.NoOptionsPermitted > 1)
                    {
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), PhraseOptions.P("PM_NotAPhraseOption", 256));
                        Pb.IssueProblemSegment(cm.Problems,
                            "You wrote %1, but '%2' is not one of the options allowed on " +
                            "the end of the phrase '%3'. (The options allowed are: '%4'.)");
                        Pb.IssueProblemEnd(cm.Problems);
                    }
                    else
                    {
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), PhraseOptions.P("PM_NotTheOnlyPhraseOption", 263));
                        Pb.IssueProblemSegment(cm.Problems,
                            "You wrote %1, but the only option allowed on the end of the " +
                            "phrase '%3' is '%4', so '%2' is not something I know how to " +
                            "deal with.");
                        Pb.IssueProblemEnd(cm.Problems);
                    }
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class PhraseOptions
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/Phrase Options.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static IdOptionsData? New(CompilerModule cm, Wording W) => new()
    {
        NoOptionsPermitted = 0,
        MultipleOptionsPermitted = 0,
        OptionsDeclaration = W,
    };

    public static int AllowsOptions(CompilerModule cm, IdBody? idb)
    {
        var phod = idb!.TypeData.OptionsData;
        if (phod.NoOptionsPermitted > 0) return 1;
        return 0;
    }

    public static void PhodAddPhraseOption(CompilerModule cm, IdOptionsData? phod, Wording W)
    {
        var a = cm.Assertions;
        cm.Foundation.LogIf(ImperativeModule.PhraseCreationsDa, "Adding phrase option <%W>\n", W);
        if (phod!.NoOptionsPermitted >= AssertionsModule.MaxOptionsPerPhrase)
        {
            if (a.PmTooManyPhraseOptionsIssued == 0)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_TooManyPhraseOptions", 66),
                    "a phrase is only allowed to have 16 different options",
                    "so either some of these will need to go, or you may want to consider " +
                    "breaking up the phrase into simpler ones whose usage is easier to describe.");
            a.PmTooManyPhraseOptionsIssued = 1;
            return;
        }
        a.PmTooManyPhraseOptionsIssued = 0;

        var po = new PhraseOption { Name = W };
        phod.OptionsPermitted[phod.NoOptionsPermitted++] = po;
    }

    public static int ParsePhod(CompilerModule cm, IdOptionsData? phod, Wording W)
    {
        for (var i = 0; i < phod!.NoOptionsPermitted; i++)
            if (cm.Words.Wordings.Match(W, phod.OptionsPermitted[i]!.Name))
                return (1 << i);
        return -1;
    }

    public static int Parse(CompilerModule cm, IdBody? idb, Wording W) =>
        ParsePhod(cm, idb!.TypeData.OptionsData, W);

    public static void ParseDeclaredOptions(CompilerModule cm, IdOptionsData? phod, Wording W)
    {
        if (Wordings.Nonempty(W))
        {
            phod!.OptionsDeclaration = W;
            cm.Assertions.PhodBeingParsed = phod;
            cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.PhraseOptionDeclList, W);
            if (cm.Words.Nonterminals.MostRecentResult != 0) phod.MultipleOptionsPermitted = 1;
        }
    }

    public static int ParseInvokedOptions(CompilerModule cm, ParseNode? inv, int silently)
    {
        var a = cm.Assertions;
        var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
        var W = Invocations.GetPhraseOptions(cm, inv);

        a.IdbBeingParsed = idb;
        a.PhodBeingParsed = a.IdbBeingParsed!.TypeData.OptionsData;

        var bitmap = 0;
        var pc = cm.Foundation.Errors.ProblemCount;
        {
            var s = a.PhodBeingParsedSilently;
            a.PhodBeingParsedSilently = silently;
            if (cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.PhraseOptionList, W) != 0)
                bitmap = cm.Words.Nonterminals.MostRecentResult;
            a.PhodBeingParsedSilently = s;

            if ((cm.Foundation.Errors.ProblemCount == pc) &&
                (a.PhodBeingParsed.MultipleOptionsPermitted == 0))
            {
                if ((bitmap & (bitmap - 1)) != 0)
                {
                    if (silently == 0)
                    {
                        Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                        Pb.QuoteWording(cm.Problems, 2, W);
                        CoreProblems.QuotePhrase(cm, 3, idb);
                        Pb.QuoteWording(cm.Problems, 4, a.PhodBeingParsed.OptionsDeclaration);
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                            P("PM_PhraseOptionsExclusive", 222));
                        Pb.IssueProblemSegment(cm.Problems,
                            "You wrote %1, supplying the options '%2' to the phrase '%3', but " +
                            "the options listed for this phrase ('%4') are mutually exclusive.");
                        Pb.IssueProblemEnd(cm.Problems);
                    }
                    return 0;
                }
            }
        }

        Invocations.SetPhraseOptionsBitmap(cm, inv, bitmap);
        if (cm.Foundation.Errors.ProblemCount > pc) return 0;
        return 1;
    }
}
