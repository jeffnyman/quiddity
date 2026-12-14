// Ported from Inform 7, core module: Chapter 1/Core Preform.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

public static partial class CorePreform
{
    private const string Section = "Chapter 1/Core Preform.w";

    public static int Load(CompilerModule cm, InformLanguage? L)
    {
        if (L is null) InternalErrorException.Raise("can't load preform from null language", "inform7/core-module/Chapter 1/Core Preform.w", 10);
        var F = Filenames.In(Quiddity.Supervisor.Languages.PathToBundle(L!), Str.Literal("Syntax.preform"));
        var nonterminalsDeclared = cm.Words.LoadPreform.Load(F, L);
        cm.Foundation.Log("%d Preform nonterminals read from %f\n", nonterminalsDeclared, F);
        return nonterminalsDeclared;
    }

    public static void PreformError(CompilerModule cm, WordAssemblage baseText, Nonterminal? nt, Production? pr, string? message)
    {
        var f = cm.Foundation;
        var m = cm.Problems;
        if (pr is not null)
        {
            f.Log("The production at fault is:\n");
            cm.Words.Instrumentation.LogProduction(pr, false);
            f.Log("\n");
        }
        Pb.QuoteNonterminal(m, 1, nt);
        Pb.QuoteText(m, 2, message);
        StandardProblems.HandmadeProblem(m, Task.SyntaxTree(cm), CoreSigil.P("Untestable", Section, 33));
        if (WordAssemblages.Nonempty(baseText))
        {
            Pb.QuoteWa(m, 5, baseText);
            Pb.IssueProblemSegment(m, "I'm having difficulties conjugating the verb '%5'. ");
        }

        var TEMP = Str.New();
        if (pr is not null)
        {
            Pb.QuoteNumber(m, 3, pr.MatchNumber);
            for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt)
            {
                cm.Words.Instrumentation.WritePtoken(TEMP, pt);
                if (pt.NextPt is not null) f.WriteTo(TEMP, " ");
            }
            Pb.QuoteStream(m, 4, TEMP);
            Pb.IssueProblemSegment(m,
                "There's a problem in Inform's linguistic grammar, which is probably " +
                "set by a translation extension. The problem occurs in line %3 of " +
                "%1 ('%4'): %2.");
        }
        else
        {
            Pb.IssueProblemSegment(m,
                "There's a problem in Inform's linguistic grammar, which is probably " +
                "set by a translation extension. The problem occurs in the definition of " +
                "%1: %2.");
        }
        Pb.IssueProblemEnd(m);
    }

    public static void InflectionsProblem(CompilerModule cm, Nonterminal? nt, InformLanguage? nl, TextStream? err)
    {
        var m = cm.Problems;
        if (nl is not null) Pb.QuoteWording(m, 1, nl.InstanceName);
        Pb.QuoteStream(m, 2, err);
        Pb.QuoteNonterminal(m, 3, nt);
        StandardProblems.HandmadeProblem(m, Task.SyntaxTree(cm), CoreSigil.P("Untestable", Section, 73));
        Pb.IssueProblemSegment(m,
            "An error occurred with the Preform syntax used to specify the grammar " +
            "of source text. If this occurs with English, that's a bug in the compiler, " +
            "and should be reported. But if it occurs with languages other than English, " +
            "there's an issue with the language definition, which should be reported " +
            "to its maintainer. At any rate, this compilation can't go further. ");
        if (nt is not null)
            Pb.IssueProblemSegment(m, "%PThe nonterminal causing problems is %3. ");
        if (nl is not null)
            Pb.IssueProblemSegment(m, "%PThe natural language affected is '%1'. ");
        Pb.IssueProblemSegment(m, "%PThe problem as reported by Preform is: %2.");
        Pb.IssueProblemEnd(m);
    }

    public static void SetCoreInternalNTIs(CompilerModule cm)
    {
        Nti.GiveNtReservedIncidenceBit(cm.Values.Nonterminals.SAdjective, Nti.AdjectiveResNtBit);
        Nti.GiveNtReservedIncidenceBit(cm.Knowledge.Nonterminals.SObjectInstance, Nti.ProperNounResNtBit);
    }

    public static void SetCoreInternalRequirements(CompilerModule cm)
    {
        cm.Words.Nti.EveryWordInMatchMustHaveMyNtiBit(cm.Values.Nonterminals.SAdjective);
        MarkNtAsRequiringItselfArticled(cm, cm.Knowledge.Nonterminals.SObjectInstance);
        var k = cm.Kinds.Nonterminals;
        MarkNtAsRequiringItselfArticled(cm, k.KKindVariable);
        MarkNtAsRequiringItselfArticled(cm, k.KFormalVariable);
        MarkNtAsRequiringItselfArticled(cm, k.KBaseKind);
        MarkNtAsRequiringItselfArticled(cm, k.KKindConstruction);
        MarkNtAsRequiringItselfArticled(cm, k.KKind);
        MarkNtAsRequiringItselfArticled(cm, k.KKindOfKind);
    }

    public static void MarkNtAsRequiringItselfArticled(CompilerModule cm, Nonterminal? nt) =>
        cm.Words.Nti.EveryWordInMatchMustHaveMyNtiBitOrThisOne(nt!,
            cm.Words.Nti.NtIncidenceBit(cm.Linguistics.Nonterminals.Article));
}
