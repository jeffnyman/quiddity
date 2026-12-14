// Ported from Inform 7, assertions module: Chapter 5/Rule Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rule_family_data</c>.</summary>
public sealed class RuleFamilyData : Allocated
{
    public Wording UsagePreamble;
    public Wording PrunedStem;
    public Wording ConstantName;
    public Wording PrewhileApplicability;
    public Wording Applicability;
    public Wording Whenwhile;
    public ParseNode? DuringSpec;
    public int NotInRulebook;
    public Rule? Defines;
    public Rulebook? OwningRulebook;
    public int OwningRulebookPlacement;
    public int PermitAllOutcomes;
    public object?[] FeatureRfd = new object?[32];
}

public sealed partial class AssertionsModule
{
    public const int TraverseForRuleFilingSmft = 5; // TRAVERSE_FOR_RULE_FILING_SMFT

    public ImperativeDefnFamily? RuleIdf; // rule_idf
    public int NapProblemExplained; // NAP_problem_explained
    public int IssuingAnlProblem; // issuing_ANL_problem
    public int DefectiveAnlClauses; // defective_ANL_clauses
}

public sealed partial class AssertionsNonterminals
{
    private int RulePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: case 5: NamelessRule(cm); x = 0; break;
            case 2: case 6: UnarticledRule(cm); x = 0; break;
            case 3: case 7: PluralisedRule(cm); x = 0; break;
            case 4: x = 2; break;
            case 8: x = 3; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static void NamelessRule(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_NamelessRule", 112),
            "there are many rules in Inform",
            "so you need to give a name: 'this is the abolish dancing rule', say, " +
            "not just 'this is the rule'.");

    private static void UnarticledRule(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_UnarticledRule", 119),
            "a rule must be given a definite name",
            "which begins with 'the', just to emphasise that it is the only one " +
            "with this name: 'this is the promote dancing rule', say, not just " +
            "'this is promote dancing rule'.");

    private static void PluralisedRule(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_PluralisedRule", 127),
            "a rule must be given a definite name ending in 'rule' not 'rules'",
            "since the plural is only used for rulebooks, which can of course " +
            "contain many rules at once.");

    private int RulePreambleFineC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[2]; break;
            case 1: x = r[1]; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulePreambleFinerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 0; break;
            case 2: x = 2; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookStemEmbellishedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RulebookBudC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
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

    private const string BadPreambleStart =
        "The punctuation makes me think %1 should be a definition of a phrase or a rule, " +
        "but it doesn't begin as it should, with either 'To' (e.g. 'To flood the riverplain:'), " +
        "'Definition:', a name for a rule (e.g. 'This is the devilishly cunning rule:'), " +
        "'At' plus a time (e.g. 'At 11:12 PM:' or 'At the time when the clock chimes:') or " +
        "the name of a rulebook. %P";

