// Ported from Inform 7, inbuild/supervisor-module: Chapter 6/Control Structures.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// A control structure such as "if" or "repeat", and how it affects the layout of
/// the phrases around it (upstream's <c>control_structure_phrase</c>).
/// </summary>
public sealed class ControlStructurePhrase
{
    public ControlStructurePhrase? SubordinateTo { get; internal set; }

    public TextStream Mnemonic { get; internal set; } = null!;

    public bool IndentSubblocks { get; internal set; }

    public bool BodyEmptyExceptForSubordinates { get; internal set; }

    public int UsedAtStage { get; internal set; }

    public bool IsALoop { get; internal set; }

    public bool RequiresNewSyntax { get; internal set; }

    public bool AllowRunOn { get; internal set; }

    public string Keyword { get; internal set; } = null!;
}

public sealed partial class SupervisorModule
{
    // The control structures built in to the language (upstream's *_CSP globals).
    public ControlStructurePhrase? SwitchCsp { get; internal set; }

    public ControlStructurePhrase? IfCsp { get; internal set; }

    public ControlStructurePhrase? RepeatCsp { get; internal set; }

    public ControlStructurePhrase? WhileCsp { get; internal set; }

    public ControlStructurePhrase? OtherwiseCsp { get; internal set; }

    public ControlStructurePhrase? AbbreviatedOtherwiseCsp { get; internal set; }

    public ControlStructurePhrase? OtherwiseIfCsp { get; internal set; }

    public ControlStructurePhrase? DefaultCaseCsp { get; internal set; }

    public ControlStructurePhrase? CaseCsp { get; internal set; }

    public ControlStructurePhrase? SayCsp { get; internal set; }

    public ControlStructurePhrase? InsteadCsp { get; internal set; }
}

/// <summary>The syntax of control structures such as repeat, if and otherwise (upstream's <c>ControlStructures::</c>).</summary>
public static class ControlStructures
{
    public const int NoSigf = 0;
    public const int SaySigf = 1;

    public static ControlStructurePhrase New(TextStream mnemonic) => new()
    {
        Mnemonic = Str.Duplicate(mnemonic),
        SubordinateTo = null,
        IndentSubblocks = false,
        BodyEmptyExceptForSubordinates = false,
        UsedAtStage = -1,
        RequiresNewSyntax = false,
        AllowRunOn = false,
        Keyword = "<none>",
        IsALoop = false,
    };

    /// <summary>Some cryptic mnemonics for logging the invocation tree.</summary>
    public static void Log(FoundationModule f, TextStream? OUT, ControlStructurePhrase? csp)
    {
        if (csp is null) f.WriteTo(OUT, "---");
        else f.WriteTo(OUT, "%S", csp.Mnemonic);
    }

    /// <summary>Creates the control structures built in to the language.</summary>
    public static void CreateStandard(SupervisorModule s)
    {
        var switchCsp = s.SwitchCsp = New(Str.Literal("SWI"));
        switchCsp.BodyEmptyExceptForSubordinates = true;
        switchCsp.IndentSubblocks = true;
        switchCsp.RequiresNewSyntax = true;
        switchCsp.Keyword = "if";

        var ifCsp = s.IfCsp = New(Str.Literal("IF"));
        ifCsp.Keyword = "if";

        var repeatCsp = s.RepeatCsp = New(Str.Literal("RPT"));
        repeatCsp.Keyword = "repeat";
        repeatCsp.IsALoop = true;

        var whileCsp = s.WhileCsp = New(Str.Literal("WHI"));
        whileCsp.Keyword = "while";
        whileCsp.IsALoop = true;

        var otherwiseCsp = s.OtherwiseCsp = New(Str.Literal("O"));
        otherwiseCsp.SubordinateTo = ifCsp;
        otherwiseCsp.UsedAtStage = 1;

        var abbreviatedOtherwiseCsp = s.AbbreviatedOtherwiseCsp = New(Str.Literal("AO"));
        abbreviatedOtherwiseCsp.SubordinateTo = ifCsp;
        abbreviatedOtherwiseCsp.UsedAtStage = 1;

        var otherwiseIfCsp = s.OtherwiseIfCsp = New(Str.Literal("OIF"));
        otherwiseIfCsp.SubordinateTo = ifCsp;
        otherwiseIfCsp.UsedAtStage = 0;

        var caseCsp = s.CaseCsp = New(Str.Literal("CAS"));
        caseCsp.SubordinateTo = switchCsp;
        caseCsp.UsedAtStage = 1;
        caseCsp.RequiresNewSyntax = true;
        caseCsp.AllowRunOn = true;

        var defaultCaseCsp = s.DefaultCaseCsp = New(Str.Literal("DEF"));
        defaultCaseCsp.SubordinateTo = switchCsp;
        defaultCaseCsp.UsedAtStage = 2;
        defaultCaseCsp.RequiresNewSyntax = true;
        defaultCaseCsp.AllowRunOn = true;

        s.SayCsp = New(Str.Literal("SAY"));

        s.InsteadCsp = New(Str.Literal("INS"));
    }

