// Ported from Inform 7, imperative module: Chapter 4/Compile Propositions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

public static partial class CompilePropositions
{
    private const string W = "inform7/imperative-module/Chapter 4/Compile Propositions.w";

    public static void ToTestAsCondition(CompilerModule cm, ParseNode? v, PcalcProp? prop)
    {
        cm.Foundation.LogIf(cm.Calculus.PredicateCalculusWorkingsDA, "Compiling as test: $D\n", prop);
        prop = Propositions.Copy(cm.Calculus, prop);
        if (prop is null)
        {
            EmitCode.ValTrue(cm);
        }
        else if (Deferrals.DeferTestOfProposition(cm, v, prop) == 0)
        {
            if (v is not null) Binding.SubstituteVar0In(cm.Calculus, prop, v);
            PcalcProp? firstAtom = prop, lastAtom = null;
            for (var atom = prop; atom is not null; atom = atom.Next) lastAtom = atom;
            ToTestSegment(cm, prop, firstAtom, lastAtom);
        }
    }

    public static void ToTestSegment(CompilerModule cm, PcalcProp? prop, PcalcProp? fromAtom, PcalcProp? toAtom)
    {
        var active = false;
        var bl = 0;
        PcalcProp? penultAtom = null;
        PcalcProp? atomPrev = null;
        for (var atom = prop; atom is not null; atomPrev = atom, atom = atom.Next)
        {
            if (atom == fromAtom) active = true;
            if (active)
            {
                if (bl == 0 && atom != fromAtom &&
                    Propositions.ImpliedConjunctionBetween(atomPrev, atom))
                {
                    EmitCode.Inv(cm, Primitives.AndBip); EmitCode.Down(cm);
                    ToTestSegment(cm, prop, fromAtom, atomPrev);
                    ToTestSegment(cm, prop, atom, toAtom);
                    EmitCode.Up(cm);
                    return;
                }
                if (atom.Element == Atoms.NegationCloseAtom) bl--;
                if (atom.Element == Atoms.NegationOpenAtom) bl++;
            }
            if (atom == toAtom) { active = false; penultAtom = atomPrev; }
        }
        if (fromAtom!.Element == Atoms.NegationOpenAtom &&
            toAtom!.Element == Atoms.NegationCloseAtom)
        {
            if (fromAtom == penultAtom)
            {
                EmitCode.ValFalse(cm);
            }
            else
            {
                EmitCode.Inv(cm, Primitives.NotBip);
                EmitCode.Down(cm);
                ToTestSegment(cm, prop, fromAtom.Next, penultAtom);
                EmitCode.Up(cm);
            }
            return;
        }
        active = false;
        for (var atom = prop; atom is not null; atom = atom.Next)
        {
            if (atom == fromAtom) active = true;
            if (active) CompileAtoms.CodeToPerform(cm, BinaryPredicateFamilies.TestAtomTask, atom);
            if (atom == toAtom) active = false;
        }
    }