    private int UnrecognisedRuleStemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
            case 1:
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_BadRulePreambleFinal", 200));
                Pb.IssueProblemSegment(cm.Problems, BadPreambleStart +
                    "I notice you began with the word 'Final'. Possibly you meant to use the word 'Last'? " +
                    "Inform allows rules to be placed at the end of rulebooks with wording like " +
                    "'Last every turn rule'.");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            case 2:
            case 3:
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_BadRulePreambleWhenStarts", 214));
                Pb.IssueProblemSegment(cm.Problems, BadPreambleStart +
                    "I wonder if you were trying to talk about a scene here? If S is a scene name, then " +
                    "'When S begins' or 'When S ends' are legal, but not 'When S starts' or 'When S finishes'.");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            case 4:
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_BadRulePreambleWhen", 227));
                Pb.IssueProblemSegment(cm.Problems, BadPreambleStart +
                    "Perhaps you meant to say that something would only happen when some condition held. " +
                    "Inform often allows this, but the 'when...' part tends to be at the end, not up " +
                    "front - for instance, 'Understand \"blue\" as the deep crevasse when the location " +
                    "is the South Pole.'");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            case 5:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_BadRulePreamble", 241),
                    "the punctuation here ':' makes me think this should be a definition of a phrase " +
                    "and it doesn't begin as it should",
                    "with either 'To' (e.g. 'To flood the riverplain:'), 'Definition:', a name for a " +
                    "rule (e.g. 'This is the devilishly cunning rule:'), 'At' plus a time (e.g. 'At " +
                    "11:12 PM:' or 'At the time when the clock chimes') or the name of a rulebook, " +
                    "possibly followed by some description of the action or value to apply to (e.g. " +
                    "'Instead of taking something:' or 'Every turn:').");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ParametricProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_WhenThePlay", 725),
                    "there's no scene called 'the play'",
                    "so I think you need to remove 'the' - Inform has two special rulebooks, 'When " +
                    "play begins' and 'When play ends', and I think you probably mean to refer to " +
                    "one of those.");
                break;
            case 1:
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_BadParameter", 732));
                Pb.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but the description of the thing(s) to which the rule applies ('%2') " +
                    "did not make sense. This is %3 based rulebook, so that should have described %3.");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionProblemDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_NonActionInPresenceOf", 748));
                Pb.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but 'in the presence of...' is a clause which can only be used to " +
                    "talk about an action: so, for instance, 'waiting in the presence of...' is needed. " +
                    "This problem arises especially with 'every turn' rules, where 'every turn in the " +
                    "presence of...' looks plausible but doesn't work. This could be fixed by writing " +
                    "'Every turn doing something in the presence of...', but a neater solution talks " +
                    "about the current situation instead: 'Every turn when the player can see...'.");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            case 1:
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), RuleFamily.P("PM_NonActionIn", 759));
                Pb.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but 'in...' used in this way should really belong to an action: for " +
                    "instance, 'Before waiting in the Library'. Rules like 'Every turn in the Library' " +
                    "don't work, because 'every turn' is not an action; what's wanted is 'Every turn " +
                    "when in the Library'.");
                Pb.IssueProblemEnd(cm.Problems);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionWhenDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1: x = 2; break;
            case 2: x = 3; break;
            case 3: x = 4; break;
            case 4: x = 5; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlInnerDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] + r[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlTailDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int AnlEntryDiagnosisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var a = cm.Assertions;
        switch (r[0])
        {
            case 0:
                if ((a.IssuingAnlProblem != 0) && (!cm.Words.Preform.PreformLookaheadMode))
                {
                    a.DefectiveAnlClauses++;
                    Pb.QuoteWording(cm.Problems, 4, w);
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, w) == 0)
                    {
                        Pb.IssueProblemSegment(cm.Problems, "'%4' did not make sense; ");
                        return 1;
                    }
                    var ap = (ActionPattern?)cm.Words.Nonterminals.MostRecentResultP;
                    var form = cm.Words.Nonterminals.MostRecentResult;
                    if (APClauses.IsRequest(cm, ap) != 0)
                    {
                        Pb.IssueProblemSegment(cm.Problems,
                            "'%4' would make sense as an action on its own, but 'or' can't " +
                            "be used in combination with 'asking... to try...' actions; ");
                        return 1;
                    }

                    if (ActionPatterns.RefersToPast(cm, ap) != 0)
                    {
                        Pb.IssueProblemSegment(cm.Problems,
                            "'%4' would make sense as an action on its own, but 'or' can't " +
                            "be used in combination with actions with time periods attached; ");
                        return 1;
                    }
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NamedActionPattern, w) != 0)
                    {
                        if (a.NapProblemExplained == 0)
                            Pb.IssueProblemSegment(cm.Problems,
                                "'%4' only made sense as a named kind of action, which can " +
                                "be used on its own but not in an action list; ");
                        else
                            Pb.IssueProblemSegment(cm.Problems,
                                "'%4' is another named kind of action; ");
                        a.NapProblemExplained = 1;
                        return 1;
                    }
                    if (form == IFModule.ActorExpPlayer)
                    {
                        Pb.IssueProblemSegment(cm.Problems,
                            "'%4' would have been okay except for using the word 'trying', " +
                            "which isn't allowed in a list like this; ");
                        return 1;
                    }
                    a.DefectiveAnlClauses--;
                    Pb.IssueProblemSegment(cm.Problems, "'%4' was okay; ");
                }
                x = 1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class RuleFamily
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/Rule Family.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static void CreateFamily(CompilerModule cm)
    {
        var f = ImperativeDefinitionFamilies.New(cm, Str.Literal("rule-idf"), 0)!;
        cm.Assertions.RuleIdf = f;
        f.Methods!.Add(AssertionsModule.IdentifyImpDefnMtid, (ImpDefnMethod)Identify);
        f.Methods.Add(AssertionsModule.AssessImpDefnMtid, (ImpDefnMethod)Assess);
        f.Methods.Add(AssertionsModule.AssessmentCompleteImpDefnMtid, (ImpFamilyMethod)AssessmentComplete);
        f.Methods.Add(AssertionsModule.AllowsRuleOnlyPhrasesImpDefnMtid, (ImpDefnIntMethod)AllowsRuleOnly);
        f.Methods.Add(AssertionsModule.GivenBodyImpDefnMtid, (ImpDefnMethod)GivenBody);
        f.Methods.Add(AssertionsModule.ToRcdImpDefnMtid, (ImpToRcdMethod)ToRcd);
        f.Methods.Add(AssertionsModule.CompileImpDefnMtid, (ImpCompileMethod)Compile);
    }

    public static RuleFamilyData? NewData(CompilerModule cm)
    {
        var rfd = cm.Foundation.Memory.Create<RuleFamilyData>();
        rfd.PrunedStem = Wordings.EmptyWording;
        rfd.ConstantName = Wordings.EmptyWording;
        rfd.UsagePreamble = Wordings.EmptyWording;
        rfd.Applicability = Wordings.EmptyWording;
        rfd.PrewhileApplicability = Wordings.EmptyWording;
        rfd.Whenwhile = Wordings.EmptyWording;
        rfd.DuringSpec = null;
        rfd.NotInRulebook = 0;
        rfd.Defines = null;
        rfd.OwningRulebook = null;
        rfd.OwningRulebookPlacement = AssertionsModule.MiddlePlacement;
        rfd.PermitAllOutcomes = 0;
        for (var i = 0; i < rfd.FeatureRfd.Length; i++) rfd.FeatureRfd[i] = null;
        return rfd;
    }

    private static RuleFamilyData Data(ImperativeDefn id) => (RuleFamilyData)id.FamilySpecificData!;

    public static void Identify(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var W = Node.GetText(id!.At);
        var nt = cm.Assertions.Nonterminals.RulePreamble;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, W) != 0)
        {
            var form = cm.Words.Nonterminals.MostRecentResult;
            id.Family = cm.Assertions.RuleIdf;
            var rfd = NewData(cm)!;

            if (form == 1) rfd.NotInRulebook = 1;
            id.FamilySpecificData = rfd;
            if (form == 1)
            {
                var RW = nt.GetRW(1);
                if (Rules.VetName(cm, RW) != 0)
                {
                    rfd.ConstantName = RW;
                    Rules.Obtain(cm, RW, 1);
                }
            }
            if (form == 2)
            {
                var RW = nt.GetRW(2);
                if (Rules.VetName(cm, RW) != 0)
                {
                    rfd.ConstantName = RW;
                    Rules.Obtain(cm, RW, 1);
                }
            }
            if ((form == 2) || (form == 3)) rfd.UsagePreamble = nt.GetRW(1);

            PluginCalls.NewRuleDefnNotify(cm, id, rfd);
        }
    }

    public static void Assess(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var nts = cm.Assertions.Nonterminals;
        var rfd = Data(id!);
        if (rfd.NotInRulebook == 0)
        {
            var W = rfd.UsagePreamble;
            cm.Words.Preform.ParseNtAgainstWordRange(nts.RulePreambleFine, W);
            var duringSpec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            var hasWhen = cm.Words.Nonterminals.MostRecentResult;
            var parsedRm = Rulebooks.Match(cm)!;
            W = nts.RulePreambleFiner.GetRW(1);
            if (hasWhen == 2)
            {
                cm.Words.Preform.ParseNtAgainstWordRange(nts.UnrecognisedRuleStemDiagnosis, W);
            }
            else
            {
                if (hasWhen != 0) rfd.Whenwhile = nts.RulePreambleFiner.GetRW(2);
                rfd.DuringSpec = duringSpec;
                rfd.OwningRulebook = parsedRm.MatchedRulebook;
                rfd.OwningRulebookPlacement = parsedRm.PlacementRequested;
                if ((parsedRm.ArticleUsed == cm.Linguistics.DefiniteArticle) &&
                    (parsedRm.PlacementRequested == AssertionsModule.MiddlePlacement))
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_RuleWithDefiniteArticle", 287),
                        "a rulebook can contain any number of rules",
                        "so (e.g.) 'the before rule: ...' is disallowed; you should write 'a before " +
                        "rule: ...' instead.");
                {
                    var BUDW = nts.RulebookStemEmbellished.GetRW(1);
                    int b1 = Wordings.FirstWn(BUDW), b2 = Wordings.LastWn(BUDW);
                    if ((b1 == -1) || (b1 > b2))
                    {
                        b1 = parsedRm.MatchFrom + parsedRm.AdvanceWords;
                        b2 = parsedRm.MatchFrom + parsedRm.AdvanceWords - 1;
                    }
                    b2 -= parsedRm.TailWords;
                    BUDW = Wordings.New(b1, b2);

                    var APPW = Wordings.EmptyWording;
                    var bud = nts.RulebookBud;
                    var preform = cm.Words.Preform;

                    if (parsedRm.AdvanceWords != parsedRm.MatchLength)
                    {
                        if (!((preform.ParseNtAgainstWordRange(bud, BUDW) != 0) && (cm.Words.Nonterminals.MostRecentResult == 0)))
                        {
                            BUDW = Wordings.From(BUDW, parsedRm.MatchFrom + parsedRm.MatchLength);
                            if (preform.ParseNtAgainstWordRange(bud, BUDW) != 0)
                            {
                                if (cm.Words.Nonterminals.MostRecentResult != 0) APPW = bud.GetRW(1);
                            }
                            else
                            {
                                APPW = BUDW;
                            }
                        }
                    }
                    else
                    {
                        if (preform.ParseNtAgainstWordRange(bud, BUDW) != 0)
                        {
                            if (cm.Words.Nonterminals.MostRecentResult != 0) APPW = bud.GetRW(1);
                        }
                        else
                        {
                            APPW = BUDW;
                        }
                    }

                    if (preform.ParseNtAgainstWordRange(bud, BUDW) != 0)
                    {
                        if (cm.Words.Nonterminals.MostRecentResult != 0) APPW = bud.GetRW(1);
                    }
                    else if (parsedRm.AdvanceWords != parsedRm.MatchLength)
                    {
                        BUDW = Wordings.From(BUDW, parsedRm.MatchFrom + parsedRm.MatchLength);
                        if (preform.ParseNtAgainstWordRange(bud, BUDW) != 0)
                        {
                            if (cm.Words.Nonterminals.MostRecentResult != 0) APPW = bud.GetRW(1);
                        }
                        else
                        {
                            APPW = BUDW;
                        }
                    }
                    else
                    {
                        APPW = BUDW;
                    }

                    if (Wordings.Nonempty(APPW))
                    {
                        rfd.Applicability = APPW;
                        rfd.PrewhileApplicability = APPW;
                    }
                }
                if ((rfd.OwningRulebook is not null) &&
                    (Rulebooks.RunsDuringActivities(cm, rfd.OwningRulebook) == 0) &&
                    (Rulebooks.ActionFocus(cm, rfd.OwningRulebook) != 0) &&
                    Wordings.Nonempty(rfd.Applicability) &&
                    Wordings.Nonempty(rfd.Whenwhile))
                {
                    rfd.Applicability =
                        Wordings.New(Wordings.FirstWn(rfd.Applicability),
                            Wordings.LastWn(rfd.Whenwhile));
                    rfd.Whenwhile = Wordings.EmptyWording;
                }
            }
            rfd.PrunedStem = W;
        }
    }

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var rfd = Data(id!);
        Rule? R = null;
        {
            var W = Wordings.EmptyWording;
            var explicitly = 0;
            if (Wordings.Nonempty(rfd.ConstantName))
            {
                W = Articles.RemoveThe(cm.Linguistics, rfd.ConstantName);
                explicitly = 1;
            }
            if (Wordings.Nonempty(W)) R = Rules.ByName(cm, W);
            if (R is not null)
            {
                var existingId = Rules.GetImperativeDefinition(cm, R);
                if ((existingId is not null) && (existingId != id))
                {
                    Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Pb.QuoteWording(cm.Problems, 2, W);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_DuplicateRuleName", 417));
                    Pb.IssueProblemSegment(cm.Problems,
                        "You wrote %1, but this would give a name ('%2') to a " +
                        "new rule which already belongs to an existing one.");
                    Pb.IssueProblemEnd(cm.Problems);
                }
            }
            else R = Rules.Obtain(cm, W, explicitly);
            Rules.SetImperativeDefinition(cm, R, id);
            {
                var IX = rfd.Applicability;
                if (Wordings.Nonempty(rfd.Whenwhile))
                {
                    if (Wordings.FirstWn(rfd.Whenwhile) == Wordings.LastWn(rfd.Applicability) + 1)
                    {
                        IX = Wordings.New(Wordings.FirstWn(rfd.Applicability),
                            Wordings.LastWn(rfd.Whenwhile));
                    }
                    else
                    {
                        IX = rfd.Whenwhile;
                    }
                }
                RTRules.SetItalicisedIndexText(cm, R, IX);
            }
        }
        rfd.Defines = R;
        id!.BodyOfDefn!.CompilationData.CompileWithRunTimeDebugging = 1;
        IDTypeData.SetMor(cm, id.BodyOfDefn.TypeData,
            AssertionsModule.DecidesNothingAndReturnsMor, null);
        if (rfd.NotInRulebook != 0) rfd.PermitAllOutcomes = 1;
    }

    public static int OutcomeRestrictionsWaived(CompilerModule cm)
    {
        var idb = ImperativeFunctions.DefnBeingCompiled(cm);
        if (idb is null) return 0;
        var id = idb.HeadOfDefn!;
        if (id.Family != cm.Assertions.RuleIdf) return 0;
        return Data(id).PermitAllOutcomes;
    }

    public static void AssessmentComplete(CompilerModule cm, ImperativeDefnFamily? self)
    {
        foreach (var id in cm.Foundation.Memory.LoopOver<ImperativeDefn>())
            if (id.Family == cm.Assertions.RuleIdf)
            {
                var rfd = Data(id);
                if (rfd.NotInRulebook == 0) Rules.RequestAutomaticPlacement(cm, rfd.Defines);
            }

        var initialProblemCount = cm.Foundation.Errors.ProblemCount;
        RuleBookings.MakeAutomaticPlacements(cm);
        if (initialProblemCount < cm.Foundation.Errors.ProblemCount) return;

        Quiddity.Syntax.SyntaxTree.Traverse(Task.SyntaxTree(cm)!, p => VisitToParsePlacements(cm, p));
    }

    public static void VisitToParsePlacements(CompilerModule cm, ParseNode? p)
    {
        if ((Node.GetType(p) == NodeType.SentenceNt) &&
            (p!.Down is not null) &&
            (Node.GetType(p.Down) == Diagrams.VerbNt))
        {
            cm.Knowledge.PrevailingMood = Annotations.ReadInt(p.Down, cm.Linguistics.Annot.VerbalCertaintyAnnot);
            MajorNodes.TrySpecialMeaning(cm, AssertionsModule.TraverseForRuleFilingSmft, p.Down);
        }
    }

    public static void ToRcd(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id, IdRuntimeContextData? rcd)
    {
        var rfd = Data(id!);
        if (rfd.NotInRulebook == 0)
        {
            if (Wordings.Nonempty(rfd.Applicability))
            {
                if (Rulebooks.ActionFocus(cm, rfd.OwningRulebook) != 0)
                {
                    var saveCs = cm.Syntax.CurrentSentence;
                    ActionRules.SetAp(cm, rcd, ActionPatterns.ParseActionBased(cm, rfd.Applicability));
                    cm.Syntax.CurrentSentence = saveCs;
                    if (ActionRules.GetAp(cm, rcd) is null) BadActionPattern(cm, rfd, rcd);
                }
                else
                {
                    var pk = Rulebooks.GetFocusKind(cm, rfd.OwningRulebook);
                    ActionRules.SetAp(cm, rcd, ActionPatterns.ParseParametric(cm, rfd.Applicability, pk));
                    if (ActionRules.GetAp(cm, rcd) is null)
                    {
                        if (Wordings.Nonempty(rfd.Whenwhile))
                        {
                            var F = Wordings.UpTo(rfd.Applicability, Wordings.LastWn(rfd.Whenwhile));
                            ActionRules.SetAp(cm, rcd, ActionPatterns.ParseParametric(cm, F, pk));
                            if (ActionRules.GetAp(cm, rcd) is not null)
                            {
                                rfd.Applicability = F;
                                rfd.Whenwhile = Wordings.EmptyWording;
                            }
                        }
                    }
                    if (ActionRules.GetAp(cm, rcd) is null)
                    {
                        Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                        Pb.QuoteWording(cm.Problems, 2, rfd.Applicability);
                        CoreProblems.QuoteKind(cm, 3, pk);
                        cm.Words.Preform.ParseNtAgainstWordRange(
                            cm.Assertions.Nonterminals.ParametricProblemDiagnosis, rfd.PrunedStem);
                    }
                }
            }
            if (Wordings.Nonempty(rfd.Whenwhile))
                rcd!.ActivityContext =
                    Wordings.From(rfd.Whenwhile, Wordings.FirstWn(rfd.Whenwhile) + 1);
            if (rfd.DuringSpec is not null) Scenes.SetRcdSpec(cm, rcd, rfd.DuringSpec);
        }
    }

    private static void BadActionPattern(CompilerModule cm, RuleFamilyData rfd, IdRuntimeContextData? rcd)
    {
        var a = cm.Assertions;
        var pm = cm.Problems;
        var papFailureReason = cm.If.PapFailureReason;
        cm.Foundation.Log("Bad action pattern: %W = $A\nPAP failure reason: %d\n",
            rfd.Applicability, ActionRules.GetAp(cm, rcd), papFailureReason);
        Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Pb.QuoteWording(pm, 2, rfd.Applicability);
        if (cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.ActionProblemDiagnosis, rfd.Applicability) == 0)
            switch (papFailureReason)
            {
                case IFModule.MixednounsPapf:
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_APWithDisjunction", 550));
                    Pb.IssueProblemSegment(pm,
                        "You wrote %1, which seems to introduce a rule, but the circumstances ('%2') seem " +
                        "to be too general for me to understand in a single rule. I can understand a " +
                        "choice of actions, in a list such as 'taking or dropping the ball', but there " +
                        "can only be one set of noun(s) supplied. So 'taking the ball or taking the bat' " +
                        "is disallowed. You can get around this by using named actions ('Taking the ball " +
                        "is being mischievous. Taking the bat is being mischievous. Instead of being " +
                        "mischievous...'), or it may be less bother just to write more than one rule.");
                    Pb.IssueProblemEnd(pm);
                    break;
                case IFModule.NoparticiplePapf:
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_APWithNoParticiple", 562));
                    Pb.IssueProblemSegment(pm,
                        "You wrote %1, which seems to introduce a rule taking effect only '%2'. But this " +
                        "does not look like an action, since there is no sign of a participle ending '-ing' " +
                        "(as in 'taking the brick', say) - which makes me think I have badly misunderstood " +
                        "what you intended.");
                    Pb.IssueProblemEnd(pm);
                    break;
                case IFModule.ImmisciblePapf:
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_APWithImmiscible", 571));
                    Pb.IssueProblemSegment(pm,
                        "You wrote %1, which seems to introduce a rule taking effect only '%2'. But this " +
                        "is a combination of actions which cannot be mixed. The only alternatives where " +
                        "'or' is allowed are cases where a choice of actions is given but applying to " +
                        "the same objects in each case. (So 'taking or dropping the CD' is allowed, but " +
                        "'dropping the CD or inserting the CD into the jewel box' is not, because the " +
                        "alternatives there would make different use of objects from each other.)");
                    Pb.IssueProblemEnd(pm);
                    break;
                case IFModule.WhenPapf:
                    {
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_APWithBadWhen", 582));
                        var Q = rfd.Applicability;
                        var diagnosis = 0;
                        var nt = a.Nonterminals.ActionWhenDiagnosis;
                        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, Q) != 0)
                        {
                            if (cm.Words.Nonterminals.MostRecentResult == 1) Q = nt.GetRW(3);
                            else Q = nt.GetRW(2);
                            diagnosis = cm.Words.Nonterminals.MostRecentResult;
                        }
                        Pb.QuoteWording(pm, 2, Q);
                        Pb.QuoteText(pm, 3, "so I am unable to accept this rule.");
                        if (diagnosis == 2)
                        {
                            Pb.QuoteText(pm, 3,
                                "perhaps because 'nothing' tends not to be allowed in Inform conditions? " +
                                "(Whereas 'no thing' is usually allowed.)");
                        }
                        if (diagnosis == 3)
                        {
                            Pb.QuoteText(pm, 3,
                                "perhaps because 'nowhere' tends not to be allowed in Inform conditions? " +
                                "(Whereas 'no room' is usually allowed.)");
                        }
                        Pb.IssueProblemSegment(pm,
                            "You wrote %1, which seems to introduce a rule taking effect only '%2'. But this " +
                            "condition did not make sense, %3");
                        if (diagnosis == 1)
                            Pb.IssueProblemSegment(pm,
                                "%PIt might be worth mentioning that a 'when' condition tacked on to " +
                                "an action like this is not allowed to mention or use 'called' values.");
                        if (diagnosis == 4)
                            Pb.IssueProblemSegment(pm,
                                "%PThe problem might be that 'and' has been followed by 'when' or 'while'. " +
                                "For example, to make a rule with two conditions, this is okay: 'Instead of " +
                                "jumping when Peter is happy and Peter is in the location'; but the same thing " +
                                "with '...and when Peter is...' is not allowed.");
                        Pb.IssueProblemEnd(pm);
                        break;
                    }
                default:
                    ActionPatternUnknown(cm, rfd, papFailureReason);
                    break;
            }
    }

    private static void ActionPatternUnknown(CompilerModule cm, RuleFamilyData rfd, int papFailureReason)
    {
        var a = cm.Assertions;
        var pm = cm.Problems;
        var mem = cm.Foundation.Memory;
        Pb.QuoteWording(pm, 2, rfd.Applicability);
        if (papFailureReason == IFModule.WhenokayPapf)
            Pb.QuoteText(pm, 3,
                "The part after 'when' (or 'while') was fine, but the earlier words");
        else Pb.QuoteText(pm, 3, "But that");
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_APUnknown", 623));
        Pb.IssueProblemSegment(pm,
            "You wrote %1, which seems to introduce a rule taking effect only if the action " +
            "is '%2'. %3 did not make sense as a description of an action.");
        foreach (var an in mem.LoopOver<ActionName>())
            if ((Wordings.Length(rfd.Applicability) <
                    Wordings.Length(ActionNameNames.Tensed(cm, an, Lcon.IsTense))) &&
                cm.Words.Wordings.Match(rfd.Applicability,
                    Wordings.Truncate(ActionNameNames.Tensed(cm, an, Lcon.IsTense),
                        Wordings.Length(rfd.Applicability))))
            {
                Pb.QuoteWording(pm, 3, ActionNameNames.Tensed(cm, an, Lcon.IsTense));
                Pb.IssueProblemSegment(pm,
                    " I notice that there's an action called '%3', though: perhaps this is " +
                    "what you meant?");
                break;
            }
        if (papFailureReason == IFModule.WhenokayPapf)
        {
            var duration = Occurrence.Parse(cm.Linguistics, rfd.PrunedStem);
            if (duration is not null)
            {
                Pb.QuoteWording(pm, 3, Occurrence.UsedWording(duration));
                Pb.IssueProblemSegment(pm,
                    " (I wonder if this might be because '%3', which looks like a condition " +
                    "on the timing, is the wrong side of the 'when...' clause?)");
            }
        }
        foreach (var an in mem.LoopOver<ActionName>())
        {
            var N = ActionNameNames.Tensed(cm, an, Lcon.IsTense);
            if ((IfActionSemantics.MaxParameters(cm, an) > 1) &&
                ((Wordings.Length(rfd.Applicability) >= Wordings.Length(N)) &&
                    cm.Words.Wordings.Match(N,
                        Wordings.Truncate(rfd.Applicability, Wordings.Length(N)))))
            {
                Pb.QuoteWording(pm, 3, ActionNameNames.Tensed(cm, an, Lcon.IsTense));
                Pb.IssueProblemSegment(pm,
                    " (I notice that there's an action called '%3': the 'it' in the name " +
                    "is meant to be where something is specified about the first thing " +
                    "it acts on. Try using 'something' rather than 'it'?)");
                break;
            }
        }
        {
            a.IssuingAnlProblem = 0; a.NapProblemExplained = 0;
            cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.AnlDiagnosis, rfd.Applicability);
            var N = cm.Words.Nonterminals.MostRecentResult;
            if (N > 1)
            {
                var positive = 1;
                ActionNameLists.Parse(cm, rfd.Applicability, Lcon.IsTense, ref positive);
                if (positive == 0)
                    Pb.IssueProblemSegment(pm,
                        " This looks like a list of actions to avoid: ");
                else
                    Pb.IssueProblemSegment(pm,
                        " Looking at this as a list of alternative actions: ");
                a.IssuingAnlProblem = 1; a.NapProblemExplained = 0;
                cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.AnlDiagnosis, rfd.Applicability);
                if (a.DefectiveAnlClauses == 0)
                    Pb.IssueProblemSegment(pm, " but the combination was ambiguous,");
                Pb.IssueProblemSegment(pm, " so");
            }
        }
        Pb.IssueProblemSegment(pm,
            " I am unable to place this rule into any rulebook.");
        Pb.IssueProblemEnd(pm);
    }

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile)
    {
        foreach (var R in cm.Foundation.Memory.LoopOver<Rule>())
        {
            if (R.DefnAsI7Source is not null)
                R.DefnAsI7Source.BodyOfDefn!.CompilationData.AtLeastOneCompiledFormNeeded = 0;
            Rules.CheckConstraintsAreTypesafe(cm, R);
        }
    }

    public static Wording GetPrewhileText(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return Wordings.EmptyWording;
        return Data(id).PrewhileApplicability;
    }

    public static int GetRulebookPlacement(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return AssertionsModule.MiddlePlacement;
        return Data(id).OwningRulebookPlacement;
    }

    public static Rulebook? GetRulebook(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.RuleIdf) return null;
        return Data(id).OwningRulebook;
    }

    public static void SetRulebook(CompilerModule cm, ImperativeDefn? id, Rulebook? rb)
    {
        if (id!.Family != cm.Assertions.RuleIdf) InternalErrorException.Raise("cannot set rulebook: not a rule", "inform7/assertions-module/Chapter 5/Rule Family.w", 878);
        Data(id).OwningRulebook = rb;
    }

    public static int AllowsRuleOnly(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) => 1;
}
