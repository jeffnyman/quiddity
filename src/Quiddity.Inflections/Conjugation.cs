// Ported from Inform 7, inflections module: Chapter 3/Verb Conjugation.w, with the
// verb form numbers of Chapter 4/English Inflections.w.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections;

/// <summary>
/// One voice of a conjugation (upstream's <c>verb_tabulation</c>): the text for each
/// tense, sense, person and number, indexed <c>[tense, sense, person, number]</c>.
/// </summary>
public sealed class VerbTabulation
{
    public WordAssemblage ToBeAuxiliary;

    public WordAssemblage[,,,] VcText { get; } =
        new WordAssemblage[Lcon.NoKnownTenses, Lcon.NoKnownSenses, Lcon.NoKnownPersons, Lcon.NoKnownNumbers];

    public int[,,,] ModalAuxiliaryUsage { get; } =
        new int[Lcon.NoKnownTenses, Lcon.NoKnownSenses, Lcon.NoKnownPersons, Lcon.NoKnownNumbers];
}

/// <summary>A fully conjugated verb (upstream's <c>verb_conjugation</c>).</summary>
public sealed class VerbConjugation : Allocated
{
    /// <summary>The infinitive, not counting the "to" in English.</summary>
    public WordAssemblage Infinitive;

    public WordAssemblage PastParticiple;

    public WordAssemblage PresentParticiple;

    /// <summary>Indexed by voice.</summary>
    public VerbTabulation[] Tabulations { get; } = [new(), new()];

    public object? DefinedIn { get; set; }

    /// <summary>Upstream's <c>vc_conjugates</c>, which exists only with the linguistics module: the verb this conjugates.</summary>
    public object? VcConjugates { get; set; }

    /// <summary>Upstream's <c>compilation_data</c>, which exists only with the runtime module.</summary>
    public object? CompilationData { get; set; }

    /// <summary>Used only as an auxiliary, such as the "have" in "I have gone".</summary>
    public bool AuxiliaryOnly { get; set; }

    /// <summary>Defines an instance of the kind "verb" at run time.</summary>
    public bool InstanceOfVerb { get; set; }
}

/// <summary>Conjugating verbs into the many forms they can take (upstream's <c>Conjugation::</c>).</summary>
public static class Conjugation
{
    public const int BaseFormType = 0;
    public const int InfinitiveFormType = 1;
    public const int PresentParticipleFormType = 2;
    public const int PastParticipleFormType = 3;
    public const int AdjointInfinitiveFormType = 4;
    public const int EnglishPresentSingularFormType = 5;
    public const int EnglishPastFormType = 6;
    public const int MaxFormTypes = 123;

    /// <summary>The first conjugation with this infinitive.</summary>
    public static VerbConjugation? FindByInfinitive(InflectionsModule m, WordAssemblage infinitive)
    {
        foreach (var vc in m.Foundation.Memory.LoopOver<VerbConjugation>())
            if (WordAssemblages.Eq(infinitive, vc.Infinitive))
                return vc;
        return null;
    }

    /// <summary>An earlier (or later) conjugation identical to this one.</summary>
    public static VerbConjugation? FindPrior(InflectionsModule m, VerbConjugation? nvc)
    {
        if (nvc is null) return null;
        foreach (var vc in m.Foundation.Memory.LoopOver<VerbConjugation>())
            if (vc != nvc && Eq(nvc, vc))
                return vc;
        return null;
    }

    public static bool Eq(VerbConjugation nvc, VerbConjugation vc)
    {
        if (WordAssemblages.Eq(nvc.Infinitive, vc.Infinitive) &&
            WordAssemblages.Eq(nvc.PastParticiple, vc.PastParticiple) &&
            WordAssemblages.Eq(nvc.PresentParticiple, vc.PresentParticiple))
        {
            for (var i = 0; i < Lcon.NoKnownVoices; i++)
            {
                var nvt = nvc.Tabulations[i];
                var vt = vc.Tabulations[i];
                if (!WordAssemblages.Eq(nvt.ToBeAuxiliary, vt.ToBeAuxiliary)) return false;
                for (var t = 0; t < Lcon.NoKnownTenses; t++)
                    for (var s = 0; s < Lcon.NoKnownSenses; s++)
                        for (var p = 0; p < Lcon.NoKnownPersons; p++)
                            for (var n = 0; n < Lcon.NoKnownNumbers; n++)
                            {
                                if (!WordAssemblages.Eq(nvt.VcText[t, s, p, n], vt.VcText[t, s, p, n]))
                                    return false;
                                if (nvt.ModalAuxiliaryUsage[t, s, p, n] != vt.ModalAuxiliaryUsage[t, s, p, n])
                                    return false;
                            }
            }
            return true;
        }
        return false;
    }

