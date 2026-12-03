// Ported from Inform 7, knowledge module: Chapter 3/Same Property Relation.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public BpFamily? SamePropertyBpFamily; // same_property_bp_family
}

public sealed partial class KnowledgeNonterminals
{
    private int SamePropertyAsConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class SameAsRelations
{
    public static void Start(CompilerModule cm)
    {
        var f = BinaryPredicateFamilies.New(cm.Calculus);
        cm.Knowledge.SamePropertyBpFamily = f;
        f.Methods.Add(BinaryPredicateFamilies.StockBpfMtid, (BpfStock)((self, n) => Stock(cm, self, n)));
        f.Methods.Add(BinaryPredicateFamilies.TypecheckBpfMtid,
            (BpfTypecheck)((self, bp, terms, kot, kr, tck) => Typecheck(cm, self, bp, terms, kot, kr, tck)));
    }

    public static void Stock(CompilerModule cm, BpFamily? self, int n)
    {
        if (n == 2)
        {
            foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            {
                if (Properties.IsValueProperty(cm, prn) != 0 && Wordings.Nonempty(prn.Name))
                {
                    VocabularyEntry? relName;
                    var i6Pname = RTProperties.Iname(cm, prn);
                    // Work out the name for the same-property-value-as relation
                    {
                        var i7Name = Str.New();
                        cm.Foundation.WriteTo(i7Name, "same-%<W-as", prn.Name);
                        for (var i = 0; i < Str.Len(i7Name); i++)
                            if (Str.GetAt(i7Name, i) == ' ') Str.PutAt(i7Name, i, '-');
                        var I7W = cm.Words.Feeds.FeedTextExpandingStrings(i7Name);
                        relName = cm.Words.Lexer.Word(Wordings.FirstWn(I7W));
                    }
                    var relname = Str.New();
                    cm.Foundation.WriteTo(relname, "%V", relName);
                    var bp = BinaryPredicates.MakePair(cm.Calculus, cm.Knowledge.SamePropertyBpFamily!,
                        BPTerms.New(null), BPTerms.New(null),
                        relname, null,
                        Schemas.New(cm.Calculus, "*1.%n = *2.%n", i6Pname, i6Pname),
                        Schemas.New(cm.Calculus, "*1.%n == *2.%n", i6Pname, i6Pname),
                        WordAssemblages.Lit1(relName));
                    bp.FamilySpecific = prn;
                    RegisterSamePropertyAs(cm, bp, Properties.GetName(cm, prn));
                }
            }
        }
    }

    public static Property? BpGetSameAsProperty(CompilerModule cm, BinaryPredicate? bp)
    {
        if (bp!.RelationFamily != cm.Knowledge.SamePropertyBpFamily) return null;
        if (!bp.RightWayRound) return null;
        return (Property?)bp.FamilySpecific;
    }

    public static void RegisterSamePropertyAs(CompilerModule cm, BinaryPredicate? root, Wording W)
    {
        if (Wordings.Empty(W)) return;
        var vm = VerbMeanings.Regular(cm.Linguistics, root);
        var prep = Prepositions.Make(cm.Linguistics,
            PreformUtilities.Merge(cm.Knowledge.Nonterminals.SamePropertyAsConstruction, 0,
                cm.Words.WordAssemblages.FromWording(W)), false, cm.Syntax.CurrentSentence);
        Verbs.AddForm(cm.Linguistics, cm.Linguistics.CopularVerb, prep, null, vm, Verbs.SvoFsBit);
    }

    public static int Typecheck(CompilerModule cm, BpFamily? self, BinaryPredicate? bp, PcalcTerm[] terms, Kind?[] kindsOfTerms, Kind?[] kindsRequired, TcProblemKit? tck) =>
        TypecheckPropositions.DeclineToMatch;
}
