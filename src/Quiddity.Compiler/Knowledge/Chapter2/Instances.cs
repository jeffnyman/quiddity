// Ported from Inform 7, knowledge module: Chapter 2/Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>instance</c>.</summary>
public sealed class Instance : Allocated
{
    public Noun? AsNoun;
    public Adjective? AsAdjective;
    public InferenceSubject? AsSubject;
    public ParseNode? CreatingSentence;
    public ParseNode? WhereKindIsSet;
    public int EnumerationIndex;
    public InstanceCompilationData CompilationData = new();
}

public sealed partial class KnowledgeModule
{
    public const int NoGrammaticalGenders = 3; // NO_GRAMMATICAL_GENDERS
    public Instance? LatestInstance; // latest_instance
    public int NoGgsRecorded; // no_ggs_recorded
    public Instance?[] GrammaticalGenders = new Instance?[3]; // grammatical_genders
}

public static partial class Instances
{
    private const string Section = "Chapter 2/Instances.w";

    /// <summary>Upstream's <c>LOOP_OVER_INSTANCES(I, K)</c>: the instances of a kind, in creation order.</summary>
    public static IEnumerable<Instance> LoopOverInstances(CompilerModule cm, Kind? K)
    {
        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
            if (OfKind(cm, I, K) != 0) yield return I;
    }

    public static Instance? Latest(CompilerModule cm) => cm.Knowledge.LatestInstance;

    public static Instance? New(CompilerModule cm, Wording W, Kind? K)
    {
        Inferences.ProtectedModelProcedure(cm);
        // Adjust the kind of a new instance
        if (K is null) K = cm.Kinds.KObject;
        if (cm.Kinds.KAbstractObject is not null && KindsK.ConformsTo(cm.Kinds, K, cm.Kinds.KAbstractObject))
            K = cm.Kinds.KAbstractObject;
        else
            K = KindsK.Weaken(cm.Kinds, K, cm.Kinds.KObject);
        var I = cm.Foundation.Memory.Create<Instance>();
        // Initialise the instance
        I.CreatingSentence = cm.Syntax.CurrentSentence;
        I.WhereKindIsSet = cm.Syntax.CurrentSentence;
        I.AsAdjective = null;
        I.EnumerationIndex = 0;
        I.AsSubject = InstanceSubjects.New(cm, I, K);
        InstancesPreform.CreateAsNoun(cm, I, K, W);
        SetKind(cm, I, K);
        I.CompilationData = RTInstances.NewCompilationData(cm, I)!;
        // Add the new instance to its enumeration
        if (!KindsBehaviour.IsObject(cm.Kinds, K))
        {
            if (!KindsBehaviour.HasNamedConstantValues(cm.Kinds, K))
                InternalErrorException.Raise("tried to make an instance value for impossible kind", "inform7/knowledge-module/Chapter 2/Instances.w", 114);
            I.EnumerationIndex = KindsBehaviour.NewEnumeratedValue(cm.Kinds, K);
            var cp = Properties.PropertyWithSameNameAs(cm, K);
            if (cp is not null) RegisterAsAdjectivalConstant(cm, I, cp);
        }
        // LOGIF evaluates its arguments only when the aspect is on, and finding the iname has side effects
        if (cm.Foundation.DebuggingLog.AspectSwitchedOn(ValuesModule.ObjectCreationsDa))
            cm.Foundation.Log("Created instance: $O (kind %u) (inter %n)\n", I, K, RTInstances.ValueIname(cm, I));
        cm.Knowledge.LatestInstance = I;
        PluginCalls.NewNamedInstanceNotify(cm, I);
        if (KindsK.Eq(K, cm.Kinds.KGrammaticalGender)) NewGrammatical(cm, I);
        AssertionsAssemblies.SatisfiesGeneralisations(cm, I.AsSubject);
        return I;
    }

    public static Wording GetName(CompilerModule cm, Instance? I, int plural)
    {
        if (I is null || I.AsNoun is null) return Wordings.EmptyWording;
        return Nouns.Nominative(cm.Linguistics, I.AsNoun, plural != 0);
    }

    public static Wording GetNameInPlay(CompilerModule cm, Instance? I, int plural)
    {
        if (I is null || I.AsNoun is null) return Wordings.EmptyWording;
        return Nouns.NominativeInLanguage(cm.Linguistics, I.AsNoun, plural != 0,
            Projects.GetLanguageOfPlay(Task.Project(cm)));
    }

    public static Noun? GetNoun(CompilerModule cm, Instance? I) => I!.AsNoun;

    public static int GetNumericalValue(CompilerModule cm, Instance? I) => I!.EnumerationIndex;

    public static void WriteName(CompilerModule cm, TextStream? OUT, Instance? I)
    {
        var f = cm.Foundation;
        var W = GetNameInPlay(cm, I, 0);
        if (Wordings.Nonempty(W))
        {
            f.WriteTo(OUT, "%+W", W);
        }
        else
        {
            var K = ToKind(cm, I);
            W = KindsBehaviour.GetNameInPlay(cm.Kinds, K, false, Projects.GetLanguageOfPlay(Task.Project(cm)));
            if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%+W", W);
            else f.WriteTo(OUT, "nameless");
        }
    }

