// Ported from Inform 7, values module: Chapter 4/Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

/// <summary>Upstream's <c>invocation_options</c>.</summary>
public sealed class InvocationOptions
{
    public int Options;
    public Wording OptionsInvokedText;
}

public static partial class Invocations
{
    private static IdBody? PhraseInvoked(ParseNode? inv) =>
        (IdBody?)Annotations.ReadObject(inv, CoreModule.PhraseInvokedAnnot);

    private static InvocationOptions? OptionsInvoked(ParseNode? inv) =>
        (InvocationOptions?)Annotations.ReadObject(inv, CoreModule.PhraseOptionsInvokedAnnot);

    public static ParseNode? New(CompilerModule cm, Wording W)
    {
        var inv = Node.New(cm.Syntax, (uint)CoreModule.InvocationNt);
        Node.SetText(inv, W);
        return inv;
    }

    public static void InvokeToPhrase(CompilerModule cm, ParseNode? inv, IdBody? idb)
    {
        if (inv is null) InternalErrorException.Raise("tried to set phrase of null inv", "inform7/values-module/Chapter 4/Invocations.w", 27);
        Annotations.WriteObject(inv, CoreModule.PhraseInvokedAnnot, idb);
    }

    public static void InvokeAdaptiveVerb(CompilerModule cm, ParseNode? inv, VerbConjugation? vc, VerbConjugation? modal, int neg)
    {
        if (inv is null) InternalErrorException.Raise("tried to set VC of null inv", "inform7/values-module/Chapter 4/Invocations.w", 33);
        Annotations.WriteObject(inv, CoreModule.SayVerbAnnot, vc);
        Annotations.WriteObject(inv, CoreModule.ModalVerbAnnot, modal);
        Annotations.WriteInt(inv, CoreModule.SayVerbNegatedAnnot, neg);
    }

    public static void InvokeAdaptiveAdjective(CompilerModule cm, ParseNode? inv, Adjective? aph)
    {
        if (inv is null) InternalErrorException.Raise("tried to set ADJ of null inv", "inform7/values-module/Chapter 4/Invocations.w", 40);
        Annotations.WriteObject(inv, CoreModule.SayAdjectiveAnnot, aph);
    }

    public static void MarkUnproven(CompilerModule cm, ParseNode? inv) =>
        Annotations.WriteInt(inv, CoreModule.UnprovenAnnot, 1);

    public static int IsMarkedUnproven(CompilerModule cm, ParseNode? inv) =>
        Annotations.ReadInt(inv, CoreModule.UnprovenAnnot);

    public static void MarkToSaveSelf(CompilerModule cm, ParseNode? inv) =>
        Annotations.WriteInt(inv, CoreModule.SaveSelfAnnot, 1);

    public static int IsMarkedToSaveSelf(CompilerModule cm, ParseNode? inv) =>
        Annotations.ReadInt(inv, CoreModule.SaveSelfAnnot);

    public static int GetNoTokensNeeded(CompilerModule cm, ParseNode? inv)
    {
        if (inv is null) InternalErrorException.Raise("tried to read NTI of null inv", "inform7/values-module/Chapter 4/Invocations.w", 136);
        var idb = PhraseInvoked(inv);
        if (idb is not null)
            return IDTypeData.GetNoTokens(cm, idb.TypeData);
        return 0;
    }

    public static int GetNoTokens(CompilerModule cm, ParseNode? inv)
    {
        var C = 0;
        for (var tok = inv!.Down; tok is not null; tok = tok.Next) C++;
        return C;
    }

    public static ParseNode? GetToken(CompilerModule cm, ParseNode? inv, int i)
    {
        var k = 0;
        for (var tok = inv!.Down; tok is not null; tok = tok.Next)
            if (k++ == i) return tok;
        return null;
    }

