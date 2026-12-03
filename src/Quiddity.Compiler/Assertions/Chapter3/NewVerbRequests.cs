// Ported from Inform 7, assertions module: Chapter 3/New Verb Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int NewImperativeVerb = 1; // NEW_IMPERATIVE_VERB
    public const int NewSvoVerb = 2; // NEW_SVO_VERB
    public const int NewOperatorVerb = 3; // NEW_OPERATOR_VERB
    public const int PropVerbm = 1; // PROP_VERBM
    public const int RelVerbm = 2; // REL_VERBM
    public const int VmVerbm = 3; // VM_VERBM
    public const int BuiltinVerbm = 4; // BUILTIN_VERBM
    public const int NoneVerbm = 5; // NONE_VERBM
    public const int MaxWordsInVerb = 28; // MAX_WORDS_IN_VERB
}

public sealed partial class AssertionsNonterminals
{
    private const string NewVerbW = "inform7/assertions-module/Chapter 3/New Verb Requests.w";

    /// <summary>Upstream's Preform variable <c>&lt;&lt;giving-parts&gt;&gt;</c>.</summary>
    public int GivingParts;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;is-participle&gt;&gt;</c>.</summary>
    public int IsParticiple;

    private int NewVerbSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NewVerbSentenceObjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = null; break;
            case 1: xp = rp[2]; break;
            case 2: xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int VerbMeansSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int VerbMeansSentenceSubjectUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: return Preform.FailNonterminal;
            case 1: x = AssertionsModule.NewImperativeVerb; xp = rp[1]; break;
            case 2: x = AssertionsModule.NewSvoVerb; xp = rp[1]; break;
            case 3: x = AssertionsModule.NewOperatorVerb; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int VerbImpliesSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[1]; break;
            case 1: x = r[1]; xp = DefaultLanguage.Get(cm.Inflections, null); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int InfinitiveDeclarationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; GivingParts = 1; break;
            case 1: x = r[1]; GivingParts = 0; break;
            case 2: x = r[1]; GivingParts = 1; break;
            case 3: x = r[1]; GivingParts = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int InfinitiveUsageC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 1; break;
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int VerbDefinitionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        switch (r[0])
        {
            case 0: x = AssertionsModule.RelVerbm; xp = BinaryPredicates.GetReversal(cm.Calculus, (BinaryPredicate?)rp[1]); break;
            case 1: x = AssertionsModule.RelVerbm; xp = rp[1]; break;
            case 2:
                {
                    // Use verb infinitive as shorthand
                    var vf = (VerbForm?)rp[1];
                    var vm = Verbs.FirstUnspecialMeaningOfVerbForm(vf);
                    if (vm is not null)
                    {
                        x = AssertionsModule.VmVerbm;
                        xp = vm;
                    }
                    else
                    {
                        StandardProblems.SentenceProblem(pm, tree, new Sigil("BelievedImpossible", NewVerbW, 256),
                            "that's another verb which has no meaning at present",
                            "so this doesn't help me.");
                        x = AssertionsModule.NoneVerbm;
                    }
                    break;
                }
            case 3: x = AssertionsModule.PropVerbm; break;
            case 4: x = AssertionsModule.BuiltinVerbm; break;
            case 5:
                StandardProblems.SentenceProblem(pm, tree, new Sigil("PM_VerbRelationUnknown", NewVerbW, 229),
                    "new verbs can only be defined in terms of existing relations",
                    "all of which have names ending 'relation': thus '...implies the " +
                    "possession relation' is an example of a valid definition, this " +
                    "being one of the relations built into Inform.");
                x = AssertionsModule.NoneVerbm;
                break;
            case 6:
                StandardProblems.SentenceProblem(pm, tree, new Sigil("PM_VerbRelationVague", NewVerbW, 237),
                    "that's too vague",
                    "calling a relation simply 'relation'.");
                x = AssertionsModule.NoneVerbm;
                break;
            case 7:
                StandardProblems.SentenceProblem(pm, tree, new Sigil("PM_VerbUnknownMeaning", NewVerbW, 243),
                    "I don't see what the meaning of this verb ought to be",
                    "because it doesn't take any of the three forms I know: a relation " +
                    "name ('...means the wearing relation'), a property name ('...means " +
                    "the matching key property'), or another verb ('...means to wear.').");
                x = AssertionsModule.NoneVerbm;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ConjugationC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = rp[1]; IsParticiple = 1; break;
            case 1: x = 0; xp = rp[1]; IsParticiple = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ParticipleLikeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class NewVerbRequests
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/New Verb Requests.w";

    /// <summary>Upstream's <c>MAX_WORDS_IN_PREPOSITION</c>.</summary>
    private const int MaxWordsInPreposition = 30;

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static int NewVerbSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.NewVerbSentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    ParseNew(cm, AssertionsModule.NewSvoVerb, V);
                    return 1;
                }
                break;
        }
        return 0;
    }

    public static int VerbMeansSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.VerbMeansSentenceSubject, SW) != 0)
                {
                    var usage = cm.Words.Nonterminals.MostRecentResult;
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticled, OW);
                    V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    ParseNew(cm, usage, V);
                    return 1;
                }
                break;
        }
        return 0;
    }

    public static void ParseNew(CompilerModule cm, int usage, ParseNode? V)
    {
        var ln = cm.Linguistics;
        var nts = cm.Assertions.Nonterminals;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var PW = Wordings.EmptyWording; // wording of the parts of speech
        var vm = VerbMeanings.Meaninglessness(ln);
        var meaningGiven = false;
        var priority = -1;
        if (V!.Next!.Next is not null)
        {
            // Find the verb meaning and priority
            cm.Words.Preform.ParseNtAgainstWordRange(nts.VerbDefinition, Node.GetText(V.Next.Next));
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case AssertionsModule.PropVerbm:
                    {
                        var RW = nts.VerbDefinition.GetRW(1);
                        vm = VerbMeanings.Regular(ln, SettingPropertyRelations.MakeSetPropertyBP(cm, RW));
                        break;
                    }
                case AssertionsModule.RelVerbm:
                    vm = VerbMeanings.Regular(ln, (IVerbMeaningRelation?)cm.Words.Nonterminals.MostRecentResultP);
                    break;
                case AssertionsModule.BuiltinVerbm:
                    {
                        var MW = nts.VerbDefinition.GetRW(1);
                        var smh = SpecialMeanings.FindFromWording(ln, MW);
                        if (smh is null)
                        {
                            return;
                        }
                        vm = VerbMeanings.Special(ln, smh);
                        priority = SpecialMeanings.GetMetadataN(smh);
                        break;
                    }
                case AssertionsModule.VmVerbm:
                    vm = ((VerbMeaning)cm.Words.Nonterminals.MostRecentResultP!).Copy();
                    break;
                default: return;
            }
            meaningGiven = true;
        }
        if (usage == AssertionsModule.NewOperatorVerb)
        {
            // Handle a new operator verb
            var W = Node.GetText(V.Next);
            ln.CurrentMainVerb = null;
            var v = Verbs.NewOperatorVerb(ln, vm);
            var gu = Stock.NewUsage(ln, v.InStock, Task.LanguageOfSyntax(cm));
            var l = Verbs.ToLcon(v);
            l = Lcon.SetVoice(l, Lcon.ActiveVoice);
            l = Lcon.SetTense(l, Lcon.IsTense);
            l = Lcon.SetSense(l, Lcon.PositiveSense);
            l = Lcon.SetPerson(l, Lcon.ThirdPerson);
            l = Lcon.SetNumber(l, Lcon.SingularNumber);
            Stock.AddFormToUsage(gu, l);
            VerbUsages.New(ln, cm.Words.WordAssemblages.FromWording(W), false, gu, null);
        }
        else
        {
            HandleNewVerbalVerb(cm, usage, V, PW, vm, meaningGiven, priority);
        }
    }

    private static void HandleNewVerbalVerb(CompilerModule cm, int usage, ParseNode V, Wording PW,
        VerbMeaning vm, bool meaningGiven, int priority)
    {
        var ln = cm.Linguistics;
        var nts = cm.Assertions.Nonterminals;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var was = cm.Words.WordAssemblages;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nts.VerbImpliesSentenceSubject, Node.GetText(V.Next)) == 0) return;
        var nl = cm.Words.Nonterminals.MostRecentResultP;
        var r = cm.Words.Nonterminals.MostRecentResult;
        var W = nts.InfinitiveUsage.GetRW(1);
        if (nts.GivingParts != 0) PW = nts.InfinitiveDeclaration.GetRW(1);
        var unexpectedUpperCasingUsed = false;
        // Determine if unexpected upper casing is used in wording
        for (var i = Wordings.FirstWn(W); i >= 0 && i <= Wordings.LastWn(W); i++)
            if (cm.Words.Word.UnexpectedlyUpperCase(i))
                unexpectedUpperCasingUsed = true;
        var VW = W;
        var PrepW = Wordings.EmptyWording;
        var SP = Wordings.EmptyWording;
        var divided = false;
        for (var pos = Wordings.FirstWn(W); pos >= 0 && pos <= Wordings.LastWn(W); pos++)
        {
            if (cm.Words.Lexer.Word(pos) == cm.Words.Vocabulary.PlusV &&
                pos > Wordings.FirstWn(W) && pos < Wordings.LastWn(W))
            {
                divided = true;
                SP = Wordings.From(W, pos + 1);
                VW = Wordings.UpTo(VW, pos - 1);
                W = Wordings.UpTo(W, pos - 1);
                break;
            }
        }
        if (Wordings.Length(W) > 1 && r == 0)
        {
            VW = Wordings.FirstWord(W);
            PrepW = Wordings.TrimFirstWord(W);
        }
        if (Wordings.Length(PrepW) > MaxWordsInPreposition ||
            Wordings.Length(SP) > MaxWordsInPreposition)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_PrepositionLong", 161),
                "prepositions can be very long indeed in today's Inform",
                "but not as long as this.");
            return;
        }
        Verb? vi = null;
        Preposition? prep = null;
        Preposition? secondPrep = null;
        if (Wordings.Nonempty(VW))
        {
            // Find or create a new verb
            var infinitive = was.FromWording(VW);
            VerbConjugation? vc = null;
            // Conjugate the new verb
            var presentSingular = WordAssemblages.Lit0();
            var presentPlural = WordAssemblages.Lit0();
            var past = WordAssemblages.Lit0();
            var pastParticiple = WordAssemblages.Lit0();
            var participle = WordAssemblages.Lit0();
            if (Wordings.Nonempty(PW))
            {
                var improperParts = false;
                // Parse the parts of speech supplied for the verb
                var moreToRead = true;
                var participleCount = 0;
                while (moreToRead)
                {
                    var CW = Wordings.EmptyWording;
                    var lcd = cm.Words.BasicNonterminals.ListCommaDivision;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(lcd, PW) != 0)
                    {
                        CW = lcd.GetRW(1);
                        PW = lcd.GetRW(2);
                        moreToRead = true;
                    }
                    else
                    {
                        CW = PW;
                        moreToRead = false;
                    }
                    // Parse the part of speech in this clause
                    if (cm.Words.Preform.ParseNtAgainstWordRange(nts.Conjugation, CW) == 0)
                    {
                        VerbMalformed(cm);
                        return;
                    }
                    CW = nts.Conjugation.GetRW(1);
                    var pu = (PronounUsage)cm.Words.Nonterminals.MostRecentResultP!;
                    var number = Lcon.PluralNumber;
                    if (Stock.UsageMightBeSingular(pu.Usage)) number = Lcon.SingularNumber;
                    var isAParticiple = nts.IsParticiple;
                    if (Wordings.Nonempty(PrepW))
                    {
                        int L = Wordings.Length(PrepW), C = Wordings.Length(CW);
                        if (C >= L)
                        {
                            var T = Wordings.From(CW, Wordings.FirstWn(CW) + C - L);
                            if (cm.Words.Wordings.Match(T, PrepW))
                            {
                                if (C > L) CW = Wordings.Truncate(CW, C - L);
                                else CW = Wordings.EmptyWording;
                            }
                            else improperParts = true;
                        }
                        else improperParts = true;
                    }
                    if (Wordings.Length(CW) > 0)
                    {
                        if (Wordings.Length(CW) > AssertionsModule.MaxWordsInVerb)
                        {
                            VerbMalformed(cm);
                            return;
                        }
                        if (isAParticiple != 0)
                        {
                            participleCount++;
                            if (cm.Words.Preform.ParseNtAgainstWordRange(nts.ParticipleLike, CW) != 0 ||
                                WordAssemblages.Nonempty(pastParticiple))
                                participle = was.FromWording(CW);
                            else
                                pastParticiple = was.FromWording(CW);
                        }
                        else
                        {
                            if (number == Lcon.PluralNumber)
                            {
                                if (WordAssemblages.Nonempty(presentPlural))
                                {
                                    StandardProblems.SentenceProblem(pm, tree, P("PM_PresentPluralTwice", 441),
                                        "the present plural has been given twice",
                                        "since two of the principal parts of this verb begin " +
                                        "with 'they'.");
                                }
                                presentPlural = was.FromWording(CW);
                            }
                            else
                            {
                                if (WordAssemblages.Nonempty(presentSingular))
                                    past = was.FromWording(CW);
                                else
                                    presentSingular = was.FromWording(CW);
                            }
                        }
                    }
                }
                if (WordAssemblages.Empty(presentPlural)) presentPlural = infinitive;
                if (improperParts)
                {
                    VerbMalformed(cm);
                    return;
                }
            }
            var overrides = new WordAssemblage[7];
            var noOverrides = 7;
            overrides[Conjugation.BaseFormType] = WordAssemblages.Lit0();
            overrides[Conjugation.InfinitiveFormType] = presentPlural;
            overrides[Conjugation.PastParticipleFormType] = pastParticiple;
            overrides[Conjugation.PresentParticipleFormType] = participle;
            overrides[Conjugation.AdjointInfinitiveFormType] = WordAssemblages.Lit0();
            overrides[Conjugation.EnglishPresentSingularFormType] = presentSingular;
            overrides[Conjugation.EnglishPastFormType] = past;
            var nvc = Conjugation.ConjugateWithOverrides(cm.Inflections, infinitive,
                overrides, noOverrides, nl);
            vc = Conjugation.FindPrior(cm.Inflections, nvc);
            vc ??= nvc;
            if (Wordings.Nonempty(PW))
            {
                if (vc is not null && vc.VcConjugates == ln.CopularVerb)
                {
                    // Reject with a problem message if preposition is conjugated
                    if (Wordings.Nonempty(PW))
                    {
                        StandardProblems.SentenceProblem(pm, tree, P("PM_PrepositionConjugated", 475),
                            "the principal parts of 'to be' are known already",
                            "so should not be spelled out again as part of the instructions " +
                            "for this new preposition.");
                        return;
                    }
                }
            }
            vi = (Verb?)vc!.VcConjugates;
            if (vi is null)
            {
                // Register the new verb's usage
                var p = 4;
                var bp = VerbMeanings.GetRegularMeaning(ln, vm);
                if (bp == cm.Calculus.AHasBPredicate) p = 1;
                if (bp == cm.Calculus.REquality) p = 2;
                if (nl is not null && nl != DefaultLanguage.Get(cm.Inflections, null)) p = 5;
                vc.Infinitive = infinitive;
                vi = Verbs.NewVerb(ln, vc, false);
                vc.VcConjugates = vi;
                if (priority >= 1) p = priority;
                VerbUsages.RegisterAllUsagesOfVerb(ln, vi, unexpectedUpperCasingUsed,
                    p, cm.Syntax.CurrentSentence);
            }
        }
        if (Wordings.Nonempty(PrepW))
            prep = Prepositions.Make(ln, was.FromWording(PrepW),
                unexpectedUpperCasingUsed, cm.Syntax.CurrentSentence);
        if (Wordings.Nonempty(SP))
            secondPrep = Prepositions.Make(ln, was.FromWording(SP),
                unexpectedUpperCasingUsed, cm.Syntax.CurrentSentence);
        if (meaningGiven)
        {
            var current = Verbs.FirstUnspecialMeaningOfVerbForm(Verbs.FindForm(vi, prep, secondPrep));
            if (!VerbMeanings.IsMeaningless(current))
            {
                cm.Foundation.Log("Currently $w means $y\n", vi, current);
                var where = VerbMeanings.GetWhereAssigned(current);
                // Issue the actual problem message
                if (where is not null)
                    CoreStandardProblems.TwoSentencesProblem(cm, P("PM_DuplicateVerbs1", 484),
                        where,
                        "this gives us two definitions of what appears to be the same verb",
                        "or at least has the same infinitive form.");
                else
                    StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 490),
                        "this verb definition appears to clash with a built-in verb",
                        "a table of which can be seen on the Phrasebook index.");
            }
        }
        var structures = 0;
        if (usage == AssertionsModule.NewImperativeVerb)
        {
            if (divided) structures = Verbs.VooFsBit;
            structures = Verbs.VoFsBit;
        }
        else
        {
            if (divided) structures = Verbs.SvooFsBit;
            else structures = Verbs.SvoFsBit;
        }
        Verbs.AddForm(ln, vi, prep, secondPrep, vm, structures);
    }

    private static void VerbMalformed(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_VerbMalformed", 459),
            "this verb's definition is malformed",
            "and should have its principal parts supplied like so: 'The verb " +
            "to sport (he sports, they sport, he sported, it is sported, " +
            "he is sporting) ...'.");
}
