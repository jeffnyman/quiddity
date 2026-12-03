// Ported from Inform 7, if module: Chapter 6/Dialogue.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public const int ConstantDialogueBeatAnnot = 128; // constant_dialogue_beat_ANNOT
    public const int ConstantDialogueLineAnnot = 129; // constant_dialogue_line_ANNOT
    public const int ConstantDialogueChoiceAnnot = 130; // constant_dialogue_choice_ANNOT

    public Kind? KDialogueBeat; // K_dialogue_beat
    public Kind? KDialogueLine; // K_dialogue_line
    public Kind? KDialogueChoice; // K_dialogue_choice
    public Property? PElaborated; // P_elaborated
    public Property? PPerformed; // P_performed
    public Activity? AvOfferingADialogueChoice; // AV_offering_a_dialogue_choice
    public Activity? AvPerformingDialogue; // AV_performing_dialogue
}

public sealed partial class IFNonterminals
{
    private int NotableDialoguePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotableDialogueActivitiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Dialogue
{
    // The shape of a COMPARE_CONSTANT_PLUG function, whose int * result is by reference.
    private delegate int CompareConstantFn(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv);

    public static void Start(CompilerModule cm)
    {
        DeclareAnnotations(cm);
        PluginCalls.Plug(cm, CoreModule.NewActivityNotifyPlug, (Func<CompilerModule, Activity?, int>)NewActivityNotify);
        PluginCalls.Plug(cm, CoreModule.NewPropertyNotifyPlug, (Func<CompilerModule, Property?, int>)NewPropertyNotify);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.CompareConstantPlug, (CompareConstantFn)CompareCONSTANT);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "DIALOGUE_BEAT_TY"))
        {
            cm.If.KDialogueBeat = newBase; return 1;
        }
        if (Str.EqWideString(name, "DIALOGUE_LINE_TY"))
        {
            cm.If.KDialogueLine = newBase; return 1;
        }
        if (Str.EqWideString(name, "DIALOGUE_CHOICE_TY"))
        {
            cm.If.KDialogueChoice = newBase; return 1;
        }
        return 0;
    }

    public static int NewPropertyNotify(CompilerModule cm, Property? prn)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableDialogueProperties, prn!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: cm.If.PElaborated = prn; break;
                case 1: cm.If.PPerformed = prn; break;
            }
        }
        return 0;
    }

    public static int NewActivityNotify(CompilerModule cm, Activity? av)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableDialogueActivities, av!.Name) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: cm.If.AvOfferingADialogueChoice = av; break;
                case 1: cm.If.AvPerformingDialogue = av; break;
            }
        }
        return 0;
    }

    // Upstream's CONV_FROM macro.
    private static ParseNode ConvFrom<T>(CompilerModule cm, ObjectAnnotation<T> annot, T? val, Kind? K) where T : class
    {
        var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
        AssertionsNodeAnnotations.KindOfValue.Set(spec, K);
        annot.Set(spec, val);
        return spec;
    }

    // Upstream's CONV_TO macro.
    private static T? ConvTo<T>(ObjectAnnotation<T> annot, ParseNode? spec) where T : class =>
        spec is null ? null : annot.Get(spec);

    public static ParseNode? RvalueFromDialogueBeat(CompilerModule cm, DialogueBeat? val) =>
        ConvFrom(cm, AssertionsNodeAnnotations.ConstantDialogueBeat, val, cm.If.KDialogueBeat);

    public static DialogueBeat? RvalueToDialogueBeat(CompilerModule cm, ParseNode? spec) =>
        ConvTo(AssertionsNodeAnnotations.ConstantDialogueBeat, spec);

    public static ParseNode? RvalueFromDialogueLine(CompilerModule cm, DialogueLine? val) =>
        ConvFrom(cm, AssertionsNodeAnnotations.ConstantDialogueLine, val, cm.If.KDialogueLine);

    public static DialogueLine? RvalueToDialogueLine(CompilerModule cm, ParseNode? spec) =>
        ConvTo(AssertionsNodeAnnotations.ConstantDialogueLine, spec);

    public static ParseNode? RvalueFromDialogueChoice(CompilerModule cm, DialogueChoice? val) =>
        ConvFrom(cm, AssertionsNodeAnnotations.ConstantDialogueChoice, val, cm.If.KDialogueChoice);

    public static DialogueChoice? RvalueToDialogueChoice(CompilerModule cm, ParseNode? spec) =>
        ConvTo(AssertionsNodeAnnotations.ConstantDialogueChoice, spec);

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv)
    {
        var K = AssertionsNodeAnnotations.KindOfValue.Get(spec1!);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueBeat))
        {
            if (RvalueToDialogueBeat(cm, spec1) == RvalueToDialogueBeat(cm, spec2))
            {
                rv = 1;
            }
            rv = 0;
            return 1;
        }
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueLine))
        {
            if (RvalueToDialogueLine(cm, spec1) == RvalueToDialogueLine(cm, spec2))
            {
                rv = 1;
            }
            rv = 0;
            return 1;
        }
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueChoice))
        {
            if (RvalueToDialogueChoice(cm, spec1) == RvalueToDialogueChoice(cm, spec2))
            {
                rv = 1;
            }
            rv = 0;
            return 1;
        }
        return 0;
    }

    public static void DeclareAnnotations(CompilerModule cm)
    {
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantDialogueBeatAnnot,
            (output, p) => WriteConstantDialogueBeatANNOT(cm, output, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantDialogueBeatAnnot);
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantDialogueLineAnnot,
            (output, p) => WriteConstantDialogueLineANNOT(cm, output, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantDialogueLineAnnot);
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantDialogueChoiceAnnot,
            (output, p) => WriteConstantDialogueChoiceANNOT(cm, output, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantDialogueChoiceAnnot);
    }

    public static void WriteConstantDialogueBeatANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var db = AssertionsNodeAnnotations.ConstantDialogueBeat.Get(p!);
        if (db is not null)
            cm.Foundation.WriteTo(OUT, " {dialogue beat: %I}", db.AsInstance);
    }

    public static void WriteConstantDialogueLineANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var dl = AssertionsNodeAnnotations.ConstantDialogueLine.Get(p!);
        if (dl is not null)
            cm.Foundation.WriteTo(OUT, " {dialogue line: %I}", dl.AsInstance);
    }

    public static void WriteConstantDialogueChoiceANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var dc = AssertionsNodeAnnotations.ConstantDialogueChoice.Get(p!);
        if (dc is not null)
            cm.Foundation.WriteTo(OUT, " {dialogue choice: %I}", dc.AsInstance);
    }

    public static void AfterPass1(CompilerModule cm)
    {
        DialogueBeats.DecideCueSequencing(cm);
        DialogueLines.DecideLineMentions(cm);
        DialogueChoices.DecideChoicePerforms(cm);
    }
}