    public static ParseNode? GetTokenCreating(CompilerModule cm, ParseNode? inv, int i)
    {
        if (i < 0) InternalErrorException.Raise("tried to set token out of range", "inform7/values-module/Chapter 4/Invocations.w", 168);
        if (inv is null) InternalErrorException.Raise("no invocation", "inform7/values-module/Chapter 4/Invocations.w", 169);
        inv!.Down ??= Node.New(cm.Syntax, NodeType.InvalidNt);
        var k = 0;
        for (var tok = inv.Down; tok is not null; tok = tok.Next)
        {
            if (k++ == i) return tok;
            tok.Next ??= Node.New(cm.Syntax, NodeType.InvalidNt);
        }
        return null;
    }

    public static void AttachToken(CompilerModule cm, ParseNode? inv, int i, uint t, Wording W)
    {
        var tok = GetTokenCreating(cm, inv, i);
        Node.SetType(tok!, t);
        Node.SetText(tok, W);
    }

    public static void SetTokenAsParsed(CompilerModule cm, ParseNode? inv, int i, ParseNode? val)
    {
        var tok = GetTokenCreating(cm, inv, i);
        tok!.Down = val;
    }

    public static ParseNode? GetTokenAsParsed(CompilerModule cm, ParseNode? inv, int i)
    {
        var tok = GetToken(cm, inv, i);
        return tok?.Down;
    }

    public static void SetKindRequiredByContext(CompilerModule cm, ParseNode? inv, int i, Kind? K)
    {
        var tok = GetTokenCreating(cm, inv, i);
        Annotations.WriteObject(tok, CoreModule.KindRequiredByContextAnnot, K);
    }

    public static Kind? GetKindRequiredByContext(CompilerModule cm, ParseNode? inv, int i)
    {
        var tok = GetToken(cm, inv, i);
        if (tok is not null) return (Kind?)Annotations.ReadObject(tok, CoreModule.KindRequiredByContextAnnot);
        return null;
    }

    public static void SetTokenToBeParsedAgainst(CompilerModule cm, ParseNode? inv, int i, ParseNode? spec)
    {
        var tok = GetTokenCreating(cm, inv, i);
        Annotations.WriteObject(tok, CoreModule.TokenToBeParsedAgainstAnnot, spec);
    }

    public static ParseNode? GetTokenToBeParsedAgainst(CompilerModule cm, ParseNode? inv, int i)
    {
        var tok = GetToken(cm, inv, i);
        if (tok is not null) return (ParseNode?)Annotations.ReadObject(tok, CoreModule.TokenToBeParsedAgainstAnnot);
        return null;
    }

    public static void SetTokenCheckToDo(CompilerModule cm, ParseNode? inv, int i, ParseNode? spec)
    {
        var tok = GetTokenCreating(cm, inv, i);
        Annotations.WriteObject(tok, CoreModule.TokenCheckToDoAnnot, spec);
    }

    public static ParseNode? GetTokenCheckToDo(CompilerModule cm, ParseNode? inv, int i)
    {
        var tok = GetToken(cm, inv, i);
        if (tok is not null) return (ParseNode?)Annotations.ReadObject(tok, CoreModule.TokenCheckToDoAnnot);
        return null;
    }

    public static void SetTokenVariableKind(CompilerModule cm, ParseNode? inv, int i, Kind? K)
    {
        var tok = GetTokenCreating(cm, inv, i);
        Annotations.WriteObject(tok, CoreModule.KindOfNewVariableAnnot, K);
    }

    public static Kind? GetTokenVariableKind(CompilerModule cm, ParseNode? inv, int i)
    {
        var tok = GetToken(cm, inv, i);
        if (tok is not null) return (Kind?)Annotations.ReadObject(tok, CoreModule.KindOfNewVariableAnnot);
        return null;
    }

    public static InvocationOptions? CreateInvo(CompilerModule cm, ParseNode? inv)
    {
        var invo = new InvocationOptions { OptionsInvokedText = Wordings.EmptyWording, Options = 0 };
        Annotations.WriteObject(inv, CoreModule.PhraseOptionsInvokedAnnot, invo);
        return invo;
    }

    public static void SetPhraseOptions(CompilerModule cm, ParseNode? inv, Wording W)
    {
        var invo = OptionsInvoked(inv) ?? CreateInvo(cm, inv);
        invo!.OptionsInvokedText = W;
    }

