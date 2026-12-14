// Ported from Inform 7, imperative module: Chapter 3/Local Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public int StackSelectionUsedRecently; // stack_selection_used_recently
    public Wording PmCalledWithDashWording = Wordings.EmptyWording; // PM_CalledWithDash_wording
    public Wording LastMncWording = Wordings.EmptyWording; // last_mnc_wording
}

public sealed partial class ImperativeNonterminals
{
    private const string LocalVariablesSourceFile = "inform7/imperative-module/Chapter 3/Local Variables.w";

    private int ExistingLocalNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var lvar = LocalVariables.Parse(cm, Frames.CurrentStackFrame(cm), w);
        if (lvar is not null)
        {
            xp = lvar;
            return 1;
        }
        return 0;
    }

    private int NewCallingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewCallingUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                if (!Wordings.Eq(cm.Imperative.PmCalledWithDashWording, w))
                {
                    cm.Imperative.PmCalledWithDashWording = w;
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CalledWithDash", LocalVariablesSourceFile, 407),
                        "a '(called ...)' name is not allowed to include a hyphen",
                        "since this would look misleadingly like a declaration of kind of value it has.");
                }
                x = 0; xp = null;
                break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2:
                {
                    var already = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (LocalVariables.PermitAsNewLocal(cm, already, 1) == 0)
                    {
                        var pm = cm.Problems;
                        cm.Foundation.Log("Meaning already existing: $T\n", already);
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, w);
                        if (Specifications.IsKindLike(cm, already) != 0)
                            PM.QuoteText(pm, 3, "a kind");
                        else
                            CoreProblems.QuoteKindOf(cm, 3, already);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            new Sigil("PM_CalledOverloaded", LocalVariablesSourceFile, 423));
                        PM.IssueProblemSegment(pm,
                            "In %1, it looks as if '%2' is going to be a temporary name which something " +
                            "will be called. But I can't allow that, because it already has a meaning " +
                            "as %3.");
                        PM.IssueProblemEnd(pm);
                        x = 0; xp = null;
                    }
                    else return 0;
                    break;
                }
            case 3: x = 0; xp = LocalVariables.NewLetValue(cm, w, cm.Kinds.KObject); break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class LocalVariables
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Local Variables.w";

    public static InterSymbol? Declare(CompilerModule cm, LocalVariable? lvar) =>
        LocalVariableSlates.DeclareOne(cm, lvar);

    public static LocalVariable? NewCallParameter(CompilerModule cm, StackFrame? frame, Wording W, Kind? K)
    {
        var lvar = LocalVariableSlates.AllocateI7Local(cm, frame!.LocalVariables,
            ImperativeModule.TokenCallParameterLv, W, K, null, -1);
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Call parameter $k added\n", lvar);
        return lvar;
    }

    public static int GetParameterNumber(CompilerModule cm, LocalVariable? lvar)
    {
        if (lvar is null || lvar.LvPurpose != ImperativeModule.TokenCallParameterLv)
            InternalErrorException.Raise("not a call parameter", "inform7/imperative-module/Chapter 3/Local Variables.w", 36);
        return lvar!.IndexWithThisPurpose;
    }

    public static LocalVariable? NewOtherParameter(CompilerModule cm, TextStream? identifier)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            return LocalVariableSlates.EnsureInterIdentifier(cm, frame.LocalVariables,
                identifier, ImperativeModule.OtherCallParameterLv);
        return null;
    }

    public static InterSymbol? NewOtherAsSymbol(CompilerModule cm, TextStream? identifier) =>
        Declare(cm, NewOtherParameter(cm, identifier));

    public static void OptionsParameterIsNeeded(CompilerModule cm, StackFrame? frame) =>
        LocalVariableSlates.EnsureInterIdentifier(cm, frame!.LocalVariables,
            Str.Literal("phrase_options"), ImperativeModule.OtherCallParameterLv);

    public static LocalVariable? OptionsParameter(CompilerModule cm)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            return LocalVariableSlates.FindInterIdentifier(cm, frame.LocalVariables,
                Str.Literal("phrase_options"), ImperativeModule.OtherCallParameterLv);
        return null;
    }

    public static int IsParameter(CompilerModule cm, LocalVariable? lvar) =>
        (lvar is not null &&
            (lvar.LvPurpose == ImperativeModule.TokenCallParameterLv ||
             lvar.LvPurpose == ImperativeModule.OtherCallParameterLv)) ? 1 : 0;

    public static LocalVariable? NewLetValue(CompilerModule cm, Wording W, Kind? K)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is null) InternalErrorException.Raise("tried to add let value without stack frame", "inform7/imperative-module/Chapter 3/Local Variables.w", 94);
        var lvar = LocalVariableSlates.AllocateI7Local(cm, frame!.LocalVariables,
            ImperativeModule.LetValueLv, W, K, null, -1);
        if (Produce.FunctionBodyIsOpen(Emit.Tree(cm)))
            Declare(cm, lvar);
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Let value $k allocated\n", lvar);
        return lvar;
    }

    public static void Unprotect(CompilerModule cm, LocalVariable? lvar) =>
        lvar!.CurrentUsage.Protected = 0;

    public static int Protected(CompilerModule cm, LocalVariable? lvar)
    {
        if (lvar!.LvPurpose == ImperativeModule.LetValueLv && lvar.CurrentUsage.Protected != 0)
        {
            var pm = cm.Problems;
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, lvar.CurrentUsage.Varname);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_ProtectedFromLet", SourceFile, 127));
            PM.IssueProblemSegment(pm,
                "In %1, it looks as if you want to use 'let' to change the value of " +
                "the temporary variable '%2'. Ordinarily that would be fine, but it's " +
                "not allowed when the variable is used as the counter in a 'repeat' " +
                "loop, or has some other do-not-disturb purpose - this could cause " +
                "chaotic effects. The rule is: you can only change an existing value " +
                "with 'let' if it was created by 'let' in the first place.");
            PM.IssueProblemEnd(pm);
            return 1;
        }
        return 0;
    }

    public static LocalVariable? NewInternal(CompilerModule cm, TextStream? identifier)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            return LocalVariableSlates.EnsureInterIdentifier(cm, frame.LocalVariables,
                identifier, ImperativeModule.InternalUseLv);
        return null;
    }

    public static InterSymbol? NewInternalAsSymbol(CompilerModule cm, TextStream? identifier) =>
        Declare(cm, NewInternal(cm, identifier));

    public static LocalVariable? NewInternalCommented(CompilerModule cm, TextStream? identifier, TextStream? comment)
    {
        var lvar = NewInternal(cm, identifier);
        if (lvar is not null) lvar.CommentOnUse = comment;
        return lvar;
    }

    public static InterSymbol? NewInternalCommentedAsSymbol(CompilerModule cm, TextStream? identifier, TextStream? comment) =>
        Declare(cm, NewInternalCommented(cm, identifier, comment));

    public static void AddTableLookup(CompilerModule cm)
    {
        NewInternalCommented(cm, Str.Literal("ct_0"), Str.Literal("currently selected table"));
        NewInternalCommented(cm, Str.Literal("ct_1"), Str.Literal("currently selected row"));
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Stack frame acquires CT locals\n");
    }

    public static int AreWeUsingTableLookup(CompilerModule cm)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is null) return 0;
        if (LocalVariableSlates.FindInterIdentifier(cm, frame.LocalVariables,
            Str.Literal("ct_0"), ImperativeModule.InternalUseLv) is not null) return 1;
        return 0;
    }

    public static LocalVariable? AddSwitchValue(CompilerModule cm, Kind? K)
    {
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Stack frame acquires switch value\n");
        return NewInternalCommented(cm, Str.Literal("sw_v"), Str.Literal("switch value"));
    }

    public static LocalVariable? FindInternal(CompilerModule cm, TextStream? identifier)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            return LocalVariableSlates.FindInterIdentifier(cm, frame.LocalVariables,
                identifier, ImperativeModule.InternalUseLv);
        return null;
    }

    public static LocalVariable? ByIdentifier(CompilerModule cm, TextStream? name)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            return LocalVariableSlates.FindAnyInterIdentifier(cm, frame.LocalVariables, name);
        return null;
    }

    public static LocalVariable? FindPcalcVar(CompilerModule cm, int v)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null)
            foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
                if (Str.Len(lvar.Identifier) == 1)
                    if (Str.GetAt(lvar.Identifier, 0) == Terms.PcalcVars[v])
                        return lvar;
        return null;
    }

    public static LocalVariable? GetIthParameter(CompilerModule cm, StackFrame? frame, int i)
    {
        int c = 0;
        foreach (var lvar in frame!.LocalVariables.LocalVariableAllocation!)
            if (lvar.LvPurpose == ImperativeModule.TokenCallParameterLv)
                if (c++ == i)
                    return lvar;
        return null;
    }

    public static LocalVariable? ItVariable(CompilerModule cm)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is not null && frame.LocalVariables.ItVariableExists != 0)
            return GetIthParameter(cm, frame, 0);
        return null;
    }

    public static LocalVariable? Parse(CompilerModule cm, StackFrame? frame, Wording W)
    {
        if (frame is null) return null;
        var lvar = ParseInner(cm, frame, W);
        if (lvar is not null) lvar.CurrentUsage.ParsedRecently = 1;
        return lvar;
    }

    public static LocalVariable? ParseInner(CompilerModule cm, StackFrame? frame, Wording W)
    {
        var preform = cm.Words.Preform;
        var lnts = cm.Linguistics.Nonterminals;
        if (frame!.LocalVariables.ItVariableExists != 0)
            if (preform.ParseNtAgainstWordRange(lnts.AgentPronoun, W) != 0)
            {
                var pu = (PronounUsage?)cm.Words.Nonterminals.MostRecentResultP;
                if (Stock.UsageMightBeThirdPerson(pu!.Usage))
                    return ItVariable(cm);
            }

        if (preform.ParseNtAgainstWordRange(lnts.DefiniteArticle, W) != 0) return null;
        W = Articles.RemoveThe(cm.Linguistics, W);

        if (Wordings.Nonempty(frame.LocalVariables.ItPseudonym) &&
            cm.Words.Wordings.Match(W, frame.LocalVariables.ItPseudonym))
            return ItVariable(cm);

        int h = Quiddity.Lexicon.Lexicon.WordingHash(cm.Lexicon, W);
        foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
            if (Wordings.Nonempty(lvar.CurrentUsage.Varname) &&
                h == lvar.CurrentUsage.NameHash &&
                lvar.Allocated == 1 &&
                cm.Words.Wordings.Match(W, lvar.CurrentUsage.Varname))
                return lvar;
        return null;
    }

    public static void MonitorLocalParsing(CompilerModule cm, StackFrame? frame)
    {
        if (frame is not null)
            foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
                lvar.CurrentUsage.ParsedRecently = 0;
        cm.Imperative.StackSelectionUsedRecently = 0;
    }

    public static void UsedCtLocals(CompilerModule cm) => cm.Imperative.StackSelectionUsedRecently = 1;

    public static int LocalParsedRecently(CompilerModule cm, StackFrame? frame)
    {
        if (frame is not null)
            foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
                if (lvar.CurrentUsage.ParsedRecently != 0) return 1;
        if (cm.Imperative.StackSelectionUsedRecently != 0) return 1;
        return 0;
    }

    public static LocalVariable? EnsureCalling(CompilerModule cm, Wording W, Kind? K)
    {
        if (Frames.CurrentStackFrame(cm) is not null &&
            cm.Words.Preform.ParseNtAgainstWordRange(cm.Imperative.Nonterminals.NewCalling, W) != 0)
        {
            var lvar = (LocalVariable?)cm.Words.Nonterminals.MostRecentResultP;
            if (K is not null && lvar is not null) SetKind(cm, lvar, K);
            return lvar;
        }
        return null;
    }

    public static void MakeNecessaryCallings(CompilerModule cm, Wording W)
    {
        if (Wordings.Within(W, cm.Imperative.LastMncWording)) return;
        cm.Imperative.LastMncWording = W;
        var nt = cm.Assertions.Nonterminals.TextIncludingACalling;
        while (Wordings.Nonempty(W))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(nt, W) != 0)
            {
                var V = nt.GetRW(2);
                W = nt.GetRW(3);
                EnsureCalling(cm, V, cm.Kinds.KObject);
            }
            else break;
        }
    }

    public static int PermitAsNewLocal(CompilerModule cm, ParseNode? found, int asCalling)
    {
        if (Node.Is(found, NodeType.AmbiguityNt)) found = found!.Down;
        if (Specifications.IsKindLike(cm, found) != 0 &&
            !KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, found))) return 0;
        var km = cm.Kinds;
        if (Node.Is(found, NodeType.UnknownNt) ||
            Node.Is(found, (uint)CoreModule.NonlocalVariableNt) ||
            Specifications.IsDescription(cm, found) != 0 ||
            Rvalues.IsObject(cm, found) != 0 ||
            Rvalues.ToInstance(cm, found) is not null ||
            Rvalues.IsCONSTANTConstruction(cm, found, km.ConRulebook) != 0 ||
            Rvalues.IsCONSTANTConstruction(cm, found, km.ConTableColumn) != 0 ||
            Rvalues.IsCONSTANTConstruction(cm, found, km.ConProperty) != 0) return 1;
        if (asCalling != 0)
            if (Specifications.IsPhrasal(cm, found) != 0) return 1;
        return 0;
    }

    public static Kind? Kind(CompilerModule cm, LocalVariable? lvar) =>
        lvar?.CurrentUsage.KindAsDeclared;

    public static void SetKind(CompilerModule cm, LocalVariable? lvar, Kind? K)
    {
        if (lvar is null) InternalErrorException.Raise("Tried to set kind of nonexistent local variable", "inform7/imperative-module/Chapter 3/Local Variables.w", 510);
        cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Kind of local $k set to %u\n", lvar, K);
        lvar!.CurrentUsage.KindAsDeclared = K;
    }

    public static void Log(CompilerModule cm, LocalVariable? lvar) =>
        Write(cm, cm.Foundation.DebugLog, lvar);

    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, object? vL)
    {
        var lvar = (LocalVariable?)vL;
        if (lvar is null) InternalErrorException.Raise("no such variable", "inform7/imperative-module/Chapter 3/Local Variables.w", 524);
        var f = cm.Foundation;
        switch (formatString![0])
        {
            case 'L':
            case '+': f.WriteTo(OUT, "%+W", lvar!.CurrentUsage.Varname); break;
            case '-': f.WriteTo(OUT, "%-W", lvar!.CurrentUsage.Varname); break;
            case '~': f.WriteTo(OUT, "%S", lvar!.Identifier); break;
            default: InternalErrorException.Raise("bad %L modifier", "inform7/imperative-module/Chapter 3/Local Variables.w", 530); break;
        }
    }

    public static void Write(CompilerModule cm, TextStream? OUT, LocalVariable? lvar)
    {
        var f = cm.Foundation;
        if (lvar!.Allocated == 0) { f.WriteTo(OUT, "LV<unallocated>"); return; }
        if (Wordings.Nonempty(lvar.CurrentUsage.Varname)) f.WriteTo(OUT, "LV\"%W\"", lvar.CurrentUsage.Varname);
        else f.WriteTo(OUT, "LV<nameless>");
        f.WriteTo(OUT, "-");
        KindsTextual.Write(cm.Kinds, OUT, lvar.CurrentUsage.KindAsDeclared);
    }
}
