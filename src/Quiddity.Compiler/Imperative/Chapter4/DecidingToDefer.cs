// Ported from Inform 7, imperative module: Chapter 4/Deciding to Defer.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;
using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>pcalc_prop_deferral</c>.</summary>
public sealed class PcalcPropDeferral : Allocated
{
    public int Reason;
    public PcalcProp? PropositionToDefer;
    public ParseNode? DeferredFrom;
    public object? DefnRef;
    public Kind?[] CinderKinds = new Kind?[16];
    public InterName? PpdIname;
    public InterName? RtpIname;
}

public sealed partial class ImperativeModule
{
    public const int ConditionDefer = 1; // CONDITION_DEFER
    public const int NowAssertionDefer = 2; // NOW_ASSERTION_DEFER
    public const int ExtremalDefer = 3; // EXTREMAL_DEFER
    public const int LoopDomainDefer = 4; // LOOP_DOMAIN_DEFER
    public const int NumberOfDefer = 5; // NUMBER_OF_DEFER
    public const int TotalDefer = 6; // TOTAL_DEFER
    public const int TotalRealDefer = 7; // TOTAL_REAL_DEFER
    public const int RandomOfDefer = 8; // RANDOM_OF_DEFER
    public const int ListOfDefer = 9; // LIST_OF_DEFER
    public const int MultipurposeDefer = 100; // MULTIPURPOSE_DEFER
    public const int MaxCindersPerDeferral = 16; // MAX_CINDERS_PER_DEFERRAL
    public const int ConditionDusage = -1; // CONDITION_DUSAGE
    public const int LoopDomainDusage = -2; // LOOP_DOMAIN_DUSAGE
    public const int NumberOfDusage = -3; // NUMBER_OF_DUSAGE
    public const int RandomOfDusage = -4; // RANDOM_OF_DUSAGE
    public const int TotalDusage = -5; // TOTAL_DUSAGE
    public const int TotalRealDusage = -6; // TOTAL_REAL_DUSAGE
    public const int ExtremalDusage = -7; // EXTREMAL_DUSAGE
    public const int ListOfDusage = -8; // LIST_OF_DUSAGE

    public PcalcProp? CacheLoopProposition; // cache_loop_proposition
    public PcalcPropDeferral? CacheLoopPdef; // cache_loop_pdef
}

public static partial class Deferrals
{
    private const string W = "inform7/imperative-module/Chapter 4/Deciding to Defer.w";