    public static Wording GetPhraseOptions(CompilerModule cm, ParseNode? inv)
    {
        var invo = OptionsInvoked(inv);
        if (invo is null) return Wordings.EmptyWording;
        return invo.OptionsInvokedText;
    }

    public static int GetPhraseOptionsBitmap(CompilerModule cm, ParseNode? inv)
    {
        var invo = OptionsInvoked(inv);
        if (invo is null) return 0;
        return invo.Options;
    }

    public static void SetPhraseOptionsBitmap(CompilerModule cm, ParseNode? inv, int furtherBits)
    {
        if (furtherBits != 0)
        {
            var invo = OptionsInvoked(inv) ?? CreateInvo(cm, inv);
            invo!.Options |= furtherBits;
        }
    }

    public static int SamePhraseAndTokens(CompilerModule cm, ParseNode? inv1, ParseNode? inv2)
    {
        if (inv1 == inv2) return 1;
        if (inv1 is not null && inv2 is null) return 0;
        if (inv1 is null && inv2 is not null) return 0;

        if (PhraseInvoked(inv1) != PhraseInvoked(inv2)) return 0;
        if (GetNoTokens(cm, inv1) != GetNoTokens(cm, inv2)) return 0;

        for (var i = 0; i < GetNoTokens(cm, inv1); i++)
        {
            var m1 = GetTokenToBeParsedAgainst(cm, inv1, i);
            var m2 = GetTokenToBeParsedAgainst(cm, inv2, i);
            if (Node.GetType(m1) != Node.GetType(m2)) return 0;
            var v1 = GetTokenAsParsed(cm, inv1, i);
            var v2 = GetTokenAsParsed(cm, inv2, i);
            if (Node.GetType(v1) != Node.GetType(v2)) return 0;
            if (!Wordings.Eq(Node.GetText(v1), Node.GetText(v2))) return 0;
        }
        return 1;
    }

    public static void Log(CompilerModule cm, ParseNode? inv)
    {
        var f = cm.Foundation;
        if (inv is null) { f.Log("<null invocation>"); return; }
        if (inv.NodeTypeId != (uint)CoreModule.InvocationNt) { f.Log("<not an invocation>"); return; }
        var verdict = Dash.VerdictToText(cm, inv);
        f.Log("[%04d%s] %8s ",
            ToPhraseFamily.SequenceCount(cm, PhraseInvoked(inv)),
            IsMarkedToSaveSelf(cm, inv) != 0 ? "-save-self" : "", verdict);
        var sayVerb = (VerbConjugation?)Annotations.ReadObject(inv, CoreModule.SayVerbAnnot);
        var sayAdjective = (Adjective?)Annotations.ReadObject(inv, CoreModule.SayAdjectiveAnnot);
        if (sayVerb is not null)
        {
            f.Log("verb:%d", sayVerb.AllocationId);
            var modal = (VerbConjugation?)Annotations.ReadObject(inv, CoreModule.ModalVerbAnnot);
            if (modal is not null)
                f.Log("modal:%d", modal.AllocationId);
        }
        else if (sayAdjective is not null)
        {
            f.Log("adj:%d", sayAdjective.AllocationId);
        }
        else
        {
            ImperativeDefinitions.LogBodyFuller(cm, PhraseInvoked(inv));
            for (var i = 0; i < GetNoTokens(cm, inv); i++)
            {
                f.Log(" ($P", GetTokenAsParsed(cm, inv, i));
                if (GetTokenCheckToDo(cm, inv, i) is not null)
                    f.Log(" =? $P", GetTokenCheckToDo(cm, inv, i));
                f.Log(")");
            }
            var ow = GetPhraseOptions(cm, inv);
            if (Wordings.Nonempty(ow))
                f.Log(" [0x%x %W]", GetPhraseOptionsBitmap(cm, inv), ow);
            var kvd = (KindVariableDeclaration?)Annotations.ReadObject(inv, CoreModule.KindVariableDeclarationsAnnot);
            for (; kvd is not null; kvd = kvd.Next) f.Log(" %c=%u", (char)('A' + kvd.KvNumber - 1), kvd.KvValue);
        }
    }
}