    public static InferenceSubject? AsSubject(CompilerModule cm, Instance? I) => I?.AsSubject;

    public static Adjective? AsAdjective(CompilerModule cm, Instance? I) => I?.AsAdjective;

    public static ParseNode? GetCreatingSentence(CompilerModule cm, Instance? I) => I?.CreatingSentence;

    public static SourceFile? GetCreatingFile(CompilerModule cm, Instance? I)
    {
        if (I is null) return null;
        return cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(I.CreatingSentence)));
    }

    public static void MakeKindCoincident(CompilerModule cm, Kind? K, Property? P)
    {
        Properties.MarkKindAsHavingSameNameAs(cm, K, P);
        UpdateAdjectivalForms(cm, P);
        if (KindsK.Eq(K, cm.Kinds.KGrammaticalGender)) cm.Knowledge.PGrammaticalGender = P;
    }

    public static void UpdateAdjectivalForms(CompilerModule cm, Property? P)
    {
        if (Properties.IsEitherOr(cm, P) == 1) return;
        var K = ValueProperties.Kind(cm, P);
        if (P == Properties.PropertyWithSameNameAs(cm, K))
            foreach (var I in LoopOverInstances(cm, K))
                RegisterAsAdjectivalConstant(cm, I, P);
    }

    public static void RegisterAsAdjectivalConstant(CompilerModule cm, Instance? I, Property? P)
    {
        var L = Properties.GetPermissions(cm, P);
        if (L is null) return;
        for (var i = 0; i < L.Count; i++)
        {
            var infs = PropertyPermissions.GetSubject(cm, L[i]);
            InferenceSubjects.MakeAdjConstDomain(cm, infs, I, P);
        }
    }

    public static Kind? ToKind(CompilerModule cm, Instance? I)
    {
        if (I is null) return null;
        var inheritsFrom = InferenceSubjects.NarrowestBroaderSubject(cm, I.AsSubject);
        return KindSubjects.ToKind(cm, inheritsFrom);
    }

    public static int OfKind(CompilerModule cm, Instance? I, Kind? match)
    {
        if (I is null || match is null) return 0;
        return KindsK.ConformsTo(cm.Kinds, ToKind(cm, I), match) ? 1 : 0;
    }

    public static void SetKind(CompilerModule cm, Instance? I, Kind? @new)
    {
        Inferences.ProtectedModelProcedure(cm);
        if (I is null)
        {
            cm.Foundation.Log("Tried to set kind to %u\n", @new);
            InternalErrorException.Raise("Tried to set the kind of a null object", "inform7/knowledge-module/Chapter 2/Instances.w", 263);
        }
        var existing = ToKind(cm, I);
        var m = KindsK.Compatible(cm.Kinds, existing, @new);
        if (m == KindsK.AlwaysMatch) return;
        if (m == KindsK.NeverMatch)
        {
            cm.Foundation.Log("Tried to set kind of $O (existing %u) to %u\n", I, existing, @new);
            // Issue a problem message for impossible kind change
            var current = cm.Syntax.CurrentSentence;
            if (current != I!.WhereKindIsSet)
            {
                PM.QuoteSource(cm.Problems, 1, current);
                PM.QuoteSource(cm.Problems, 2, I.WhereKindIsSet);
                CoreProblems.QuoteKind(cm, 3, @new);
                CoreProblems.QuoteKind(cm, 4, existing);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_KindsIncompatible", Section, 286));
                PM.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but that seems to contradict %2, as %3 and %4 " +
                    "are incompatible. (If %3 were a kind of %4 or vice versa " +
                    "there'd be no problem, but they aren't.)");
                PM.IssueProblemEnd(cm.Problems);
            }
            else
            {
                PM.QuoteSource(cm.Problems, 1, current);
                CoreProblems.QuoteObject(cm, 2, I);
                CoreProblems.QuoteKind(cm, 3, @new);
                CoreProblems.QuoteKind(cm, 4, existing);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("BelievedImpossible", Section, 297));
                PM.IssueProblemSegment(cm.Problems,
                    "You wrote %1, which made me think the kind of %2 was %4, " +
                    "but for other reasons I now think it ought to be %3, and those " +
                    "are incompatible. (If %3 were a kind of %4 or vice versa " +
                    "there'd be no problem, but they aren't.)");
                PM.IssueProblemEnd(cm.Problems);
            }
            return;
        }
        PluginCalls.SetKindNotify(cm, I, @new);
        InferenceSubjects.FallsWithin(cm, I!.AsSubject, KindSubjects.FromKind(cm, @new));
        AssertionsAssemblies.SatisfiesGeneralisations(cm, I.AsSubject);
        I.WhereKindIsSet = cm.Syntax.CurrentSentence;
        cm.Foundation.LogIf(cm.Kinds.KindChangesDA, "Setting kind of $O to %u\n", I, @new);
    }

    public static ParseNode? GetKindSetSentence(CompilerModule cm, Instance? I) => I!.WhereKindIsSet;

    public static int Count(CompilerModule cm, Kind? K)
    {
        var c = 0;
        foreach (var _ in LoopOverInstances(cm, K)) c++;
        return c;
    }

    public static Instance? Grammatical(CompilerModule cm, int g)
    {
        if (cm.Knowledge.NoGgsRecorded != KnowledgeModule.NoGrammaticalGenders) return null;
        return cm.Knowledge.GrammaticalGenders[g - 1];
    }

    public static void NewGrammatical(CompilerModule cm, Instance? I)
    {
        if (cm.Knowledge.NoGgsRecorded < KnowledgeModule.NoGrammaticalGenders)
            cm.Knowledge.GrammaticalGenders[cm.Knowledge.NoGgsRecorded++] = I;
    }

    public static void MakeInstancesFromNeptune(CompilerModule cm)
    {
        foreach (var kc in cm.Foundation.Memory.LoopOver<KindConstructor>())
        {
            var L = KindConstructors.Instances(kc);
            if (L is null) continue;
            var currentVal = 0;
            int highestVal = 0;
            var highestSet = false;
            foreach (var kci in L)
            {
                if (kci.ValueSpecified)
                {
                    currentVal = kci.Value;
                    if (!highestSet || currentVal > highestVal)
                    {
                        highestVal = currentVal;
                        highestSet = true;
                    }
                }
            }
            foreach (var kci in L)
            {
                var W = cm.Words.Feeds.FeedText(kci.NaturalLanguageName);
                var K = KindsK.BaseConstruction(cm.Kinds, kc);
                var prop = PropositionsAbstract.ToCreateSomething(cm, K, W);
                Assert.True(cm, prop, Certainty.CertainCe);
                var I = Latest(cm);
                if (kci.ValueSpecified)
                {
                    currentVal = kci.Value;
                }
                else
                {
                    highestVal++;
                    currentVal = highestVal;
                }
                RTKindConstructors.SetExplicitRuntimeInstanceValue(cm, K, I, currentVal);
                RTInstances.SetTranslation(cm, I, kci.Identifier);
            }
        }
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.InstanceOfNonObject, W) != 0)
        {
            var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
            var N = Str.New();
            cm.Foundation.WriteTo(N, "%N", Wordings.FirstWn(Node.GetText(p2)));
            RTInstances.SetAccessibilityName(cm, I, N);
        }
        else
        {
            cm.Foundation.Log("Tried %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_TranslatesNonInstance", Section, 400),
                "this is not the name of an instance of a kind of value",
                "so cannot be translated.");
        }
    }

    /// <summary>Upstream's <c>Instances::log</c>, the <c>$O</c> logger.</summary>
    public static void Log(CompilerModule cm, Instance? I) => Write(cm, cm.Foundation.DebugLog, I);

    public static void Write(CompilerModule cm, TextStream? OUT, Instance? I)
    {
        var f = cm.Foundation;
        if (I is null) { f.WriteTo(OUT, "<null instance>"); return; }
        if (!Streams.I6EscapesEnabled(f.DebugLog)) f.WriteTo(OUT, "I%d", I.AllocationId);
        Nouns.Write(cm.Linguistics, OUT, I.AsNoun);
        if (!KindsBehaviour.IsObject(cm.Kinds, ToKind(cm, I)))
        {
            f.WriteTo(OUT, "[");
            KindsTextual.Write(cm.Kinds, OUT, ToKind(cm, I));
            f.WriteTo(OUT, "]");
        }
    }

    /// <summary>
    /// Upstream's <c>Instances::writer</c>, the <c>%I</c> escape: the format string's
    /// first character is the modifier (<c>+</c>, <c>-</c> or <c>~</c>), or <c>I</c> itself.
    /// </summary>
    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, object? vI)
    {
        var f = cm.Foundation;
        var I = (Instance?)vI;
        if (I is null) { f.WriteTo(OUT, "nothing"); return; }
        switch (formatString![0])
        {
            case 'I':
            case '+':
                {
                    var W = GetName(cm, I, 0);
                    if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%+W", W);
                    else
                    {
                        f.WriteTo(OUT, "nameless ");
                        var K = ToKind(cm, I);
                        W = KindsBehaviour.GetName(cm.Kinds, K, false);
                        if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%+W", W);
                    }
                    break;
                }
            case '-':
                {
                    var W = GetName(cm, I, 0);
                    if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%W", W);
                    else
                    {
                        f.WriteTo(OUT, "nameless ");
                        var K = ToKind(cm, I);
                        W = KindsBehaviour.GetName(cm.Kinds, K, false);
                        if (Wordings.Nonempty(W)) f.WriteTo(OUT, "%W", W);
                    }
                    break;
                }
            case '~':
                {
                    var N = RTInstances.ValueIname(cm, I);
                    if (Str.Len(NounIdentifiers.Identifier(cm, I.AsNoun)) > 0)
                        f.WriteTo(OUT, "%S", NounIdentifiers.Identifier(cm, I.AsNoun));
                    else f.WriteTo(OUT, "%n", N);
                    break;
                }
            default: InternalErrorException.Raise("bad %I modifier", "inform7/knowledge-module/Chapter 2/Instances.w", 441); break;
        }
    }
}
