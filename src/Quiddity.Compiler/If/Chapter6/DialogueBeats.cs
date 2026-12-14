// Ported from Inform 7, if module: Chapter 6/Dialogue Beats.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>dialogue_beat</c>.</summary>
public sealed class DialogueBeat : Allocated
{
    public Wording BeatName;
    public ParseNode? CueAt;
    public Heading? UnderHeading;
    public Instance? AsInstance;
    public Wording SceneName;
    public Scene? AsScene;
    public Wording DuringSceneW;
    public Scene? DuringScene;
    public List<Instance>? Required;
    public int StartingBeat;
    public int RequiringNothing;
    public ParseNode? ImmediatelyAfter;
    public List<ParseNode>? SomeTimeAfter;
    public List<ParseNode>? SomeTimeBefore;
    public List<ParseNode>? AboutList;
    public DialogueNode? Root;
    public DialogueBeatCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int BeatNameDbc = 1; // BEAT_NAME_DBC
    public const int SceneNameDbc = 2; // SCENE_NAME_DBC
    public const int AboutDbc = 3; // ABOUT_DBC
    public const int IfDbc = 4; // IF_DBC
    public const int UnlessDbc = 5; // UNLESS_DBC
    public const int AfterDbc = 6; // AFTER_DBC
    public const int ImmediatelyAfterDbc = 7; // IMMEDIATELY_AFTER_DBC
    public const int BeforeDbc = 8; // BEFORE_DBC
    public const int RequiringNothingDbc = 9; // REQUIRING_NOTHING_DBC
    public const int RequiringDbc = 10; // REQUIRING_DBC
    public const int LaterDbc = 11; // LATER_DBC
    public const int NextDbc = 12; // NEXT_DBC
    public const int FullyRecurringDbc = 13; // FULLY_RECURRING_DBC
    public const int PropertyDbc = 14; // PROPERTY_DBC
    public const int NoDefinedDbcValues = 14; // NO_DEFINED_DBC_VALUES

    public Heading? DialogueSectionBeingScanned; // dialogue_section_being_scanned
    public DialogueBeat? PreviousDialogueBeat; // previous_dialogue_beat
    public DialogueBeat? CurrentDialogueBeat; // current_dialogue_beat
    public int DialogueSectionsArePresent; // dialogue_sections_are_present
}

public sealed partial class IFNonterminals
{
    private int DialogueBeatClauseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = IFModule.BeatNameDbc; break;
            case 1: x = IFModule.SceneNameDbc; break;
            case 2: x = IFModule.AboutDbc; break;
            case 3: x = IFModule.IfDbc; break;
            case 4: x = IFModule.UnlessDbc; break;
            case 5: x = IFModule.AfterDbc; break;
            case 6: x = IFModule.ImmediatelyAfterDbc; break;
            case 7: x = IFModule.BeforeDbc; break;
            case 8: x = IFModule.RequiringNothingDbc; break;
            case 9: x = IFModule.RequiringDbc; break;
            case 10: x = IFModule.LaterDbc; break;
            case 11: x = IFModule.NextDbc; break;
            case 12: x = IFModule.FullyRecurringDbc; break;
            case 13: x = IFModule.PropertyDbc; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DialogueBeatStartingNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int DialogueBeatNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class DialogueBeats
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 6/Dialogue Beats.w", line);

    public static void NoteHeading(CompilerModule cm, Heading? h)
    {
        var m = cm.If;
        if (h!.HoldsDialogue) m.DialogueSectionBeingScanned = h;
        else m.DialogueSectionBeingScanned = null;
        m.PreviousDialogueBeat = null;
        m.CurrentDialogueBeat = null;
        m.DialogueSectionsArePresent = 1;
        DialogueNodes.ClearPrecursors(cm, 0);
    }

    public static int DialogueExists(CompilerModule cm) => cm.If.DialogueSectionsArePresent;

