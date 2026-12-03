// Ported from Inform 7, assertions module: Chapter 6/Activities.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>activity</c>.</summary>
public sealed class Activity : Allocated
{
    public Wording Name;
    public Rulebook? BeforeRules;
    public Rulebook? ForRules;
    public Rulebook? AfterRules;
    public Kind? ActivityOnWhatKind;
    public SharedVariableSet? ActivityVariables;
    public ActivityCompilationData CompilationData = new();
    public int FutureActionFlag;
    public int HideInDebuggingFlag;
}

public sealed partial class AssertionsNonterminals
{
    // Upstream's Preform variables for activity declarations.
    public int DsVal; // ds_NTMV
    public int FutureVal; // future_NTMV
    public int HideVal; // hide_NTMV
    public int AnyVal; // any_NTMV

    private int ActivitySentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = r[1]; break;
            case 1: x = r[1]; break;
            case 2:
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Activities.P("PM_ActivityNoteUnknown", 64),
                    "one of the notes about this activity makes no sense",
                    "and should be either 'documented at SYMBOL', 'hidden in RULES command' " +
                    "or 'future action'.");
                x = 0;
                break;
            case 4: x = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityNoteC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: DsVal = r[1]; break;
            case 1: FutureVal = 1; break;
            case 2: HideVal = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityNewNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; AnyVal = 1; break;
            case 1: x = 1; AnyVal = 1; break;
            case 2: x = 1; AnyVal = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActivityNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActivityRulebookConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ActivityNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, ValuesModule.ActivityMc, w);
        if (Rvalues.IsCONSTANTConstruction(cm, p, cm.Kinds.ConActivity) != 0)
        {
            xp = Rvalues.ToActivity(cm, p);
            return 1;
        }
        return 0;
    }
}

public static partial class Activities
{
    private const string SourceFile = "inform7/assertions-module/Chapter 6/Activities.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static Kind? ToKind(CompilerModule cm, Activity? av) =>
        KindsOps.UnaryCon(cm.Kinds, cm.Kinds.ConActivity!, av!.ActivityOnWhatKind);

    public static int UsedByFutureActions(CompilerModule cm, Activity? av) => av!.FutureActionFlag;

    public static int HideInDebugging(CompilerModule cm, Activity? av) => av!.HideInDebuggingFlag;