    /// <summary>Writes a tidy conjugation table, with <c>^</c> for line breaks as upstream.</summary>
    public static void Write(FoundationModule f, TextStream? output, VerbConjugation vc)
    {
        f.WriteTo(output, "Infinitive: %A / Present participle: %A / Past participle: %A^",
            vc.Infinitive, vc.PresentParticiple, vc.PastParticiple);
        var voiceCount = 2;
        if (WordAssemblages.Nonempty(vc.Tabulations[Lcon.PassiveVoice].ToBeAuxiliary))
            voiceCount = 1;
        for (var voice = 0; voice < voiceCount; voice++)
        {
            for (var sense = 0; sense < Lcon.NoKnownSenses; sense++)
            {
                f.WriteTo(output, voice == 0 ? "Active " : "Passive ");
                f.WriteTo(output, sense == 0 ? "positive^" : "negative^");
                for (var tense = 0; tense < Lcon.NoKnownTenses; tense++)
                {
                    f.WriteTo(output, "Tense %d: ", tense);
                    var person = 0;
                    for (var n = 0; n < Lcon.NoKnownNumbers; n++)
                        for (var p = 0; p < Lcon.NoKnownPersons; p++)
                        {
                            var wa = voice == 0
                                ? vc.Tabulations[Lcon.ActiveVoice].VcText[tense, sense, p, n]
                                : vc.Tabulations[Lcon.PassiveVoice].VcText[tense, sense, p, n];
                            if (person++ > 0) f.WriteTo(output, " / ");
                            if (WordAssemblages.Nonempty(wa)) f.WriteTo(output, "%A", wa);
                            else f.WriteTo(output, "--");
                        }
                    f.WriteTo(output, "^");
                }
            }
        }
        if (WordAssemblages.Nonempty(vc.Tabulations[Lcon.PassiveVoice].ToBeAuxiliary))
            f.WriteTo(output, "Form passive as to be + %A\n", vc.Tabulations[Lcon.PassiveVoice].ToBeAuxiliary);
    }

    public static VerbConjugation Conjugate(InflectionsModule m, WordAssemblage baseText, object? nl) =>
        ConjugateWithOverrides(m, baseText, null, 0, nl);

    /// <summary>
    /// Conjugates a verb from its base text, with irregular verb forms given in
    /// <paramref name="overrides"/> (indexed by form number; form 0 cannot be overridden).
    /// </summary>
    public static VerbConjugation ConjugateWithOverrides(InflectionsModule m, WordAssemblage baseText,
        WordAssemblage[]? overrides, int noOverrides, object? nl)
    {
        nl = DefaultLanguage.Get(m, nl);
        if (!WordAssemblages.Nonempty(baseText))
            InternalErrorException.Raise("No base text for verb conjugation", "services/inflections-module/Chapter 3/Verb Conjugation.w", 144);

        var verbForms = new WordAssemblage[MaxFormTypes + 1];
        for (var k = 0; k <= MaxFormTypes; k++) verbForms[k] = baseText;

        var tabulation = FollowInstructions(m, verbForms, out _, out _, out var avoFlag, out var nivFlag, nl);

        for (var k = 1; k < noOverrides; k++)
            if (WordAssemblages.Nonempty(overrides![k]))
                verbForms[k] = overrides[k];

        var vc = m.Foundation.Memory.Create<VerbConjugation>();
        vc.VcConjugates = null;
        vc.Infinitive = verbForms[InfinitiveFormType];
        vc.PresentParticiple = verbForms[PresentParticipleFormType];
        vc.PastParticiple = verbForms[PastParticipleFormType];
        vc.DefinedIn = nl;
        vc.AuxiliaryOnly = avoFlag;
        vc.InstanceOfVerb = !nivFlag;
        m.VcCompilationCallback?.Invoke(vc);

        // Start by blanking out all the passive and active slots.
        vc.Tabulations[Lcon.ActiveVoice].ToBeAuxiliary = WordAssemblages.Lit0();
        vc.Tabulations[Lcon.PassiveVoice].ToBeAuxiliary = WordAssemblages.Lit0();
        for (var t = 0; t < Lcon.NoKnownTenses; t++)
            for (var s = 0; s < Lcon.NoKnownSenses; s++)
                for (var n = 0; n < Lcon.NoKnownNumbers; n++)
                    for (var p = 0; p < Lcon.NoKnownPersons; p++)
                    {
                        vc.Tabulations[Lcon.ActiveVoice].VcText[t, s, p, n] = WordAssemblages.Lit0();
                        vc.Tabulations[Lcon.PassiveVoice].VcText[t, s, p, n] = WordAssemblages.Lit0();
                    }

        // Work through the supplied tabulation, filling in slots as directed.
        foreach (var pl in tabulation!.ProductionLists)
        {
            if (nl == pl.DefinitionLanguage)
            {
                foreach (var pr in pl.Productions)
                {
                    var selector = pr.FirstPt;
                    var line = selector?.NextPt;
                    if (selector is not null && selector.PtokenCategory == PToken.FixedWordPtc && line is not null)
                        ApplyTabulationLine(m, vc, baseText, tabulation, pr, selector, line, verbForms, nl);
                    else
                        Error(m, baseText, tabulation, pr,
                            "tabulation row doesn't consist of a selector and then text");
                }
            }
        }

        return vc;
    }

