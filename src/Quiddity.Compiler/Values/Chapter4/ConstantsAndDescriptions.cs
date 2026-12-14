// Ported from Inform 7, values module: Chapter 4/Constants and Descriptions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using LP = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Values;

public sealed partial class ValuesModule
{
    public const int ConstantValBitmap = 293632; // CONSTANT_VAL_BITMAP

    public Kind? SAdjDomain; // s_adj_domain
    public ParseNode? PmDefiniteCommonNounIssuedAt; // PM_DefiniteCommonNoun_issued_at
    public ParseNode? PmSpecificCallingIssuedAt; // PM_SpecificCalling_issued_at
    public ParseNode? PmPastSubordinateIssuedAt; // PM_PastSubordinate_issued_at
}

public sealed partial class ValuesNonterminals
{
    private const string ConstantsAndDescriptionsW = "inform7/values-module/Chapter 4/Constants and Descriptions.w";

    private int SConstantValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = Rvalues.NewNothingObjectConstant(cm); break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3: x = r[1]; xp = rp[1]; break;
            case 4: x = r[1]; xp = rp[1]; break;
            case 5:
            case 6:
                {
                    // Compose verb ML
                    var vf = (VerbForm?)rp[1];
                    if (RTVerbs.VerbFormIsInstance(cm, vf) == 0)
                    {
                        LP.QuoteWording(cm.Problems, 1, w);
                        StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                            new Sigil("PM_NonInstanceVerbForm", ConstantsAndDescriptionsW, 30));
                        LP.IssueProblemSegment(cm.Problems,
                            "'%1' can't be used as a value of the kind 'verb'. In general, forms " +
                            "such as 'to be' plus a preposition, or auxiliary verbs, are not allowed " +
                            "in this context, because they aren't really different verbs in the way " +
                            "that, say, 'the verb carry' or 'the verb enclose' are.");
                        LP.IssueProblemEnd(cm.Problems);
                        return Preform.FailNonterminal;
                    }
                    var spec = Rvalues.FromVerbForm(cm, vf);
                    Node.SetText(spec, w);
                    xp = spec;
                    break;
                }
            case 7:
                {
                    // Compose response ML
                    var spec = (ParseNode?)rp[1];
                    Annotations.WriteObject(spec, CoreModule.KindOfValueAnnot, cm.Kinds.KResponse);
                    Annotations.WriteInt(spec, CoreModule.ResponseCodeAnnot, r[2]);
                    xp = spec;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SMiscellaneousProperNounR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, w);
        if (p is not null)
        {
            if (Rvalues.IsCONSTANTOfKind(cm, p, cm.If.KActionName) != 0 ||
                Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConRelation) != 0 ||
                Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConRule) != 0)
            {
                xp = p;
                return 1;
            }
        }
        p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.VariableMc, w);
        if (p is not null)
        {
            var nlv = Lvalues.GetNonlocalVariableIfAny(cm, p);
            if (NonlocalVariables.IsConstant(cm, nlv) != 0)
            {
                xp = p;
                return 1;
            }
        }
        if ((cm.Words.Vocabulary.DisjunctionOfFlags(w) & ValuesModule.ConstantValBitmap) != 0)
        {
            p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.ConstantValBitmap, w);
            if (p is not null)
            {
                xp = p;
                return 1;
            }
        }
        return 0;
    }

    private int SNamedConstantR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.VariableMc, w);
        if (p is not null)
        {
            var nlv = Lvalues.GetNonlocalVariableIfAny(cm, p);
            if (NonlocalVariables.IsConstant(cm, nlv) != 0)
            {
                xp = p;
                return 1;
            }
        }
        return 0;
    }

    private int SRulebookOutcomeNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, w);
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KRulebookOutcome) != 0)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private int SUseOptionNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, w);
        if (Rvalues.IsCONSTANTOfKind(cm, p, cm.Kinds.KUseOption) != 0)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private int SRuleNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.MiscellaneousMC, w);
        if (Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConRule) != 0)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private int STableColumnNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.TableColumnMc, w);
        if (p is not null)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private static int PropertyNameAsNounPhraseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int SPropertyNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.PropertyMc, w);
        if (p is not null)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(PropertyNameAsNounPhrase, w) != 0)
                Annotations.WriteInt(p, CoreModule.PropertyNameUsedAsNounAnnot, 1);
            else
                Annotations.WriteInt(p, CoreModule.PropertyNameUsedAsNounAnnot, 0);
            xp = p;
            return 1;
        }
        return 0;
    }

    private int SAdjectiveListAsDescC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = SPDesc.AddAdjlist(cm, Descriptions.FromProposition(cm, null, w), (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SAdjectiveListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = SPDesc.MakeAdjlist(cm, SPDesc.NegateAdjlist(cm, (ParseNode?)rp[2]), w); break;
            case 1: x = 0; xp = SPDesc.MakeAdjlist(cm, (ParseNode?)rp[2], w); break;
            case 2: x = 0; xp = SPDesc.MakeAdjlist(cm, (ParseNode?)rp[1], w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SAdjectiveListUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 0; xp = SPDesc.NegateAdjlist(cm, (ParseNode?)rp[1]); break;
            case 1: x = 0; xp = rp[1]; break;
            case 2: x = 0; xp = SPDesc.JoinAdjlist(cm, SPDesc.NegateAdjlist(cm, (ParseNode?)rp[1]), (ParseNode?)rp[2]); break;
            case 3: x = 0; xp = SPDesc.JoinAdjlist(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>
    /// <c>&lt;s-adjective&gt;</c>: the longest initial segment of the text which names an
    /// adjective, as a description; the return value is the last word matched.
    /// </summary>
    private int SAdjectiveR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.RetrieveLongestInitialSegment(cm.Lexicon, LexiconModule.AdjectiveMC, w);
        if (p is not null)
        {
            var a = Descriptions.FromProposition(cm, null, w);
            var adj = (Adjective?)Quiddity.Lexicon.Lexicon.GetData(cm.Lexicon.Meaning.Get(p)!);
            var ale = AdjectivalPredicates.NewUp(cm, adj, 1);
            Descriptions.AddToAdjectiveList(cm, ale, a);
            var sc = Node.GetScore(p);
            if (sc == 0) InternalErrorException.Raise("Length-scored maximal parse with length 0", "inform7/values-module/Chapter 4/Constants and Descriptions.w", 281);
            xp = a;
            return Wordings.FirstWn(w) + sc - 1;
        }
        return 0;
    }

    private int SQualifiableNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Specifications.FromKind(cm, (Kind?)rp[1]); cm.Values.SAdjDomain = (Kind?)rp[1]; break;
            case 1: xp = rp[1]; cm.Values.SAdjDomain = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SQualifiableCommonNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Specifications.FromKind(cm, (Kind?)rp[1]); cm.Values.SAdjDomain = (Kind?)rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SQualifiableProperNounC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = rp[1]; cm.Values.SAdjDomain = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SApplicableAdjectiveListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                xp = rp[1];
                if (cm.Values.SAdjDomain is not null &&
                    SPDesc.AdjlistAppliesToKind(cm, (ParseNode?)rp[1], cm.Values.SAdjDomain) == 0)
                    return 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static int SDescUncompositeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescUncompositeInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                if (ComposeCalling(Module!, ref xp, (ParseNode?)rp[1], (ParseNode?)rp[2]) == 0)
                    return Preform.FailNonterminal;
                break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Upstream's paragraph "Compose calling ML": nonzero on success.</summary>
    private static int ComposeCalling(CompilerModule cm, ref object? xp, ParseNode? p, ParseNode? c)
    {
        if (Node.Is(p, (uint)CoreModule.ConstantNt))
        {
            if (cm.Values.PmSpecificCallingIssuedAt != cm.Syntax.CurrentSentence)
            {
                cm.Values.PmSpecificCallingIssuedAt = cm.Syntax.CurrentSentence;
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_SpecificCalling", ConstantsAndDescriptionsW, 525),
                    "a 'called' name can only be given to something " +
                    "which is described vaguely",
                    "and can't be given to a definite object or value. " +
                    "So 'if a thing (called the gadget) is carried' is " +
                    "allowed, but 'if the X-Ray Zapper (called the gadget) " +
                    "is carried' isn't allowed - if it's the X-Ray Zapper, " +
                    "then call it that.");
            }
        }
        else if (Specifications.IsDescription(cm, p) != 0)
        {
            if (Frames.CurrentStackFrame(cm) is not null)
            {
                var C = Node.GetText(c);
                Descriptions.AttachCalling(cm, p, C);
                var K = Specifications.ToKind(cm, p);
                LocalVariables.EnsureCalling(cm, C, K);
            }
        }
        else
        {
            return 0;
        }
        xp = p;
        return 1;
    }

    /// <summary>Upstream's paragraph "Compose quantified ML": nonzero on success.</summary>
    private static int ComposeQuantified(CompilerModule cm, ref object? xp, ParseNode? p, ParseNode? annotation)
    {
        var quant = (Quantifier?)Annotations.ReadObject(annotation, CoreModule.QuantAnnot);
        if (quant is not null)
        {
            if (Specifications.IsDescription(cm, p) != 0)
            {
                Descriptions.Quantify(cm, p, quant,
                    Annotations.ReadInt(annotation, CoreModule.QuantificationParameterAnnot));
            }
            else if (!(quant == cm.Linguistics.ExistsQuantifier && Node.Is(p, (uint)CoreModule.ConstantNt)))
            {
                return 0;
            }
        }
        xp = p;
        return 1;
    }

    /// <summary>Upstream's paragraph "Issue PM_DefiniteCommonNoun problem".</summary>
    private static void ComposeDefiniteCommonNoun(CompilerModule cm, ref object? xp, object? noun, Wording w)
    {
        if (cm.Values.PmDefiniteCommonNounIssuedAt != cm.Syntax.CurrentSentence ||
            cm.Values.PmDefiniteCommonNounIssuedAt is null)
        {
            cm.Values.PmDefiniteCommonNounIssuedAt = cm.Syntax.CurrentSentence;
            LP.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            LP.QuoteWording(cm.Problems, 2, w);
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_DefiniteCommonNoun", ConstantsAndDescriptionsW, 571));
            LP.IssueProblemSegment(cm.Problems,
                "In %1, I'm not able to understand what specific thing is meant " +
                "by the phrase '%2'. You use the definite article 'the', which " +
                "suggests you have a particular thing in mind, but then you go " +
                "on to refer to a kind rather than something definite. Quite " +
                "likely a human reading this sentence would find it obvious what " +
                "you mean, but I don't. %P" +
                "This often arises when writing something like: 'Instead of " +
                "opening a door when the door is closed' - where clearly a human " +
                "would understand that 'the door' refers to the same one in 'a " +
                "door' earlier. I can make sense of this only if you help: for " +
                "example, 'Instead of opening a door (called the portal) when " +
                "the portal is closed' would work. So would 'Instead of opening " +
                "a closed door'; or 'Instead of opening a door which is closed'. " +
                "All of these alternatives help me by making clear that only one " +
                "door is being talked about.");
            LP.IssueProblemEnd(cm.Problems);
        }
        xp = noun;
    }

    private int SDescUncalledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                if (ComposeQuantified(cm, ref xp, (ParseNode?)rp[2], (ParseNode?)rp[1]) == 0)
                    return Preform.FailNonterminal;
                break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = SPDesc.AddAdjlistW(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 3: x = r[3]; xp = rp[3]; break;
            case 4: ComposeDefiniteCommonNoun(cm, ref xp, rp[4], w); break;
            case 5: x = r[2]; xp = rp[2]; break;
            case 6: x = r[2]; xp = rp[2]; break;
            case 7: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPDesc.AddAdjlist(cm, (ParseNode?)rp[2], (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SCommonDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPDesc.AddAdjlist(cm, (ParseNode?)rp[2], (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SProperDescUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPDesc.AddAdjlist(cm, (ParseNode?)rp[2], (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int IfMultiplicitousR(Wording w, ref int x, ref object? xp) =>
        SValueUncached.Multiplicitous ? 1 : 0;

    private static int SDescNounlessC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescNounlessUncompositeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                if (ComposeCalling(Module!, ref xp, (ParseNode?)rp[1], (ParseNode?)rp[2]) == 0)
                    return Preform.FailNonterminal;
                break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescNounlessUncalledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                if (ComposeQuantified(cm, ref xp, (ParseNode?)rp[2], (ParseNode?)rp[1]) == 0)
                    return Preform.FailNonterminal;
                break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: xp = SPDesc.AddAdjlistW(cm, (ParseNode?)rp[1], (ParseNode?)rp[2]); break;
            case 3: x = r[3]; xp = rp[3]; break;
            case 4: ComposeDefiniteCommonNoun(cm, ref xp, rp[4], w); break;
            case 5: x = r[2]; xp = rp[2]; break;
            case 6: x = r[2]; xp = rp[2]; break;
            case 7: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SDescNounlessUnspecifiedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: xp = SPDesc.AddAdjlist(cm, (ParseNode?)rp[2], (ParseNode?)rp[1]); break;
            case 2: xp = SPDesc.AddAdjlist(cm, Descriptions.FromProposition(cm, null, w), (ParseNode?)rp[1]); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SCallingNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
            case 1:
                xp = Node.NewWithWords(cm.Syntax, NodeType.UnknownNt, SCallingName.RangeResult[1]);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>
    /// <c>&lt;s-specifier&gt;</c>: a determiner, perhaps followed by an article, at the
    /// start of the text; the return value is the last word of it.
    /// </summary>
    private int SSpecifierR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var whichN = -1;
        Quantifier? quantifierUsed = null;
        var x1 = Quantifiers.ParseAgainstText(cm.Linguistics, w, ref whichN, ref quantifierUsed);
        if (x1 >= 0)
        {
            if (x1 < Wordings.LastWn(w) && cm.Words.Nti.TestWord(x1, cm.Linguistics.Nonterminals.Article)) x1++;
            var qp = Specifications.NewUNKNOWN(cm, Wordings.UpTo(w, x1 - 1));
            Annotations.WriteObject(qp, CoreModule.QuantAnnot, quantifierUsed);
            Annotations.WriteInt(qp, CoreModule.QuantificationParameterAnnot, whichN);
            xp = qp;
            return x1 - 1;
        }
        return 0;
    }

    private int SSpecifyingNounR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var dw = Wordings.FirstWord(w);
        Quantifier? quantifierUsed = null;
        Kind? someKind = null;
        PluginCalls.ParseCompositeNQs(cm, ref w, ref dw, ref quantifierUsed, ref someKind);
        if (someKind is not null)
        {
            var p = Descriptions.FromKind(cm, someKind, 1);
            if (quantifierUsed is not null) Descriptions.Quantify(cm, p, quantifierUsed, -1);
            xp = p;
            return Wordings.FirstWn(w) - 1;
        }
        return 0;
    }
}

public static partial class SPDesc
{
    public static ParseNode? JoinAdjlist(CompilerModule cm, ParseNode? A, ParseNode? B)
    {
        for (var au = Propositions.FirstUnaryPredicate(cm.Calculus, Descriptions.ToProposition(cm, B), out var auProp);
            au is not null; au = Propositions.NextUnaryPredicate(cm.Calculus, ref auProp))
            Descriptions.AddToAdjectiveList(cm, UnaryPredicates.Copy(au), A);
        return A;
    }

    public static ParseNode? JoinAdjlistW(CompilerModule cm, ParseNode? A, ParseNode? B)
    {
        for (var au = Propositions.FirstUnaryPredicate(cm.Calculus, Descriptions.ToProposition(cm, B), out var auProp);
            au is not null; au = Propositions.NextUnaryPredicate(cm.Calculus, ref auProp))
            Descriptions.AddToAdjectiveListW(cm, UnaryPredicates.Copy(au), A);
        return A;
    }

    public static ParseNode? MakeAdjlist(CompilerModule cm, ParseNode? A, Wording W)
    {
        Node.SetText(A, W);
        return A;
    }

    public static ParseNode? NegateAdjlist(CompilerModule cm, ParseNode? A)
    {
        for (var au = Propositions.FirstUnaryPredicate(cm.Calculus, Descriptions.ToProposition(cm, A), out var auProp);
            au is not null; au = Propositions.NextUnaryPredicate(cm.Calculus, ref auProp))
            AdjectivalPredicates.FlipParity(cm, au);
        return A;
    }

    public static ParseNode? AddAdjlist(CompilerModule cm, ParseNode? spec, ParseNode? adjlist)
    {
        if (adjlist is not null)
        {
            var I = Rvalues.ToObjectInstance(cm, spec);
            if (I is not null) spec = Descriptions.FromInstance(cm, I, Node.GetText(spec));
            JoinAdjlist(cm, spec, adjlist);
        }
        return spec;
    }

    public static ParseNode? AddAdjlistW(CompilerModule cm, ParseNode? spec, ParseNode? adjlist)
    {
        if (adjlist is not null)
        {
            var I = Rvalues.ToObjectInstance(cm, spec);
            if (I is not null) spec = Descriptions.FromInstance(cm, I, Node.GetText(spec));
            JoinAdjlistW(cm, spec, adjlist);
        }
        return spec;
    }

    public static int AdjlistAppliesToKind(CompilerModule cm, ParseNode? A, Kind? K)
    {
        for (var au = Propositions.FirstUnaryPredicate(cm.Calculus, Descriptions.ToProposition(cm, A), out var auProp);
            au is not null; au = Propositions.NextUnaryPredicate(cm.Calculus, ref auProp))
        {
            var aph = AdjectivalPredicates.ToAdjective(cm, au);
            if (AdjectiveAmbiguity.CanBeAppliedTo(cm, aph, K) == 0) return 0;
        }
        return 1;
    }
}
