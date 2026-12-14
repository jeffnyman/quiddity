// Ported from Inform 7, imperative module: Chapter 3/Local Variable Slates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>locals_slate</c>.</summary>
public sealed class LocalsSlate
{
    public List<LocalVariable>? LocalVariableAllocation;
    public int ItVariableExists;
    public int ItsFormAllowed;
    public Wording ItPseudonym;
}

/// <summary>Upstream's <c>I7_local_variable</c>.</summary>
public sealed class I7LocalVariable
{
    public Wording Varname;
    public int NameHash;
    public Kind? KindAsDeclared;
    public int BlockScope;
    public int FreeAtEndOfScope;
    public int Protected;
    public int ParsedRecently;
}

/// <summary>Upstream's <c>local_variable</c>.</summary>
public sealed class LocalVariable
{
    public int Allocated;
    public int LvPurpose;
    public int IndexWithThisPurpose;
    public TextStream? Identifier;
    public TextStream? CommentOnUse;
    public I7LocalVariable CurrentUsage = new();
}

public sealed partial class ImperativeModule
{
    public const int TokenCallParameterLv = 1; // TOKEN_CALL_PARAMETER_LV
    public const int OtherCallParameterLv = 2; // OTHER_CALL_PARAMETER_LV
    public const int LetValueLv = 3; // LET_VALUE_LV
    public const int InternalUseLv = 4; // INTERNAL_USE_LV
}

