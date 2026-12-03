// Ported from Inform 7, assertions module: Chapter 6/Rulebooks.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>rulebook</c>.</summary>
public sealed class Rulebook : Allocated
{
    public Wording PrimaryName;
    public Wording AlternativeName;
    public int ActionStemLength;
    public BookingList? Contents;
    public Focus MyFocus = new();
    public Outcomes MyOutcomes = new();
    public int RulesAlwaysTestActor;
    public int AutomaticallyGenerated;
    public int RunsDuringActivities;
    public SharedVariableSet? MyVariables;
    public SharedVariableAccessList? AccessibleVariables;
    public RulebookCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>rulebook_match</c>.</summary>
public sealed class RulebookMatch
{
    public Rulebook? MatchedRulebook;
    public int MatchFrom;
    public int MatchLength;
    public int AdvanceWords;
    public int TailWords;
    public Article? ArticleUsed;
    public int PlacementRequested;
}

public sealed partial class AssertionsModule
{
    public Rulebook? RbActionProcessing; // RB_action_processing
    public Rulebook? RbAfter; // RB_after
    public Rulebook? RbBefore; // RB_before
    public Rulebook? RbCarryOut; // RB_carry_out
    public Rulebook? RbCheck; // RB_check
    public Rulebook? RbInstead; // RB_instead
    public Rulebook? RbReport; // RB_report
    public Rulebook? RbSettingActionVariables; // RB_setting_action_variables
    public Rulebook? RbUnsuccessfulAttempt; // RB_unsuccessful_attempt
    public Rulebook? RbWhenSceneBegins; // RB_when_scene_begins
    public Rulebook? RbWhenSceneEnds; // RB_when_scene_ends
    public RulebookMatch ParsedRm = new(); // parsed_rm
    public int ParsedSceneStemLen; // parsed_scene_stem_len
    public Rulebook? ParsedSceneStemB; // parsed_scene_stem_B
}

public sealed partial class AssertionsNonterminals
{
    private int NewRulebookNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Rulebooks.P("PM_RulebookWithAt", 81),
                    "this would create a rulebook whose name begins with 'at'",
                    "which is forbidden since it would lead to ambiguities in the way people write " +
                    "rules. A rule beginning with 'At' is one which happens at a given time, whereas " +
                    "a rule belonging to a rulebook starts with the name of that rulebook, so a " +
                    "rulebook named 'at ...' would make such a rule inscrutable.");
                break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Rulebooks.P("PM_RulebookWithTo", 89),
                    "this would create a rulebook whose name begins with 'to'",
                    "which is forbidden since it would lead to ambiguities in the way people write " +
                    "rules. A rule beginning with 'To' is one which defines a phrase, whereas a rule " +
                    "belonging to a rulebook starts with the name of that rulebook, so a rulebook " +
                    "named 'to ...' would make such a rule inscrutable.");
                break;
            case 4:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Rulebooks.P("PM_RulebookWithDefinition", 97),
                    "this would create a rulebook whose name begins with 'definition'",
                    "which is forbidden since it would lead to ambiguities in the way people write " +
                    "rules. A rule beginning with 'Definition' is one which defines an adjective, " +
                    "whereas a rule belonging to a rulebook starts with the name of that rulebook, so " +
                    "a rulebook named 'to ...' would make such a rule inscrutable.");
                break;
            case 5: break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int RulebookNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.RulebookMc, w);
        if (Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConRulebook) != 0)
        {
            xp = Rvalues.ToRulebook(cm, p);
            return 1;
        }
        return 0;
    }

    private int RulebookStemR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var a = cm.Assertions;
        var initialW1 = Wordings.FirstWn(w);
        a.ParsedSceneStemLen = 0;
        a.ParsedSceneStemB = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(RulebookStemInner, w) != 0)
        {
            w = RulebookStemName.GetRW(1);
            var modifierWords = Wordings.FirstWn(w) - initialW1;
            var au = (ArticleUsage?)cm.Words.Nonterminals.MostRecentResultP;
            var pl = cm.Words.Nonterminals.MostRecentResult;
            var rm = new RulebookMatch
            {
                MatchLength = 0,
                AdvanceWords = 0,
                TailWords = 0,
                MatchedRulebook = null,
            };
            if (Rulebooks.RbMatchFromDescription(cm, w, a.ParsedSceneStemB,
                a.ParsedSceneStemLen, rm) != 0)
            {
                var prm = a.ParsedRm;
                prm.MatchedRulebook = rm.MatchedRulebook;
                prm.MatchFrom = rm.MatchFrom;
                prm.MatchLength = rm.MatchLength;
                prm.AdvanceWords = rm.AdvanceWords;
                prm.TailWords = rm.TailWords;
                prm.ArticleUsed = rm.ArticleUsed;
                prm.PlacementRequested = rm.PlacementRequested;
                prm.MatchLength += modifierWords;
                prm.AdvanceWords += modifierWords;
                prm.MatchFrom = initialW1;
                prm.ArticleUsed = au?.ArticleUsed;
                prm.PlacementRequested = pl;
                return initialW1 + prm.AdvanceWords - 1;
            }
        }
        return 0;
    }

    private int RulebookStemInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[1]; break;
            case 1: x = r[2]; xp = rp[1]; break;
            case 2: x = r[1]; xp = null; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookStemInnerUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.MiddlePlacement; break;
            case 1: x = AssertionsModule.MiddlePlacement; break;
            case 2: x = AssertionsModule.VeryFirstPlacement; break;
            case 3: x = AssertionsModule.VeryFirstPlacement; break;
            case 4: x = AssertionsModule.FirstPlacement; break;
            case 5: x = AssertionsModule.FirstPlacement; break;
            case 6: x = AssertionsModule.LastPlacement; break;
            case 7: x = AssertionsModule.LastPlacement; break;
            case 8: x = AssertionsModule.VeryLastPlacement; break;
            case 9: x = AssertionsModule.VeryLastPlacement; break;
            case 10: x = AssertionsModule.MiddlePlacement; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int RulebookStemNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var a = Module!.Assertions;
        switch (r[0])
        {
            case 0:
                a.ParsedSceneStemB = a.RbWhenSceneBegins;
                a.ParsedSceneStemLen = 2;
                break;
            case 1:
                a.ParsedSceneStemB = a.RbWhenSceneEnds;
                a.ParsedSceneStemLen = 2;
                break;
            case 2: break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NotableRulebooksC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Rulebooks
{
    private const string SourceFile = "inform7/assertions-module/Chapter 6/Rulebooks.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static Rulebook? New(CompilerModule cm, Kind? createAs, Wording W, PackageRequest? R)
    {
        var a = cm.Assertions;
        var nts = a.Nonterminals;
        var B = cm.Foundation.Memory.Create<Rulebook>();

        cm.Words.Preform.ParseNtAgainstWordRange(nts.NewRulebookName, W);
        B.PrimaryName = nts.NewRulebookName.GetRW(1);
        B.AlternativeName = Wordings.EmptyWording;
        B.ActionStemLength = 0;
        DetectNotable(cm, B);

        B.Contents = BookingLists.New(cm);

        B.RulesAlwaysTestActor = 0;
        B.AutomaticallyGenerated = 0;
        B.RunsDuringActivities = 0;

        {
            KindsOps.BinaryConstructionMaterial(createAs, out var parameterKind, out var producingKind);

            if (!KindsBehaviour.Definite(cm.Kinds, parameterKind))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RulebookIndefinite", 110),
                    "this is a rulebook for values of a kind which isn't definite",
                    "and doesn't tell me enough about what sort of value the rulebook should " +
                    "work on. For example, 'The mystery rules are a number based rulebook' is " +
                    "fine because 'number' is definite, but 'The mystery rules are a value based " +
                    "rulebook' is too vague.");
                parameterKind = cm.Kinds.KObject;
            }

            FocusAndOutcome.InitialiseFocus(cm, B.MyFocus, parameterKind);

            var def = AssertionsModule.NoOutcome;
            if (B == a.RbInstead) def = AssertionsModule.FailureOutcome;
            if (B == a.RbAfter) def = AssertionsModule.SuccessOutcome;
            if (B == a.RbUnsuccessfulAttempt) def = AssertionsModule.SuccessOutcome;
            FocusAndOutcome.InitialiseOutcomes(cm, B.MyOutcomes, producingKind, def);
        }

        B.CompilationData = RTRulebooks.NewCompilationData(cm, B, R)!;

        B.MyVariables = SharedVariables.NewSet(cm, RTRulebooks.IdIname(cm, B));
        B.AccessibleVariables = SharedVariables.NewAccessList(cm);
        SharedVariables.AddSetToAccessList(cm, B.AccessibleVariables, B.MyVariables);

        {
            var was = cm.Words.WordAssemblages;
            Nouns.NewProperNoun(cm.Linguistics, B.PrimaryName, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.RulebookMc, Rvalues.FromRulebook(cm, B), Task.LanguageOfSyntax(cm));
            var wa = PreformUtilities.Merge(nts.RulebookNameConstruction, 0, was.FromWording(B.PrimaryName));
            var AW = was.ToWording(wa);
            Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.RulebookMc, Rvalues.FromRulebook(cm, B), Task.LanguageOfSyntax(cm));
            wa = PreformUtilities.Merge(nts.RulebookNameConstruction, 1, was.FromWording(B.PrimaryName));
            AW = was.ToWording(wa);
            Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.RulebookMc, Rvalues.FromRulebook(cm, B), Task.LanguageOfSyntax(cm));
        }
        return B;
    }

    public static int ActionFocus(CompilerModule cm, Rulebook? B)
    {
        if (B is not null) return FocusAndOutcome.ActionFocus(cm, B.MyFocus);
        return 0;
    }

    public static Kind? GetFocusKind(CompilerModule cm, Rulebook? B) =>
        FocusAndOutcome.GetFocusParameterKind(cm, B!.MyFocus);

    public static void BaseOnNothing(CompilerModule cm, Rulebook? B) =>
        FocusAndOutcome.FocusOnNothing(cm, B!.MyFocus);

    public static Kind? GetOutcomeKind(CompilerModule cm, Rulebook? B) =>
        FocusAndOutcome.GetOutcomeKind(cm, B!.MyOutcomes);

    public static Outcomes? GetOutcomes(CompilerModule cm, Rulebook? B) => B!.MyOutcomes;

    public static Kind? KindFromContext(CompilerModule cm)
    {
        var idb = ImperativeFunctions.DefnBeingCompiled(cm);
        if (idb is not null)
            foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
                if (BookingLists.ContainsPh(cm, B.Contents, idb) != 0)
                    return GetOutcomeKind(cm, B);
        return null;
    }

    public static Kind? ToKind(CompilerModule cm, Rulebook? B) =>
        KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRulebook!, GetFocusKind(cm, B), GetOutcomeKind(cm, B));

    public static Kind? ContainsKind(CompilerModule cm, Rulebook? B) =>
        KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRule!, GetFocusKind(cm, B), GetOutcomeKind(cm, B));

    public static void SetAltName(CompilerModule cm, Rulebook? B, Wording AW)
    {
        B!.AlternativeName = AW;
        Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            ValuesModule.RulebookMc, Rvalues.FromRulebook(cm, B), Task.LanguageOfSyntax(cm));
    }

    public static Rulebook? NewAutomatic(CompilerModule cm, Wording W, Kind? basis, int defaultOutcome, int alwaysTestActor, int forActivities, int stemLength, PackageRequest? R)
    {
        var B = New(cm, KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConRulebook!, basis, cm.Kinds.KVoid), W, R)!;
        FocusAndOutcome.SetDefaultOutcome(cm, B.MyOutcomes, defaultOutcome);
        B.RulesAlwaysTestActor = alwaysTestActor;
        B.AutomaticallyGenerated = 1;
        B.RunsDuringActivities = forActivities;
        B.ActionStemLength = stemLength;
        return B;
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.RulebookName, W) != 0)
        {
            var B = (Rulebook?)cm.Words.Nonterminals.MostRecentResultP;
            RTRulebooks.Translate(cm, B, Node.GetText(p2));
        }
        else
        {
            cm.Foundation.Log("Tried %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_TranslatesNonRulebook", 265),
                "this is not the name of a rulebook",
                "so cannot be translated.");
        }
    }

    public static int RequiresSpecificAction(CompilerModule cm, Rulebook? B)
    {
        var a = cm.Assertions;
        if (B == a.RbCheck) return 1;
        if (B == a.RbCarryOut) return 1;
        if (B == a.RbReport) return 1;
        if (B!.ActionStemLength > 0) return 1;
        return 0;
    }

    public static int IsEmpty(CompilerModule cm, Rulebook? B)
    {
        if (B is null) return 1;
        return BookingLists.IsEmptyOfI7Rules(cm, B.Contents);
    }

    public static int NoRules(CompilerModule cm, Rulebook? B)
    {
        if (B is null) return 0;
        return BookingLists.Length(cm, B.Contents);
    }

    public static int RuleInRulebook(CompilerModule cm, Rule? R, Rulebook? B)
    {
        if (B is null) return 0;
        return BookingLists.Contains(cm, B.Contents, R);
    }

    public static Booking? FirstBooking(CompilerModule cm, Rulebook? B)
    {
        if (B is null) return null;
        return BookingLists.First(cm, B.Contents);
    }

    public static int RunsDuringActivities(CompilerModule cm, Rulebook? B) => B!.RunsDuringActivities;

    public static void ModifyRuleToSuitFocus(CompilerModule cm, Rulebook? B, Rule? R)
    {
        if (ActionFocus(cm, B) != 0)
        {
            if (B!.RulesAlwaysTestActor != 0)
            {
                cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa,
                    "Setting always test actor for destination rulebook\n");
                Rules.SetAlwaysTestActor(cm, R);
            }
        }
        else
        {
            cm.Foundation.LogIf(KnowledgeModule.RuleAttachmentsDa,
                "Setting never test actor for destination rulebook\n");
            Rules.SetNeverTestActor(cm, R);
        }
    }

    public static void LogNameOnly(CompilerModule cm, Rulebook? B) =>
        cm.Foundation.Log("Rulebook %d (%W)", B!.AllocationId, B.PrimaryName);

    public static void Log(CompilerModule cm, Rulebook? B)
    {
        LogNameOnly(cm, B);
        cm.Foundation.Log(": ");
        BookingLists.Log(cm, B!.Contents);
    }

    public static SharedVariableSet? Variables(CompilerModule cm, Rulebook? B) => B!.MyVariables;

    public static SharedVariableAccessList? AccessibleVariables(CompilerModule cm, Rulebook? B) => B!.AccessibleVariables;

    public static void AddVariable(CompilerModule cm, Rulebook? B, ParseNode? cnode)
    {
        var pm = cm.Problems;
        if (Node.GetType(cnode) != (uint)CoreModule.PropertycalledNt)
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVarUncalled", 380));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for an rulebook - a value associated with a action and which has a name. " +
                "But since you only give a kind, not a name, I'm stuck. ('The every turn " +
                "rulebook has a number called importance' is right, 'The every turn rulebook " +
                "has a number' is too vague.)");
            Pb.IssueProblemEnd(pm);
            return;
        }
        var D = Node.GetText(cnode!.Down);
        var W = Node.GetText(cnode.Down!.Next);

        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnfortunateName, W) != 0)
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, W);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVariableAnd", 396));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for a rulebook - a value associated with a rulebook and which has a name. " +
                "The request seems to say that the name in question is '%2', but I'd prefer to " +
                "avoid punctuation marks, 'and', 'or', 'with', or 'having' in such names, please.");
            Pb.IssueProblemEnd(pm);
            return;
        }

        ParseNode? spec = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, D) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;

        if ((Specifications.IsDescription(cm, spec) != 0) &&
            (Descriptions.IsQualified(cm, spec) != 0))
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, D);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVariableTooSpecific", 412));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for a rulebook - a value associated with a rulebook and which has a name. " +
                "The request seems to say that the value in question is '%2', but this is " +
                "too specific a description. (Instead, a kind of value (such as 'number') or " +
                "a kind of object (such as 'room' or 'thing') should be given. To get a " +
                "property whose contents can be any kind of object, use 'object'.)");
            Pb.IssueProblemEnd(pm);
            return;
        }
        if (Node.Is(spec, (uint)CoreModule.ConstantNt))
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, D);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVariableBadKind", 429));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, but '%2' is not the name of a kind of value which I know " +
                "(such as 'number' or 'text').");
            Pb.IssueProblemEnd(pm);
            return;
        }

        var K = Specifications.ToKind(cm, spec);
        if (K is null)
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, D);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVariableKindless", 442));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, but I was expecting to see a kind of value there, and '%2' " +
                "isn't something I recognise as a kind.");
            Pb.IssueProblemEnd(pm);
            return;
        }
        if (!KindsBehaviour.Definite(cm.Kinds, K))
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, D);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_RulebookVariableVague", 455));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, but saying that a variable is something as vague as this does " +
                "not give me a clear enough idea what it will hold. You need to say what kind " +
                "of value: for instance, 'A door has a number called street address.' is " +
                "allowed because 'number' is specific about the kind of value.");
            Pb.IssueProblemEnd(pm);
            return;
        }

        var isActor = 0;
        var vars = Variables(cm, B);
        if ((B == cm.Assertions.RbActionProcessing) &&
            (SharedVariables.SetEmpty(cm, vars) != 0))
            isActor = 1;
        SharedVariables.New(cm, vars, W, K, isActor);
    }

    public static void GrantAccessToVariables(CompilerModule cm, Rulebook? B, SharedVariableSet? set) =>
        SharedVariables.AddSetToAccessList(cm, AccessibleVariables(cm, B), set);

    public static void AttachRule(CompilerModule cm, Rulebook? B, Booking? br, int placing, int side, Rule? refRule)
    {
        var f = cm.Foundation;
        f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Attaching booking $b to rulebook $K", br, B);

        var R = RuleBookings.GetRule(cm, br);

        if ((R == refRule) && (side != AssertionsModule.InsteadSide))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_BeforeOrAfterSelf", 498),
                "a rule can't be before or after itself",
                "so this makes no sense to me.");
            return;
        }

        if ((placing == AssertionsModule.VeryFirstPlacement) || (placing == AssertionsModule.VeryLastPlacement))
        {
            var BX = Quiddity.Supervisor.Extensions.Containing(cm.Supervisor, B!.CompilationData.WhereDeclared);
            var RX = Quiddity.Supervisor.Extensions.Containing(cm.Supervisor, R!.CompilationData.WhereDeclared);
            if (BX != RX)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_VeryRuleTooDistant", 509),
                    "the 'very first' or 'very last' rule for a rulebook can only be " +
                    "created in the same extension as the rulebook itself",
                    "or else in the main body of the source text if that's where the " +
                    "rulebook is defined.");
                return;
            }
        }

        PluginCalls.RulePlacementNotify(cm, R, B, side, refRule);

        Rules.PutVariablesInScope(cm, R, AccessibleVariables(cm, B));
        if (side == AssertionsModule.InsteadSide)
        {
            f.LogIf(KnowledgeModule.RuleAttachmentsDa,
                "Copying former rulebook's variable permissions to displaced rule\n");
            Rules.PutVariablesInScope(cm, refRule, AccessibleVariables(cm, B));
        }

        RuntimeContextData.EnsureAvl(cm, R);

        BookingLists.Add(cm, B!.Contents, br, placing, side, refRule);
        f.LogIf(KnowledgeModule.RuleAttachmentsDa, "Rulebook after attachment: $K", B);
    }

    public static void DetachRule(CompilerModule cm, Rulebook? B, Rule? R) =>
        BookingLists.Remove(cm, B!.Contents, R);

    public static RulebookMatch? Match(CompilerModule cm) => cm.Assertions.ParsedRm;

    public static int RbMatchFromDescription(CompilerModule cm, Wording W, Rulebook? SB, int len, RulebookMatch? rm)
    {
        foreach (var B in cm.Foundation.Memory.LoopOver<Rulebook>())
        {
            if (B == SB)
            {
                if (rm!.MatchLength < len)
                {
                    rm.MatchLength = len;
                    rm.MatchedRulebook = B;
                }
            }
            else
            {
                if (cm.Words.Wordings.StartsWith(W, B.PrimaryName))
                {
                    if (rm!.MatchLength < Wordings.Length(B.PrimaryName))
                    {
                        rm.MatchLength = Wordings.Length(B.PrimaryName);
                        rm.MatchedRulebook = B;
                    }
                }
                else if (cm.Words.Wordings.StartsWith(W, B.AlternativeName))
                {
                    if (rm!.MatchLength < Wordings.Length(B.AlternativeName))
                    {
                        rm.MatchLength = Wordings.Length(B.AlternativeName);
                        rm.MatchedRulebook = B;
                    }
                }
            }
        }
        if (rm!.MatchedRulebook is null) return 0;

        rm.AdvanceWords = rm.MatchLength;
        if (rm.MatchedRulebook == SB)
        {
            rm.TailWords = 1;
            rm.MatchLength = 1;
        }

        if (rm.MatchedRulebook.ActionStemLength > 0)
        {
            var w1a = Wordings.FirstWn(W) + rm.MatchLength - 1;
            if (w1a != Wordings.LastWn(W))
                rm.MatchLength = rm.MatchedRulebook.ActionStemLength;
        }
        return 1;
    }

    public static void DetectNotable(CompilerModule cm, Rulebook? B)
    {
        var a = cm.Assertions;
        if (cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.NotableRulebooks, B!.PrimaryName) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: a.RbActionProcessing = B; break;
                case 1: a.RbAfter = B; break;
                case 2: a.RbBefore = B; break;
                case 3: a.RbCarryOut = B; break;
                case 4: a.RbCheck = B; break;
                case 5: a.RbInstead = B; break;
                case 6: a.RbReport = B; break;
                case 7: a.RbSettingActionVariables = B; break;
                case 8: a.RbUnsuccessfulAttempt = B; break;
                case 9: a.RbWhenSceneBegins = B; break;
                case 10: a.RbWhenSceneEnds = B; break;
            }
        }
    }
}