    public static DialogueBeat? New(CompilerModule cm, ParseNode? PN)
    {
        var m = cm.If;
        var f = cm.Foundation;
        var nts = m.Nonterminals;
        // Check that the beat is not indented
        if (m.DialogueSectionBeingScanned is null) InternalErrorException.Raise("cue outside dialogue section", "inform7/if-module/Chapter 6/Dialogue Beats.w", 84);
        if (Annotations.ReadInt(PN, Annotations.DialogueLevelAnnot) > 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_IndentedBeat", 86),
                "this dialogue beat seems to be indented",
                "which in dialogue would mean that it is part of something above it. " +
                "But all beats (unlike lines) are free-standing, and should not be " +
                "indented.");
        }
        var db = f.Memory.Create<DialogueBeat>();
        AssertionsNodeAnnotations.BeatDefinedHere.Set(PN!, db);
        var DW = Wordings.EmptyWording;
        var w1 = Annotations.ReadInt(PN, Annotations.DialogueDuringTextW1Annot);
        var w2 = Annotations.ReadInt(PN, Annotations.DialogueDuringTextW2Annot);
        var W = Wordings.New(w1, w2);
        if (w1 > 0 && Wordings.Nonempty(W)) DW = W;

        // Initialise the beat
        db.BeatName = Wordings.EmptyWording;
        db.SceneName = Wordings.EmptyWording;
        db.CueAt = PN;
        db.UnderHeading = m.DialogueSectionBeingScanned;
        db.AsInstance = null;
        db.AsScene = null;
        db.DuringScene = null;
        db.DuringSceneW = DW;
        db.Required = new List<Instance>();
        db.StartingBeat = 0;
        db.RequiringNothing = 0;
        db.ImmediatelyAfter = null;
        db.SomeTimeAfter = new List<ParseNode>();
        db.SomeTimeBefore = new List<ParseNode>();
        db.AboutList = new List<ParseNode>();
        db.Root = null;
        db.CompilationData = RTDialogueBeats.NewBeat(cm, PN, db)!;

        m.PreviousDialogueBeat = m.CurrentDialogueBeat;
        m.CurrentDialogueBeat = db;
        DialogueNodes.ClearPrecursors(cm, 0);

