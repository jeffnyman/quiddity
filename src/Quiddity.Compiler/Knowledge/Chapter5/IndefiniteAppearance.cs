// Ported from Inform 7, knowledge module: Chapter 5/Indefinite Appearance.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public static partial class PropertiesAppearance
{
    private const string Section = "Chapter 5/Indefinite Appearance.w";

    public static void Infer(CompilerModule cm, InferenceSubject? infs, ParseNode? spec)
    {
        var k = cm.Knowledge;
        foreach (var inf in Inferences.KnowledgeLoop(cm, infs, k.PropertyInf))
            if (PropertyInferences.GetProperty(cm, inf) == k.PIndefiniteAppearanceText)
            {
                // Issue a problem for a second appearance text
                CoreStandardProblems.InfsContradictionProblem(cm,
                    KnowledgeSigils.P("PM_TwoAppearances", Section, 35),
                    Inferences.WhereInferred(cm, inf), cm.Syntax.CurrentSentence, infs,
                    "seems to have two different descriptions",
                    "perhaps because you intended the second description to apply to something " +
                    "mentioned in between, but declared it in such a way that it was never the " +
                    "subject of an assertion. For instance, 'The Forest Clearing is northeast of " +
                    "the Woods.' makes the Forest Clearing the current room being discussed, but " +
                    "'Northeast of the Woods is the Forest Clearing.' leaves the room under " +
                    "discussion unchanged, because the Forest Clearing is not the subject of " +
                    "the sentence.");
                return;
            }
        k.PrevailingMood = Certainty.CertainCe;
        if (KindSubjects.ToKind(cm, infs) is not null &&
            InferenceSubjects.IsWithin(cm, infs, KindSubjects.FromKind(cm, cm.Kinds.KObject)) != 0)
            k.PrevailingMood = Certainty.LikelyCe;
        ValueProperties.Assert(cm, k.PIndefiniteAppearanceText, infs, spec, k.PrevailingMood);
    }

    public static void Reallocate(CompilerModule cm, InferenceSubject? infs)
    {
        var k = cm.Knowledge;
        foreach (var inf in Inferences.KnowledgeLoop(cm, infs, k.PropertyInf))
        {
            if (PropertyInferences.GetProperty(cm, inf) == k.PIndefiniteAppearanceText)
            {
                var txt = PropertyInferences.GetValue(cm, inf);
                cm.Syntax.CurrentSentence = Inferences.WhereInferred(cm, inf);
                if (PluginCalls.DefaultAppearance(cm, infs, txt) == 0)
                {
                    if (k.PDescription is not null &&
                        PropertyPermissions.Find(cm, infs, k.PDescription, 1) is not null)
                    {
                        ValueProperties.Assert(cm, k.PDescription, infs, txt, Certainty.CertainCe);
                    }
                    else CoreStandardProblems.InferenceProblem(cm,
                        KnowledgeSigils.P("PM_IndefiniteTextMeaningless", Section, 66),
                        infs, inf, "is not allowed",
                        "i.e., you can't write a double-quoted piece of text as a " +
                        "sentence all by itself here. Some kinds or kinds of value " +
                        "are allowed this - objects and scenes, for instance - but " +
                        "most are not. (They would need to provide a 'description' " +
                        "property.)");
                }
            }
        }
    }
}
