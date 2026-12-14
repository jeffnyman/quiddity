// Ported from Inform 7, imperative module: Chapter 2/Compile Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int MaxCallingsInMatch = 128; // MAX_CALLINGS_IN_MATCH

    public int CurrentSessionNumber = -1; // current_session_number
    public int CallingsInConditionSp; // callings_in_condition_sp
    public int[] CallingsSessionNumber = new int[128]; // callings_session_number
    public LocalVariable?[] CallingsInCondition = new LocalVariable?[128]; // callings_in_condition
}

public static partial class CompileConditions
{
    private const string SourceFile = "inform7/imperative-module/Chapter 2/Compile Conditions.w";

    public static void Compile(CompilerModule cm, ValueHolster? VH, ParseNode? cond)
    {
        if (PluginCalls.CompileCondition(cm, VH, cond) != 0) return;
        switch ((long)Node.GetType(cond))
        {
            case CoreModule.TestPropositionNt:
                CompilePropositions.ToTestAsCondition(cm, null, Specifications.ToProposition(cm, cond));
                break;
            case CoreModule.LogicalTenseNt:
                Chronology.CompilePastTenseCondition(cm, cond);
                break;
            case CoreModule.LogicalNotNt:
                if (Node.NoChildren(cond) != 1)
                    InternalErrorException.Raise("Compiled malformed LOGICAL_NOT_NT", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 37);
                EmitCode.Inv(cm, Primitives.NotBip);
                EmitCode.Down(cm);
                CompileValues.ToCodeVal(cm, cond!.Down);
                EmitCode.Up(cm);
                break;
            case CoreModule.LogicalAndNt:
            case CoreModule.LogicalOrNt:
                {
                    if (Node.NoChildren(cond) != 2)
                        InternalErrorException.Raise("Compiled malformed logical operator", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 47);
                    var leftOperand = cond!.Down;
                    var rightOperand = cond.Down!.Next;
                    if (leftOperand is null || rightOperand is null)
                        InternalErrorException.Raise("Compiled CONDITION/AND with LHS operands", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 51);
                    if (Node.Is(cond, (uint)CoreModule.LogicalAndNt)) EmitCode.Inv(cm, Primitives.AndBip);
                    if (Node.Is(cond, (uint)CoreModule.LogicalOrNt)) EmitCode.Inv(cm, Primitives.OrBip);
                    EmitCode.Down(cm);
                    CompileValues.ToCodeVal(cm, leftOperand);
                    CompileValues.ToCodeVal(cm, rightOperand);
                    EmitCode.Up(cm);
                    break;
                }
            case CoreModule.TestValueNt:
                if (Specifications.IsDescription(cm, cond) != 0)
                    EmitCode.ValNumber(cm, 1);
                else
                    CompileValues.ToCodeVal(cm, cond!.Down);
                break;
            case CoreModule.TestPhraseOptionNt:
                {
                    EmitCode.Inv(cm, Primitives.BitwiseandBip);
                    EmitCode.Down(cm);
                    var po = LocalVariables.OptionsParameter(cm);
                    if (po is null) InternalErrorException.Raise("no phrase options exist in this frame", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 70);
                    var poS = LocalVariables.Declare(cm, po);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, poS);
                    EmitCode.ValNumber(cm, (uint)Annotations.ReadInt(cond, CoreModule.PhraseOptionAnnot));
                    EmitCode.Up(cm);
                    break;
                }
        }
    }

    public static void Begin(CompilerModule cm)
    {
        cm.Imperative.CurrentSessionNumber++;
        EmitCode.Inv(cm, Primitives.OrBip);
        EmitCode.Down(cm);
    }

    public static void AddCalling(CompilerModule cm, LocalVariable? lvar)
    {
        var im = cm.Imperative;
        if (im.CurrentSessionNumber < 0) InternalErrorException.Raise("no PM session", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 128);
        if (im.CallingsInConditionSp + 1 == ImperativeModule.MaxCallingsInMatch)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("BelievedImpossible", SourceFile, 130),
                "that makes too complicated a condition to test",
                "with all of those clauses involving 'called' values.");
        else
        {
            im.CallingsSessionNumber[im.CallingsInConditionSp] = im.CurrentSessionNumber;
            im.CallingsInCondition[im.CallingsInConditionSp++] = lvar;
        }
    }

    public static void End(CompilerModule cm)
    {
        var im = cm.Imperative;
        if (im.CurrentSessionNumber < 0) InternalErrorException.Raise("unstarted PM session", "inform7/imperative-module/Chapter 2/Compile Conditions.w", 147);
        int NC = 0, x = im.CallingsInConditionSp, downs = 1;
        while (x > 0 && im.CallingsSessionNumber[x - 1] == im.CurrentSessionNumber)
        {
            NC++;
            x--;
        }
        if (NC == 0)
        {
            EmitCode.ValFalse(cm);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm); downs++;
            int NM = 0, innerDowns = 0;
            while (im.CallingsInConditionSp > 0 &&
                im.CallingsSessionNumber[im.CallingsInConditionSp - 1] == im.CurrentSessionNumber)
            {
                NM++;
                var lvar = im.CallingsInCondition[im.CallingsInConditionSp - 1];
                if (NM < NC)
                {
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm); innerDowns++;
                }
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                var lvarS = LocalVariables.Declare(cm, lvar);
                EmitCode.RefSymbol(cm, cm.Kinds.KValue, lvarS);
                var K = LocalVariables.Kind(cm, lvar);
                if (K is null ||
                    KindsBehaviour.IsObject(cm.Kinds, K) ||
                    !KindsBehaviour.Definite(cm.Kinds, K) ||
                    DefaultValues.Val(cm, K, Wordings.EmptyWording, "'called' value") != 1)
                    EmitCode.ValFalse(cm);
                EmitCode.Up(cm);
                im.CallingsInConditionSp--;
            }
            while (innerDowns > 0) { innerDowns--; EmitCode.Up(cm); }
            EmitCode.ValFalse(cm);
        }
        im.CurrentSessionNumber--;
        while (downs > 0) { downs--; EmitCode.Up(cm); }
    }
}
