// Ported from Inform 7, linguistics module: Chapter 4/Verb Phrases.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>Verb phrases: finding the primary verb of a sentence (upstream's <c>VerbPhrases::</c>).</summary>
public static class VerbPhrases
{
    public const int SeekVpTrace = 1;
    public const int ViabilityVpTrace = 2;
    public const int ResultsVpTrace = 3;
    public const int SurgeryVpTrace = 4;

    /// <summary>Upstream's <c>VIABILITY_MAP_SIZE</c>.</summary>
    public const int ViabilityMapSize = 100;

    /// <summary>Upstream's <c>MAX_NPS_IN_VP</c>.</summary>
    public const int MaxNpsInVp = 3;

    /// <summary>Upstream's <c>&lt;sentence&gt;</c> and <c>&lt;sentence-without-occurrences&gt;</c>.</summary>
    internal static int SentenceR(LinguisticsModule m, Wording w, ref int x, ref object? xp, bool detectOccurrences)
    {
        var rv = Seek(m, w, ref x, ref xp, 0, detectOccurrences);
        CorrectiveSurgery(m, (ParseNode?)xp);
        // Tell the debugging log what the outcome of the sentence was
        if (Tracing(m, ResultsVpTrace))
        {
            var f = m.Foundation;
            if (rv != 0)
            {
                f.Log("Sentence subtree:\n");
                Streams.Indent(f.DebugLog);
                for (var n = (ParseNode?)xp; n is not null; n = n.Next) f.Log("$T", n);
                Streams.Outdent(f.DebugLog);
            }
            else f.Log("No verb found\n");
        }
        return rv;
    }

    public static bool Tracing(LinguisticsModule m, int a) => m.TracingCallback is not null && m.TracingCallback(a);

    public static int Seek(LinguisticsModule m, Wording w, ref int x, ref object? xp, int existentialOpEdge,
        bool detectOccurrences)
    {
        var f = m.Foundation;
        if (Tracing(m, SeekVpTrace))
        {
            if (existentialOpEdge > 0)
            {
                f.Log("Seek verb in: %W | %W\n", Wordings.UpTo(w, existentialOpEdge), Wordings.From(w, existentialOpEdge + 1));
                Streams.Indent(f.DebugLog);
            }
            else
            {
                f.Log("Seek verb in: %W\n", w);
                Streams.Indent(f.DebugLog);
            }
        }
        var rv = SeekInner(m, w, ref x, ref xp, existentialOpEdge, detectOccurrences);
        if (Tracing(m, SeekVpTrace))
        {
            Streams.Outdent(f.DebugLog);
            if (rv != 0) f.Log("Seek succeeded: $T\n", xp);
            else f.Log("Seek failed\n");
        }
        return rv;
    }