        // Parse the clauses just enough to classify them
        for (var clause = PN!.Down; clause is not null; clause = clause.Next)
        {
            var CW = Node.GetText(clause);
            if (Node.Is(clause, NodeType.DialogueClauseNt))
            {
                cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                Annotations.WriteInt(clause, CoreModule.DialogueBeatClauseAnnot, cm.Words.Nonterminals.MostRecentResult);
            }
            else InternalErrorException.Raise("damaged DIALOGUE_CUE_NT subtree", "inform7/if-module/Chapter 6/Dialogue Beats.w", 168);
        }
        // Look through the clauses for a name
        {
            var dialogueBeatNameCount = 0;
            for (var clause = PN.Down; clause is not null; clause = clause.Next)
            {
                var CW = Node.GetText(clause);
                switch (Annotations.ReadInt(clause, CoreModule.DialogueBeatClauseAnnot))
                {
                    case IFModule.BeatNameDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var NW = nts.DialogueBeatClause.GetRW(1);
                            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.Instance, NW) != 0)
                            {
                                var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                                NonUniqueInstanceProblem(cm, I, m.KDialogueBeat);
                            }
                            else
                            {
                                m.CurrentDialogueBeat.BeatName = NW;
                                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatStartingName, NW) != 0)
                                    m.CurrentDialogueBeat.StartingBeat = 1;
                            }
                            dialogueBeatNameCount++;
                            break;
                        }
                    case IFModule.SceneNameDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var SW = nts.DialogueBeatClause.GetRW(1);
                            var wa =
                                PreformUtilities.Merge(nts.DialogueBeatNameConstruction, 0,
                                    cm.Words.WordAssemblages.FromWording(SW));
                            m.CurrentDialogueBeat.BeatName = cm.Words.WordAssemblages.ToWording(wa);
                            wa = PreformUtilities.Merge(nts.DialogueBeatNameConstruction, 1,
                                cm.Words.WordAssemblages.FromWording(SW));
                            m.CurrentDialogueBeat.SceneName = cm.Words.WordAssemblages.ToWording(wa);
                            dialogueBeatNameCount++;
                            break;
                        }
                }
            }
            if (dialogueBeatNameCount > 1)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BeatNamedTwice", 253),
                    "this dialogue beat seems to be named more than once",
                    "which is not allowed. It can be anonymous, but otherwise can only have " +
                    "one name (either as a beat or as a scene, and not both).");
        }
        // Create the beat as an instance of the kind dialogue beat
        {
            var BW = db.BeatName;
            if (Wordings.Empty(BW))
            {
                var fauxName = Str.New();
                f.WriteTo(fauxName, "beat-%d", db.AllocationId + 1);
                BW = cm.Words.Feeds.FeedText(fauxName);
            }
            if (m.KDialogueBeat is null) InternalErrorException.Raise("DialogueKit has not created K_dialogue_beat", "inform7/if-module/Chapter 6/Dialogue Beats.w", 286);
            var prop = PropositionsAbstract.ToCreateSomething(cm, m.KDialogueBeat, BW);
            Assert.True(cm, prop, Certainty.CertainCe);
            db.AsInstance = Instances.Latest(cm);
        }
        return db;
    }

    public static void WriteDbc(CompilerModule cm, TextStream? OUT, int c)
    {
        var f = cm.Foundation;
        switch (c)
        {
            case IFModule.BeatNameDbc: f.WriteTo(OUT, "BEAT_NAME"); break;
            case IFModule.SceneNameDbc: f.WriteTo(OUT, "SCENE_NAME"); break;
            case IFModule.AboutDbc: f.WriteTo(OUT, "ABOUT"); break;
            case IFModule.IfDbc: f.WriteTo(OUT, "IF"); break;
            case IFModule.UnlessDbc: f.WriteTo(OUT, "UNLESS"); break;
            case IFModule.AfterDbc: f.WriteTo(OUT, "AFTER"); break;
            case IFModule.ImmediatelyAfterDbc: f.WriteTo(OUT, "IMMEDIATELY_AFTER"); break;
            case IFModule.BeforeDbc: f.WriteTo(OUT, "BEFORE"); break;
            case IFModule.RequiringDbc: f.WriteTo(OUT, "REQUIRING"); break;
            case IFModule.RequiringNothingDbc: f.WriteTo(OUT, "REQUIRING_NOTHING"); break;
            case IFModule.LaterDbc: f.WriteTo(OUT, "LATER"); break;
            case IFModule.NextDbc: f.WriteTo(OUT, "NEXT"); break;
            case IFModule.FullyRecurringDbc: f.WriteTo(OUT, "FULLY RECURRING"); break;
            case IFModule.PropertyDbc: f.WriteTo(OUT, "PROPERTY"); break;
            default: f.WriteTo(OUT, "?"); break;
        }
    }

    public static void NonUniqueInstanceProblem(CompilerModule cm, Instance? I, Kind? K)
    {
        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, Instances.GetName(cm, I, 0));
        Quiddity.Problems.Problems.QuoteSource(pm, 3, Instances.GetCreatingSentence(cm, I));
        CoreProblems.QuoteKind(cm, 4, Instances.ToKind(cm, I));
        CoreProblems.QuoteKind(cm, 5, K);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
            P("PM_BeatNameNotUnique", 301));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "%1 would like to make %5 called '%2', but there is %4 already called that " +
            "(created at %3).");
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static void MakeTiedScene(CompilerModule cm, ParseNode? p)
    {
        var db = AssertionsNodeAnnotations.BeatDefinedHere.Get(p!);
        if (db is not null && Wordings.Nonempty(db.SceneName))
        {
            var prop =
                PropositionsAbstract.ToCreateSomething(cm, cm.If.KScene, db.SceneName);
            Assert.True(cm, prop, Certainty.CertainCe);
            db.AsScene = Scenes.FromNamedConstant(cm, Instances.Latest(cm));
            Scenes.SetBeat(cm, db.AsScene, db);
        }
        if (db is not null && Wordings.Nonempty(db.DuringSceneW))
        {
            var W = db.DuringSceneW;
            Scene? S = null;
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.Instance, W) != 0)
            {
                var I = (Instance?)cm.Words.Nonterminals.MostRecentResultP;
                S = Scenes.FromNamedConstant(cm, I);
            }
            if (S is null)
            {
                var pm = cm.Problems;
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, W);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    P("...", 332));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "%1 would like to make a beat which, judging by its heading, " +
                    "should be restricted to the scene '%2'. But there is no such scene.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
            db.DuringScene = S;
        }
    }

    private static void NoPreviousBeatProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NoPreviousBeat", 411),
            "this dialogue beat asks to be performed after the previous one",
            "but in this dialogue section, there is no previous one.");

    public static void DecideCueSequencing(CompilerModule cm)
    {
        var nts = cm.If.Nonterminals;
        DialogueBeat? previous = null;
        foreach (var db in cm.Foundation.Memory.LoopOver<DialogueBeat>())
        {
            cm.Syntax.CurrentSentence = db.CueAt;
            // Parse the clauses for sequencing
            var iac = 0;
            for (var clause = db.CueAt!.Down; clause is not null; clause = clause.Next)
            {
                var CW = Node.GetText(clause);
                var c = Annotations.ReadInt(clause, CoreModule.DialogueBeatClauseAnnot);
                switch (c)
                {
                    case IFModule.NextDbc:
                        if (previous is not null && previous.UnderHeading == db.UnderHeading)
                        {
                            iac++;
                            db.ImmediatelyAfter = Rvalues.FromInstance(cm, previous.AsInstance);
                        }
                        else
                        {
                            NoPreviousBeatProblem(cm);
                        }
                        break;
                    case IFModule.LaterDbc:
                        if (previous is not null && previous.UnderHeading == db.UnderHeading)
                        {
                            var desc = Rvalues.FromInstance(cm, previous.AsInstance);
                            db.SomeTimeAfter!.Add(desc!);
                        }
                        else
                        {
                            NoPreviousBeatProblem(cm);
                        }
                        break;
                    case IFModule.ImmediatelyAfterDbc:
                    case IFModule.AfterDbc:
                    case IFModule.BeforeDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var A = nts.DialogueBeatClause.GetRW(1);
                            cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                            var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            ParseBeatList(cm, c, db, AL, ref iac);
                            break;
                        }
                    case IFModule.RequiringDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var A = nts.DialogueBeatClause.GetRW(1);
                            cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                            var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            ParseRequiredSpeakerList(cm, db, AL);
                            break;
                        }
                    case IFModule.RequiringNothingDbc:
                        db.RequiringNothing = 1;
                        break;
                }
            }
            if (iac > 1)
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_DoubleImmediateBeat", 406),
                    "this dialogue beat asks to be immediately after two or more other beats",
                    "either with 'next' or 'immediately after'. It can only give one.");
            DialogueNodes.FindDecisionsInBeat(cm, db);
            previous = db;
        }
    }

    public static void ParseBeatList(CompilerModule cm, int c, DialogueBeat? db, ParseNode? AL, ref int iac)
    {
        if (Node.Is(AL, Diagrams.AndNt))
        {
            ParseBeatList(cm, c, db, AL!.Down, ref iac);
            ParseBeatList(cm, c, db, AL.Down!.Next, ref iac);
        }
        else if (Node.Is(AL, Diagrams.UnparsedNounNt))
        {
            switch (c)
            {
                case IFModule.ImmediatelyAfterDbc:
                    {
                        var B = Node.GetText(AL);
                        var desc = ParseBeatName(cm, B);
                        if (desc is not null)
                        {
                            iac++;
                            db!.ImmediatelyAfter = desc;
                        }
                        break;
                    }
                case IFModule.AfterDbc:
                    {
                        var B = Node.GetText(AL);
                        var desc = ParseBeatName(cm, B);
                        if (desc is not null) db!.SomeTimeAfter!.Add(desc);
                        break;
                    }
                case IFModule.BeforeDbc:
                    {
                        var B = Node.GetText(AL);
                        var desc = ParseBeatName(cm, B);
                        if (desc is not null) db!.SomeTimeBefore!.Add(desc);
                        break;
                    }
            }
        }
    }

    public static void ParseRequiredSpeakerList(CompilerModule cm, DialogueBeat? db, ParseNode? AL)
    {
        if (Node.Is(AL, Diagrams.AndNt))
        {
            ParseRequiredSpeakerList(cm, db, AL!.Down);
            ParseRequiredSpeakerList(cm, db, AL.Down!.Next);
        }
        else if (Node.Is(AL, Diagrams.UnparsedNounNt))
        {
            var B = Node.GetText(AL);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionUncached, B) != 0)
            {
                var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                var I = Rvalues.ToInstance(cm, desc);
                if (I is not null)
                {
                    var K = Instances.ToKind(cm, I);
                    if (KindsBehaviour.IsObject(cm.Kinds, K))
                    {
                        db!.Required!.Add(I);
                        return;
                    }
                }
            }
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, B);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NotASpeaker", 474));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The dialogue beat %1 apparently requires a speaker (other than the player) " +
                "called '%2' to be present in order for it to be performed, but there's " +
                "nobody of that name.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    public static ParseNode? ParseBeatName(CompilerModule cm, Wording CW)
    {
        var pm = cm.Problems;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionUncached, CW) != 0)
        {
            var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            var K = Specifications.ToKind(cm, desc);
            if (Quiddity.Kinds.Kinds.Ne(K, cm.If.KDialogueBeat))
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, CW);
                CoreProblems.QuoteKind(cm, 3, K);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_NotABeat", 491));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The dialogue beat %1 refers to another beat with '%2', but that " +
                    "seems to describe %3.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return null;
            }
            return desc;
        }
        else
        {
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, CW);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), P("PM_UnrecognisedBeat", 502));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The dialogue beat %1 refers to another beat with '%2', but that " +
                "isn't something I recognise as a description.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            return null;
        }
    }

    public static void DecideCueTopics(CompilerModule cm)
    {
        var nts = cm.If.Nonterminals;
        foreach (var db in cm.Foundation.Memory.LoopOver<DialogueBeat>())
        {
            cm.Syntax.CurrentSentence = db.CueAt;
            for (var clause = db.CueAt!.Down; clause is not null; clause = clause.Next)
            {
                var CW = Node.GetText(clause);
                switch (Annotations.ReadInt(clause, CoreModule.DialogueBeatClauseAnnot))
                {
                    case IFModule.AboutDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var A = nts.DialogueBeatClause.GetRW(1);
                            cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                            var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            ParseTopic(cm, db.AboutList, AL, NodeType.DialogueCueNt);
                            break;
                        }
                    case IFModule.PropertyDbc:
                        {
                            cm.Words.Preform.ParseNtAgainstWordRange(nts.DialogueBeatClause, CW);
                            var A = nts.DialogueBeatClause.GetRW(1);
                            cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpArticledList, A);
                            var AL = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                            ParseProperty(cm, db, AL);
                            break;
                        }
                    case IFModule.FullyRecurringDbc:
                        MakeFullyRecurring(cm, db);
                        break;
                }
            }
        }
    }

    public static void ParseTopic(CompilerModule cm, List<ParseNode>? aboutList, ParseNode? AL, uint nt)
    {
        var pm = cm.Problems;
        if (Node.Is(AL, Diagrams.AndNt))
        {
            ParseTopic(cm, aboutList, AL!.Down, nt);
            ParseTopic(cm, aboutList, AL.Down!.Next, nt);
        }
        else if (Node.Is(AL, Diagrams.UnparsedNounNt))
        {
            var A = Node.GetText(AL);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionUncached, A) != 0)
            {
                var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                var K = Specifications.ToKind(cm, desc);
                if (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KObject) || KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    aboutList!.Add(desc!);
                }
                else
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, A);
                    CoreProblems.QuoteKind(cm, 3, K);
                    if (nt == NodeType.DialogueCueNt)
                    {
                        Quiddity.Problems.Problems.QuoteStream(pm, 4, Str.Literal("beat"));
                        Quiddity.Problems.Problems.QuoteStream(pm, 5, Str.Literal("about"));
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteStream(pm, 4, Str.Literal("line"));
                        Quiddity.Problems.Problems.QuoteStream(pm, 5, Str.Literal("to mention"));
                    }
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        P("PM_NotAnAboutTopic", 575));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "The dialogue %4 %1 is apparently %5 '%2', but that " +
                        "seems to be %3. (Dialogue can only be about objects: " +
                        "people, things, rooms, that sort of stuff.)");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                }
            }
            else
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, A);
                if (nt == NodeType.DialogueCueNt)
                {
                    Quiddity.Problems.Problems.QuoteStream(pm, 4, Str.Literal("beat"));
                    Quiddity.Problems.Problems.QuoteStream(pm, 5, Str.Literal("about"));
                }
                else
                {
                    Quiddity.Problems.Problems.QuoteStream(pm, 4, Str.Literal("line"));
                    Quiddity.Problems.Problems.QuoteStream(pm, 5, Str.Literal("to mention"));
                }
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    P("PM_UnrecognisedAboutTopic", 593));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The dialogue %4 %1 is apparently %5 '%2', but that " +
                    "isn't something I recognise as an object. (Dialogue can " +
                    "only be about objects: people, things, rooms, that sort of stuff.)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
    }

    public static void ParseProperty(CompilerModule cm, DialogueBeat? db, ParseNode? AL)
    {
        if (Node.Is(AL, Diagrams.AndNt))
        {
            ParseProperty(cm, db, AL!.Down);
            ParseProperty(cm, db, AL.Down!.Next);
        }
        else if (Node.Is(AL, Diagrams.UnparsedNounNt))
        {
            var A = Node.GetText(AL);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValueUncached, A) != 0)
            {
                var val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                if (Rvalues.IsCONSTANTConstruction(cm, val, cm.Kinds.ConProperty) != 0)
                {
                    var prn = Rvalues.ToProperty(cm, val);
                    if (Properties.IsEitherOr(cm, prn) != 0)
                    {
                        ApplyProperty(cm, db, prn);
                        return;
                    }
                }
                if (Specifications.IsDescription(cm, val) != 0 || Node.Is(val, (uint)CoreModule.TestValueNt))
                {
                    ApplyPropertyValue(cm, db, val);
                    return;
                }
                cm.Foundation.Log("Unexpected prop: $T\n", val);
            }
            else
            {
                cm.Foundation.Log("Unrecognised prop: '%W'\n", A);
            }
            var pm = cm.Problems;
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, A);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_UnrecognisedBeatProperty", 634));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The dialogue beat %1 should apparently be '%2', but that " +
                "isn't something I recognise as a property which a beat can have.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    public static void ApplyProperty(CompilerModule cm, DialogueBeat? db, Property? prn)
    {
        var subj = Instances.AsSubject(cm, db!.AsInstance);
        var prop = AdjectivalPredicates.NewAtomOnX(cm,
            EitherOrProperties.AsAdjective(cm, prn), 0);
        prop = Propositions.Concatenate(cm.Calculus,
            PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueBeat), prop);
        Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
    }

    public static void ApplyPropertyValue(CompilerModule cm, DialogueBeat? db, ParseNode? val)
    {
        var subj = Instances.AsSubject(cm, db!.AsInstance);
        var prop = Descriptions.ToProposition(cm, val);
        if (prop is not null)
        {
            prop = Propositions.Concatenate(cm.Calculus,
                PropositionsAbstract.PropToSetKind(cm, cm.If.KDialogueBeat), prop);
            Assert.TrueAbout(cm, prop, subj, Certainty.CertainCe);
        }
    }

    public static void MakeFullyRecurring(CompilerModule cm, DialogueBeat? db)
    {
        ApplyProperty(cm, db, cm.If.PRecurring);
        MakeFullyRecurringR(cm, db!.Root);
    }

    public static void MakeFullyRecurringR(CompilerModule cm, DialogueNode? node)
    {
        for (; node is not null; node = node.NextNode)
        {
            if (node.IfLine is not null) DialogueLines.ApplyProperty(cm, node.IfLine, cm.If.PRecurring);
            if (node.IfChoice is not null) DialogueChoices.ApplyProperty(cm, node.IfChoice, cm.If.PRecurring);
            if (node.ChildNode is not null) MakeFullyRecurringR(cm, node.ChildNode);
        }
    }
}