    public static void ToTestIfVariableMatches(CompilerModule cm, ParseNode? v, ParseNode? desc)
    {
        if (desc is null) InternalErrorException.Raise("VMD against null description", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 88);
        if (v is null) InternalErrorException.Raise("VMD on null variable", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 89);
        if (Lvalues.GetStorageForm(cm, v) != (uint)CoreModule.NonlocalVariableNt &&
            Lvalues.GetStorageForm(cm, v) != (uint)CoreModule.LocalVariableNt)
            InternalErrorException.Raise("VMD on non-variable", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 92);
        var f = cm.Foundation;
        Streams.Indent(f.DebugLog);
        var prop = SentencePropositions.FromSpec(cm.Calculus, desc);
        var K = Specifications.ToKind(cm, v);
        prop = Propositions.Concatenate(cm.Calculus,
            KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0)), prop);
        f.LogIf(ImperativeModule.DescriptionCompilationDa, "[VMD: $P (%u) matches $D]\n", v, K, prop);
        if (TypecheckPropositions.TypeCheck(cm.Calculus, prop,
            TypecheckPropositions.TcNoProblemReporting()) == Quiddity.Kinds.Kinds.NeverMatch)
        {
            EmitCode.ValFalse(cm);
        }
        else
        {
            ToTestAsCondition(cm, v, prop);
        }
        Streams.Outdent(f.DebugLog);
    }

    public static void ToMakeTrue(CompilerModule cm, PcalcProp? prop)
    {
        cm.Foundation.LogIf(cm.Calculus.PredicateCalculusWorkingsDA, "Compiling as 'now': $D\n", prop);
        // Reject 'now' propositions with quantifiers or callings
        for (var atom = prop; atom is not null; atom = atom.Next)
        {
            if (atom.Element == Atoms.QuantifierAtom)
            {
                if (Atoms.IsExistenceQuantifier(cm.Calculus, atom))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CantForceExistence", W, 149),
                        "this is not explicit enough",
                        "and should set out definite relationships between specific things, " +
                        "like 'now the cat is in the bag', not something more elusive like " +
                        "'now the cat is carried by a woman.' (Which woman? That's the trouble.)");
                    return;
                }
                if (!Atoms.IsNowAssertableQuantifier(atom))
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_CantForceGeneralised", W, 158),
                        "this can't be made true with 'now'",
                        "because it is too vague about what it applies to. It's fine to say " +
                        "'now all the doors are open' or 'now none of the doors is open', " +
                        "because that clearly tells me which doors are affected; but if you " +
                        "write 'now six of the doors are open' or 'now almost all the doors " +
                        "are open', what am I to do?");
                    return;
                }
            }
            if (CreationPredicates.IsCallingUpAtom(cm, atom) != 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_CantForceCalling", W, 170),
                    "a 'now' is not allowed to call names",
                    "and it wouldn't really make sense to do so anyway. 'if a person (called " +
                    "the victim) is in the Trap Room' makes sense, because it gives a name - " +
                    "'victim' - to someone whose identity we don't know. But 'now a person " +
                    "(called the victim) is in the Trap Room' won't be allowed, because 'now' " +
                    "can only talk about people or things whose identities we do know.");
                return;
            }
        }
        if (Deferrals.DeferNowProposition(cm, prop) == 0)
        {
            var parity = true;
            for (var atom = prop; atom is not null; atom = atom.Next)
            {
                switch (atom.Element)
                {
                    case Atoms.NegationOpenAtom:
                    case Atoms.NegationCloseAtom:
                        parity = !parity;
                        break;
                    default:
                        CompileAtoms.CodeToPerform(cm,
                            parity ? BinaryPredicateFamilies.NowAtomTrueTask : BinaryPredicateFamilies.NowAtomFalseTask,
                            atom);
                        break;
                }
            }
        }
    }

    public static void ToMakeTrueAbout(CompilerModule cm, PcalcProp? prop, ParseNode? t)
    {
        Binding.SubstituteVar0In(cm.Calculus, prop, t);
        TypecheckPropositions.TypeCheck(cm.Calculus, prop, TypecheckPropositions.TcNoProblemReporting());
        var saveCck = cm.Assertions.SuppressC14CantChangeKind;
        cm.Assertions.SuppressC14CantChangeKind = 1;
        ToMakeTrue(cm, prop);
        cm.Assertions.SuppressC14CantChangeKind = saveCck;
    }

    public static void ToNumberOfMatches(CompilerModule cm, ParseNode? desc)
    {
        var prop = AssertionsNodeAnnotations.Proposition.Get(desc);
        if (Propositions.Length(prop) == 1)
        {
            var K = Propositions.DescribesKind(cm.Calculus, prop);
            var N = ListLiterals.ExtentOfInstanceList(cm, K);
            if (N >= 0)
            {
                EmitCode.ValNumber(cm, (uint)N);
                return;
            }
        }
        if (Deferrals.DeferNumberOfMatches(cm, desc) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 221);
    }

    public static void ToListOfMatches(CompilerModule cm, ParseNode? desc, Kind? K)
    {
        var prop = AssertionsNodeAnnotations.Proposition.Get(desc);
        if (Propositions.Length(prop) == 1)
        {
            var K2 = Propositions.DescribesKind(cm.Calculus, prop);
            var iname = ListLiterals.GetInstanceList(cm, K2);
            if (iname is not null)
            {
                EmitCode.ValIname(cm, cm.Kinds.KValue, iname);
                return;
            }
        }
        if (Deferrals.DeferListOfMatches(cm, desc, K) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 235);
    }

    public static void ToRandomMatch(CompilerModule cm, ParseNode? desc)
    {
        var prop = AssertionsNodeAnnotations.Proposition.Get(desc);
        if (Propositions.Length(prop) == 1)
        {
            var K = Propositions.DescribesKind(cm.Calculus, prop);
            if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K))
            {
                EmitCode.Inv(cm, Primitives.Indirect0Bip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, RTKindConstructors.RandomValueFnIname(cm, K));
                EmitCode.Up(cm);
                return;
            }
            if (LiteralPatterns.FiniteExtent(cm, K) > 0)
            {
                EmitCode.Inv(cm, Primitives.Indirect0Bip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, RTKindConstructors.RandomValueFnIname(cm, K));
                EmitCode.Up(cm);
                return;
            }
        }
        if (Deferrals.DeferRandomMatch(cm, desc) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 260);
    }

    public static void ToTotalOfMatches(CompilerModule cm, Property? prn, ParseNode? desc)
    {
        if (Deferrals.DeferTotalOfMatches(cm, prn, desc) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 265);
    }

    public static void ToExtremalMatch(CompilerModule cm, ParseNode? desc, Property? prn, int sign)
    {
        if (Deferrals.DeferExtremalMatch(cm, desc, prn, sign) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 270);
    }

    public static void ToTestIfMatches(CompilerModule cm, ParseNode? @in, ParseNode? desc)
    {
        if (Deferrals.DeferIfMatches(cm, @in, desc) != 0) return;
        InternalErrorException.Raise("no way to compile this without deferral", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 275);
    }

    public static void VerifyDescriptive(CompilerModule cm, PcalcProp? prop, string? billing, ParseNode? constructor)
    {
        if (constructor is null) InternalErrorException.Raise("description with null constructor", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 288);
        var EW = Node.GetText(constructor);
        if (Wordings.Empty(EW) && constructor!.Down is not null)
            EW = Node.GetText(constructor.Down);
        if (!Binding.IsWellFormed(cm.Calculus, prop, null))
            InternalErrorException.Raise("malformed proposition in description verification", "inform7/imperative-module/Chapter 4/Compile Propositions.w", 296);
        var N = Binding.NumberFree(cm.Calculus, prop);
        var pm = cm.Problems;
        if (N == 1)
            TypecheckPropositions.TypeCheck(cm.Calculus, prop,
                TypecheckPropositions.TcProblemReporting(EW,
                    "involve a range of objects matching a description"));
        if (N > 1)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteText(pm, 2, billing);
            PM.QuoteWording(pm, 3, EW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", W, 309));
            PM.IssueProblemSegment(pm,
                "In %1, you are asking for %2, but this should range over a simpler " +
                "description than '%3', please - it should not include any determiners such " +
                "as 'at least three', 'all' or 'most'. (The range is always taken to be all " +
                "of the things matching the description.)");
            PM.IssueProblemEnd(pm);
            return;
        }
        if (N < 1)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteText(pm, 2, billing);
            PM.QuoteWording(pm, 3, EW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", W, 323));
            PM.IssueProblemSegment(pm,
                "In %1, you are asking for %2, but '%3' looks as if it ranges over only a " +
                "single specific object, not a whole collection of objects.");
            PM.IssueProblemEnd(pm);
        }
    }
}