    public static Activity? New(CompilerModule cm, Kind? K, Wording W, int bypassed)
    {
        var nts = cm.Assertions.Nonterminals;
        var onKind = KindsOps.UnaryConstructionMaterial(K);
        var kindGiven = true;
        if (KindsOps.Eq(onKind, cm.Kinds.KNil)) kindGiven = false;
        if (bypassed != 0) { kindGiven = false; onKind = cm.Kinds.KObject; }
        nts.DsVal = -1;
        nts.FutureVal = 0;
        nts.HideVal = 0;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.ActivitySentenceSubject, W);
        W = nts.ActivityNewName.GetRW(1);
        var docSymbol = Wordings.OneWord(nts.DsVal);

        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, W) != 0)
        {
            var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (!Node.Is(spec, NodeType.UnknownNt) && !Node.Is(spec, (uint)CoreModule.PropertyValueNt))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_BadActivityName", 114),
                    "this already has a meaning",
                    "and so cannot be the name of a newly created activity.");
                return null;
            }
        }
        if (!KindsBehaviour.Definite(cm.Kinds, onKind))
        {
            cm.Foundation.Log("I'm reading the kind as: %u\n", onKind);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ActivityIndefinite", 125),
                "this is an activity on a kind which isn't definite",
                "and doesn't tell me enough about what sort of value the activity should work " +
                "on. For example, 'Divining is an activity on numbers' is fine because " +
                "'numbers' is definite, but 'Divining is an activity on values' is not " +
                "allowed.");
            return null;
        }
        if ((nts.AnyVal == 0) && kindGiven)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ActivityMisnamed", 137),
                "the name of this activity implies that it acts on nothing",
                "which doesn't fit with what you say about it. For example, 'Painting is an " +
                "activity on brushes' isn't allowed because the activity's name doesn't end " +
                "with 'something': it should be 'Painting something is an activity on brushes'.");
            return null;
        }

        var av = cm.Foundation.Memory.Create<Activity>();
        av.Name = W;
        av.CompilationData = RTActivities.NewCompilationData(cm, av, docSymbol)!;
        av.ActivityOnWhatKind = onKind;
        av.FutureActionFlag = nts.FutureVal;
        av.HideInDebuggingFlag = nts.HideVal;

        cm.Foundation.LogIf(KnowledgeModule.ActivityCreationsDa, "Created activity '%W'\n", av.Name);

        {
            var was = cm.Words.WordAssemblages;
            Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.ActivityMc, Rvalues.FromActivity(cm, av), Task.LanguageOfSyntax(cm));
            var wa = PreformUtilities.Merge(nts.ActivityNameConstruction, 0, was.FromWording(av.Name));
            var AW = was.ToWording(wa);
            Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.ActivityMc, Rvalues.FromActivity(cm, av), Task.LanguageOfSyntax(cm));
        }

        av.ActivityVariables = SharedVariables.NewSet(cm, av.CompilationData.VariablesId);

        av.BeforeRules = MakeRulebook(cm, av, 0);
        av.ForRules = MakeRulebook(cm, av, 1);
        av.AfterRules = MakeRulebook(cm, av, 2);

        PluginCalls.NewActivityNotify(cm, av);
        return av;
    }

    public static Rulebook? MakeRulebook(CompilerModule cm, Activity? av, int N)
    {
        var def = AssertionsModule.NoOutcome;
        if (N == 1) def = AssertionsModule.SuccessOutcome;
        var was = cm.Words.WordAssemblages;
        var wa = PreformUtilities.Merge(cm.Assertions.Nonterminals.ActivityRulebookConstruction, N,
            was.FromWording(av!.Name));
        var RW = was.ToWording(wa);
        var R = Rulebooks.NewAutomatic(cm, RW, av.ActivityOnWhatKind,
            def, 0, 1, 0, RTActivities.RulebookPackage(cm, av, N));
        Rulebooks.GrantAccessToVariables(cm, R, av.ActivityVariables);
        return R;
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.ActivityName, W) != 0)
        {
            var av = (Activity?)cm.Words.Nonterminals.MostRecentResultP;
            RTActivities.Translate(cm, av, Node.GetText(p2));
        }
        else
        {
            cm.Foundation.Log("Tried %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_TranslatesNonActivity", 206),
                "this is not the name of an activity",
                "so cannot be translated.");
        }
    }

    public static void AddVariable(CompilerModule cm, Activity? av, ParseNode? cnode)
    {
        var pm = cm.Problems;
        if (Node.GetType(cnode) == Diagrams.UnparsedNounNt)
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ActivityVariableNameless", 220));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for an activity - a value associated with a activity and which has a name. " +
                "Here, though, there seems to be no name for the variable as such, only an " +
                "indication of its kind. Try something like 'The printing the banner text " +
                "activity has a number called the accumulated vanity'.");
            Pb.IssueProblemEnd(pm);
            return;
        }

        var SW = Node.GetText(cnode!.Down);
        var VW = Node.GetText(cnode.Down!.Next);

        ParseNode? spec = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, SW) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;

        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnfortunateName, VW) != 0)
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, VW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ActivityVarAnd", 249));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for an activity - a value associated with a activity and which has a name. " +
                "The request seems to say that the name in question is '%2', but I'd prefer " +
                "to avoid 'and', 'or', 'with', or 'having' in such names, please.");
            Pb.IssueProblemEnd(pm);
            return;
        }
        if ((Specifications.IsKindLike(cm, spec) == 0) &&
            (Specifications.IsDescription(cm, spec) != 0))
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, SW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ActivityVarOverspecific", 265));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, which I am reading as a request to make a new named variable " +
                "for an activity - a value associated with a activity and which has a name. " +
                "The request seems to say that the value in question is '%2', but this is too " +
                "specific a description. (Instead, a kind of value (such as 'number') or a " +
                "kind of object (such as 'room' or 'thing') should be given. To get a property " +
                "whose contents can be any kind of object, use 'object'.)");
            Pb.IssueProblemEnd(pm);
            return;
        }
        if (Specifications.IsKindLike(cm, spec) == 0)
        {
            cm.Foundation.Log("Offending SP: $T", spec);
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, SW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ActivityVarUnknownKOV", 283));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, but '%2' is not the name of a kind of value which I know " +
                "(such as 'number' or 'text').");
            Pb.IssueProblemEnd(pm);
            return;
        }
        if (!KindsBehaviour.Definite(cm.Kinds, Specifications.ToKind(cm, spec)))
        {
            Pb.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Pb.QuoteWording(pm, 2, SW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_ActivityVarValue", 296));
            Pb.IssueProblemSegment(pm,
                "You wrote %1, but this does not give me a clear enough idea what it will hold. " +
                "You need to say what kind of value: for instance, 'A door has a number called " +
                "street address.' is allowed because 'number' is specific about the kind of " +
                "value.");
            Pb.IssueProblemEnd(pm);
            return;
        }

        SharedVariables.New(cm, av!.ActivityVariables, VW, Specifications.ToKind(cm, spec), 0);
    }
}
