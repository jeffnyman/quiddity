// Ported from Inform 7, runtime module: Chapter 7/Command Grammar Tokens.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KH = Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public int OlLoopCounter; // ol_loop_counter
}

public static partial class RTCommandGrammarTokens
{
    public static void Compile(CompilerModule cm, GprKit? kit, CgToken? cgt, int codeMode, InterSymbol? failureLabel, int consultMode)
    {
        if (CGTokens.IsLiteral(cm, cgt) != 0)
        {
            HandleLiteralWordToken(cm, cgt!, codeMode, failureLabel);
            return;
        }

        var bp = cgt!.TokenRelation;
        if (bp is not null)
        {
            HandleRelationToken(cm, kit!, bp, failureLabel);
            return;
        }

        var spec = cgt.WhatTokenDescribes;
        if (cgt.DefinedBy is not null) spec = ParsingPlugin.RvalueFromCommandGrammar(cm, cgt.DefinedBy);

        if (CGTokens.IsI6ParserToken(cm, cgt) != 0)
        {
            HandleBuiltInToken(cm, kit, cgt, codeMode, failureLabel);
            return;
        }

        if (Specifications.IsDescription(cm, spec) != 0)
        {
            HandleDescriptionToken(cm, kit, cgt, spec, codeMode, failureLabel);
            return;
        }

        if (cgt.DefinedBy is not null)
        {
            HandleIndirection(cm, kit, cgt, codeMode, failureLabel);
            return;
        }

        if (Node.Is(spec, (uint)CoreModule.ConstantNt) && Rvalues.IsObject(cm, spec) != 0)
        {
            NounFilterOrArray(cm, kit, cgt, codeMode, failureLabel);
            return;
        }

        InternalErrorException.Raise("unimplemented token", "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w", 36);
    }

    // Upstream's "Jump to our doom".
    private static void JumpToDoom(CompilerModule cm, InterSymbol? failureLabel)
    {
        EmitCode.Inv(cm, Primitives.JumpBip);
        EmitCode.Down(cm);
        EmitCode.Lab(cm, failureLabel);
        EmitCode.Up(cm);
    }

    // Upstream's "Then jump to our doom".
    private static void ThenJumpToDoom(CompilerModule cm, InterSymbol? failureLabel)
    {
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        JumpToDoom(cm, failureLabel);
        EmitCode.Up(cm);
    }

