// Ported from Inform 7, if module: Chapter 3/Scenes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>scene_end</c>.</summary>
public sealed class SceneEnd : Allocated
{
    public Wording EndNames;
    public Rulebook? EndRulebook;
    public DialogueBeat? AsBeat;
    public ParseNode? AnchorCondition;
    public SceneConnector? AnchorConnectors;
    public ParseNode? AnchorConditionSet;
}

/// <summary>Upstream's <c>scene</c>.</summary>
public sealed class Scene : Allocated
{
    public Instance? AsInstance;
    public int OnceOnly;
    public int StartOfPlay;
    public int Marker;
    public int NoEnds;
    public SceneEnd[] Ends = CArrays.New<SceneEnd>(32);
    public int Indexed;
}

/// <summary>Upstream's <c>scene_connector</c>.</summary>
public sealed class SceneConnector
{
    public Scene? ConnectTo;
    public int End;
    public SceneConnector? Next;
    public ParseNode? WhereSaid;
}

/// <summary>Upstream's <c>scenes_rcd_data</c>.</summary>
public sealed class ScenesRcdData : Allocated
{
    public ParseNode? DuringScene;
}

public sealed partial class IFModule
{
    public const int ConstantSceneAnnot = 121; // constant_scene_ANNOT

    public Kind? KScene; // K_scene
    public Property? PRecurring; // P_recurring
    public Scene? ScEntireGame; // SC_entire_game
    public Scene? SceneEndOfWhichParsed; // scene_end_of_which_parsed
}

public sealed partial class IFNonterminals
{
    /// <summary>Upstream's Preform variable <c>scene_named</c>.</summary>
    public Scene? SceneNamed;

    /// <summary>Upstream's Preform variable <c>parse_node_cond</c>.</summary>
    public ParseNode? ParseNodeCond;

    private int NotableScenePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableScenesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int SceneEndsSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Scenes.P("PM_ScenesOnly", 418),
                    "'begins when' and 'ends when' can only be applied to scenes",
                    "which have already been defined with a sentence like 'The final " +
                    "confrontation is a scene.'");
                x = 0; xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SceneEndsSentenceAdverbC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SceneEndsSentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Scenes.P("PM_ScenesDisallowCalled", 447),
                    "'(called ...)' is not allowed within conditions for a scene to begin or end",
                    "since calling gives only a temporary name to something, for the purpose " +
                    "of further instructions which immediately follow in. Here there is no room " +
                    "for such further instructions, so a calling would have no effect. Anyway - " +
                    "not allowed!");
                x = -1;
                break;
            case 1: x = -1; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Scenes.P("PM_ScenesNotPlay", 456),
                    "'play' is not really a scene",
                    "so although you can write '... when play begins' you cannot write '... " +
                    "when play ends'. But there's no need to do so, anyway. When play ends, " +
                    "all scenes end.");
                x = -1;
                break;
            case 3: x = 0; SceneNamed = (Scene?)rp[1]; break;
            case 4: x = 1; SceneNamed = (Scene?)rp[1]; break;
            case 5: x = r[2]; SceneNamed = (Scene?)rp[1]; break;
            case 6:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), Scenes.P("PM_ScenesUnknownEnd", 464),
                    "that's not one of the known ends for that scene",
                    "which must be declared with something like 'Confrontation ends happily " +
                    "when...' or 'Confrontation ends tragically when...'.");
                x = -1;
                break;
            case 7: x = -2; ParseNodeCond = (ParseNode?)rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SceneNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[2]; xp = rp[2]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SceneNameUnarticledC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                    if (Instances.OfKind(cm, I, cm.If.KScene) == 0) return 0;
                    cm.If.SceneEndOfWhichParsed = Scenes.FromNamedConstant(cm, I);
                    xp = cm.If.SceneEndOfWhichParsed;
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int SceneEndNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var end = Scenes.ParseSceneEndName(cm, cm.If.SceneEndOfWhichParsed, w, 0);
        if (end < 0) return 0;
        x = end;
        return 1;
    }

    private int SceneEndNameCreatingR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var end = Scenes.ParseSceneEndName(cm, cm.If.SceneEndOfWhichParsed, w, 1);
        x = end;
        return 1;
    }

    private int SSceneDescriptionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    if (cm.If.KScene is null) return 0;
                    var spec = (ParseNode?)rp[1];
                    var I = Rvalues.ToInstance(cm, spec);
                    if (((I is not null) && (Instances.OfKind(cm, I, cm.If.KScene) != 0)) ||
                        ((Specifications.IsDescription(cm, spec) != 0) &&
                            Quiddity.Kinds.Kinds.Eq(Specifications.ToKind(cm, spec), cm.If.KScene)))
                    {
                        xp = spec;
                    }
                    else return 0;
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