    private static int SeekInner(LinguisticsModule m, Wording w, ref int x, ref object? xp, int existentialOpEdge,
        bool detectOccurrences)
    {
        var f = m.Foundation;
        var words = m.Words;
        var lexer = words.Lexer;
        var vocabulary = words.Vocabulary;
        var preform = words.Preform;
        var nts = m.Nonterminals;
        var viable = new int[ViabilityMapSize];

        // Calculate the viability map
        for (var i = 0; i <= Wordings.Length(w) && i < ViabilityMapSize; i++) viable[i] = 0;
        var bl = 0;
        if (w.First >= 0)
            for (var pos = w.First; pos <= w.Last; pos++)
            {
                if (pos == existentialOpEdge) break;
                if (lexer.Word(pos) == vocabulary.OpenBracketV || lexer.Word(pos) == vocabulary.OpenBraceV) bl++;
                if (lexer.Word(pos) == vocabulary.CloseBracketV || lexer.Word(pos) == vocabulary.CloseBraceV) bl--;
                var i = pos - Wordings.FirstWn(w);
                if (i >= ViabilityMapSize) break;
                if (!words.Nti.TestVocabulary(lexer.Word(pos)!, nts.NonimperativeVerb))
                {
                    viable[i] = 0;
                }
                else
                {
                    if (bl == 0) viable[i] = 1;
                    else viable[i] = 2;
                    var posTo = -preform.ParseNtAgainstWordRange(nts.NegatedNoncopularVerbPresent, Wordings.From(w, pos));
                    if (posTo > pos)
                    {
                        while (posTo >= pos)
                        {
                            if (i < ViabilityMapSize) viable[i] = 3;
                            pos++;
                            i++;
                        }
                        pos--;
                    }
                    // Upstream reads past the end of the map here when a negated verb takes
                    // the position beyond it; such a position is not viable.
                    if (i < ViabilityMapSize && (viable[i] == 1 || viable[i] == 2) && existentialOpEdge > 0)
                    {
                        var s = Wordings.UpTo(w, pos - 1);
                        if (preform.ParseNtAgainstWordRange(nts.PreVerbRcMarker, s) == 0) viable[i] = 0;
                    }
                }
            }

        if (Tracing(m, ViabilityVpTrace))
        {
            // Log the viability map
            f.Log("viability map of '%W':\n", w);
            if (w.First >= 0)
                for (var pos = w.First; pos <= w.Last; pos++)
                {
                    var i = pos - Wordings.FirstWn(w);
                    if (i >= ViabilityMapSize) break;
                    if (viable[i] != 0) f.Log("%W[%d] ", Wordings.OneWord(pos), viable[i]);
                    else f.Log("-- ");
                }
            f.Log("\n");
        }

        // Seek verbs at viability levels 1 and then 2
        for (var viabilityLevel = 1; viabilityLevel <= 2; viabilityLevel++)
            for (var pass = 1; pass <= 2; pass++)
                for (var tier = m.FirstSearchTier; tier is not null; tier = tier.NextTier)
                    if (tier.Priority != 0)
                        if (w.First >= 0)
                            for (var pos = w.First; pos <= w.Last; pos++)
                            {
                                var j = pos - Wordings.FirstWn(w);
                                if (j >= ViabilityMapSize || viable[j] == viabilityLevel)
                                {
                                    var rv = SeekAtPosition(m, w, ref x, ref xp, existentialOpEdge, detectOccurrences,
                                        pass, tier, ref pos);
                                    if (rv != 0) return rv;
                                }
                            }
        return 0;
    }

