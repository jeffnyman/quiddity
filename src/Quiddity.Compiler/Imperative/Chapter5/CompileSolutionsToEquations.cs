// Ported from Inform 7, imperative module: Chapter 5/Compile Solutions to Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

public static partial class EquationSolver
{
    private const string W_ = "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w";

    public static void SetUsageNotes(CompilerModule cm, Equation? eqn, Wording W) => eqn!.UsageText = W;

    public static void CompileSolution(CompilerModule cm, Wording W, Equation? eqn)
    {
        if (Wordings.Nonempty(eqn!.UsageText))
            Equations.EqnDeclareVariablesInner(cm, eqn, eqn.UsageText, 1);
        CompileSolutionInner(cm, W, eqn);
        Equations.EqnRemoveTempVariables(cm, eqn);
        eqn.UsageText = Wordings.EmptyWording;
    }

    public static void CompileSolutionInner(CompilerModule cm, Wording W, Equation? eqn)
    {
        var pm = cm.Problems;
        var km = cm.Kinds;
        EquationSymbol? toSolve = null;
        // Identify which symbol we are to solve for, or throw problem if not found
        if (Wordings.Length(W) == 1)
            for (var ev = eqn!.SymbolList; ev is not null; ev = ev.Next)
                if (cm.Words.Wordings.MatchCs(W, ev.Name))
                    toSolve = ev;
        if (toSolve is null)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, W);
            PM.QuoteWording(pm, 3, eqn!.EquationText);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EquationBadTarget", W_, 72));
            PM.IssueProblemSegment(pm,
                "In %1, you asked to let %2 be given by the equation '%3', but '%2' isn't " +
                "a symbol in that equation.");
            PM.IssueProblemEnd(pm);
            return;
        }
        if (toSolve.VarConst is not null)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, W);
            PM.QuoteWording(pm, 3, eqn!.EquationText);
            CoreProblems.QuoteSpec(cm, 4, toSolve.VarConst);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EquationConstantTarget", W_, 86));
            PM.IssueProblemSegment(pm,
                "In %1, you asked to let %2 be given by the equation '%3', but '%2' isn't " +
                "something which can vary freely in that equation - it's been set equal to %4.");
            PM.IssueProblemEnd(pm);
            return;
        }
        // Rearrange to make the symbol we want the subject, or throw problem if we can't
        if (Equations.EqnRearrange(cm, eqn, toSolve) == 0)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, W);
            PM.QuoteWording(pm, 3, eqn!.EquationText);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EquationInsoluble", W_, 111));
            PM.IssueProblemSegment(pm,
                "In %1, you asked to let %2 be given by the equation '%3', but I am unable " +
                "to rearrange the equation in any simple way so that it sets '%2' equal to " +
                "something else. Maybe you could write a more explicit equation? (You're " +
                "certainly better at maths than I am; I can only make easy deductions.)");
            PM.IssueProblemEnd(pm);
            return;
        }
        if (Equations.EqnTypecheck(cm, eqn) == 0) return;
        // Check that the values to be substituted are all of the right kinds
        for (var ev = eqn!.SymbolList; ev is not null; ev = ev.Next)
            if (ev.VarConst is null)
            {
                ev.LocalMap = LocalVariables.Parse(cm, Frames.CurrentStackFrame(cm), ev.Name);
                ev.PromoteLocalToReal = 0;
                if (ev.LocalMap is null)
                {
                    // Throw a problem because a symbol has no value
                    if (ev == toSolve) InternalErrorException.Raise("can't find 'let' variable to assign", "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w", 150);
                    PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    PM.QuoteWording(pm, 2, W);
                    PM.QuoteWording(pm, 3, eqn.EquationText);
                    PM.QuoteWording(pm, 4, ev.Name);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EquationSymbolMissing", W_, 155));
                    PM.IssueProblemSegment(pm,
                        "In %1, you asked to let %2 be given by the equation '%3', but I can't see " +
                        "what to use for '%4'. The usual idea is to set the other variables in the " +
                        "equation using 'let': so adding 'let %4 be ...' before trying to find '%2' " +
                        "should work.");
                    PM.IssueProblemEnd(pm);
                    return;
                }
                else
                {
                    // Check that the kind of this local is compatible with the symbol
                    var K = LocalVariables.Kind(cm, ev.LocalMap);
                    if (QKinds.Eq(K, km.KValue))
                    {
                        K = ev.VarKind;
                        LocalVariables.SetKind(cm, ev.LocalMap, K);
                    }
                    if (QKinds.Eq(K, km.KNumber) && QKinds.Eq(ev.VarKind, km.KRealNumber))
                    {
                        K = km.KRealNumber;
                        ev.PromoteLocalToReal = 1;
                    }
                    if (!QKinds.Eq(K, ev.VarKind))
                    {
                        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        PM.QuoteWording(pm, 2, W);
                        PM.QuoteWording(pm, 3, eqn.EquationText);
                        PM.QuoteWording(pm, 4, ev.Name);
                        CoreProblems.QuoteKind(cm, 5, K);
                        CoreProblems.QuoteKind(cm, 6, ev.VarKind);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_EquationSymbolWrongKOV", W_, 192));
                        PM.IssueProblemSegment(pm,
                            "In %1, you asked to let %2 be given by the equation '%3', but in that " +
                            "equation '%4' is supposedly %6 - whereas right here, it seems to be %5. " +
                            "Perhaps two different quantities have ended up with the same symbol in " +
                            "the source text?");
                        PM.IssueProblemEnd(pm);
                        return;
                    }
                }
            }
        var C = Str.New();
        cm.Foundation.WriteTo(C, "Solving %n for '$w'", eqn.CompilationData.EqnIname, toSolve.Name);
        EmitCode.Comment(cm, C);
        CompileEnode(cm, eqn, eqn.ParsedEquation);
    }

    public static void CompileEnode(CompilerModule cm, Equation? eqn, EquationNode? tok)
    {
        var km = cm.Kinds;
        var a = 0;
        if (KindsFloatingPoint.IsReal(km, tok!.GKBefore)) a = 1;
        var b = 0;
        if (KindsFloatingPoint.IsReal(km, tok.GKAfter)) b = 1;
        var f = b - a;
        if (f == 1) KindsArithmeticEmission.BeginFlotationEmit(cm, KindsFloatingPoint.Underlying(tok.GKBefore));
        else if (f == -1) KindsArithmeticEmission.BeginDeflotationEmit(cm, KindsFloatingPoint.Underlying(tok.GKBefore));
        switch (tok.EqnType)
        {
            case AssertionsModule.SymbolEqn:
                if (tok.LeafSymbol!.VarConst is not null)
                    CompileValues.ToCodeVal(cm, tok.LeafSymbol.VarConst);
                else if (tok.LeafSymbol.LocalMap is not null)
                {
                    if (tok.LeafSymbol.PromoteLocalToReal != 0)
                    {
                        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.NumberTyToRealNumberTyHl));
                        EmitCode.Down(cm);
                    }
                    var tokS = LocalVariables.Declare(cm, tok.LeafSymbol.LocalMap);
                    EmitCode.ValSymbol(cm, km.KValue, tokS);
                    if (tok.LeafSymbol.PromoteLocalToReal != 0)
                        EmitCode.Up(cm);
                }
                else if (tok.LeafSymbol.FunctionNotated is not null)
                {
                    var RS = PhraseRequests.SimpleRequest(cm,
                        tok.LeafSymbol.FunctionNotated,
                        IDTypeData.Kind(cm, tok.LeafSymbol.FunctionNotated.TypeData));
                    EmitCode.ValIname(cm, km.KValue, RS);
                }
                else InternalErrorException.Raise("uncompilable equation node", "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w", 235);
                break;
            case AssertionsModule.ConstantEqn:
                CompileValues.ToCodeVal(cm, tok.LeafConstant);
                break;
            case AssertionsModule.OperationEqn:
                {
                    // Emit code for an operation node
                    var X = tok.EnodeOperands[0]!;
                    var KX = (Kind?)KindsFloatingPoint.Underlying(X.GKAfter);
                    var Y = tok.EnodeOperands[1];
                    var KY = Y is not null ? KindsFloatingPoint.Underlying(Y.GKAfter) : null;
                    if (KindsFloatingPoint.IsReal(km, X.GKAfter))
                    {
                        KX = km.KRealNumber; KY = km.KRealNumber;
                    }
                    CompileArithmetic.PerformArithmeticEmit(cm, tok.EqnOperation, eqn,
                        null, X, KX, null, Y, KY);
                    break;
                }
            default: InternalErrorException.Raise("forbidden enode found in parsed equation", "inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w", 241); break;
        }
        if (f == 1) KindsArithmeticEmission.EndFlotationEmit(cm, KindsFloatingPoint.Underlying(tok.GKBefore));
        else if (f == -1) KindsArithmeticEmission.EndDeflotationEmit(cm, KindsFloatingPoint.Underlying(tok.GKBefore));
    }

    public static void IssueProblemOnRoot(CompilerModule cm, Equation? eqn, EquationNode? tok)
    {
        var pm = cm.Problems;
        PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        PM.QuoteWording(pm, 2, eqn!.EquationText);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_HardIntegerRoot", W_, 267));
        PM.IssueProblemSegment(pm,
            "In %1, you asked me to solve the equation '%2', but that would have " +
            "involved taking a tricky root of a whole number. Using real numbers " +
            "that would be easy, but with whole numbers I'm unable to get there.");
        PM.IssueProblemEnd(pm);
    }
}