    public static bool CommaPossible(SupervisorModule s, ControlStructurePhrase? csp) =>
        csp == s.IfCsp || csp == s.SwitchCsp || csp == s.OtherwiseIfCsp;

    public static bool IsALoop(ControlStructurePhrase? csp) => csp is not null && csp.IsALoop;

    public static bool OpensBlock(SupervisorModule s, ControlStructurePhrase? csp) =>
        csp is not null && csp.SubordinateTo is null && csp != s.SayCsp && csp != s.InsteadCsp;

    public static bool PermitsBreak(SupervisorModule s, ControlStructurePhrase? csp) =>
        csp == s.RepeatCsp || csp == s.WhileCsp;

    public static string Incipit(ControlStructurePhrase? csp) => csp is not null ? csp.Keyword : "<none>";

    /// <summary>Which control structure, if any, a phrase opens (an abbreviated otherwise does not count).</summary>
    public static ControlStructurePhrase? Detect(SupervisorModule s, Wording W)
    {
        if (s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.ControlStructurePhrase, W) != 0)
        {
            var csp = (ControlStructurePhrase?)s.Words.Nonterminals.MostRecentResultP;
            if (csp == s.AbbreviatedOtherwiseCsp) return null;
            return csp;
        }
        return null;
    }

    public static bool AbbreviatedOtherwise(SupervisorModule s, Wording W)
    {
        if (s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.ControlStructurePhrase, W) != 0)
        {
            if (s.Words.Nonterminals.MostRecentResultP == s.AbbreviatedOtherwiseCsp) return true;
        }
        return false;
    }

    public static ControlStructurePhrase? DetectEnd(SupervisorModule s, Wording W)
    {
        if (s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.EndControlStructurePhrase, W) != 0)
            return (ControlStructurePhrase?)s.Words.Nonterminals.MostRecentResultP;
        return null;
    }
}

public sealed partial class SupervisorNonterminals
{
    private int ControlStructurePhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0: xp = s.SwitchCsp; break;
            case 1: xp = s.SwitchCsp; break;
            case 2: xp = s.IfCsp; break;
            case 3: xp = s.RepeatCsp; break;
            case 4: xp = s.WhileCsp; break;
            case 5: xp = s.OtherwiseCsp; break;
            case 6: xp = s.OtherwiseIfCsp; break;
            case 7: xp = s.AbbreviatedOtherwiseCsp; break;
            case 8: xp = s.DefaultCaseCsp; break;
            case 9: xp = s.CaseCsp; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int EndControlStructurePhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0: xp = s.IfCsp; break;
            case 1: xp = s.WhileCsp; break;
            case 2: xp = s.RepeatCsp; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int OtherSignificantPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = ControlStructures.SaySigf; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PhraseWithCommaNotationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int InsteadKeywordC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int PhraseBeginningBlockC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}
