// Ported from Inform 7, runtime module: Chapter 2/General Parsing Routines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>gpr_kit</c>.</summary>
public sealed class GprKit
{
    public InterSymbol? CurAddrS;
    public InterSymbol? CurLenS;
    public InterSymbol? CurWordS;
    public InterSymbol? FS;
    public InterSymbol? GS;
    public InterSymbol? GroupWnS;
    public InterSymbol? InstanceS;
    public InterSymbol? MatchedNumberS;
    public InterSymbol? MidWordS;
    public InterSymbol? NS;
    public InterSymbol? OriginalWnS;
    public InterSymbol? PassS;
    public InterSymbol? Pass1NS;
    public InterSymbol? Pass2NS;
    public InterSymbol? RangeFromS;
    public InterSymbol? RangeWordsS;
    public InterSymbol? RvS;
    public LocalVariable? RvLv;
    public InterSymbol? SgnS;
    public InterSymbol? SpnS;
    public InterSymbol? SsS;
    public InterSymbol? TotS;
    public InterSymbol? TryFromWnS;
    public InterSymbol? VS;
    public InterSymbol? WS;
    public InterSymbol? WposS;
    public InterSymbol? XS;
    public InterSymbol? FailLabel;
    public int LabelCount;
    public int CurrentGrammarBlock;
    public int GVISVALUEInstanceMode;
}

/// <summary>
/// General parsing routines: the local variables and labels which compiled grammar
/// functions use (upstream's <c>GPRs::</c>).
/// </summary>
public static partial class GPRs
{
    public static GprKit NewKit(CompilerModule cm) => new()
    {
        CurAddrS = null,
        CurLenS = null,
        CurWordS = null,
        FS = null,
        GS = null,
        GroupWnS = null,
        InstanceS = null,
        MatchedNumberS = null,
        MidWordS = null,
        NS = null,
        OriginalWnS = null,
        PassS = null,
        Pass1NS = null,
        Pass2NS = null,
        RangeFromS = null,
        RangeWordsS = null,
        RvS = null,
        RvLv = null,
        SgnS = null,
        SpnS = null,
        SsS = null,
        TotS = null,
        TryFromWnS = null,
        VS = null,
        WS = null,
        WposS = null,
        XS = null,
        FailLabel = null,
        LabelCount = 0,
        CurrentGrammarBlock = 0,
        GVISVALUEInstanceMode = 0,
    };

    public static void AddStandardVars(CompilerModule cm, GprKit? kit)
    {
        kit!.GroupWnS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("group_wn"));
        kit.VS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("v"));
        kit.WS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("w"));
        kit.RvLv = LocalVariables.NewInternal(cm, Str.Literal("rv"));
        kit.RvS = LocalVariables.Declare(cm, kit.RvLv);
    }

    public static void AddInstanceVar(CompilerModule cm, GprKit? kit) =>
        kit!.InstanceS = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("instance"));

    public static void AddRangeVars(CompilerModule cm, GprKit? kit)
    {
        kit!.RangeFromS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("range_from"),
            Str.Literal("call parameter: word number of snippet start"));
        kit.RangeWordsS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("range_words"),
            Str.Literal("call parameter: snippet length"));
    }

    public static void AddOriginalVar(CompilerModule cm, GprKit? kit) =>
        kit!.OriginalWnS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("original_wn"));

    public static void AddLPVars(CompilerModule cm, GprKit? kit)
    {
        kit!.WposS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("wpos"));
        kit.MidWordS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("mid_word"));
        kit.MatchedNumberS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("matched_number"));
        kit.CurWordS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("cur_word"));
        kit.CurLenS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("cur_len"));
        kit.CurAddrS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("cur_addr"));
        kit.SgnS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("sgn"));
        kit.TotS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("tot"));
        kit.FS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("f"));
        kit.XS = LocalVariables.NewInternalAsSymbol(cm, Str.Literal("x"));
    }

    public static void AddParseNameVars(CompilerModule cm, GprKit? kit)
    {
        kit!.OriginalWnS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("original_wn"),
            Str.Literal("first word of text parsed"));
        kit.GroupWnS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("group_wn"),
            Str.Literal("first word matched against A/B/C/... disjunction"));
        kit.TryFromWnS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("try_from_wn"),
            Str.Literal("position to try matching from"));
        kit.NS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("n"),
            Str.Literal("number of words matched"));
        kit.FS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("f"),
            Str.Literal("flag: sufficiently good match found to justify success"));
        kit.WS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("w"),
            Str.Literal("for use by individual grammar lines"));
        kit.RvLv = LocalVariables.NewInternal(cm, Str.Literal("rv"));
        kit.RvS = LocalVariables.Declare(cm, kit.RvLv);
        kit.GS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("g"),
            Str.Literal("temporary: success flag for parsing visibles"));
        kit.SsS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("ss"),
            Str.Literal("temporary: saves 'self' in distinguishing visibles"));
        kit.SpnS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("spn"),
            Str.Literal("temporary: saves 'parsed_number' in parsing visibles"));
        kit.PassS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("pass"),
            Str.Literal("pass counter (1 to 3)"));
        kit.Pass1NS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("pass1_n"),
            Str.Literal("value of n recorded during pass 1"));
        kit.Pass2NS = LocalVariables.NewInternalCommentedAsSymbol(cm, Str.Literal("pass2_n"),
            Str.Literal("value of n recorded during pass 2"));
    }

    public static void BeginLine(CompilerModule cm, GprKit? kit)
    {
        if (kit is not null) kit.LabelCount++;
        if (kit is not null)
        {
            var L = Str.New();
            cm.Foundation.WriteTo(L, ".Fail_%d", kit.LabelCount);
            kit.FailLabel = EmitCode.ReserveLabel(cm, L);
            kit.CurrentGrammarBlock++;
        }
    }
}