    private static void ApplyTabulationLine(InflectionsModule m, VerbConjugation vc, WordAssemblage baseText,
        Nonterminal tabulation, Production pr, PToken selector, PToken line, WordAssemblage[] verbForms, object? nl)
    {
        // Upstream's NOT_APPLICABLE: neither TRUE nor FALSE.
        int activeSet = 2, tenseSet = -1, senseSet = -1;
        var setTba = false;

        // Parse the slot selector.
        var ve = selector.VePt!;
        var p = Vocabulary.GetExemplar(ve, false);
        if (p[0] == 'a') activeSet = 1;
        if (p[0] == 'p') activeSet = 0;
        if (activeSet == 2)
            Error(m, baseText, tabulation, pr, "tabulation row doesn't begin with 'a' or 'p'");
        var at = 1;
        if (Characters.IsDigit(p[at])) { tenseSet = (int)p[at++] - '1'; }
        if (p[at] == '+') { senseSet = 0; at++; }
        else if (p[at] == '-') { senseSet = 1; at++; }
        else if (p[at] == '*' && tenseSet == -1 && activeSet == 0)
        {
            setTba = true;
            at++;
        }
        if (p[at] != 0)
        {
            m.Foundation.Log("The selector here is: <%w>\n", p);
            Error(m, baseText, tabulation, pr, "unrecognised selector in tabulation row");
        }

        if (setTba)
            vc.Tabulations[Lcon.PassiveVoice].ToBeAuxiliary =
                Merge(m, line, Lcon.PositiveSense, Lcon.IsTense, Lcon.FirstPerson,
                    Lcon.SingularNumber, MaxFormTypes + 1, verbForms, nl, null);

        for (var tense = 0; tense < Lcon.NoKnownTenses; tense++)
            for (var sense = 0; sense < Lcon.NoKnownSenses; sense++)
                for (var n = 0; n < Lcon.NoKnownNumbers; n++)
                    for (var person = 0; person < Lcon.NoKnownPersons; person++)
                    {
                        if (senseSet >= 0 && sense != senseSet) continue;
                        if (tenseSet >= 0 && tense != tenseSet) continue;
                        var tab = vc.Tabulations[activeSet != 0 ? Lcon.ActiveVoice : Lcon.PassiveVoice];
                        var modal = new StrongModal();
                        tab.VcText[tense, sense, person, n] =
                            Merge(m, line, sense, tense, person, n, MaxFormTypes + 1, verbForms, nl, modal);
                        tab.ModalAuxiliaryUsage[tense, sense, person, n] = modal.Value;
                    }
    }

    /// <summary>A place for <see cref="Merge"/> to record auxiliary modal usage (upstream's <c>int *modal_following</c>).</summary>
    public sealed class StrongModal
    {
        public int Value;
    }