    /// <summary>
    /// Tries each usage in the tier at the position: upstream's "Seek verbs at this tier and
    /// position", which can move the position on.
    /// </summary>
    private static int SeekAtPosition(LinguisticsModule m, Wording w, ref int x, ref object? xp, int existentialOpEdge,
        bool detectOccurrences, int pass, VerbUsageTier tier, ref int pos)
    {
        var f = m.Foundation;
        var words = m.Words;
        var preform = words.Preform;
        var nts = m.Nonterminals;
        var tw = Wordings.From(w, pos);
        for (var vu = tier.TierContents; vu is not null; vu = vu.NextWithinTier)
        {
            // Consider whether this usage is being made at this position
            var vi = VerbUsages.GetVerb(m, vu)!;
            var i = -1;
            Wording isw = Wordings.EmptyWording, iow = Wordings.EmptyWording;
            int certainty = Certainty.UnknownCe, preCertainty = Certainty.UnknownCe, postCertainty = Certainty.UnknownCe;
            for (var vf = vi.FirstForm; vf is not null; vf = vf.NextForm)
            {
                var vm = vf.ListOfSenses!.Vm;
                if (VerbMeanings.IsMeaningless(vm)) continue;
                if (i < 0)
                {
                    i = VerbUsages.ParseAgainstVerb(m, tw, vu);
                    if (!(i > Wordings.FirstWn(tw) && i <= Wordings.LastWn(tw))) break;
                    // Check whether the form structure allows the verb here
                    if ((vf.FormStructures & (Verbs.VoFsBit + Verbs.VooFsBit)) == 0)
                    {
                        if (pos == Wordings.FirstWn(w)) break;
                    }
                    if ((vf.FormStructures & (Verbs.SvoFsBit + Verbs.SvooFsBit)) == 0)
                    {
                        if (pos > Wordings.FirstWn(w)) break;
                    }
                    // Find the subject and object, and any certainty adverbs
                    isw = Wordings.UpTo(w, pos - 1);
                    iow = Wordings.From(w, i);
                    if (preform.ParseNtAgainstWordRange(nts.PreVerbCertainty, isw) != 0)
                    {
                        preCertainty = words.Nonterminals.MostRecentResult;
                        isw = nts.PreVerbCertainty.GetRW(1);
                    }
                    if (preform.ParseNtAgainstWordRange(nts.PostVerbCertainty, iow) != 0)
                    {
                        postCertainty = words.Nonterminals.MostRecentResult;
                        iow = nts.PostVerbCertainty.GetRW(1);
                    }
                    certainty = preCertainty;
                    if (certainty == Certainty.UnknownCe) certainty = postCertainty;
                    if (Tracing(m, SeekVpTrace))
                        f.Log("Found usage, pass %d tier %d: (%W) $w (%W)\n", pass, tier.Priority, isw, vi, iow);
                }

                // Try this verb form
                Wording sw = isw, ow = iow, o2w = Wordings.EmptyWording;
                var vw = Wordings.UpTo(tw, Wordings.FirstWn(ow) - 1);
                if (existentialOpEdge > 0)
                    if (preform.ParseNtAgainstWordRange(nts.PreVerbRcMarker, sw) != 0)
                        sw = nts.PreVerbRcMarker.GetRW(1);
                Preposition? prep1 = vf.Preposition, req1 = prep1;
                Preposition? prep2 = vf.SecondClausePreposition, req2 = prep2;
                var lastPrepositionPosition = Wordings.LastWn(ow);
                var existential = false;

                // Consider "There is" as an existential special case
                if (existentialOpEdge == 0 && vi == m.CopularVerb && req2 is null &&
                    preform.ParseNtAgainstWordRange(nts.NpExistential, sw) != 0)
                {
                    if (preform.ParseNtAgainstWordRange(nts.PhraseWithCalling, ow) != 0)
                        lastPrepositionPosition = Wordings.LastWn(nts.PhraseWithCalling.GetRW(1));
                    Streams.Indent(f.DebugLog);
                    var rv = Seek(m, ow, ref x, ref xp, lastPrepositionPosition, detectOccurrences);
                    Streams.Outdent(f.DebugLog);
                    if (rv != 0)
                    {
                        Annotations.WriteInt((ParseNode?)xp, m.Annot.SentenceIsExistentialAnnot, 1);
                        return rv;
                    }
                    existential = true;
                    req1 = null;
                    req2 = prep1;
                }

                // Check that the required prepositions are present
                if (req1 is not null)
                {
                    var usageSucceeds = false;
                    if (!(!req1.AllowUnexpectedUpperCase && words.Word.UnexpectedlyUpperCase(Wordings.FirstWn(ow))))
                        if (words.WordAssemblages.IsAt(req1.PrepText, Wordings.FirstWn(ow), Wordings.LastWn(tw)))
                        {
                            ow = Wordings.From(ow, Wordings.FirstWn(ow) + WordAssemblages.Length(req1.PrepText));
                            vw = Wordings.UpTo(tw, Wordings.FirstWn(ow) - 1);
                            usageSucceeds = true;
                        }
                    if (!usageSucceeds) continue;
                }
                if (req2 is not null)
                {
                    var usageSucceeds = false;
                    var found = -1;
                    for (var k = Wordings.FirstWn(ow) + 1; k < lastPrepositionPosition; k++)
                    {
                        var tow = Wordings.From(ow, k);
                        if (words.WordAssemblages.IsAt(req2.PrepText, Wordings.FirstWn(tow), Wordings.LastWn(tow)))
                        {
                            found = k;
                            break;
                        }
                    }
                    if (found >= 0)
                    {
                        if (existential) sw = Wordings.UpTo(ow, found - 1);
                        else o2w = Wordings.UpTo(ow, found - 1);
                        ow = Wordings.From(ow, found + WordAssemblages.Length(req2.PrepText));
                        usageSucceeds = true;
                    }
                    if (!usageSucceeds) continue;
                }

                // Upstream moves the position on, past this usage, and goes on to the next form.
                if (pass == 1 && preform.ParseNtAgainstWordRange(nts.PreVerbRcMarker, sw) != 0)
                {
                    pos = Wordings.FirstWn(ow) - 1;
                    continue;
                }

                // Check whether the verb phrase is acceptable
                var vpPn = Node.New(m.Syntax, Diagrams.VerbNt);
                if (certainty != Certainty.UnknownCe)
                    Annotations.WriteInt(vpPn, m.Annot.VerbalCertaintyAnnot, certainty);
                m.Annot.Verb.Set(vpPn, vu);
                m.Annot.Preposition.Set(vpPn, prep1);
                m.Annot.SecondPreposition.Set(vpPn, prep2);
                Node.SetText(vpPn, vw);
                if (existential) Annotations.WriteInt(vpPn, m.Annot.SentenceIsExistentialAnnot, 1);
                if (preCertainty != Certainty.UnknownCe && postCertainty != Certainty.UnknownCe)
                    Annotations.WriteInt(vpPn, m.Annot.LinguisticErrorHereAnnot, Diagrams.TwoLikelihoodsLinError);
                if (detectOccurrences)
                {
                    var tp = Occurrence.Parse(m, ow);
                    if (tp is not null)
                    {
                        ow = Occurrence.UnusedWording(tp);
                        m.Annot.Occurrence.Set(vpPn, tp);
                    }
                }
                var nps = new Wording[MaxNpsInVp];
                nps[0] = sw;
                nps[1] = ow;
                nps[2] = o2w;
                var accepted = Accept(m, vf, vpPn, nps);
                if (accepted is not null)
                {
                    xp = accepted;
                    if (Tracing(m, SeekVpTrace))
                        f.Log("Accepted as $w + $p + $p\n", vi, prep1, prep2);
                    return 1;
                }
                if (Tracing(m, SeekVpTrace))
                    f.Log("Rejected as $w + $p + $p\n", vi, prep1, prep2);
            }
        }
        return 0;
    }