    private static void HandleLiteralWordToken(CompilerModule cm, CgToken cgt, int codeMode, InterSymbol? failureLabel)
    {
        var wn = Wordings.FirstWn(CGTokens.Text(cm, cgt));
        if (codeMode != 0)
        {
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.NeBip);
            EmitCode.Down(cm);
            EmitCode.Call(cm, Hierarchy.Find(cm, KH.NextwordstoppedHl));
            var N = Str.New();
            cm.Foundation.WriteTo(N, "%N", wn);
            EmitCode.ValDword(cm, N);
            EmitCode.Up(cm);
            ThenJumpToDoom(cm, failureLabel);
            EmitCode.Up(cm);
        }
        else
        {
            var WT = Str.New();
            cm.Foundation.WriteTo(WT, "%N", wn);
            EmitArrays.DwordEntry(cm, WT);
        }
    }

    // An extra test: fail unless the self object has the given attribute (either a
    // kit attribute or the worn property).
    private static void FailUnlessSelfHas(CompilerModule cm, InterName? attribute, bool negate, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        if (negate)
        {
            EmitCode.Inv(cm, Primitives.NotBip);
            EmitCode.Down(cm);
        }
        EmitCode.Inv(cm, Primitives.PropertyvalueBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
        EmitCode.ValIname(cm, KV, attribute);
        EmitCode.Up(cm);
        if (negate) EmitCode.Up(cm);
        ThenJumpToDoom(cm, failureLabel);
        EmitCode.Up(cm);
    }

    // The common middle of several searches: try to match the object in rv at wn.
    private static void TryRvAtW(CompilerModule cm, GprKit kit)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.ValSymbol(cm, KV, kit.WS);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.Inv(cm, Primitives.PlusBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, kit.WS);
        EmitCode.Call(cm, Hierarchy.Find(cm, KH.TrygivenobjectHl));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KV, kit.RvS);
        EmitCode.ValTrue(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void IfWnBeyondWJumpTo(CompilerModule cm, GprKit kit, InterSymbol successLabel)
    {
        var KV = cm.Kinds.KValue;
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.GtBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.ValSymbol(cm, KV, kit.WS);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.JumpBip);
        EmitCode.Down(cm);
        EmitCode.Lab(cm, successLabel);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void StoreRvZero(CompilerModule cm, GprKit kit)
    {
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, cm.Kinds.KValue, kit.RvS);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
    }

    private static InterSymbol ReserveOlLabel(CompilerModule cm)
    {
        var L = Str.New();
        cm.Foundation.WriteTo(L, ".ol_mm_%d", cm.Runtime.OlLoopCounter++);
        return EmitCode.ReserveLabel(cm, L);
    }

    // The tail of a search loop which jumps to the success label on a match.
    private static void FinishSearch(CompilerModule cm, GprKit kit, InterSymbol successLabel, InterSymbol? failureLabel)
    {
        StoreRvZero(cm, kit);
        JumpToDoom(cm, failureLabel);
        EmitCode.PlaceLabel(cm, successLabel);
        StoreRvZero(cm, kit);
    }

    private static void HandleRelationToken(CompilerModule cm, GprKit kit, BinaryPredicate bp, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        var c = cm.Calculus;
        var m = cm.If;
        EmitCode.Call(cm, Hierarchy.Find(cm, KH.ArticledescriptorsHl));
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KV, kit.WS);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.Up(cm);
        if (bp == m.RContainment)
            FailUnlessSelfHas(cm, Hierarchy.Find(cm, KH.ContainerHl), true, failureLabel);
        if (bp == m.RSupport)
            FailUnlessSelfHas(cm, Hierarchy.Find(cm, KH.SupporterHl), true, failureLabel);
        if (bp == c.AHasBPredicate || bp == m.RWearing || bp == m.RCarrying)
            FailUnlessSelfHas(cm, Hierarchy.Find(cm, KH.AnimateHl), true, failureLabel);
        var rev = BinaryPredicates.GetReversal(c, bp);
        if (bp == m.RContainment ||
            bp == m.RSupport ||
            bp == c.AHasBPredicate ||
            bp == m.RWearing ||
            bp == m.RCarrying)
        {
            // Main test for a possessive relation token
            var successLabel = ReserveOlLabel(cm);

            EmitCode.Inv(cm, Primitives.ObjectloopBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValIname(cm, KV, RTKindDeclarations.Iname(cm, cm.Kinds.KObject));
            EmitCode.Inv(cm, Primitives.InBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.RvS);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            if (bp == m.RCarrying)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                EmitCode.ValSymbol(cm, KV, kit.RvS);
                EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, m.PWorn));
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.ContinueBip);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            if (bp == m.RWearing)
            {
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.NotBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                EmitCode.ValSymbol(cm, KV, kit.RvS);
                EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, m.PWorn));
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Code(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.ContinueBip);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
            TryRvAtW(cm, kit);
            IfWnBeyondWJumpTo(cm, kit, successLabel);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            FinishSearch(cm, kit, successLabel, failureLabel);
        }
        else if (bp == m.RIncorporation)
        {
            // Main test for an incorporation relation token
            var successLabel = ReserveOlLabel(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.Inv(cm, Primitives.PropertyvalueBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.ComponentChildHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.WhileBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.RvS);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            TryRvAtW(cm, kit);
            IfWnBeyondWJumpTo(cm, kit, successLabel);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.Inv(cm, Primitives.PropertyvalueBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            EmitCode.ValSymbol(cm, KV, kit.RvS);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.ComponentSiblingHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            FinishSearch(cm, kit, successLabel, failureLabel);
        }
        else if (rev == m.RContainment ||
            rev == m.RSupport ||
            rev == c.AHasBPredicate ||
            rev == m.RWearing ||
            rev == m.RCarrying)
        {
            if (rev == m.RCarrying)
                FailUnlessSelfHas(cm, RTProperties.Iname(cm, m.PWorn), false, failureLabel);
            if (rev == m.RWearing)
                FailUnlessSelfHas(cm, RTProperties.Iname(cm, m.PWorn), true, failureLabel);
            // Main test for a reverse possessive relation token
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.Inv(cm, Primitives.ParentBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            TryRvAtWThenFailIfNoProgress(cm, kit, failureLabel);
        }
        else if (rev == m.RIncorporation)
        {
            // Main test for a reverse incorporation relation token
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.Inv(cm, Primitives.PropertyvalueBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.ComponentParentHl));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            TryRvAtWThenFailIfNoProgress(cm, kit, failureLabel);
        }
        else
        {
            MoreGeneralRelation(cm, kit, bp, failureLabel);
        }
    }

    private static void TryRvAtWThenFailIfNoProgress(CompilerModule cm, GprKit kit, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        TryRvAtW(cm, kit);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.WnHl));
        EmitCode.ValSymbol(cm, KV, kit.WS);
        EmitCode.Up(cm);
        ThenJumpToDoom(cm, failureLabel);
        EmitCode.Up(cm);
    }

    // Upstream's "Conclude the general relation search loop".
    private static void ConcludeGeneralSearch(CompilerModule cm, GprKit kit, InterSymbol successLabel, InterSymbol? failureLabel)
    {
        TryRvAtW(cm, kit);
        IfWnBeyondWJumpTo(cm, kit, successLabel);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        FinishSearch(cm, kit, successLabel, failureLabel);
    }

    private static void MoreGeneralRelation(CompilerModule cm, GprKit kit, BinaryPredicate bp, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        var c = cm.Calculus;
        var f = cm.Foundation;
        var successLabel = ReserveOlLabel(cm);

        if (BinaryPredicates.GetTestFunction(bp) is not null ||
            BinaryPredicates.GetTestFunction(BinaryPredicates.GetReversal(c, bp)!) is not null)
        {
            // Main test for a general relation by schema
            var reverse = false;
            var i6s = BinaryPredicates.GetTestFunction(bp);
            f.LogIf(IFModule.GrammarConstructionDa, "Read I6s $i from $2\n", i6s, bp);
            if (i6s is null &&
                BinaryPredicates.GetTestFunction(BinaryPredicates.GetReversal(c, bp)!) is not null)
            {
                reverse = true;
                i6s = BinaryPredicates.GetTestFunction(BinaryPredicates.GetReversal(c, bp)!);
                f.LogIf(IFModule.GrammarConstructionDa, "But read I6s $i from reversal\n", i6s);
            }
            if (i6s is not null)
            {
                var K = BinaryPredicates.TermKind(c, bp, 1);
                if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    f.LogIf(IFModule.GrammarConstructionDa, "Term 1 of BP is %u\n", K);
                    EmitCode.Inv(cm, Primitives.ObjectloopxBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, kit.RvS);
                    EmitCode.ValIname(cm, KV, RTKindDeclarations.Iname(cm, K));
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    var rvTerm = Terms.NewConstant(
                        Lvalues.NewLOCALVARIABLE(cm, Wordings.EmptyWording, kit.RvLv));
                    var selfTerm = Terms.NewConstant(
                        Rvalues.NewSelfObjectConstant(cm));
                    if (reverse)
                        CompileSchemas.FromTermsInValContext(cm, i6s, ref rvTerm, ref selfTerm);
                    else
                        CompileSchemas.FromTermsInValContext(cm, i6s, ref selfTerm, ref rvTerm);
                    EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.ContinueBip);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    ConcludeGeneralSearch(cm, kit, successLabel, failureLabel);
                }
                else InternalErrorException.Raise("unimplemented for non-objects", "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w", 573);
                return;
            }
        }
        if (ExplicitRelations.GetI6StorageProperty(cm, bp) is not null)
        {
            // Main test for a general relation by property
            var prn = ExplicitRelations.GetI6StorageProperty(cm, bp);
            var reverse = false;
            if (BinaryPredicates.IsTheWrongWayRound(bp)) reverse = true;
            if (ExplicitRelations.GetFormOfRelation(cm, bp) == AssertionsModule.RelationVtoO)
            {
                reverse = !reverse;
            }
            if (prn is not null)
            {
                if (reverse)
                {
                    // Open a general relation search loop using a reversed property
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.PropertyexistsBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                    EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                    EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);

                    EmitCode.Inv(cm, Primitives.StoreBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, kit.RvS);
                    EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                    EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                    EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KV, kit.RvS);
                    EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    JumpToDoom(cm, failureLabel);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    ConcludeGeneralSearch(cm, kit, successLabel, failureLabel);
                    return;
                }
                else
                {
                    // Open a general relation search loop using a forwards property
                    var K = BinaryPredicates.TermKind(c, bp, 1);
                    EmitCode.Inv(cm, Primitives.ObjectloopxBip);
                    EmitCode.Down(cm);
                    EmitCode.RefSymbol(cm, KV, kit.RvS);
                    EmitCode.ValIname(cm, KV, RTKindDeclarations.Iname(cm, K));
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.IfBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.AndBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.PropertyexistsBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                    EmitCode.ValSymbol(cm, KV, kit.RvS);
                    EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
                    EmitCode.Up(cm);
                    EmitCode.Inv(cm, Primitives.EqBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.PropertyvalueBip);
                    EmitCode.Down(cm);
                    EmitCode.ValIname(cm, KV, RTKindIDs.WeakIname(cm, cm.Kinds.KObject));
                    EmitCode.ValSymbol(cm, KV, kit.RvS);
                    EmitCode.ValIname(cm, KV, RTProperties.Iname(cm, prn));
                    EmitCode.Up(cm);
                    EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                    EmitCode.ValFalse(cm);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, Primitives.ContinueBip);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);

                    ConcludeGeneralSearch(cm, kit, successLabel, failureLabel);
                    return;
                }
            }
        }
        InternalErrorException.Raise("unimplemented relation token", "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w", 528);
    }

    private static void HandleBuiltInToken(CompilerModule cm, GprKit? kit, CgToken cgt, int codeMode, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        var i6TokenIname = RTCommandGrammars.InameForI6ParserToken(cm, cgt);
        if (codeMode != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit!.WS);
            EmitCode.Call(cm, Hierarchy.Find(cm, KH.ParsetokenstoppedHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.ElementaryTtHl));
            EmitCode.ValIname(cm, KV, i6TokenIname);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprFailHl));
            EmitCode.Up(cm);
            ThenJumpToDoom(cm, failureLabel);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.Up(cm);
        }
        else
        {
            EmitArrays.InameEntry(cm, i6TokenIname);
        }
    }

    private static void HandleDescriptionToken(CompilerModule cm, GprKit? kit, CgToken cgt, ParseNode? spec, int codeMode, InterSymbol? failureLabel)
    {
        if (Descriptions.IsQualified(cm, spec) != 0)
        {
            NounFilterOrArray(cm, kit, cgt, codeMode, failureLabel);
            return;
        }

        var K = Specifications.ToKind(cm, spec);
        if (KindsBehaviour.IsObject(cm.Kinds, K))
        {
            NounFilterOrArray(cm, kit, cgt, codeMode, failureLabel);
            return;
        }
        if (K is not null)
        {
            // Handle an unqualified common noun non-object token
            var KV = cm.Kinds.KValue;
            var GPR = RTKindConstructors.GPRIname(cm, K, 1);
            if (codeMode != 0)
            {
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, kit!.WS);
                EmitCode.Call(cm, Hierarchy.Find(cm, KH.ParsetokenstoppedHl));
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprTtHl));
                EmitCode.ValIname(cm, KV, GPR);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.IfBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.NeBip);
                EmitCode.Down(cm);
                EmitCode.ValSymbol(cm, KV, kit.WS);
                EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprNumberHl));
                EmitCode.Up(cm);
                ThenJumpToDoom(cm, failureLabel);
                EmitCode.Up(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.RefSymbol(cm, KV, kit.RvS);
                EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprNumberHl));
                EmitCode.Up(cm);
            }
            else
            {
                EmitArrays.InameEntry(cm, GPR);
            }
            return;
        }

        InternalErrorException.Raise("unimplemented description token", "inform7/runtime-module/Chapter 7/Command Grammar Tokens.w", 765);
    }

    // Upstream's "Handle a qualified description token", "Handle an unqualified common
    // noun object token" and "Handle a constant object name token", which are identical.
    private static void NounFilterOrArray(CompilerModule cm, GprKit? kit, CgToken cgt, int codeMode, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        if (codeMode != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit!.WS);
            NounFilterTokens.FunctionAndFilter(cm, cgt.NounFilter);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprFailHl));
            EmitCode.Up(cm);
            ThenJumpToDoom(cm, failureLabel);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.Up(cm);
        }
        else
        {
            NounFilterTokens.ArrayEntry(cm, cgt.NounFilter);
        }
    }

    private static void HandleIndirection(CompilerModule cm, GprKit? kit, CgToken cgt, int codeMode, InterSymbol? failureLabel)
    {
        var KV = cm.Kinds.KValue;
        var cg = cgt.DefinedBy;
        if (codeMode != 0)
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit!.WS);
            EmitCode.Call(cm, Hierarchy.Find(cm, KH.ParsetokenstoppedHl));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KV, Hierarchy.Find(cm, KH.GprTtHl));
            EmitCode.ValIname(cm, KV, RTCommandGrammars.GetCgTokenIname(cm, cg));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.EqBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprFailHl));
            EmitCode.Up(cm);
            ThenJumpToDoom(cm, failureLabel);
            EmitCode.Up(cm);

            EmitCode.Inv(cm, Primitives.IfBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.NeBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.ValIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, KH.GprPrepositionHl));
            EmitCode.Up(cm);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, KV, kit.RvS);
            EmitCode.ValSymbol(cm, KV, kit.WS);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitArrays.InameEntry(cm, RTCommandGrammars.GetCgTokenIname(cm, cg));
        }
    }
}