    public static PcalcPropDeferral? New(CompilerModule cm, PcalcProp? prop, int reason)
    {
        var pdef = cm.Foundation.Memory.Create<PcalcPropDeferral>();
        pdef.PropositionToDefer = prop;
        pdef.Reason = reason;
        pdef.DeferredFrom = cm.Syntax.CurrentSentence;
        pdef.RtpIname = null;
        pdef.PpdIname = Enclosures.NewIname(cm, RuntimeModule.PropositionsHap, RuntimeModule.PropositionHl);
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "deferred proposition (reason %d) for ", reason);
        Propositions.Write(cm.Calculus, desc, prop);
        Sequence.Queue(cm, DeferredPropositions.CompilationAgent, pdef, desc);
        return pdef;
    }

    public static PcalcPropDeferral? DeferLoopDomain(CompilerModule cm, PcalcProp? prop)
    {
        var im = cm.Imperative;
        if (prop == im.CacheLoopProposition) return im.CacheLoopPdef;
        var pdef = New(cm, prop, ImperativeModule.LoopDomainDefer);
        im.CacheLoopProposition = prop;
        im.CacheLoopPdef = pdef;
        return pdef;
    }

    public static int DeferTestOfProposition(CompilerModule cm, ParseNode? substitution, PcalcProp? prop)
    {
        if (Propositions.ContainsQuantifier(prop))
        {
            CompileConditions.Begin(cm);
            var goUp = false;
            // If the proposition is a negation, take care of that now
            if (Propositions.IsAGroup(cm.Calculus, prop, Atoms.NegationOpenAtom))
            {
                prop = Propositions.RemoveTopmostGroup(cm.Calculus, prop);
                EmitCode.Inv(cm, Primitives.NotBip);
                EmitCode.Down(cm);
                goUp = true;
            }
            var NC = CountCallingsInCondition(cm, prop);
            if (NC > 0)
            {
                EmitCode.Inv(cm, Primitives.AndBip);
                EmitCode.Down(cm);
            }
            var pdef = New(cm, prop, ImperativeModule.ConditionDefer);
            // Compile the call to the test-proposition routine
            EmitCode.Call(cm, pdef!.PpdIname);
            EmitCode.Down(cm);
            Cinders.CompileCinderedValues(cm, prop, pdef);
            if (substitution is not null) CompileValues.ToCodeVal(cm, substitution);
            EmitCode.Up(cm);
            if (NC > 0)
            {
                PrepareToRetrieveCallingsInTestContext(cm, prop);
                RetrieveCallingsInTestContext(cm, prop, NC);
            }
            if (NC > 0) EmitCode.Up(cm);
            if (goUp) EmitCode.Up(cm);
            CompileConditions.End(cm);
            return 1;
        }
        return 0;
    }

    public static int CountCallingsInCondition(CompilerModule cm, PcalcProp? prop)
    {
        var callingCount = 0;
        for (var atom = prop; atom is not null; atom = atom.Next)
            if (CreationPredicates.IsCallingUpAtom(cm, atom) != 0)
                callingCount++;
        return callingCount;
    }

    public static void PrepareToRetrieveCallingsInTestContext(CompilerModule cm, PcalcProp? prop) =>
        PrepareToRetrieveCallings(cm, prop, 1);

    public static void PrepareToRetrieveCallingsInOtherContext(CompilerModule cm, PcalcProp? prop) =>
        PrepareToRetrieveCallings(cm, prop, 0);

    public static void PrepareToRetrieveCallings(CompilerModule cm, PcalcProp? prop, int asTest)
    {
        var stash = LocalParking.Callings(cm);
        if (CreationPredicates.ContainsCallings(cm, prop) != 0)
        {
            if (asTest != 0)
            {
                EmitCode.Inv(cm, Primitives.SequentialBip);
                EmitCode.Down(cm);
            }
            else
            {
                EmitCode.Inv(cm, Primitives.SequentialBip);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                EmitCode.Reference(cm);
                EmitCode.Down(cm);
                EmitCode.Inv(cm, Primitives.LookupBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, cm.Kinds.KValue, stash);
                EmitCode.ValNumber(cm, 26);
                EmitCode.Up(cm);
                EmitCode.Up(cm);
            }
        }
    }

    public static void RetrieveCallingsInTestContext(CompilerModule cm, PcalcProp? prop, int NC)
    {
        if (NC > 0) RetrieveCallingsInner(cm, prop, NC, 1);
    }

    public static void RetrieveCallingsInOtherContext(CompilerModule cm, PcalcProp? prop)
    {
        var NC = CountCallingsInCondition(cm, prop);
        if (NC > 0) RetrieveCallingsInner(cm, prop, NC, 0);
    }

    public static void RetrieveCallingsInner(CompilerModule cm, PcalcProp? prop, int NC, int asTest)
    {
        var KValue = cm.Kinds.KValue;
        if (asTest == 0)
        {
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
        }
        var stash = LocalParking.Callings(cm);
        int callingCount = 0, downs = 0;
        for (var atom = prop; atom is not null; atom = atom.Next)
            if (CreationPredicates.IsCallingUpAtom(cm, atom) != 0)
            {
                // Retrieve this calling
                var Wd = CreationPredicates.GetCallingName(cm, atom);
                var local = LocalVariables.EnsureCalling(cm, Wd, CreationPredicates.WhatKindOfCalling(cm, atom));
                callingCount++;
                if (callingCount < NC)
                {
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm);
                    downs++;
                }
                EmitCode.Inv(cm, Primitives.StoreBip);
                EmitCode.Down(cm);
                var localS = LocalVariables.Declare(cm, local);
                EmitCode.RefSymbol(cm, KValue, localS);
                EmitCode.Inv(cm, Primitives.LookupBip);
                EmitCode.Down(cm);
                EmitCode.ValIname(cm, KValue, stash);
                EmitCode.ValNumber(cm, (uint)(callingCount - 1));
                EmitCode.Up(cm);
                EmitCode.Up(cm);
                if (asTest != 0) CompileConditions.AddCalling(cm, local);
            }
        while (downs > 0) { EmitCode.Up(cm); downs--; }
        if (asTest != 0)
        {
            EmitCode.ValTrue(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.LookupBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, stash);
            EmitCode.ValNumber(cm, 26);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static InterName? FunctionToTestDescription(CompilerModule cm, ParseNode? spec)
    {
        var prop = Specifications.ToProposition(cm, spec);
        if (CreationPredicates.ContainsCallings(cm, prop) != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CantCallDeferredDescs", W, 309),
                "'called' can't be used when testing a description",
                "since it would make a name for something which existed only so temporarily " +
                "that it couldn't be used anywhere else.");
            return null;
        }
        var pdef = New(cm, prop, ImperativeModule.ConditionDefer);
        return pdef!.PpdIname;
    }

    public static int DeferNowProposition(CompilerModule cm, PcalcProp? prop)
    {
        if (Propositions.ContainsQuantifier(prop))
        {
            var pdef = New(cm, prop, ImperativeModule.NowAssertionDefer);
            EmitCode.Call(cm, pdef!.PpdIname);
            EmitCode.Down(cm);
            Cinders.CompileCinderedValues(cm, prop, pdef);
            EmitCode.Up(cm);
            return 1;
        }
        return 0;
    }

    public static void CallDeferredFn(CompilerModule cm, PcalcProp? prop, int reason, object? data, Kind? K)
    {
        var pdef = New(cm, prop, reason);
        pdef!.DefnRef = data;
        PrepareToRetrieveCallingsInOtherContext(cm, prop);
        var arity = Cinders.Count(cm, prop, pdef);
        if (K is not null) arity += 2;
        switch (arity)
        {
            case 0: EmitCode.Inv(cm, Primitives.Indirect0Bip); break;
            case 1: EmitCode.Inv(cm, Primitives.Indirect1Bip); break;
            case 2: EmitCode.Inv(cm, Primitives.Indirect2Bip); break;
            case 3: EmitCode.Inv(cm, Primitives.Indirect3Bip); break;
            case 4: EmitCode.Inv(cm, Primitives.Indirect4Bip); break;
            default: InternalErrorException.Raise("indirect function call with too many arguments", "inform7/imperative-module/Chapter 4/Deciding to Defer.w", 360); break;
        }
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, cm.Kinds.KValue, pdef.PpdIname);
        Cinders.CompileCinderedValues(cm, prop, pdef);
        if (K is not null)
        {
            Frames.EmitNewLocalValue(cm, K);
            RTKindIDs.EmitStrongIDAsVal(cm, QKinds.UnaryConstructionMaterial(K));
        }
        EmitCode.Up(cm);
        RetrieveCallingsInOtherContext(cm, prop);
    }

    public static void CompileMultipleUseProposition(CompilerModule cm, ValueHolster? VH, ParseNode? spec, Kind? K)
    {
        var pm = cm.Problems;
        var negate = false;
        var q = Descriptions.GetQuantifier(cm, spec);
        if (q == cm.Linguistics.NotExistsQuantifier) negate = true;
        else if (q is not null && q != cm.Linguistics.ForAllQuantifier)
        {
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            CoreProblems.QuoteSpec(cm, 2, spec);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("BelievedImpossible", W, 410));
            PM.IssueProblemSegment(pm,
                "In %1 you wrote the description '%2' in the context of a value, " +
                "but descriptions used that way are not allowed to talk about " +
                "quantities. For example, it's okay to write 'an even number' " +
                "as a description value, but not 'three numbers' or 'most numbers'.");
            PM.IssueProblemEnd(pm);
        }
        var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
        if (negate)
        {
            prop = Propositions.Concatenate(cm.Calculus, Atoms.New(Atoms.NegationOpenAtom), prop);
            prop = Propositions.Concatenate(cm.Calculus, prop, Atoms.New(Atoms.NegationCloseAtom));
        }
        prop = Propositions.Concatenate(cm.Calculus,
            KindPredicates.NewAtom(cm.Calculus, K, Terms.NewVariable(cm.Calculus, 0)), prop);
        if (TypecheckPropositions.TypeCheck(cm.Calculus, prop,
            TypecheckPropositions.TcNoProblemReporting()) == QKinds.NeverMatch) return;
        ParseNode? example = null;
        if (Binding.DetectLocals(cm.Calculus, prop, ref example) > 0)
        {
            cm.Foundation.Log("Offending proposition: $D\n", prop);
            PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(pm, 2, Node.GetText(example));
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_LocalInDescription", W, 433));
            PM.IssueProblemSegment(pm,
                "You wrote %1, but descriptions used as values are not allowed to " +
                "contain references to temporary values (defined by 'let', or by loops, " +
                "or existing only in certain rulebooks or actions, say) - unfortunately " +
                "'%2' is just such a temporary value. The problem is that it may well " +
                "not exist any more when the description needs to be used, in another " +
                "time and another place.");
            PM.IssueProblemEnd(pm);
        }
        else
        {
            var pdef = New(cm, prop, ImperativeModule.MultipurposeDefer);
            EmitCode.ValIname(cm, cm.Kinds.KValue, pdef!.PpdIname);
        }
    }

    public static int DeferNumberOfMatches(CompilerModule cm, ParseNode? spec)
    {
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.Indirect1Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.NumberOfDusage));
            EmitCode.Up(cm);
        }
        else
        {
            var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
            CompilePropositions.VerifyDescriptive(cm, prop,
                "a number of things matching a description", spec);
            CallDeferredFn(cm, prop, ImperativeModule.NumberOfDefer, null, null);
        }
        return 1;
    }

    public static int SpecIsVariableOfKindDescription(CompilerModule cm, ParseNode? spec)
    {
        if (Lvalues.IsLvalue(cm, spec) != 0 &&
            QKinds.GetConstruct(Specifications.ToKind(cm, spec)) == cm.Kinds.ConDescription)
            return 1;
        return 0;
    }

    public static int DeferListOfMatches(CompilerModule cm, ParseNode? spec, Kind? K)
    {
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTyDescHl));
            EmitCode.Down(cm);
            Frames.EmitNewLocalValue(cm, K);
            CompileValues.ToCodeVal(cm, spec);
            RTKindIDs.EmitStrongIDAsVal(cm, QKinds.UnaryConstructionMaterial(K));
            EmitCode.Up(cm);
        }
        else
        {
            var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
            CompilePropositions.VerifyDescriptive(cm, prop,
                "a list of things matching a description", spec);
            CallDeferredFn(cm, prop, ImperativeModule.ListOfDefer, null, K);
        }
        return 1;
    }

    public static int DeferRandomMatch(CompilerModule cm, ParseNode? spec)
    {
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.Indirect1Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.RandomOfDusage));
            EmitCode.Up(cm);
        }
        else
        {
            var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
            CompilePropositions.VerifyDescriptive(cm, prop,
                "a random thing matching a description", spec);
            var K = Propositions.DescribesKind(cm.Calculus, prop);
            if (K is not null && HasFiniteDomain(cm, K) == 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_RandomImpossible", W, 543),
                    "this asks to find a random choice from a range which is too large or " +
                    "impractical",
                    "so can't be done. For instance, 'a random person' is fine - it's clear " +
                    "exactly who all the people are, and the supply is limited - but not 'a " +
                    "random text'.");
                return 1;
            }
            CallDeferredFn(cm, prop, ImperativeModule.RandomOfDefer, null, null);
        }
        return 1;
    }

    public static int HasFiniteDomain(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) return 1;
        if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) return 1;
        if (LiteralPatterns.FiniteExtent(cm, K) > 0) return 1;
        if (Str.Len(K.Construct!.LoopDomainSchema) > 0) return 1;
        return 0;
    }

    public static int DeferTotalOfMatches(CompilerModule cm, Property? prn, ParseNode? spec)
    {
        if (prn is null) InternalErrorException.Raise("total of on non-property", "inform7/imperative-module/Chapter 4/Deciding to Defer.w", 570);
        var K = ValueProperties.Kind(cm, prn);
        int reason, usage;
        if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, K))
        {
            reason = ImperativeModule.TotalRealDefer;
            usage = ImperativeModule.TotalRealDusage;
        }
        else
        {
            reason = ImperativeModule.TotalDefer;
            usage = ImperativeModule.TotalDusage;
        }
        var KValue = cm.Kinds.KValue;
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyToBeTotalledHl));
            EmitCode.ValIname(cm, KValue, RTProperties.Iname(cm, prn));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.Indirect1Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)usage));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
            CompilePropositions.VerifyDescriptive(cm, prop,
                "a total property value for things matching a description", spec);
            CallDeferredFn(cm, prop, reason, prn, null);
        }
        return 1;
    }

    public static int DeferExtremalMatch(CompilerModule cm, ParseNode? spec, Property? prn, int sign)
    {
        if (prn is null) InternalErrorException.Raise("extremal of on non-property", "inform7/imperative-module/Chapter 4/Deciding to Defer.w", 612);
        var KValue = cm.Kinds.KValue;
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyToBeTotalledHl));
            EmitCode.ValIname(cm, KValue, RTProperties.Iname(cm, prn));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.SequentialBip);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefIname(cm, KValue, Hierarchy.Find(cm, KitHierarchy.PropertyLoopSignHl));
            EmitCode.ValNumber(cm, unchecked((uint)sign));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Primitives.Indirect1Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.ExtremalDusage));
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            var mdefFound = Measurements.Retrieve(cm, prn, sign);
            if (mdefFound is not null)
            {
                var prop = SentencePropositions.FromSpec(cm.Calculus, spec);
                CompilePropositions.VerifyDescriptive(cm, prop,
                    "an extreme case of something matching a description", spec);
                CallDeferredFn(cm, prop, ImperativeModule.ExtremalDefer, mdefFound, null);
            }
        }
        return 1;
    }

    public static int DeferIfMatches(CompilerModule cm, ParseNode? @in, ParseNode? spec)
    {
        if (SpecIsVariableOfKindDescription(cm, spec) != 0)
        {
            EmitCode.Inv(cm, Primitives.Indirect2Bip);
            EmitCode.Down(cm);
            CompileValues.ToCodeVal(cm, spec);
            EmitCode.ValNumber(cm, unchecked((uint)ImperativeModule.ConditionDusage));
            CompileValues.ToCodeVal(cm, @in);
            EmitCode.Up(cm);
        }
        else
        {
            CompilePropositions.ToTestAsCondition(cm,
                @in, SentencePropositions.FromSpec(cm.Calculus, spec));
        }
        return 1;
    }
}
