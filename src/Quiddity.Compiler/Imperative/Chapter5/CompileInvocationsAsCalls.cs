// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations As Calls.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

public static partial class CallingFunctions
{
    public static void CsiByCall(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom,
        TokensPacket? tokens)
    {
        var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
        var IS = PhraseRequests.ComplexRequest(cm, idb, tokens!.FnKind,
            AssertionsNodeAnnotations.KindVariableDeclarations.Get(inv), Node.GetText(inv));
        cm.Foundation.LogIf(cm.Kinds.MatchingDA, "Calling function %n with kind %u from $e\n", IS,
            tokens.FnKind, inv);
        var optionsSupplied = Invocations.GetPhraseOptionsBitmap(cm, inv);
        if (AssertionsNodeAnnotations.PhraseOptionsInvoked.Get(inv) is null) optionsSupplied = -1;
        if (VH!.VhmodeWanted == Holsters.InterValVhmode) VH.VhmodeProvided = Holsters.InterValVhmode;
        else VH.VhmodeProvided = Holsters.InterVoidVhmode;
        DirectFunctionCall(cm, tokens, IS, optionsSupplied);
    }

    public static void DirectFunctionCall(CompilerModule cm, TokensPacket? tokens, InterName? identifier, int phraseOptions)
    {
        var returnKind = ReturnKind(cm, tokens!);
        EmitCode.Call(cm, identifier);
        EmitCode.Down(cm);
        EmitArguments(cm, tokens!, returnKind, phraseOptions);
        EmitCode.Up(cm);
    }

    public static void IndirectFunctionCall(CompilerModule cm, TokensPacket? tokens, ParseNode? indirectSpec, int lookupFlag)
    {
        var returnKind = ReturnKind(cm, tokens!);
        var arity = tokens!.TokensCount;
        if (KindsBehaviour.UsesBlockValues(cm.Kinds, returnKind)) arity++;
        var BIP = Primitives.BipForIndirectCallReturningValue(arity);
        EmitCode.Inv(cm, BIP);
        EmitCode.Down(cm);
        if (lookupFlag != 0)
        {
            EmitCode.Inv(cm, Primitives.LookupBip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, indirectSpec);
            EmitCode.ValNumber(cm, 1);
            EmitCode.Up(cm);
        }
        else
        {
            CompileValues.ToCodeVal(cm, indirectSpec);
        }
        var phraseOptions = -1;
        EmitArguments(cm, tokens, returnKind, phraseOptions);
        EmitCode.Up(cm);
    }

    // Find what kind of value the function should return
    private static Kind? ReturnKind(CompilerModule cm, TokensPacket tokens)
    {
        var K = tokens.FnKind;
        if (QKinds.GetConstruct(K) != cm.Kinds.ConPhrase) InternalErrorException.Raise("no function kind", "inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w", 44);
        QKinds.BinaryConstructionMaterial(K, out _, out var returnKind);
        return returnKind;
    }

    // Emit the comma-separated list of arguments
    private static void EmitArguments(CompilerModule cm, TokensPacket tokens, Kind? returnKind, int phraseOptions)
    {
        if (KindsBehaviour.UsesBlockValues(cm.Kinds, returnKind))
            Frames.EmitNewLocalValue(cm, returnKind);
        for (var k = 0; k < tokens.TokensCount; k++)
            CompileValues.ToFreshCodeValOfKind(cm, tokens.TokenVals[k], tokens.TokenKinds[k]);
        if (phraseOptions != -1)
            EmitCode.ValNumber(cm, unchecked((uint)phraseOptions));
    }
}