    /// <summary>Upstream's <c>VerbPhrases::accept</c>: the verb node, with its noun phrases after it, or null.</summary>
    public static ParseNode? Accept(LinguisticsModule m, VerbForm? vf, ParseNode vpPn, Wording[] nps)
    {
        VerbMeaning? vm = null;
        for (var vs = vf?.ListOfSenses; vs is not null; vs = vs.NextSense)
        {
            vm = vs.Vm;
            var sm = VerbMeanings.GetSpecialMeaning(vm);
            if (sm is not null)
            {
                var snps = new Wording[MaxNpsInVp];
                if (VerbMeanings.GetReversalStatusOfSmf(vm))
                {
                    snps[0] = nps[1];
                    snps[1] = nps[0];
                    snps[2] = nps[2];
                }
                else
                {
                    snps[0] = nps[0];
                    snps[1] = nps[1];
                    snps[2] = nps[2];
                }
                if (SpecialMeanings.Call(sm, SpecialMeanings.AcceptSmft, vpPn, snps) != 0)
                {
                    m.Annot.SpecialMeaning.Set(vpPn, sm);
                    return vpPn;
                }
            }
        }
        if (VerbMeanings.GetRegularMeaning(m, vm) is not null &&
            Wordings.Nonempty(nps[0]) &&
            Wordings.Nonempty(nps[1]) &&
            Wordings.Empty(nps[2]) &&
            DefaultVerb(m, SpecialMeanings.AcceptSmft, vpPn, vm, nps) != 0) return vpPn;
        return null;
    }

    public static int DefaultVerb(LinguisticsModule m, int task, ParseNode v, VerbMeaning? vm, Wording[]? nps)
    {
        var sw = nps is not null ? nps[0] : Wordings.EmptyWording;
        var ow = nps is not null ? nps[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                {
                    var preform = m.Words.Preform;
                    var vu = m.Annot.Verb.Get(v);
                    var vsave = m.PermittedVerb;
                    m.PermittedVerb = VerbUsages.GetVerb(m, vu);
                    if (preform.ParseNtAgainstWordRange(m.Nonterminals.NpAsObject, ow) == 0)
                        InternalErrorException.Raise("np_as_object_NTM failed", "services/linguistics-module/Chapter 4/Verb Phrases.w", 513);
                    var oPn = (ParseNode?)m.Words.Nonterminals.MostRecentResultP;
                    if (preform.ParseNtAgainstWordRange(m.Nonterminals.NpAsSubject, sw) == 0)
                        InternalErrorException.Raise("np_as_subject_NTM failed", "services/linguistics-module/Chapter 4/Verb Phrases.w", 516);
                    var sPn = (ParseNode?)m.Words.Nonterminals.MostRecentResultP;
                    v.Next = sPn;
                    v.Next!.Next = oPn;
                    // Insert a relationship subtree if the verb creates one without a special meaning
                    var meaning = VerbMeanings.GetRegularMeaning(m, vm);
                    if (meaning != m.VerbMeaningEquality)
                        v.Next.Next = Diagrams.NewRelationship(m, Node.GetText(v), VerbMeanings.ReverseVMT(m, meaning), oPn);
                    m.PermittedVerb = vsave;
                    return 1;
                }
        }
        return 0;
    }

    public static void CorrectiveSurgery(LinguisticsModule m, ParseNode? p)
    {
        var permitOf = m.Annot.SpecialMeaning.Get(p) is null;
        var rv = true;
        while (rv) rv = CorrectiveSurgeryR(m, p, permitOf, 0);
    }