    /// <summary>
    /// The preliminary pass: works out the numbered verb forms, starting from
    /// <c>&lt;verb-conjugation-instructions&gt;</c>, and returns the tabulation to use.
    /// </summary>
    public static Nonterminal? FollowInstructions(InflectionsModule m, WordAssemblage[] verbForms,
        out int highestFormWritten, out int auxLen, out bool avoFlag, out bool nivFlag, object? nl)
    {
        var nts = m.Nonterminals;
        var instructionsNt = nts.VerbConjugationInstructions;
        Nonterminal? tabulationNt = null, conjugationNt = null;
        highestFormWritten = 1;
        auxLen = 0;
        avoFlag = false;
        nivFlag = false;

        // Pattern match on the base text to decide which conjugation to use.
        var baseTextWords = WordAssemblages.AsArray(verbForms[BaseFormType], out var baseTextWordCount);
        foreach (var pl in instructionsNt.ProductionLists)
        {
            if (nl != pl.DefinitionLanguage) continue;
            foreach (var pr in pl.Productions)
            {
                PToken? last = null;
                int len = 0;
                var malformed = false;
                for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt) { last = pt; len++; }
                if (len >= 1 && last!.PtokenCategory == PToken.NonterminalPtc)
                {
                    if (conjugationNt is null)
                    {
                        var failedToMatch = false;
                        var wildcardFrom = -1;
                        var wordCount = 0;
                        for (var pt = pr.FirstPt; pt is not null && pt != last; pt = pt.NextPt)
                        {
                            if (pt.PtokenCategory == PToken.FixedWordPtc)
                            {
                                if (wordCount < baseTextWordCount &&
                                    CompareVeWithTails(baseTextWords[wordCount]!, pt.VePt!))
                                    wordCount++;
                                else failedToMatch = true;
                            }
                            else if (pt.PtokenCategory == PToken.MultipleWildcardPtc)
                            {
                                wildcardFrom = wordCount;
                                if (baseTextWordCount <= wordCount)
                                    failedToMatch = true; // must match at least one word
                            }
                            else malformed = true;
                        }
                        if (wildcardFrom == -1)
                        {
                            if (wordCount != baseTextWordCount) failedToMatch = true;
                            wildcardFrom = 0;
                        }
                        if (!failedToMatch)
                        {
                            conjugationNt = last.NtPt;
                            verbForms[AdjointInfinitiveFormType] = verbForms[BaseFormType];
                            if (wildcardFrom > 0)
                                WordAssemblages.Truncate(ref verbForms[AdjointInfinitiveFormType], wildcardFrom);
                            auxLen = wildcardFrom;
                        }
                    }
                }
                else malformed = true;
                if (malformed)
                    Error(m, verbForms[BaseFormType], nts.VerbConjugationInstructions, pr, "malformed line");
            }
        }
        if (conjugationNt is null)
            Error(m, verbForms[0], instructionsNt, null, "the instructions here failed to choose a conjugation");

