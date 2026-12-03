// Ported from Inform 7, knowledge module: Chapter 5/The Naming Thicket.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public Property? PArticle; // P_article
    public Property? PPluralNamed; // P_plural_named
    public Property? PProperNamed; // P_proper_named
    public Property? PPrintedName; // P_printed_name
    public Property? PPrintedPluralName; // P_printed_plural_name
    public Property? PPrivatelyNamed; // P_privately_named
    public Property? PAdaptiveTextViewpoint; // P_adaptive_text_viewpoint
    public Property? PNeuter; // P_neuter
    public Property? PFemale; // P_female
    public ParseNode? TextOfWordThe; // text_of_word_the
}

public sealed partial class KnowledgeNonterminals
{
    private int NotableNamingPropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Naming
{
    private const string Section = "Chapter 5/The Naming Thicket.w";

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug,
            (Func<CompilerModule, Property?, int>)NamingNewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug,
            (Func<CompilerModule, int, int>)NamingCompleteModel);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.Inter5Cseq)
        {
            // BENCH(ShortNames::compile_cap_short_name)
            var f = cm.Foundation;
            if (f.Errors.ProblemCount == 0)
            {
                var name = Str.Literal("//ShortNames::compile_cap_short_name//");
                var st = f.Time.StartStopwatch(sequenceTimer, name);
                Str.Clear(cm.Core.CurrentSequenceBench);
                f.WriteTo(cm.Core.CurrentSequenceBench, "%S", name);
                ShortNames.CompileCapShortName(cm);
                var cs = f.Time.StopStopwatch(st);
                if (cs > 0) f.Log(".... ShortNames__compile_cap_short_name() took %dcs\n", cs);
            }
        }
        return 0;
    }

    public static int NamingNewPropertyNotify(CompilerModule cm, Property? prn)
    {
        var k = cm.Knowledge;
        if (cm.Words.Preform.ParseNtAgainstWordRange(k.Nonterminals.NotableNamingProperties, prn!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: k.PArticle = prn; break;
                case 1: k.PPluralNamed = prn; break;
                case 2: k.PProperNamed = prn; break;
                case 3: k.PPrintedName = prn; break;
                case 4: k.PPrintedPluralName = prn; break;
                case 5: RTProperties.DontShowInIndex(cm, prn); break;
                case 6:
                    k.PPrivatelyNamed = prn;
                    RTProperties.DontShowInIndex(cm, prn);
                    break;
                case 7:
                    k.PAdaptiveTextViewpoint = prn;
                    RTProperties.DontShowInIndex(cm, prn);
                    break;
                case 8: k.PNeuter = prn; break;
                case 9: k.PFemale = prn; break;
            }
        }
        return 0;
    }

    public static void NowHasProperName(CompilerModule cm, InferenceSubject? infs)
    {
        var wto = InstanceSubjects.ToObjectInstance(cm, infs);
        if (wto is not null) ObjectNowHasProperName(cm, wto);
    }

    public static void ObjectNowHasProperName(CompilerModule cm, Instance? I)
    {
        if (cm.Knowledge.PProperNamed is not null)
            EitherOrProperties.Assert(cm, cm.Knowledge.PProperNamed, Instances.AsSubject(cm, I), 1, Certainty.LikelyCe);
    }

    public static void ObjectNowHasPluralName(CompilerModule cm, Instance? I)
    {
        if (cm.Knowledge.PPluralNamed is not null)
            EitherOrProperties.Assert(cm, cm.Knowledge.PPluralNamed, Instances.AsSubject(cm, I), 1, Certainty.LikelyCe);
    }

    public static void ObjectTakesDefiniteArticle(CompilerModule cm, InferenceSubject? subj)
    {
        var k = cm.Knowledge;
        if (k.TextOfWordThe is null)
            k.TextOfWordThe = Rvalues.FromWording(cm, cm.Words.Feeds.FeedCString("\"the\""));
        ValueProperties.Assert(cm, k.PArticle, subj, k.TextOfWordThe, Certainty.LikelyCe);
    }

    public static void TransferDetails(CompilerModule cm, InferenceSubject? from, InferenceSubject? to)
    {
        var wto = InstanceSubjects.ToObjectInstance(cm, to);
        if (wto is not null)
        {
            if (PropertyInferences.EitherOrState(cm, from, cm.Knowledge.PProperNamed) > 0)
                NowHasProperName(cm, to);
            var art = PropertyInferences.ValueOf(cm, from, cm.Knowledge.PArticle);
            if (art is not null) ValueProperties.Assert(cm, cm.Knowledge.PArticle, to, art, Certainty.LikelyCe);
        }
    }

    public static Instance? ObjectThisIsNamedAfter(CompilerModule cm, Instance? I) =>
        InstanceSubjects.ToObjectInstance(cm,
            AssertionsAssemblies.WhatThisIsNamedAfter(cm, Instances.AsSubject(cm, I)));

    public static int ObjectIsPrivatelyNamed(CompilerModule cm, Instance? I)
    {
        var certainty = PropertyInferences.EitherOrState(cm, Instances.AsSubject(cm, I), cm.Knowledge.PPrivatelyNamed);
        if (certainty > 0) return 1;
        if (certainty < 0) return 0;
        return 2; // NOT_APPLICABLE
    }

    /// <summary>Upstream's paragraph "Issue problem message if the name contains a comma".</summary>
    private static void CheckNameForCommaOrQuotes(CompilerModule cm, Wording W, InferenceSubject? subj)
    {
        if (Wordings.Empty(W)) return;
        for (var j = W.First; j <= W.Last; j++)
        {
            if (cm.Words.Lexer.Word(j) == cm.Words.Vocabulary.CommaV)
            {
                CoreStandardProblems.SubjectCreationProblem(cm,
                    KnowledgeSigils.P("PM_CommaInName", Section, 203),
                    subj,
                    "has a comma in its name",
                    "which is forbidden. Perhaps you used a comma in " +
                    "punctuating a sentence? Inform generally doesn't " +
                    "like this because it reserves commas for specific " +
                    "purposes such as dividing rules or 'if' phrases.");
                break;
            }
            if (cm.Words.Vocabulary.TestFlags(j, Vocabulary.TextMC + Vocabulary.TextWithSubsMC) != 0)
            {
                CoreStandardProblems.SubjectCreationProblem(cm,
                    KnowledgeSigils.P("BelievedImpossible", Section, 213),
                    subj,
                    "has some double-quoted text in its name",
                    "which is forbidden. Perhaps something odd happened " +
                    "to do with punctuation between sentences? Or perhaps " +
                    "you really do need the item to be described with " +
                    "literal quotation marks on screen when the player " +
                    "sees it. If so, try giving it a printed name: perhaps " +
                    "'The printed name of Moby Dick is \"'Moby Dick'\".'");
                break;
            }
        }
    }

    public static int NamingCompleteModel(CompilerModule cm, int stage)
    {
        if (stage == KnowledgeModule.WorldStageIii)
        {
            var k = cm.Knowledge;
            var languageOfPlay = Projects.GetLanguageOfPlay(Task.Project(cm));
            // Issue problem messages for names, and set plural names for kinds of object
            foreach (var K in KindsK.LoopOverBaseKinds(cm.Kinds))
                if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    var W = KindsBehaviour.GetNameInPlay(cm.Kinds, K, false, languageOfPlay);
                    var PW = KindsBehaviour.GetNameInPlay(cm.Kinds, K, true, languageOfPlay);
                    var subj = KindSubjects.FromKind(cm, K);
                    CheckNameForCommaOrQuotes(cm, W, subj);
                    // Assert the I6 plural-name property for the kind
                    ParseNode? where = null;
                    if (!KindsBehaviour.IsObjectOfKind(cm.Kinds, K, cm.If.KRoom) &&
                        !KindsK.Eq(K, cm.If.KThing) &&
                        PropertyInferences.ValueAndWhereWithoutInheritance(cm, subj, k.PPrintedPluralName, ref where) is null)
                    {
                        if (Wordings.Nonempty(PW))
                        {
                            var textualValue = Str.New();
                            ComposeWordsToI6NamingText(cm, textualValue, PW, 0, 1);
                            ValueProperties.Assert(cm, k.PPrintedPluralName, subj,
                                Rvalues.FromUnescapedWording(cm, cm.Words.Feeds.FeedText(textualValue)), Certainty.CertainCe);
                        }
                    }
                }
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
            {
                var W = Instances.GetNameInPlay(cm, I, 0);
                var subj = Instances.AsSubject(cm, I);
                var thisIsARoom = Spatial.ObjectIsARoom(cm, I);
                var thisHasAPrintedName = LookForPrintedName(cm, subj);
                var thisIsNamedForSomethingWithAPrintedName = false;
                if (ObjectThisIsNamedAfter(cm, I) is not null)
                    if (LookForPrintedName(cm, Instances.AsSubject(cm, ObjectThisIsNamedAfter(cm, I))) != 0)
                        thisIsNamedForSomethingWithAPrintedName = true;
                CheckNameForCommaOrQuotes(cm, W, subj);
                if (thisHasAPrintedName == 0)
                    AssertPrintedNames(cm, I, subj, thisIsARoom != 0, thisIsNamedForSomethingWithAPrintedName);
                if (languageOfPlay != DefaultLanguage.Get(cm.Inflections, null))
                {
                    // Assert gender properties for the instance, if the language of play needs them
                    var spec = PropertyInferences.ValueOf(cm, subj, k.PGrammaticalGender);
                    if (spec is not null)
                    {
                        var g = Annotations.ReadInt(spec, CoreModule.ConstantEnumerationAnnot);
                        switch (g)
                        {
                            case Lcon.NeuterGender:
                                if (PropertyPermissions.Grant(cm, subj, k.PNeuter, 1) is not null)
                                    EitherOrProperties.Assert(cm, k.PNeuter, subj, 1, Certainty.LikelyCe);
                                break;
                            case Lcon.MasculineGender:
                                if (PropertyPermissions.Grant(cm, subj, k.PFemale, 1) is not null)
                                    EitherOrProperties.Assert(cm, k.PFemale, subj, 0, Certainty.LikelyCe);
                                break;
                            case Lcon.FeminineGender:
                                if (PropertyPermissions.Grant(cm, subj, k.PFemale, 1) is not null)
                                    EitherOrProperties.Assert(cm, k.PFemale, subj, 1, Certainty.LikelyCe);
                                break;
                        }
                    }
                }
            }
        }
        return 0;
    }

    /// <summary>Upstream's paragraph "Assert the printed name and capitalised short name properties".</summary>
    private static void AssertPrintedNames(CompilerModule cm, Instance I, InferenceSubject? subj, bool thisIsARoom,
        bool thisIsNamedForSomethingWithAPrintedName)
    {
        var k = cm.Knowledge;
        var W = Instances.GetNameInPlay(cm, I, 0);
        if (Wordings.Empty(W))
        {
            var kk = Instances.ToKind(cm, I);
            W = KindsBehaviour.GetNameInPlay(cm.Kinds, kk, false, Projects.GetLanguageOfPlay(Task.Project(cm)));
        }
        var beginsWithLowerCase = false;
        if (Wordings.Nonempty(W))
        {
            var p = cm.Words.Lexer.WordRawText(Wordings.FirstWn(W));
            if (Characters.IsLower(p[0])) beginsWithLowerCase = true;
        }
        // Assert the printed name property
        {
            InterName? faux = null;
            var textualValue = Str.New();
            if (thisIsNamedForSomethingWithAPrintedName)
                faux = ShortNames.InameForShortNameFn(cm, I, subj, 0);
            else
                ComposeWordsToI6NamingText(cm, textualValue, W, 0, thisIsARoom ? 0 : 1);
            if (faux is not null)
                ValueProperties.Assert(cm, k.PPrintedName, subj, Rvalues.FromIname(cm, faux), Certainty.CertainCe);
            else
                ValueProperties.Assert(cm, k.PPrintedName, subj,
                    Rvalues.FromUnescapedWording(cm, cm.Words.Feeds.FeedText(textualValue)), Certainty.CertainCe);
        }
        // Assert the capitalised short name property
        {
            InterName? faux = null;
            var setCsn = true;
            var textualValue = Str.New();
            if (thisIsNamedForSomethingWithAPrintedName)
            {
                faux = ShortNames.InameForShortNameFn(cm, I, subj, 1);
            }
            else
            {
                if (PropertyInferences.EitherOrState(cm, subj, k.PProperNamed) > 0 && beginsWithLowerCase)
                    ComposeWordsToI6NamingText(cm, textualValue, W, 1, thisIsARoom ? 0 : 1);
                else setCsn = false;
            }
            if (setCsn)
            {
                var prn = ShortNames.CapShortNameProperty(cm);
                if (faux is not null)
                    ValueProperties.Assert(cm, prn, subj, Rvalues.FromIname(cm, faux), Certainty.CertainCe);
                else
                    ValueProperties.Assert(cm, prn, subj,
                        Rvalues.FromUnescapedWording(cm, cm.Words.Feeds.FeedText(textualValue)), Certainty.CertainCe);
            }
        }
    }

    public static int LookForPrintedName(CompilerModule cm, InferenceSubject? subj)
    {
        for (var check = subj; check is not null; check = InferenceSubjects.NarrowestBroaderSubject(cm, check))
        {
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, check, cm.Knowledge.PropertyInf))
                if (Inferences.DuringStage(cm, inf) == 0)
                    if (PropertyInferences.GetProperty(cm, inf) == cm.Knowledge.PPrintedName)
                        return 1;
        }
        return 0;
    }

    public static void ComposeWordsToI6NamingText(CompilerModule cm, TextStream? OUT, Wording W, int cap, int yourFlag)
    {
        var f = cm.Foundation;
        f.WriteTo(OUT, "\"");
        if (Wordings.Nonempty(W))
        {
            for (var j = W.First; j <= W.Last; j++)
            {
                var yourHere = cm.Words.Preform.ParseNtAgainstWordRange(
                    cm.Linguistics.Nonterminals.PossessiveSecondPerson, Wordings.OneWord(j)) != 0;
                var p = cm.Words.Lexer.WordRawText(j);
                if (cap != 0)
                {
                    if (j == Wordings.FirstWn(W) && yourHere && yourFlag != 0)
                    {
                        Streams.PutC(Characters.ToUpper(p[0]), OUT);
                        TranscodeText.FromWideString(cm, OUT, p + 1, ValuesModule.CtRaw);
                    }
                    else if (j == Wordings.FirstWn(W))
                    {
                        TranscodeText.FromWideString(cm, OUT, p, ValuesModule.CtRaw + ValuesModule.CtCapitalise);
                    }
                    else
                    {
                        TranscodeText.FromWideString(cm, OUT, p, ValuesModule.CtRaw);
                    }
                }
                else
                {
                    if (j == Wordings.FirstWn(W) && yourHere && yourFlag != 0)
                    {
                        Streams.PutC(Characters.ToLower(p[0]), OUT);
                        TranscodeText.FromWideString(cm, OUT, p + 1, ValuesModule.CtRaw);
                    }
                    else TranscodeText.FromWideString(cm, OUT, p, ValuesModule.CtRaw);
                }
                if (j < Wordings.LastWn(W)) f.WriteTo(OUT, " ");
            }
        }
        else
        {
            if (cap != 0) f.WriteTo(OUT, "Object");
            else f.WriteTo(OUT, "object");
        }
        f.WriteTo(OUT, "\"");
    }

    public static int AdaptivePerson(CompilerModule cm, InformLanguage? L)
    {
        var C = AdaptiveCombination(cm, L);
        if (C < 0) return -1;
        return C % Lcon.NoKnownPersons;
    }

    public static int AdaptiveNumber(CompilerModule cm, InformLanguage? L)
    {
        var C = AdaptiveCombination(cm, L);
        if (C < 0) return -1;
        return C / Lcon.NoKnownPersons;
    }

    private static readonly ObjectAnnotation<Instance> ConstantInstance = new(CoreModule.ConstantInstanceAnnot);

    public static int AdaptiveCombination(CompilerModule cm, InformLanguage? L)
    {
        if (L!.AdaptivePerson >= 0) return L.AdaptivePerson;
        if (L.AdaptivePerson == -1 && cm.Knowledge.PAdaptiveTextViewpoint is not null)
        {
            var I = (Instance?)L.NlInstance;
            var val = PropertyInferences.ValueOf(cm, Instances.AsSubject(cm, I), cm.Knowledge.PAdaptiveTextViewpoint);
            if (Node.Is(val, (uint)CoreModule.ConstantNt))
            {
                var V = ConstantInstance.Get(val);
                L.AdaptivePerson = Instances.GetNumericalValue(cm, V) - 1;
            }
        }
        return L.AdaptivePerson;
    }
}