    public static bool CorrectiveSurgeryR(LinguisticsModule m, ParseNode? p, bool permitOf, uint par)
    {
        var n = 1;
        for (; p is not null; p = p.Next)
        {
            if (permitOf && (par != Diagrams.CalledNt || n != 2) && PerformOfSurgery(m, p)) return true;
            if (PerformLocationSurgery(m, p)) return true;
            if (PerformCalledSurgery(m, p)) return true;
            if (p.Down is not null && CorrectiveSurgeryR(m, p.Down, permitOf, Node.GetType(p))) return true;
            n++;
        }
        return false;
    }

    public static bool PerformOfSurgery(LinguisticsModule m, ParseNode p)
    {
        if (Node.GetType(p) == Diagrams.UnparsedNounNt)
        {
            var preform = m.Words.Preform;
            var nts = m.Nonterminals;
            var w = Node.GetText(p);
            int a = Wordings.FirstWn(w) + 1, b = Wordings.LastWn(w) - 1;
            for (var i = a; i <= b; i++)
                if (preform.ParseNtAgainstWordRange(nts.NpXOfY, Wordings.From(w, i)) != 0)
                {
                    var pw = Wordings.UpTo(w, i - 1);
                    var ow = nts.NpXOfY.GetRW(1);
                    if (AllowOfSurgery(m, pw, ow))
                    {
                        Node.SetType(p, Diagrams.XOfYNt);
                        preform.ParseNtAgainstWordRange(nts.NpPronounOrArticled, ow);
                        p.Down = (ParseNode?)m.Words.Nonterminals.MostRecentResultP;
                        preform.ParseNtAgainstWordRange(nts.NpAsObject, pw);
                        p.Down!.Next = (ParseNode?)m.Words.Nonterminals.MostRecentResultP;
                        return true;
                    }
                }
        }
        return false;
    }

    public static bool AllowOfSurgery(LinguisticsModule m, Wording pw, Wording ow)
    {
        if (m.AllowOfCallback is not null) return m.AllowOfCallback(pw, ow);
        return true;
    }

    public static bool PerformLocationSurgery(LinguisticsModule m, ParseNode p)
    {
        if (Node.GetType(p) == Diagrams.RelationshipNt &&
            p.Down is not null && Node.GetType(p.Down) == Diagrams.AndNt &&
            p.Down.Down is not null && p.Down.Down.Next is not null &&
            Node.GetType(p.Down.Down.Next) == Diagrams.RelationshipNt)
        {
            var f = m.Foundation;
            if (Tracing(m, SurgeryVpTrace)) f.Log("Location surgery on:\n$T", p);
            var aw = Node.GetText(p.Down);
            var oldAnd = p.Down;
            var oldNp1 = oldAnd.Down;
            var oldLoc2 = oldAnd.Down!.Next;
            Node.Copy(oldAnd, p);
            Node.SetTypeAndClearAnnotations(p, Diagrams.AndNt);
            Node.SetText(p, aw);
            p.Down = oldAnd;
            oldAnd.Down = oldNp1;
            oldAnd.Next = oldLoc2;
            oldNp1!.Next = null;
            if (Tracing(m, SurgeryVpTrace)) f.Log("Results in:\n$T", p);
            return true;
        }
        return false;
    }

    public static bool PerformCalledSurgery(LinguisticsModule m, ParseNode p)
    {
        if (Node.GetType(p) == Diagrams.CalledNt &&
            p.Down is not null && Node.GetType(p.Down) == Diagrams.RelationshipNt && p.Down.Down is not null)
        {
            var f = m.Foundation;
            if (Tracing(m, SurgeryVpTrace)) f.Log("Called surgery on:\n$T", p);
            var xPn = p.Down.Down.Next;
            var namePn = p.Down.Next;
            Node.SetType(p, Diagrams.RelationshipNt);
            Node.SetType(p.Down, Diagrams.CalledNt);
            p.Down.Next = xPn;
            p.Down.Down.Next = namePn;
            if (Tracing(m, SurgeryVpTrace)) f.Log("Results in:\n$T", p);
            return true;
        }
        return false;
    }
}

public sealed partial class LinguisticsNonterminals
{
    private int SentenceR(Wording w, ref int x, ref object? xp) => VerbPhrases.SentenceR(M, w, ref x, ref xp, true);

    private int SentenceWithoutOccurrencesR(Wording w, ref int x, ref object? xp) =>
        VerbPhrases.SentenceR(M, w, ref x, ref xp, false);
}