        // Process the conjugation and determine the tabulation.
        foreach (var pl in conjugationNt!.ProductionLists)
        {
            if (nl != pl.DefinitionLanguage) continue;
            foreach (var pr in pl.Productions)
            {
                var len = 0;
                var malformed = false;
                for (var pt = pr.FirstPt; pt is not null; pt = pt.NextPt) len++;
                switch (len)
                {
                    case 1:
                        if (pr.FirstPt!.PtokenCategory == PToken.NonterminalPtc)
                        {
                            if (pr.FirstPt.NtPt == nts.AuxiliaryVerbOnly) avoFlag = true;
                            else if (pr.FirstPt.NtPt == nts.NotInstanceOfVerbAtRunTime) nivFlag = true;
                            else tabulationNt = pr.FirstPt.NtPt;
                        }
                        else malformed = true;
                        break;
                    case 2:
                        {
                            // Set a verb form from the conjugation line.
                            var numberToken = pr.FirstPt!;
                            var contentToken = numberToken.NextPt!;
                            var n = PtokenToVerbFormNumber(numberToken);
                            if (n >= 0)
                            {
                                if (n > highestFormWritten) highestFormWritten = n;
                                if (contentToken.PtokenCategory == PToken.NonterminalPtc)
                                    verbForms[n] = Inflect.FirstWord(m, verbForms[BaseFormType],
                                        m.Words.PreformUtilities.DefineTrie(contentToken.NtPt!, Tries.TrieEnd,
                                            DefaultLanguage.Get(m, nl)));
                                else if (contentToken.PtokenCategory == PToken.FixedWordPtc)
                                    verbForms[n] = ExpandWithEndings(m, contentToken.VePt, verbForms);
                                else malformed = true;
                            }
                            else malformed = true;
                            break;
                        }
                    default:
                        malformed = true;
                        break;
                }
                if (malformed)
                    Error(m, verbForms[BaseFormType], conjugationNt, pr, "malformed line");
            }
        }
        if (tabulationNt is null)
            Error(m, verbForms[0], conjugationNt, null, "the conjugation here failed to choose a tabulation");
        return tabulationNt;
    }

    /// <summary>
    /// Copies the text of a tabulation row into an assemblage for the given sense,
    /// tense, person and number, carrying out its special syntaxes: verb form numbers,
    /// lifts from other verbs in brackets, tables of persons, and modal markers.
    /// </summary>
    public static WordAssemblage Merge(InflectionsModule m, PToken? row, int sense, int tense, int person, int number,
        int numIngredients, WordAssemblage[] ingredients, object? nl, StrongModal? modalFollowing)
    {
        if (modalFollowing is not null) modalFollowing.Value = 0;
        var wa = WordAssemblages.Lit0();
        var verbFormToLift = -1;
        for (var chunk = row; chunk is not null; chunk = chunk.NextPt)
        {
            // A plus-plus-digit indicates auxiliary modal usage.
            if (chunk.PtokenCategory == PToken.FixedWordPtc)
            {
                var p = Vocabulary.GetExemplar(chunk.VePt!, true);
                if (p[0] == '+' && p[1] == '+' && Characters.IsDigit(p[2]) && p[3] == 0)
                {
                    if (modalFollowing is not null) modalFollowing.Value = (int)p[2] - '0';
                    continue;
                }
            }

            // A form number followed by a bracketed verb lifts the relevant form.
            var x = PtokenToVerbFormNumber(chunk);
            if (x >= 0 && PtokenAsBracket(m, chunk.NextPt) != 0)
            {
                verbFormToLift = x;
                continue;
            }

            // A bracketed verb becomes a lift.
            if (PtokenAsBracket(m, chunk) == 1)
            {
                chunk = chunk.NextPt; // move past open bracket

                // If there is a tense/sense indicator, use it, and move forward.
                var s = -1;
                var t = PtokenToTenseIndicator(chunk, ref s) - 1;
                if (t >= 0) chunk = chunk!.NextPt; else t = tense;
                if (s == -1) s = sense;

                // Extract the text of the infinitive.
                var verbLifted = WordAssemblages.Lit0();
                while (chunk is not null && PtokenAsBracket(m, chunk) != -1)
                {
                    verbLifted = WordAssemblages.Join(verbLifted, ExpandWithEndings(m, chunk.VePt, ingredients));
                    chunk = chunk.NextPt;
                }

                var aux = FindByInfinitive(m, verbLifted) ?? Conjugate(m, verbLifted, nl);
                switch (verbFormToLift)
                {
                    case 1: wa = WordAssemblages.Join(wa, aux.Infinitive); break;
                    case 2: wa = WordAssemblages.Join(wa, aux.PresentParticiple); break;
                    case 3: wa = WordAssemblages.Join(wa, aux.PastParticiple); break;
                    case -1:
                        wa = WordAssemblages.Join(wa, aux.Tabulations[Lcon.ActiveVoice].VcText[t, s, person, number]);
                        break;
                    default: InternalErrorException.Raise("only parts 1, 2, 3 can be extracted", "services/inflections-module/Chapter 3/Verb Conjugation.w", 604); break;
                }
                if (chunk is null) break;
                continue;
            }

            // A fixed word is simply added to the result.
            if (chunk.PtokenCategory == PToken.FixedWordPtc)
            {
                wa = WordAssemblages.Join(wa, ExpandWithEndings(m, chunk.VePt, ingredients));
                continue;
            }

            // A nonterminal is a table of persons.
            if (chunk.PtokenCategory == PToken.NonterminalPtc)
            {
                foreach (var pl in chunk.NtPt!.ProductionLists)
                {
                    var nn = 0;
                    foreach (var pr in pl.Productions)
                    {
                        if (nn == number * 3 + person)
                            wa = WordAssemblages.Join(wa,
                                Merge(m, pr.FirstPt, sense, tense, person, number, numIngredients, ingredients, nl, null));
                        nn++;
                    }
                }
                continue;
            }

            InternalErrorException.Raise("Error in merge material line", "services/inflections-module/Chapter 3/Verb Conjugation.w", 503);
        }
        return ShortenWithContractions(m, wa);
    }

    /// <summary>
    /// Expands a single word: a verb form number becomes that form, <c>+</c> joins two
    /// pieces and <c>~</c> joins them with a space; anything else is itself.
    /// </summary>
    public static WordAssemblage ExpandWithEndings(InflectionsModule m, VocabularyEntry? ve, WordAssemblage[] verbForms)
    {
        if (ve is null) return WordAssemblages.Lit0();

        var p = Vocabulary.GetExemplar(ve, true);
        for (var i = 0; p[i] != 0; i++)
            if (i > 0 && p[i + 1] != 0 && (p[i] == '+' || p[i] == '~'))
            {
                var vocabulary = m.Words.Vocabulary;
                var front = vocabulary.EntryForPartialText(p, 0, i - 1);
                var back = vocabulary.EntryForPartialText(p, i + 1, p.Length - 1);
                var frontWa = ExpandWithEndings(m, front, verbForms);
                var backWa = ExpandWithEndings(m, back, verbForms);
                var temp = Str.New();
                m.Foundation.WriteTo(temp, "%A", frontWa);
                if (p[i] == '~') Streams.PutC(' ', temp);
                m.Foundation.WriteTo(temp, "%A", backWa);
                var wd = m.Words.Feeds.FeedText(temp);
                return m.Words.WordAssemblages.FromWording(wd);
            }

        var x = VeToVerbFormNumber(ve);
        if (x >= 0) return verbForms[x];

        return WordAssemblages.Lit1(ve);
    }

    /// <summary>
    /// Attends to contractions marked <c>-'</c>: <c>ne-' ai pas</c> becomes <c>n'ai pas</c>,
    /// but <c>ne-' jette pas</c> becomes <c>ne jette pas</c>.
    /// </summary>
    public static WordAssemblage ShortenWithContractions(InflectionsModule m, WordAssemblage wa)
    {
        // Upstream changes the assemblage's own words through the array it is given.
        var wordCount = wa.NoIndivWords;
        for (var i = 0; i < wordCount - 1; i++)
        {
            var p = Vocabulary.GetExemplar(wa.IndivWords[i]!, true);
            var q = Vocabulary.GetExemplar(wa.IndivWords[i + 1]!, true);
            var j = p.Length - 2;
            if (j >= 0 && p[j] == '-' && p[j + 1] == '\'')
            {
                var temp = Str.New();
                var incipit = q[0];
                var first = Characters.ToLower(Characters.RemoveAccent(incipit));
                var contractThis = first == 'a' || first == 'e' || first == 'i' ||
                    first == 'o' || first == 'u' || first == 'y';
                if (contractThis)
                {
                    for (var k = 0; k < j - 1; k++) m.Foundation.WriteTo(temp, "%c", p[k]);
                    m.Foundation.WriteTo(temp, "'%w", q);
                    var wd = m.Words.Feeds.FeedText(temp);
                    wa.IndivWords[i] = m.Words.Lexer.Word(Wordings.FirstWn(wd));
                    for (var k = i + 1; k < wordCount; k++)
                        wa.IndivWords[k] = k + 1 < WordAssemblages.MaxWordsInAssemblage ? wa.IndivWords[k + 1] : null;
                    wordCount--;
                    WordAssemblages.TruncateTo(ref wa, wordCount);
                }
                else
                {
                    for (var k = 0; k < j; k++) m.Foundation.WriteTo(temp, "%c", p[k]);
                    var wd = m.Words.Feeds.FeedText(temp);
                    wa.IndivWords[i] = m.Words.Lexer.Word(Wordings.FirstWn(wd));
                }
            }
        }
        return wa;
    }

    public static int PtokenToVerbFormNumber(PToken? pt)
    {
        if (pt is not null && pt.PtokenCategory == PToken.FixedWordPtc)
            return VeToVerbFormNumber(pt.VePt!);
        return -1;
    }

    public static int VeToVerbFormNumber(VocabularyEntry ve)
    {
        if (Vocabulary.TestVFlags(ve, Vocabulary.NumberMC) != 0)
        {
            var x = Vocabulary.GetLiteralNumberValue(ve);
            if (x >= 0 && x < MaxFormTypes) return x;
        }
        return -1;
    }

    /// <summary>Reads a tense indicator such as <c>t2</c> or <c>t3+</c>: the tense plus 1, or -1; a sign sets the sense.</summary>
    public static int PtokenToTenseIndicator(PToken? pt, ref int setSense)
    {
        if (pt is not null && pt.PtokenCategory == PToken.FixedWordPtc)
        {
            var p = Vocabulary.GetExemplar(pt.VePt!, false);
            if (p[0] == 't' && Characters.IsDigit(p[1]) && p[2] == 0)
            {
                var n = (int)p[1] - '1' + 1;
                if (n >= 1 && n <= Lcon.NoKnownTenses) return n;
            }
            if (p[0] == 't' && Characters.IsDigit(p[1]) && p[2] == '+' && p[3] == 0)
            {
                var n = (int)p[1] - '1' + 1;
                if (n >= 1 && n <= Lcon.NoKnownTenses)
                {
                    setSense = 0;
                    return n;
                }
            }
            if (p[0] == 't' && Characters.IsDigit(p[1]) && p[2] == '-' && p[3] == 0)
            {
                var n = (int)p[1] - '1' + 1;
                if (n >= 1 && n <= Lcon.NoKnownTenses)
                {
                    setSense = 1;
                    return n;
                }
            }
        }
        return -1;
    }

    /// <summary>1 for an open bracket, -1 for a close bracket, 0 otherwise.</summary>
    public static int PtokenAsBracket(InflectionsModule m, PToken? pt)
    {
        if (pt is not null && pt.PtokenCategory == PToken.FixedWordPtc)
        {
            var ve = pt.VePt;
            if (ve == m.Words.Vocabulary.OpenBracketV) return 1;
            if (ve == m.Words.Vocabulary.CloseBracketV) return -1;
        }
        return 0;
    }

    /// <summary>Whether <paramref name="ve"/> matches <paramref name="pattern"/>, where a pattern <c>-veter</c> matches any word ending "veter".</summary>
    public static bool CompareVeWithTails(VocabularyEntry ve, VocabularyEntry pattern)
    {
        if (ve == pattern) return true;
        var p = Vocabulary.GetExemplar(pattern, false);
        if (p[0] == '-')
        {
            var q = Vocabulary.GetExemplar(ve, false);
            int i, j = q.Length - (p.Length - 1);
            for (i = 1; p[i] != 0; i++, j++)
                if (j < 0 || p[i] != q[j])
                    return false;
            return true;
        }
        return false;
    }

    /// <summary>Reports an error in the conjugation grammar, which ends the run (upstream calls <c>exit(1)</c>).</summary>
    public static void Error(InflectionsModule m, WordAssemblage baseText, Nonterminal? nt, Production? pr, string message)
    {
        m.Words.PreformUtilities.Error(baseText, nt, pr, message);
        throw new FatalErrorException(1);
    }

    /// <summary>Conjugates a verb and writes the table, for translators' unit tests.</summary>
    public static void Test(InflectionsModule m, TextStream? output, Wording wd, object? nl)
    {
        var vc = Conjugate(m, m.Words.WordAssemblages.FromWording(wd), nl);
        Write(m.Foundation, output, vc);
        m.Foundation.Memory.Destroy(vc);
    }

    /// <summary>Conjugates a verb and writes its participles, for the English test suite.</summary>
    public static void TestParticiple(InflectionsModule m, TextStream? output, Wording wd)
    {
        var vc = Conjugate(m, m.Words.WordAssemblages.FromWording(wd), DefaultLanguage.Get(m, null));
        WriteParticiple(m.Foundation, output, vc);
        m.Foundation.Memory.Destroy(vc);
    }

    public static void WriteParticiple(FoundationModule f, TextStream? output, VerbConjugation vc) =>
        f.WriteTo(output, "To %A: he is %A; it was %A.\n", vc.Infinitive, vc.PresentParticiple, vc.PastParticiple);
}
