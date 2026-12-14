// Ported from Inform 7, knowledge module: Chapter 5/The Model World.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public const int WorldStageI = 1; // WORLD_STAGE_I
    public const int WorldStageIi = 2; // WORLD_STAGE_II
    public const int WorldStageIii = 3; // WORLD_STAGE_III
    public const int WorldStageIv = 4; // WORLD_STAGE_IV
    public const int WorldStageV = 5; // WORLD_STAGE_V
    public int CurrentModelWorldStage; // current_model_world_stage
}

public static partial class World
{
    private const string Section = "Chapter 5/The Model World.w";

    public static void AskPluginsAtStage(CompilerModule cm, int S)
    {
        if (S != cm.Knowledge.CurrentModelWorldStage + 1) InternalErrorException.Raise("Stage mistimed", "inform7/knowledge-module/Chapter 5/The Model World.w", 22);
        cm.Knowledge.CurrentModelWorldStage = S;
        PluginCalls.CompleteModel(cm, S);
    }

    public static int CurrentBuildingStage(CompilerModule cm) => cm.Knowledge.CurrentModelWorldStage;

    public static void DeduceObjectInstanceKinds(CompilerModule cm) => AskPluginsAtStage(cm, KnowledgeModule.WorldStageI);

    public static void StagesIIAndIII(CompilerModule cm)
    {
        var mem = cm.Foundation.Memory;
        foreach (var infs in mem.LoopOver<InferenceSubject>())
        {
            InferenceSubjects.CompleteModel(cm, infs);
            PropertiesAppearance.Reallocate(cm, infs);
        }
        foreach (var infs in mem.LoopOver<InferenceSubject>())
            AssertionsImplications.ConsiderAll(cm, infs);
        AskPluginsAtStage(cm, KnowledgeModule.WorldStageIi);
        AskPluginsAtStage(cm, KnowledgeModule.WorldStageIii);
        foreach (var set in mem.LoopOver<AdditionalPropertySet>())
        {
            var O = set.OwnerName;
            var W = cm.Words.Feeds.FeedText(O);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0)
            {
                var K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                if (set.Properties is not null)
                    foreach (var ap in set.Properties)
                    {
                        Property? P;
                        if (ap.Attr) P = EitherOrProperties.NewNameless(cm, ap.PropertyName);
                        else P = ValueProperties.NewNameless(cm, ap.PropertyName, cm.Kinds.KValue);
                        var val = InterValuePairs.NumberFromI6Notation(ap.ValueText, out _);
                        if (InterValuePairs.IsUndef(val))
                        {
                            PM.QuoteStream(cm.Problems, 1, O);
                            PM.QuoteStream(cm.Problems, 2, ap.PropertyName);
                            PM.QuoteStream(cm.Problems, 3, ap.ValueText);
                            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                                KnowledgeSigils.P("Untestable", Section, 85));
                            PM.IssueProblemSegment(cm.Problems,
                                "A Neptune file inside one of the kits you're using says " +
                                "that the kind '%1' should have the Inter-level property '%2' " +
                                "set to '%3', but I can't read that value.");
                            PM.IssueProblemEnd(cm.Problems);
                        }
                        var V = (int)InterValuePairs.ToNumber(val);
                        if (ap.Attr)
                        {
                            var parity = 1;
                            if (V == 0) parity = 0;
                            EitherOrProperties.Assert(cm, P, KindSubjects.FromKind(cm, K), parity, Certainty.LikelyCe);
                        }
                        else
                        {
                            var R = Rvalues.FromInt(cm, V, Wordings.EmptyWording);
                            ValueProperties.Assert(cm, P, KindSubjects.FromKind(cm, K), R, Certainty.CertainCe);
                        }
                    }
            }
            else
            {
                PM.QuoteStream(cm.Problems, 1, O);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("Untestable", Section, 104));
                PM.IssueProblemSegment(cm.Problems,
                    "A Neptune file inside one of the kits you're using says " +
                    "that the kind '%1' should have certain Inter-level properties, " +
                    "but no such kind seems to exist.");
                PM.IssueProblemEnd(cm.Problems);
            }
        }
    }

    public static void StageIV(CompilerModule cm)
    {
        var k = cm.Knowledge;
        foreach (var infs in cm.Foundation.Memory.LoopOver<InferenceSubject>())
        {
            InferenceSubjects.CheckModel(cm, infs);
            // Check that properties are permitted
            foreach (var inf in Inferences.KnowledgeLoop(cm, infs, k.PropertyInf))
            {
                var prn = PropertyInferences.GetProperty(cm, inf);
                if (Wordings.Nonempty(prn!.Name))
                    if (PropertyPermissions.Find(cm, infs, prn, 1) is null)
                        CoreStandardProblems.InferenceProblem(cm,
                            KnowledgeSigils.P("PM_PropertyNotPermitted", Section, 158),
                            infs, inf, "is not allowed to exist",
                            "because you haven't said it is. What properties something can " +
                            "have depends on what kind of thing it is: see the Index for " +
                            "details.");
            }
            // Check that properties are not in contradiction with those of broader subjects
            foreach (var narrow in Inferences.KnowledgeLoop(cm, infs, k.PropertyInf))
            {
                if (Inferences.DuringStage(cm, narrow) == 0)
                {
                    var prn = PropertyInferences.GetProperty(cm, narrow);
                    var sign = 1;
                    if (Inferences.GetCertainty(cm, narrow) < 0) sign = -1;
                    CheckAgainstWiderInferences(cm, infs, narrow, prn, sign);
                    if (Properties.IsEitherOr(cm, prn) != 0 && EitherOrProperties.GetNegation(cm, prn) is not null)
                    {
                        prn = EitherOrProperties.GetNegation(cm, prn);
                        sign = -sign;
                        CheckAgainstWiderInferences(cm, infs, narrow, prn, sign);
                    }
                }
            }
            // Check that relations relate the right kinds
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, infs, k.RelationInf))
            {
                var bp = RelationSubjects.ToBp(cm, infs);
                InferenceSubject? leftInfs = null;
                InferenceSubject? rightInfs = null;
                RelationInferences.GetTermSubjects(cm, inf, ref leftInfs, ref rightInfs);
                var leftInstance = InstanceSubjects.ToInstance(cm, leftInfs);
                var rightInstance = InstanceSubjects.ToInstance(cm, rightInfs);
                var leftKind = Instances.ToKind(cm, leftInstance);
                var rightKind = Instances.ToKind(cm, rightInstance);
                var leftNeededKind = BinaryPredicates.TermKind(cm.Calculus, bp, 0);
                var rightNeededKind = BinaryPredicates.TermKind(cm.Calculus, bp, 1);
                if (leftInstance is not null && !KindsK.ConformsTo(cm.Kinds, leftKind, leftNeededKind))
                {
                    cm.Syntax.CurrentSentence = Inferences.WhereInferred(cm, inf);
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteObject(cm, 2, leftInstance);
                    CoreProblems.QuoteKind(cm, 3, leftKind);
                    CoreProblems.QuoteKind(cm, 4, leftNeededKind);
                    CoreProblems.QuoteKind(cm, 5, rightNeededKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_LateLeftTermWrongKind", Section, 270));
                    PM.IssueProblemSegment(cm.Problems,
                        "You wrote %1, but I think the kind of %2 is %3, and not %4, " +
                        "which is what this relationship would need it to be. (It " +
                        "relates %4 to %5.)");
                    PM.IssueProblemEnd(cm.Problems);
                }
                if (rightInstance is not null && !KindsK.ConformsTo(cm.Kinds, rightKind, rightNeededKind))
                {
                    cm.Syntax.CurrentSentence = Inferences.WhereInferred(cm, inf);
                    PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    CoreProblems.QuoteObject(cm, 2, rightInstance);
                    CoreProblems.QuoteKind(cm, 3, rightKind);
                    CoreProblems.QuoteKind(cm, 4, leftNeededKind);
                    CoreProblems.QuoteKind(cm, 5, rightNeededKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_LateRightTermWrongKind", Section, 285));
                    PM.IssueProblemSegment(cm.Problems,
                        "You wrote %1, but I think the kind of %2 is %3, and not %5, " +
                        "which is what this relationship would need it to be. (It " +
                        "relates %4 to %5.)");
                    PM.IssueProblemEnd(cm.Problems);
                }
            }
        }
        AskPluginsAtStage(cm, KnowledgeModule.WorldStageIv);
    }

    /// <summary>Upstream's paragraph "Look for clashes concerning this property from wider inferences".</summary>
    private static void CheckAgainstWiderInferences(CompilerModule cm, InferenceSubject infs, Inference narrow, Property? prn, int sign)
    {
        var boss = InferenceSubjects.NarrowestBroaderSubject(cm, infs);
        while (boss is not null)
        {
            foreach (var wide in Inferences.KnowledgeLoop(cm, boss, cm.Knowledge.PropertyInf))
                if (Inferences.DuringStage(cm, wide) == 0)
                    if (prn == PropertyInferences.GetProperty(cm, wide))
                    {
                        // Check that these differently scoped inferences do not clash
                        var abcw = Inferences.GetCertainty(cm, wide);
                        if (abcw < 0) abcw = -abcw;
                        if (abcw == Certainty.CertainCe)
                        {
                            var clash = false;
                            var wideSign = 1;
                            if (Inferences.GetCertainty(cm, wide) < 0) wideSign = -1;
                            if (Properties.IsEitherOr(cm, prn) == 0)
                            {
                                var narrowVal = PropertyInferences.GetValue(cm, narrow);
                                var wideVal = PropertyInferences.GetValue(cm, wide);
                                if (Rvalues.CompareCONSTANT(cm, narrowVal, wideVal) == 0)
                                {
                                    cm.Foundation.Log("Clash of $P and $P\n  $I\n  $I\n",
                                        narrowVal, wideVal, narrow, wide);
                                    clash = true;
                                }
                            }
                            if (sign != wideSign) clash = !clash;
                            if (clash)
                            {
                                var abcn = Inferences.GetCertainty(cm, narrow);
                                if (abcn < 0) abcn = -abcn;
                                if (abcn == Certainty.CertainCe)
                                {
                                    cm.Foundation.Log("Checking infs $j compatible with infs $j for property $Y:\n  $I\n  $I\n",
                                        infs, boss, prn, narrow, wide);
                                    CoreStandardProblems.InfsContradictionProblem(cm,
                                        KnowledgeSigils.P("PM_InstanceContradiction", Section, 233),
                                        Inferences.WhereInferred(cm, narrow), Inferences.WhereInferred(cm, wide), infs,
                                        "therefore has to have two contradictory states of the same property at once",
                                        "which is impossible. When a kind's definition says that something is 'always' " +
                                        "true, there is no way to override that for particular things of the kind.");
                                }
                                else
                                    Inferences.RenderImpossible(cm, narrow);
                            }
                        }
                    }
            boss = InferenceSubjects.NarrowestBroaderSubject(cm, boss);
        }
    }

    public static void StageV(CompilerModule cm) => AskPluginsAtStage(cm, KnowledgeModule.WorldStageV);
}
