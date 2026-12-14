// Ported from Inform 7, imperative module: Chapter 5/Compile Invocations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>tokens_packet</c>.</summary>
public sealed class TokensPacket
{
    public int TokensCount;
    public ParseNode?[] TokenVals = new ParseNode?[10];
    public Kind?[] TokenKinds = new Kind?[10];
    public Kind? FnKind;
}

public static partial class CompileInvocations
{
    private const string W_ = "inform7/imperative-module/Chapter 5/Compile Invocations.w";

    public static void List(CompilerModule cm, ValueHolster? VH, ParseNode? invl, Wording W, int allowImpliedNewlines)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var KValue = km.KValue;
        // Make a consistency check that the invocation list is in canonical form
        {
            int noProven = 0, noUnproven = 0, commonTokenCount = -1;
            var noncanonical = false;
            for (var inv = invl; inv is not null; inv = inv.NextAlternative)
            {
                var N = Invocations.GetNoTokens(cm, inv);
                if (commonTokenCount == -1) commonTokenCount = N;
                else if (commonTokenCount != N) noncanonical = true;
                if (Invocations.IsMarkedUnproven(cm, inv) != 0)
                {
                    noUnproven++;
                    if (noProven > 0) noncanonical = true;
                }
                else
                {
                    noProven++;
                    if (noProven > 1) noncanonical = true;
                }
            }
            if (noncanonical)
            {
                for (var inv = invl; inv is not null; inv = inv.NextAlternative) f.Log("$e\n", inv);
                InternalErrorException.Raise("invocation list not in canonical form", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 50);
            }
        }
        // Tell the value holster what we are going to compile
        if (VH!.VhmodeWanted == Holsters.InterValVhmode) VH.VhmodeProvided = Holsters.InterValVhmode;
        else VH.VhmodeProvided = Holsters.InterVoidVhmode;

