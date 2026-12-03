// Ported from Inform 7, if module: Chapter 3/The Player.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public NonlocalVariable? PlayerVar; // player_VAR
    public NonlocalVariable? TimeOfDayVar; // time_of_day_VAR
    public Instance? StartRoom; // start_room
    public Instance? StartObject; // start_object
    public Instance? PlayerCharacterObject; // player_character_object
    public Instance? IYourself; // I_yourself
}

public sealed partial class IFNonterminals
{
    private int NotablePlayerVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotablePlayerInstancesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ImplicitPlayerRelationshipC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>The shape of <c>Player::detect_bodysnatching</c>, whose last two arguments are written back.</summary>
public delegate int DetectBodysnatchingFn(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart);

/// <summary>The shape of <c>Player::irregular_genitive</c>, whose last argument is written back.</summary>
public delegate int IrregularGenitiveFn(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety);

public static partial class Player
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/The Player.w", line);

    public static void Start(CompilerModule cm)
    {
        PluginCalls.Plug(cm, CoreModule.ProductionLinePlug,
            (Func<CompilerModule, int, int, StopwatchTimer?, int>)ProductionLine);
        PluginCalls.Plug(cm, CoreModule.NewVariableNotifyPlug, (Func<CompilerModule, NonlocalVariable?, int>)NewVariableNotify);
        PluginCalls.Plug(cm, CoreModule.VariableValueNotifyPlug,
            (Func<CompilerModule, NonlocalVariable?, ParseNode?, int>)VariableSetWarning);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug, (Func<CompilerModule, Instance?, int>)NewInstanceNotify);
        PluginCalls.Plug(cm, CoreModule.IrregularGenitiveInAssemblyPlug, (IrregularGenitiveFn)IrregularGenitive);
        PluginCalls.Plug(cm, CoreModule.CompleteModelPlug, (Func<CompilerModule, int, int>)CompleteModel);
        PluginCalls.Plug(cm, CoreModule.RefineImplicitNounPlug, (Func<CompilerModule, ParseNode?, int>)RefineImplicitNoun);
        PluginCalls.Plug(cm, CoreModule.DetectBodysnatchingPlug, (DetectBodysnatchingFn)DetectBodysnatching);
    }

    public static int ProductionLine(CompilerModule cm, int stage, int debugging, StopwatchTimer? sequenceTimer)
    {
        if (stage == CoreModule.TablesCseq)
            Sequence.Bench(cm, sequenceTimer, "RTPlayer__InitialSituation", RTPlayer.InitialSituation);
        return 0;
    }

    /// <summary>Upstream's paragraph "Alias the player variable to the yourself object".</summary>
    private static void AliasPlayer(CompilerModule cm)
    {
        var subj = Instances.AsSubject(cm, cm.If.IYourself);
        InferenceSubjects.AliasToNonlocalVariable(cm, subj, cm.If.PlayerVar);
        NonlocalVariables.SetAlias(cm, cm.If.PlayerVar, subj);
    }

    public static int NewVariableNotify(CompilerModule cm, NonlocalVariable? nlv)
    {
        var m = cm.If;
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotablePlayerVariables, nlv!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0:
                    m.PlayerVar = nlv;
                    RTPlayer.PlayerSchema(cm, m.PlayerVar);
                    if (m.IYourself is not null) AliasPlayer(cm);
                    break;
                case 1:
                    m.TimeOfDayVar = nlv;
                    RTVariables.MakeInitialisable(cm, m.TimeOfDayVar);
                    break;
            }
        }
        return 0;
    }

    public static int NewInstanceNotify(CompilerModule cm, Instance? inst)
    {
        var m = cm.If;
        var IW = Instances.GetName(cm, inst, 0);
        if (cm.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NotablePlayerInstances, IW) != 0)
        {
            m.IYourself = inst; m.PlayerCharacterObject = m.IYourself;
            if (m.PlayerVar is not null) AliasPlayer(cm);
        }
        return 0;
    }

    public static Instance? GetStartRoom(CompilerModule cm) => cm.If.StartRoom;

    public static int VariableSetWarning(CompilerModule cm, NonlocalVariable? nlv, ParseNode? val)
    {
        if (nlv == cm.If.PlayerVar)
        {
            var npc = Rvalues.ToObjectInstance(cm, val);
            if (npc is not null)
            {
                cm.If.PlayerCharacterObject = npc;
                return 1;
            }
        }
        return 0;
    }

    public static int DetectBodysnatching(CompilerModule cm, InferenceSubject? body, ref int snatcher, ref InferenceSubject? counterpart)
    {
        var m = cm.If;
        if ((m.PlayerCharacterObject == m.IYourself) ||
            (m.PlayerCharacterObject is null) || (m.IYourself is null)) return 0;

        var KP = Instances.ToKind(cm, m.PlayerCharacterObject);
        var KY = Instances.ToKind(cm, m.IYourself);

        if (Quiddity.Kinds.Kinds.ConformsTo(cm.Kinds, KP, KY) && !Quiddity.Kinds.Kinds.Eq(KP, KY))
        {
            if (body == Instances.AsSubject(cm, m.PlayerCharacterObject))
            {
                snatcher = 0;
                counterpart = Instances.AsSubject(cm, m.IYourself);
                return 1;
            }
            if (body == Instances.AsSubject(cm, m.IYourself))
            {
                snatcher = 1;
                counterpart = Instances.AsSubject(cm, m.PlayerCharacterObject);
                return 1;
            }
        }
        else
        {
            if (body == Instances.AsSubject(cm, m.PlayerCharacterObject))
            {
                snatcher = 1;
                counterpart = Instances.AsSubject(cm, m.IYourself);
                return 1;
            }
            if (body == Instances.AsSubject(cm, m.IYourself))
            {
                snatcher = 0;
                counterpart = Instances.AsSubject(cm, m.PlayerCharacterObject);
                return 1;
            }
        }
        return 0;
    }

    public static int IrregularGenitive(CompilerModule cm, InferenceSubject? owner, TextStream? genitive, ref int propriety)
    {
        var m = cm.If;
        if (owner == Instances.AsSubject(cm, m.IYourself))
        {
            cm.Foundation.WriteTo(genitive, "your ");
            propriety = 1;
            return 1;
        }
        if ((m.PlayerCharacterObject is not null) && (m.IYourself is not null) &&
            (m.PlayerCharacterObject != m.IYourself) &&
            (owner == Instances.AsSubject(cm, m.PlayerCharacterObject)))
        {
            cm.Foundation.WriteTo(genitive, "your ");
            propriety = 1;
            return 1;
        }
        return 0;
    }

    public static int RefineImplicitNoun(CompilerModule cm, ParseNode? p)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ImplicitPlayerRelationship, Node.GetText(p)) != 0)
        {
            Refiner.GiveSubjectToNoun(cm, p, Instances.AsSubject(cm, cm.If.PlayerCharacterObject));
            return 1;
        }
        return 0;
    }

    public static int CompleteModel(CompilerModule cm, int stage)
    {
        var m = cm.If;
        if ((stage == KnowledgeModule.WorldStageIii) && (m.IYourself is not null))
        {
            var pSsn = ValueProperties.NewNameless(cm, Str.Literal("saved_short_name"), cm.Kinds.KText);
            ValueProperties.Assert(cm, pSsn, Instances.AsSubject(cm, m.IYourself),
                Rvalues.FromUnescapedWording(cm, cm.Words.Feeds.FeedText(Str.Literal("yourself"))), Certainty.CertainCe);
        }
        if (stage == KnowledgeModule.WorldStageIv)
        {
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if ((Spatial.ObjectIsARoom(cm, I) != 0) && (m.StartRoom is null)
                    && Projects.DrawsFromSourceFile(Task.Project(cm), Instances.GetCreatingFile(cm, I)))
                    m.StartRoom = I;
            foreach (var I in Instances.LoopOverInstances(cm, cm.Kinds.KObject))
                if ((Spatial.ObjectIsARoom(cm, I) != 0) && (m.StartRoom is null))
                    m.StartRoom = I;
            m.StartObject = m.StartRoom;

            if ((m.StartRoom is null) && (Task.WrapsExistingStoryfile(cm) == 0))
            {
                StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NoStartRoom", 298),
                    "There doesn't seem to be any location in this story, so there's " +
                    "nowhere for the player to begin. This may be because I have " +
                    "misunderstood what was meant to be a room and what wasn't: I " +
                    "only know something is a room if you tell me explicitly ('The " +
                    "Observatory is a room') or if you imply it by giving map " +
                    "directions ('East of the Observatory is the Planetarium').");
                return 0;
            }

            if (m.PlayerCharacterObject is not null)
            {
                m.StartObject = Spatial.Progenitor(cm, m.PlayerCharacterObject);
                if (m.StartObject is not null)
                {
                    m.StartRoom = m.StartObject;
                    while ((m.StartRoom is not null) && (Spatial.Progenitor(cm, m.StartRoom) is not null))
                        m.StartRoom = Spatial.Progenitor(cm, m.StartRoom);
                    if ((m.StartRoom is not null) && (Spatial.ObjectIsARoom(cm, m.StartRoom) == 0))
                    {
                        CoreStandardProblems.ObjectProblem(cm, P("PM_StartsOutsideRooms", 321),
                            m.StartObject,
                            "seems to be where the player is supposed to begin",
                            "but (so far as I know) it is not a room, nor is it ultimately " +
                            "contained inside a room.");
                    }
                    foreach (var _ in Inferences.PositiveKnowledgeLoop(cm,
                        Instances.AsSubject(cm, m.PlayerCharacterObject), m.PartOfInf))
                    {
                        CoreStandardProblems.ObjectProblem(cm, P("PM_PlayerIsPart", 330),
                            m.StartObject,
                            "seems to have the player attached as a component part",
                            "which is not allowed. The player can be in a room, or " +
                            "inside a container, or on a supporter, but can't be part " +
                            "of something.");
                    }
                }
            }
        }
        return 0;
    }
}