public static partial class LocalVariableSlates
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Local Variable Slates.w";

    /// <summary>Upstream's by-value copy of a <c>locals_slate</c>, which shares its list.</summary>
    internal static LocalsSlate CopyOf(LocalsSlate from) =>
        new()
        {
            LocalVariableAllocation = from.LocalVariableAllocation,
            ItVariableExists = from.ItVariableExists,
            ItsFormAllowed = from.ItsFormAllowed,
            ItPseudonym = from.ItPseudonym,
        };

    /// <summary>Upstream's <c>*dup = *lvar</c>: the usage record is held by value.</summary>
    private static LocalVariable CopyOfLocal(LocalVariable from) =>
        new()
        {
            Allocated = from.Allocated,
            LvPurpose = from.LvPurpose,
            IndexWithThisPurpose = from.IndexWithThisPurpose,
            Identifier = from.Identifier,
            CommentOnUse = from.CommentOnUse,
            CurrentUsage = new I7LocalVariable
            {
                Varname = from.CurrentUsage.Varname,
                NameHash = from.CurrentUsage.NameHash,
                KindAsDeclared = from.CurrentUsage.KindAsDeclared,
                BlockScope = from.CurrentUsage.BlockScope,
                FreeAtEndOfScope = from.CurrentUsage.FreeAtEndOfScope,
                Protected = from.CurrentUsage.Protected,
                ParsedRecently = from.CurrentUsage.ParsedRecently,
            },
        };

    public static void ClearI7Local(CompilerModule cm, I7LocalVariable? i7Local, Wording W, Kind? K)
    {
        if (Wordings.Empty(W))
        {
            i7Local!.Varname = Wordings.EmptyWording;
            i7Local.NameHash = 0;
        }
        else
        {
            i7Local!.Varname = W;
            i7Local.NameHash = Quiddity.Lexicon.Lexicon.WordingHash(cm.Lexicon, W);
        }
        i7Local.BlockScope = 0;
        i7Local.FreeAtEndOfScope = 0;
        i7Local.KindAsDeclared = K;
        i7Local.Protected = 1;
        i7Local.ParsedRecently = 0;
    }

    public static void NameLv(CompilerModule cm, TextStream? OUT, int purpose, int ix)
    {
        var f = cm.Foundation;
        switch (purpose)
        {
            case ImperativeModule.TokenCallParameterLv: f.WriteTo(OUT, "t"); break;
            case ImperativeModule.OtherCallParameterLv: f.WriteTo(OUT, "ti"); break;
            case ImperativeModule.LetValueLv: f.WriteTo(OUT, "tmp"); break;
            case ImperativeModule.InternalUseLv: f.WriteTo(OUT, "misc"); break;
            default: InternalErrorException.Raise("unknown local variable purpose", "inform7/imperative-module/Chapter 3/Local Variable Slates.w", 137); break;
        }
        f.WriteTo(OUT, "_%d", ix);
    }

    public static int Size(CompilerModule cm, StackFrame? frame)
    {
        int ct = 0;
        if (frame is not null) ct = frame.LocalVariables.LocalVariableAllocation!.Count;
        return ct;
    }

    public static LocalsSlate? New(CompilerModule cm) =>
        new()
        {
            LocalVariableAllocation = new List<LocalVariable>(),
            ItPseudonym = Wordings.EmptyWording,
            ItVariableExists = 0,
            ItsFormAllowed = 0,
        };

    public static void DeepCopy(CompilerModule cm, LocalsSlate? slateTo, LocalsSlate? slateFrom)
    {
        slateTo!.LocalVariableAllocation = slateFrom!.LocalVariableAllocation;
        slateTo.ItVariableExists = slateFrom.ItVariableExists;
        slateTo.ItsFormAllowed = slateFrom.ItsFormAllowed;
        slateTo.ItPseudonym = slateFrom.ItPseudonym;
        var list = new List<LocalVariable>();
        foreach (var lvar in slateFrom.LocalVariableAllocation!)
            list.Add(CopyOfLocal(lvar));
        slateTo.LocalVariableAllocation = list;
    }

    public static void Append(CompilerModule cm, StackFrame? frameTo, StackFrame? frameFrom)
    {
        var slateFrom = frameFrom!.LocalVariables;
        var slateTo = frameTo!.LocalVariables;

        foreach (var lvar in slateFrom.LocalVariableAllocation!.ToArray())
        {
            var copied = AllocateI7Local(cm, slateTo, lvar.LvPurpose, lvar.CurrentUsage.Varname,
                lvar.CurrentUsage.KindAsDeclared, lvar.Identifier, lvar.IndexWithThisPurpose);
            Str.Copy(copied!.Identifier, lvar.Identifier);
        }

        if (slateFrom.ItVariableExists != 0)
        {
            slateTo.ItVariableExists = slateFrom.ItVariableExists;
            slateTo.ItsFormAllowed = slateFrom.ItsFormAllowed;
            slateTo.ItPseudonym = slateFrom.ItPseudonym;
        }

        if (frameFrom.SharedVariables is not null)
        {
            if (frameTo.SharedVariables is null)
                frameTo.SharedVariables = SharedVariables.NewAccessList(cm);
            SharedVariables.AppendAccessList(cm, frameTo.SharedVariables, frameFrom.SharedVariables);
        }
    }

    public static LocalVariable? AllocateI7Local(CompilerModule cm, LocalsSlate? slate, int purpose, Wording W, Kind? K, TextStream? overrideIdentifier, int overrideIndex)
    {
        if (slate is null) InternalErrorException.Raise("no slate", "inform7/imperative-module/Chapter 3/Local Variable Slates.w", 236);
        LocalVariable? lvar = null;

        int ix = 0;
        if (overrideIndex >= 0)
        {
            ix = overrideIndex;
        }
        else
        {
            foreach (var find in slate!.LocalVariableAllocation!)
                if (find.LvPurpose == purpose)
                {
                    if (find.Allocated == 0) { lvar = find; break; }
                    ix++;
                }
        }
        if (lvar is null)
        {
            lvar = new LocalVariable { CommentOnUse = null };
            slate!.LocalVariableAllocation!.Add(lvar);
        }
        lvar.LvPurpose = purpose;
        lvar.Allocated = 1;
        if (Str.Len(overrideIdentifier) > 0)
        {
            lvar.Identifier = Str.Duplicate(overrideIdentifier);
        }
        else
        {
            lvar.Identifier = Str.New();
            NameLv(cm, lvar.Identifier, purpose, ix);
        }
        lvar.IndexWithThisPurpose = ix;
        if (purpose == ImperativeModule.LetValueLv || purpose == ImperativeModule.TokenCallParameterLv)
        {
            if (lvar.CommentOnUse is null) lvar.CommentOnUse = Str.New();
            else cm.Foundation.WriteTo(lvar.CommentOnUse, ", ");
            cm.Foundation.WriteTo(lvar.CommentOnUse, "%+W:%u", W, K);
        }

        if (Wordings.Nonempty(W))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnsuitableNameForLocals, W) != 0)
            {
                var pm = cm.Problems;
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(pm, 2, W);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_CalledThe", SourceFile, 286));
                PM.IssueProblemSegment(pm,
                    "In %1, you seem to be giving a temporary value a pretty odd name - '%2', which " +
                    "I won't allow because it would lead to too many ambiguities.");
                PM.IssueProblemEnd(pm);
            }
            W = Articles.RemoveThe(cm.Linguistics, W);
        }
        ClearI7Local(cm, lvar.CurrentUsage, W, K);
        PreformCache.WarnOfChanges(cm.Syntax);
        return lvar;
    }

    public static LocalVariable? FindInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? identifier, int purpose)
    {
        if (slate is not null)
            foreach (var lvar in slate.LocalVariableAllocation!)
                if (lvar.LvPurpose == purpose && Str.Eq(lvar.Identifier, identifier))
                    return lvar;
        return null;
    }

    public static LocalVariable? FindAnyInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? name)
    {
        if (slate is not null)
            foreach (var lvar in slate.LocalVariableAllocation!)
                if (Str.Eq(lvar.Identifier, name))
                    return lvar;
        return null;
    }

    public static LocalVariable? EnsureInterIdentifier(CompilerModule cm, LocalsSlate? slate, TextStream? identifier, int purpose)
    {
        var lvar = FindInterIdentifier(cm, slate, identifier, purpose);
        if (lvar is null)
            lvar = AllocateI7Local(cm, slate, purpose, Wordings.EmptyWording, null, identifier, -1);
        return lvar;
    }

    public static void DeallocateI7Local(CompilerModule cm, LocalVariable? lvar)
    {
        if (lvar!.LvPurpose != ImperativeModule.LetValueLv)
            InternalErrorException.Raise("only let variables can be deallocated", "inform7/imperative-module/Chapter 3/Local Variable Slates.w", 337);
        if (lvar.Allocated != 0)
            cm.Foundation.WriteTo(lvar.CommentOnUse, " (later deallocated)");
        lvar.Allocated = 0;
        ClearI7Local(cm, lvar.CurrentUsage, Wordings.EmptyWording, null);
        PreformCache.WarnOfChanges(cm.Syntax);
    }

    public static void DeallocateAll(CompilerModule cm, StackFrame? frame)
    {
        foreach (var lvar in frame!.LocalVariables.LocalVariableAllocation!)
            if (lvar.LvPurpose == ImperativeModule.LetValueLv && lvar.Allocated != 0)
                DeallocateI7Local(cm, lvar);
    }

    public static void SetScopeTo(CompilerModule cm, LocalVariable? lvar, int s)
    {
        if (s > 0 && lvar is not null && lvar.LvPurpose == ImperativeModule.LetValueLv)
        {
            lvar.CurrentUsage.BlockScope = s;
            cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "Setting scope of $k to block level %d\n", lvar, s);
        }
    }

    public static void FreeAtEndOfScope(CompilerModule cm, LocalVariable? lvar) =>
        lvar!.CurrentUsage.FreeAtEndOfScope = 1;

    public static void EndScope(CompilerModule cm, int s)
    {
        var frame = Frames.CurrentStackFrame(cm);
        if (frame is null) InternalErrorException.Raise("relinquishing locals where no stack frame exists", "inform7/imperative-module/Chapter 3/Local Variable Slates.w", 380);
        if (s <= 0) InternalErrorException.Raise("the outermost scope cannot end", "inform7/imperative-module/Chapter 3/Local Variable Slates.w", 381);

        foreach (var lvar in frame!.LocalVariables.LocalVariableAllocation!)
            if (lvar.LvPurpose == ImperativeModule.LetValueLv &&
                lvar.Allocated != 0 && lvar.CurrentUsage.BlockScope >= s)
            {
                cm.Foundation.LogIf(ImperativeModule.LocalVariablesDa, "De-allocating $k at end of block\n", lvar);
                if (lvar.CurrentUsage.FreeAtEndOfScope != 0)
                {
                    var iname = Hierarchy.Find(cm, KitHierarchy.DestroypvHl);
                    var LN = LocalVariables.Declare(cm, lvar);
                    EmitCode.Call(cm, iname);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, LN);
                    EmitCode.Up(cm);
                }
                DeallocateI7Local(cm, lvar);
            }
    }

    public static void DeclareAllParameters(CompilerModule cm, StackFrame? frame)
    {
        DeclareAllWithPurpose(cm, frame, ImperativeModule.TokenCallParameterLv);
        DeclareAllWithPurpose(cm, frame, ImperativeModule.OtherCallParameterLv);
    }

    public static void DeclareAll(CompilerModule cm, StackFrame? frame)
    {
        DeclareAllWithPurpose(cm, frame, ImperativeModule.TokenCallParameterLv);
        DeclareAllWithPurpose(cm, frame, ImperativeModule.OtherCallParameterLv);
        DeclareAllWithPurpose(cm, frame, ImperativeModule.LetValueLv);
        DeclareAllWithPurpose(cm, frame, ImperativeModule.InternalUseLv);
    }

    public static void DeclareAllWithPurpose(CompilerModule cm, StackFrame? frame, int p)
    {
        if (frame is not null)
            foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
                if (lvar.LvPurpose == p)
                    DeclareOne(cm, lvar);
    }

    public static InterSymbol? DeclareOne(CompilerModule cm, LocalVariable? lvar)
    {
        var S = Produce.LocalExists(Emit.Tree(cm), lvar!.Identifier);
        if (S is null)
            S = Produce.Local(Emit.Tree(cm), lvar.CurrentUsage.KindAsDeclared, lvar.Identifier, lvar.CommentOnUse);
        return S;
    }

    public static void EmitAllParameters(CompilerModule cm, StackFrame? frame)
    {
        EmitAllWithPurpose(cm, frame, ImperativeModule.TokenCallParameterLv);
        EmitAllWithPurpose(cm, frame, ImperativeModule.OtherCallParameterLv);
    }

    public static void EmitAllWithPurpose(CompilerModule cm, StackFrame? frame, int p)
    {
        if (frame is not null)
            foreach (var lvar in frame.LocalVariables.LocalVariableAllocation!)
                if (lvar.LvPurpose == p)
                {
                    var vs = LocalVariables.Declare(cm, lvar);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, vs);
                }
    }
}