        if (InvocationLists.Length(cm, invl) > 0)
        {
            f.LogIf(km.MatchingDA, "Compiling from %d invocation(s)\n", InvocationLists.Length(cm, invl));
            var sl = cm.Words.Lexer.WordLocation(Wordings.FirstWn(W));
            var firstInv = InvocationLists.FirstReading(cm, invl);
            if (Invocations.IsMarkedUnproven(cm, firstInv) != 0)
            {
                // Compile using run-time resolution to choose between invocations
                var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(firstInv)!;
                var voidMode = idb.TypeData.MannerOfReturn == AssertionsModule.DecidesNothingMor;
                // Compile the resolution
                var N = Invocations.GetNoTokens(cm, firstInv);
                var formalVars = new NonlocalVariable?[1000];
                var formalVarInames = new InterName?[1000];
                for (var i = 0; i < N; i++)
                {
                    formalVars[i] = TemporaryVariables.FormalParameter(cm, i);
                    formalVarInames[i] = TemporaryVariables.InameOfFormalParameter(cm, i);
                }
                var total = TemporaryVariables.ClaimFormalParameters(cm, N);
                Frames.NeedAtLeastThisManyFormals(cm, total);
                if (voidMode)
                {
                    // Compile the resolution in void mode
                    for (var i = 0; i < N; i++) SetFormal(i);
                    int pos = 0, ifDepth = 0;
                    ParseNode? lastInv = null;
                    for (var inv = invl; inv is not null; inv = inv.NextAlternative)
                    {
                        f.LogIf(km.MatchingDA, "RC%d: $e\n", pos, inv); pos++;
                        lastInv = inv;
                        if (ifDepth > 0)
                        {
                            EmitCode.Up(cm);
                            EmitCode.Code(cm);
                            EmitCode.Down(cm);
                        }
                        var tokens = NewTokensPacket(cm, inv)!;
                        SubstituteFormals(tokens);
                        if (Invocations.IsMarkedUnproven(cm, inv) != 0)
                        {
                            EmitCode.Inv(cm, Primitives.IfelseBip);
                            EmitCode.Down(cm);
                            // Put the condition check here
                            var checkNeeded = 0;
                            for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
                            {
                                var checkAgainst = Invocations.GetTokenCheckToDo(cm, inv, i);
                                if (checkAgainst is not null) checkNeeded++;
                            }
                            var checkCount = 0;
                            for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
                            {
                                var checkAgainst = Invocations.GetTokenCheckToDo(cm, inv, i);
                                if (checkAgainst is not null)
                                {
                                    checkCount++;
                                    if (checkCount < checkNeeded)
                                    {
                                        EmitCode.Inv(cm, Primitives.AndBip);
                                        EmitCode.Down(cm);
                                    }
                                    CheckToken(i, checkAgainst);
                                }
                            }
                            if (checkCount == 0) InternalErrorException.Raise("this should not be marked unproven", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 231);
                            for (var i = 1; i <= checkCount - 1; i++) EmitCode.Up(cm);
                            EmitCode.Code(cm);
                            EmitCode.Down(cm);
                            ifDepth++;
                        }
                        Single(cm, VH, inv, ref sl, tokens, allowImpliedNewlines);
                    }
                    if (Invocations.IsMarkedUnproven(cm, lastInv) != 0)
                    {
                        EmitCode.Up(cm);
                        EmitCode.Code(cm);
                        EmitCode.Down(cm);
                        ArgumentTypeFailed();
                    }
                    while (ifDepth > 0)
                    {
                        EmitCode.Up(cm); EmitCode.Up(cm);
                        ifDepth--;
                    }
                }
                else
                {
                    // Compile the resolution in value mode
                    EmitCode.Inv(cm, Primitives.TernarysequentialBip);
                    EmitCode.Down(cm);
                    {
                        // Compile code to set the formal parameters in value mode
                        var L = EmitCode.Level(cm);
                        for (var i = N - 1; i >= 0; i--)
                        {
                            if (i > 0) { EmitCode.Inv(cm, Primitives.PlusBip); EmitCode.Down(cm); }
                            SetFormal(i);
                        }
                        for (var i = N - 1; i >= 0; i--)
                        {
                            if (i > 0) EmitCode.Up(cm);
                        }
                        if (L != EmitCode.Level(cm)) InternalErrorException.Raise("misimplemented", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 332);
                    }
                    {
                        // Compile code to apply the first invocation which matches
                        var L = EmitCode.Level(cm);
                        int numberUnproven = 0;
                        var lastIsUnproven = true;
                        for (var inv = invl; inv is not null; inv = inv.NextAlternative)
                            if (Invocations.IsMarkedUnproven(cm, inv) != 0) numberUnproven++;
                            else lastIsUnproven = false;
                        if (lastIsUnproven)
                        {
                            EmitCode.Inv(cm, Primitives.OrBip);
                            EmitCode.Down(cm);
                        }
                        {
                            // Compile the invocations in value mode, one per disjunct
                            var L2 = EmitCode.Level(cm);
                            var pos = 0;
                            for (var inv = invl; inv is not null; inv = inv.NextAlternative)
                            {
                                f.LogIf(km.MatchingDA, "RC%d: $e\n", pos, inv); pos++;
                                if (pos < InvocationLists.Length(cm, invl))
                                {
                                    EmitCode.Inv(cm, Primitives.OrBip);
                                    EmitCode.Down(cm);
                                }
                                var tokens = NewTokensPacket(cm, inv)!;
                                SubstituteFormals(tokens);
                                {
                                    // Compile the check and then the invocation in value mode
                                    var L3 = EmitCode.Level(cm);
                                    var andsMade = 0;
                                    if (Invocations.IsMarkedUnproven(cm, inv) != 0)
                                    {
                                        var checksMade = 0;
                                        for (var i = 0; i < Invocations.GetNoTokens(cm, inv); i++)
                                        {
                                            var checkAgainst = Invocations.GetTokenCheckToDo(cm, inv, i);
                                            if (checkAgainst is not null)
                                            {
                                                EmitCode.Inv(cm, Primitives.AndBip);
                                                EmitCode.Down(cm); andsMade++;
                                                CheckToken(i, checkAgainst);
                                                checksMade++;
                                            }
                                        }
                                        if (checksMade == 0) InternalErrorException.Raise("this should not be marked unproven", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 429);
                                    }
                                    EmitCode.Inv(cm, Primitives.BitwiseorBip);
                                    EmitCode.Down(cm);
                                    EmitCode.Inv(cm, Primitives.StoreBip);
                                    EmitCode.Down(cm);
                                    EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.FormalRvHl));
                                    Single(cm, VH, inv, ref sl, tokens, allowImpliedNewlines);
                                    EmitCode.Up(cm);
                                    EmitCode.ValNumber(cm, 1);
                                    EmitCode.Up(cm);
                                    for (var i = 0; i < andsMade; i++) EmitCode.Up(cm);
                                    if (L3 != EmitCode.Level(cm)) InternalErrorException.Raise("misimplemented", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 415);
                                }
                            }
                            for (var i = 1; i <= InvocationLists.Length(cm, invl) - 1; i++)
                                EmitCode.Up(cm);
                            if (L2 != EmitCode.Level(cm)) InternalErrorException.Raise("misimplemented", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 399);
                        }
                        if (lastIsUnproven)
                        {
                            ArgumentTypeFailed();
                            EmitCode.Up(cm);
                        }
                        if (L != EmitCode.Level(cm)) InternalErrorException.Raise("misimplemented", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 382);
                    }
                    EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.FormalRvHl));
                    EmitCode.Up(cm);
                }
                TemporaryVariables.ReleaseFormalParameters(cm, N);

                // Set the formal parameter i to the value of token i in the first invocation
                void SetFormal(int i)
                {
                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefIname(cm, KValue, formalVarInames[i]);
                    if (idb.TypeData.TokenSequence[i].Construct == AssertionsModule.KindNameIdtc)
                    {
                        EmitCode.ValNumber(cm, 0);
                    }
                    else
                    {
                        var value = Invocations.GetTokenAsParsed(cm, firstInv, i);
                        var toBeUsedAs = Specifications.ToKind(cm, idb.TypeData.TokenSequence[i].ToMatch);
                        CompileValues.ToFreshCodeValOfKind(cm, value, toBeUsedAs);
                    }
                    EmitCode.Up(cm);
                }

                // Substitute the formal parameter variables into the tokens
                void SubstituteFormals(TokensPacket tokens)
                {
                    for (var i = 0; i < tokens.TokensCount; i++)
                    {
                        var nlv = formalVars[i];
                        NonlocalVariables.SetKind(cm, nlv, tokens.TokenKinds[i]);
                        tokens.TokenVals[i] = Lvalues.NewActualNONLOCALVARIABLE(cm, nlv);
                    }
                }

                // Put a condition check for a specific token here
                void CheckToken(int i, ParseNode checkAgainst)
                {
                    var nlv = formalVars[i];
                    var spec = Lvalues.NewActualNONLOCALVARIABLE(cm, nlv);
                    if (Specifications.IsDescription(cm, checkAgainst) != 0)
                    {
                        CompilePropositions.ToTestIfVariableMatches(cm, spec, checkAgainst);
                    }
                    else if (Specifications.IsValue(cm, checkAgainst) != 0)
                    {
                        var prop = PropositionsAbstract.ToSetRelation(cm, cm.Calculus.REquality,
                            null, spec, null, checkAgainst);
                        CompilePropositions.ToTestAsCondition(cm, null, prop);
                    }
                    else
                    {
                        f.Log("Error on: $T", checkAgainst);
                        InternalErrorException.Raise("bad check-against in runtime type check", "inform7/imperative-module/Chapter 5/Compile Invocations.w", 248);
                    }
                }

                // Compile code to throw a run-time problem when checking fails
                void ArgumentTypeFailed()
                {
                    EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ArgumenttypefailedHl));
                    EmitCode.Down(cm);
                    EmitCode.ValNumber(cm, (uint)sl.LineNumber);
                    var E = Quiddity.Supervisor.Extensions.CorrespondingTo(sl.FileOfOrigin);
                    if (E is not null) EmitCode.ValNumber(cm, (uint)(E.AllocationId + 1));
                    EmitCode.Up(cm);
                }
            }
            else
            {
                var tokens = NewTokensPacket(cm, firstInv);
                Single(cm, VH, firstInv, ref sl, tokens, allowImpliedNewlines);
            }
        }
    }

    public static void Single(CompilerModule cm, ValueHolster? VH, ParseNode? inv, ref SourceLocation whereFrom,
        TokensPacket? tokens, int allowImpliedNewlines)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        f.LogIf(km.MatchingDA, "Compiling single invocation: $e\n", inv);
        if (AssertionsNodeAnnotations.SayVerb.Get(inv) is not null)
        {
            RTVerbs.ConjugateVerbInvokeEmit(cm,
                AssertionsNodeAnnotations.SayVerb.Get(inv),
                AssertionsNodeAnnotations.ModalVerb.Get(inv),
                Annotations.ReadInt(inv, CoreModule.SayVerbNegatedAnnot));
        }
        else if (AssertionsNodeAnnotations.SayAdjective.Get(inv) is not null)
        {
            RTAdjectives.Invoke(cm, AssertionsNodeAnnotations.SayAdjective.Get(inv));
        }
        else
        {
            // Otherwise, use the standard way to compile an invocation
            var mannerOfReturn = AssertionsModule.DontKnowMor;
            var saveSelf = Invocations.IsMarkedToSaveSelf(cm, inv) != 0;
            if (saveSelf)
            {
                EmitCode.Inv(cm, Primitives.PushBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, km.KValue, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                EmitCode.Up(cm);
            }
            {
                // Compile the invocation, either inline or as a function call
                var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
                if (IDTypeData.InvokedInline(cm, idb) != 0)
                    mannerOfReturn = CSIInline.CsiInline(cm, VH, inv, ref whereFrom, tokens);
                else
                    CallingFunctions.CsiByCall(cm, VH, inv, ref whereFrom, tokens);
            }
            // Compile a newline if the phrase implies one
            if (IDTypeData.IsASayPhrase(cm, AssertionsNodeAnnotations.PhraseInvoked.Get(inv)) != 0)
            {
                if (AssertionsNodeAnnotations.PhraseInvoked.Get(inv)!.TypeData.AsSay.SayPhraseRunningOn == 0 &&
                    allowImpliedNewlines != 0 &&
                    tokens!.TokensCount > 0 &&
                    Rvalues.IsCONSTANTOfKind(cm, tokens.TokenVals[0], km.KText) != 0 &&
                    cm.Words.Word.TextEndingSentence(
                        Wordings.FirstWn(Node.GetText(tokens.TokenVals[0]))))
                {
                    EmitCode.Inv(cm, Primitives.PrintBip);
                    EmitCode.Down(cm);
                    EmitCode.ValText(cm, Str.Literal("\n"));
                    EmitCode.Up(cm);
                }
            }
            if (saveSelf)
            {
                EmitCode.Inv(cm, Primitives.PullBip);
                EmitCode.Down(cm);
                EmitCode.RefIname(cm, km.KValue, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                EmitCode.Up(cm);
            }
            if (mannerOfReturn != AssertionsModule.DontKnowMor)
                f.LogIf(km.MatchingDA, "Single invocation return manner: %d\n", mannerOfReturn);
            if (ImperativeFunctions.DefnBeingCompiled(cm) is not null && mannerOfReturn != AssertionsModule.DontKnowMor)
            {
                // Check that we aren't returning in the wrong manner
                var currentIdb = ImperativeFunctions.DefnBeingCompiled(cm)!;
                var mannerExpected = currentIdb.TypeData.MannerOfReturn;
                if (mannerOfReturn != mannerExpected &&
                    mannerExpected != AssertionsModule.DecidesNothingAndReturnsMor)
                {
                    var pm = cm.Problems;
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Kind? unused = null;
                    PM.QuoteText(pm, 2,
                        IDTypeData.DescribeMannerOfReturn(cm, mannerOfReturn, null, ref unused));
                    Kind? K = null;
                    PM.QuoteText(pm, 3,
                        IDTypeData.DescribeMannerOfReturn(cm, mannerExpected, currentIdb.TypeData, ref K));
                    if (K is not null) CoreProblems.QuoteKind(cm, 4, K);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_WrongEndToPhrase", W_, 498));
                    if (K is not null)
                        PM.IssueProblemSegment(pm,
                            "The line %1 seems to be a way that the phrase you're defining can come " +
                            "to an end, with %2, but it should always end up with a phrase to " +
                            "decide %4.");
                    else
                        PM.IssueProblemSegment(pm,
                            "The line %1 seems to be a way that the phrase you're defining can come " +
                            "to an end, with %2, but it should always end up with %3.");
                    PM.IssueProblemEnd(pm);
                }
            }
        }
    }

    public static TokensPacket? NewTokensPacket(CompilerModule cm, ParseNode? inv)
    {
        var km = cm.Kinds;
        var idb = AssertionsNodeAnnotations.PhraseInvoked.Get(inv);
        var tokens = new TokensPacket { TokensCount = Invocations.GetNoTokensNeeded(cm, inv) };
        for (var i = 0; i < tokens.TokensCount; i++)
        {
            var val = Invocations.GetTokenAsParsed(cm, inv, i);
            var K = Specifications.ToKind(cm, idb!.TypeData.TokenSequence[i].ToMatch);
            if (IDTypeData.InvokedInline(cm, idb) == 0 &&
                !KindsBehaviour.Definite(km, K))
                tokens.TokenKinds[i] = Specifications.ToKind(cm, val);
            else
                tokens.TokenKinds[i] = K;
            if (idb.TypeData.TokenSequence[i].Construct == AssertionsModule.KindNameIdtc)
                tokens.TokenVals[i] = Rvalues.NewNothingObjectConstant(cm);
            else
                tokens.TokenVals[i] = val;
        }
        var returnKind = AssertionsNodeAnnotations.KindResulting.Get(inv);
        if (returnKind is null && idb is not null) returnKind = idb.TypeData.ReturnKind;
        tokens.FnKind = QKinds.FunctionKind(km, tokens.TokensCount, tokens.TokenKinds, returnKind);
        return tokens;
    }
}