/// <summary>The shape of <c>Scenes::compare_CONSTANT</c>, whose last argument is written back.</summary>
public delegate int CompareConstantFn(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv);

public static partial class Scenes
{
    internal static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Scenes.w", line);

    /// <summary>Upstream's <c>Node::get_constant_scene</c> and <c>set_constant_scene</c>.</summary>
    public static readonly ObjectAnnotation<Scene> ConstantScene = new(IFModule.ConstantSceneAnnot);

    public static void Start(CompilerModule cm)
    {
        DeclareAnnotations(cm);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug, (Func<CompilerModule, Instance?, int>)NewNamedInstanceNotify);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.CompareConstantPlug, (CompareConstantFn)CompareCONSTANT);
        PluginCalls.Plug(cm, CoreModule.MakeSpecialMeaningsPlug, (Func<CompilerModule, int>)MakeSpecialMeanings);
        PluginCalls.Plug(cm, CoreModule.NewRcdNotifyPlug, (Func<CompilerModule, IdRuntimeContextData?, int>)NewRcd);
    }

    public static void DeclareAnnotations(CompilerModule cm)
    {
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantSceneAnnot, (OUT, p) => WriteConstantSceneANNOT(cm, OUT, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantSceneAnnot);
    }

    public static void WriteConstantSceneANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var sc = ConstantScene.Get(p);
        if (sc is not null)
            cm.Foundation.WriteTo(OUT, " {scene: %I}", sc.AsInstance);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "SCENE_TY"))
        {
            cm.If.KScene = newBase;
            return 1;
        }
        return 0;
    }

    public static ParseNode? RvalueFromScene(CompilerModule cm, Scene? val)
    {
        var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
        AssertionsNodeAnnotations.KindOfValue.Set(spec, cm.If.KScene);
        ConstantScene.Set(spec, val);
        return spec;
    }

    public static Scene? RvalueToScene(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return null;
        return ConstantScene.Get(spec);
    }

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv)
    {
        var K = AssertionsNodeAnnotations.KindOfValue.Get(spec1);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KScene))
        {
            // Upstream sets the result to true and then, unconditionally, to false.
            if (RvalueToScene(cm, spec1) == RvalueToScene(cm, spec2))
            {
                rv = 1;
            }
            rv = 0;
            return 1;
        }
        return 0;
    }

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        if ((cm.If.KScene is not null) && Quiddity.Kinds.Kinds.Eq(Instances.ToKind(cm, I), cm.If.KScene))
        {
            NewScene(cm, I);
            return 1;
        }
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableSceneProperties, prn!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: cm.If.PRecurring = prn; break;
            }
        }
        return 0;
    }

    public static Wording GetName(CompilerModule cm, Scene? sc) =>
        Instances.GetName(cm, sc!.AsInstance, 0);

    public static Instance? GetInstance(CompilerModule cm, Scene? sc) => sc!.AsInstance;

    public static void NewScene(CompilerModule cm, Instance? I)
    {
        var sc = cm.Foundation.Memory.Create<Scene>();
        sc.AsInstance = I;
        I!.AsSubject!.AdditionalDataForFeatures[cm.If.ScenesFeature!.AllocationId] = sc;
        var W = Instances.GetName(cm, I, 0);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableScenes, W) != 0) cm.If.ScEntireGame = sc;

        sc.OnceOnly = 1;
        sc.Indexed = 0;
        sc.NoEnds = 2;
        sc.StartOfPlay = 0;
        for (var end = 0; end < sc.NoEnds; end++)
        {
            sc.Ends[end].AnchorCondition = null;
            sc.Ends[end].AsBeat = null;
            sc.Ends[end].AnchorConnectors = null;
            NewSceneRulebook(cm, sc, end);
        }
    }

    public static Scene? FromNamedConstant(CompilerModule cm, Instance? I)
    {
        if (cm.If.KScene is null) return null;
        var K = Instances.ToKind(cm, I);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KScene))
            return (Scene?)I!.AsSubject!.AdditionalDataForFeatures[cm.If.ScenesFeature!.AllocationId];
        return null;
    }

    public static int IsEntireGame(CompilerModule cm, Instance? I)
    {
        if ((cm.If.ScEntireGame is not null) && (FromNamedConstant(cm, I) == cm.If.ScEntireGame))
            return 1;
        return 0;
    }

    public static int ParseSceneEndName(CompilerModule cm, Scene? sc, Wording EW, int create)
    {
        for (var i = 2; i < sc!.NoEnds; i++)
            if (cm.Words.Wordings.Match(EW, sc.Ends[i].EndNames))
                return i;
        if (create != 0)
        {
            var end = sc.NoEnds++;
            var max = 31;
            if (TargetVMs.Is16Bit(Task.Vm(cm))) max = 15;
            if (end >= max)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ScenesWithTooManyEnds", 238),
                    "this scene now has too many different ways to end",
                    "and will need to be simplified. (We can have up to 15 ends to a scene " +
                    "if the project format is for the Z-machine, and 31 for Glulx: see the " +
                    "project's Settings panel. Note that the ordinary 'begins' and 'ends' " +
                    "count as two of those, so you can only name up to 13 or 29 more specific " +
                    "ways for the scene to end.)");
            }
            else
            {
                sc.Ends[end].EndNames = EW;
                NewSceneRulebook(cm, sc, end);
                return end;
            }
        }
        return -1;
    }

    public static void SetBeat(CompilerModule cm, Scene? sc, DialogueBeat? db)
    {
        sc!.Ends[0].AsBeat = db;
        sc.Ends[1].AsBeat = db;
    }

    public static void NewSceneRulebook(CompilerModule cm, Scene? sc, int end)
    {
        var feeds = cm.Words.Feeds;
        Wording RW, AW;
        {
            var NW = Instances.GetName(cm, sc!.AsInstance, 0);

            var id = feeds.Begin();
            feeds.FeedCStringExpandingStrings("when");
            feeds.FeedWording(NW);
            feeds.FeedCStringExpandingStrings((end == 0) ? "begins" : "ends");
            if (end >= 2) feeds.FeedWording(sc.Ends[end].EndNames);
            RW = feeds.End(id);

            id = feeds.Begin();
            feeds.FeedCStringExpandingStrings("when the");
            NW = Instances.GetName(cm, sc.AsInstance, 0);
            feeds.FeedWording(NW);
            feeds.FeedCStringExpandingStrings((end == 0) ? "begins" : "ends");
            if (end >= 2) feeds.FeedWording(sc.Ends[end].EndNames);
            AW = feeds.End(id);
        }

        var rb = Rulebooks.NewAutomatic(cm, RW, cm.If.KActionName,
            AssertionsModule.NoOutcome, 0, 0, 0, null);
        Rulebooks.SetAltName(cm, rb, AW);
        sc.Ends[end].EndRulebook = rb;

        if (end >= 2)
        {
            var NW = Instances.GetName(cm, sc.AsInstance, 0);

            var i6Code = Str.New();
            var id = feeds.Begin();
            feeds.FeedCStringExpandingStrings("To decide if (S - ");
            feeds.FeedWording(NW);
            feeds.FeedCStringExpandingStrings(") ended ");
            feeds.FeedWording(sc.Ends[end].EndNames);
            Sentences.MakeNode(Task.SyntaxTree(cm)!, feeds.End(id), ':');

            id = feeds.Begin();
            Str.Clear(i6Code);
            cm.Foundation.WriteTo(i6Code, " (- (scene_latest_ending-->%d == %d) -) ",
                sc.AllocationId, end);
            feeds.FeedTextExpandingStrings(i6Code);
            Sentences.MakeNode(Task.SyntaxTree(cm)!, feeds.End(id), '.');

            id = feeds.Begin();
            feeds.FeedCStringExpandingStrings("To decide if (S - ");
            feeds.FeedWording(NW);
            feeds.FeedCStringExpandingStrings(") did not end ");
            feeds.FeedWording(sc.Ends[end].EndNames);
            Sentences.MakeNode(Task.SyntaxTree(cm)!, feeds.End(id), ':');

            id = feeds.Begin();
            Str.Clear(i6Code);
            cm.Foundation.WriteTo(i6Code, " (- (scene_latest_ending-->%d ~= 0 or %d) -) ",
                sc.AllocationId, end);
            feeds.FeedTextExpandingStrings(i6Code);
            Sentences.MakeNode(Task.SyntaxTree(cm)!, feeds.End(id), '.');
            ImperativeSubtrees.AcceptAll(cm);
        }
    }

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, BeginsWhenSMF, "scene-begins-when", 1);
        BootVerbs.Declare(cm, EndsWhenSMF, "scene-ends-when", 1);
        return 0;
    }

    private static ParseNode? NpUnparsed(CompilerModule cm, Wording W)
    {
        cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, W);
        return (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
    }

    public static int BeginsWhenSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = (NPs is not null) ? NPs[0] : Wordings.EmptyWording;
        var OW = (NPs is not null) ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                var O = NpUnparsed(cm, OW);
                V!.Next = NpUnparsed(cm, SW);
                V.Next!.Next = O;
                return 1;
            case AssertionsModule.Pass1Smft:
                NewSceneAnchor(cm, V, 1, 0);
                break;
            case AssertionsModule.Pass2Smft:
                NewSceneAnchor(cm, V, 2, 0);
                break;
        }
        return 0;
    }

    public static int EndsWhenSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = (NPs is not null) ? NPs[0] : Wordings.EmptyWording;
        var OW = (NPs is not null) ? NPs[1] : Wordings.EmptyWording;
        var O2W = (NPs is not null) ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                var O = NpUnparsed(cm, OW);
                V!.Next = NpUnparsed(cm, SW);
                if (Wordings.Nonempty(O2W))
                {
                    V.Next!.Next = NpUnparsed(cm, O2W);
                    V.Next.Next!.Next = O;
                }
                else
                {
                    V.Next!.Next = O;
                }
                return 1;
            case AssertionsModule.Pass1Smft:
                NewSceneAnchor(cm, V, 1, 1);
                break;
            case AssertionsModule.Pass2Smft:
                NewSceneAnchor(cm, V, 2, 1);
                break;
        }
        return 0;
    }

    public static void NewSceneAnchor(CompilerModule cm, ParseNode? p, int phase, int givenEnd)
    {
        var m = cm.If;
        Scene? thisScene;
        int end;

        Scene? otherScene = null;
        var otherEnd = -1;
        ParseNode? externalCondition = null;
        var whenPlayBegins = false;

        var SW = Node.GetText(p!.Next);
        var EW = Wordings.EmptyWording;
        Wording CW;
        if (p.Next!.Next!.Next is not null)
        {
            EW = Node.GetText(p.Next.Next);
            CW = Node.GetText(p.Next.Next.Next);
        }
        else
        {
            CW = Node.GetText(p.Next.Next);
        }

        {
            cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.SceneEndsSentenceSubject, SW);
            if (cm.Words.Nonterminals.MostRecentResult == 0) return;
            thisScene = (Scene?)cm.Words.Nonterminals.MostRecentResultP;
            m.SceneEndOfWhichParsed = thisScene;

            if (Wordings.Nonempty(EW))
            {
                cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.SceneEndsSentenceAdverb, EW);
                end = cm.Words.Nonterminals.MostRecentResult;
            }
            else end = givenEnd;
            if (end < 0) return;
        }
        if ((thisScene is null) || (end < 0)) InternalErrorException.Raise("scene misparsed", "inform7/if-module/Chapter 3/Scenes.w", 533);

        if (phase == 2)
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.SceneEndsSentenceObject, CW) != 0)
            {
                var e = cm.Words.Nonterminals.MostRecentResult;
                switch (e)
                {
                    case -2: externalCondition = m.Nonterminals.ParseNodeCond; break;
                    case -1: whenPlayBegins = true; break;
                    default: otherEnd = e; otherScene = m.Nonterminals.SceneNamed; break;
                }
            }
            else externalCondition = Specifications.NewUNKNOWN(cm, CW);
            if ((thisScene == m.ScEntireGame) && (externalCondition is null))
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_EntireGameHardwired", 539),
                    "the special 'Entire Game' scene cannot have its start or end modified",
                    "because it is a built-in scene designed to be going on whenever there " +
                    "is play going on in the story.");
            }
            else if (whenPlayBegins)
            {
                thisScene!.StartOfPlay = 1;
            }
            else if (otherScene is not null)
            {
                var scon = new SceneConnector
                {
                    ConnectTo = otherScene,
                    End = otherEnd,
                    WhereSaid = cm.Syntax.CurrentSentence,
                    Next = thisScene!.Ends[end].AnchorConnectors,
                };
                thisScene.Ends[end].AnchorConnectors = scon;
            }
            else if (externalCondition is not null)
            {
                if (thisScene!.Ends[end].AnchorCondition is not null)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_ScenesOversetEnd", 559),
                        "you have already told me a condition for when that happens",
                        "and although a scene can be linked to the beginning or ending " +
                        "of any number of other scenes, it can only have a single " +
                        "condition such as 'when the player is in the Dining Car' " +
                        "to trigger it from outside the scene machinery.");

                thisScene.Ends[end].AnchorCondition = externalCondition;
                thisScene.Ends[end].AnchorConditionSet = cm.Syntax.CurrentSentence;
            }
            else InternalErrorException.Raise("failed to obtain an anchor condition", "inform7/if-module/Chapter 3/Scenes.w", 549);
        }
    }

    public static ScenesRcdData? NewRcdData(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var srd = cm.Foundation.Memory.Create<ScenesRcdData>();
        srd.DuringScene = null;
        return srd;
    }

    /// <summary>Upstream's <c>RCD_FEATURE_DATA(scenes, idrcd)</c>.</summary>
    private static ScenesRcdData? RcdData(CompilerModule cm, IdRuntimeContextData idrcd) =>
        (ScenesRcdData?)idrcd.FeatureRcd[cm.If.ScenesFeature!.AllocationId];

    public static int NewRcd(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        idrcd!.FeatureRcd[cm.If.ScenesFeature!.AllocationId] = NewRcdData(cm, idrcd);
        return 0;
    }

    public static void SetRcdSpec(CompilerModule cm, IdRuntimeContextData? idrcd, ParseNode? toMatch)
    {
        var srcd = RcdData(cm, idrcd!);
        if (srcd is not null)
        {
            srcd.DuringScene = toMatch;
        }
    }

    public static ParseNode? GetRcdSpec(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        var srcd = RcdData(cm, idrcd!);
        if (srcd is not null) return srcd.DuringScene;
        return null;
    }

    public static Scene? RcdScene(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        if (idrcd is null) return null;
        var srcd = RcdData(cm, idrcd);
        if (srcd is not null)
        {
            if (Rvalues.IsRvalue(cm, srcd.DuringScene) != 0)
            {
                var q = Rvalues.ToInstance(cm, srcd.DuringScene);
                if (q is not null) return FromNamedConstant(cm, q);
            }
        }
        return null;
    }

    public static Wording DuringWording(CompilerModule cm, IdRuntimeContextData? idrcd)
    {
        if (idrcd is not null)
        {
            var srcd = RcdData(cm, idrcd);
            if (srcd is not null) return Node.GetText(srcd.DuringScene);
        }
        return Wordings.EmptyWording;
    }
}
