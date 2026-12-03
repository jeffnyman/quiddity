// Ported from Inform 7, if module: Chapter 5/Property Visibility.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>parsing_pp_data</c>.</summary>
public sealed class ParsingPpData : Allocated
{
    public int VisibilityLevelInParser;
    public Wording VisibilityCondition;
    public ParseNode? VisibilitySentence;
}

public sealed partial class IFModule
{
    public const int NoVisibilityLevel = 0; // NO_VISIBILITY_LEVEL
    public const int ReferringToVisibilityLevel = 1; // REFERRING_TO_VISIBILITY_LEVEL
    public const int DescribingVisibilityLevel = 2; // DESCRIBING_VISIBILITY_LEVEL
}

public static partial class Visibility
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Property Visibility.w", line);

    // Upstream's PP_FEATURE_DATA(parsing, pp).
    private static ParsingPpData Data(CompilerModule cm, PropertyPermission? pp) =>
        (ParsingPpData)pp!.FeaturePp[cm.If.ParsingFeature!.AllocationId]!;

    public static ParsingPpData? NewPpData(CompilerModule cm, PropertyPermission? pp)
    {
        var pd = cm.Foundation.Memory.Create<ParsingPpData>();
        pd.VisibilityLevelInParser = IFModule.NoVisibilityLevel;
        pd.VisibilityCondition = Wordings.EmptyWording;
        pd.VisibilitySentence = null;
        return pd;
    }

    public static int NewPermissionNotify(CompilerModule cm, PropertyPermission? newPp)
    {
        newPp!.FeaturePp[cm.If.ParsingFeature!.AllocationId] = NewPpData(cm, newPp);
        return 0;
    }

    public static int Set(CompilerModule cm, Property? pr, InferenceSubject? subj, int level, Wording WHENW)
    {
        var upto = 1;
        if (Properties.IsEitherOr(cm, pr) == 0) upto = 0;
        for (var parity = 0; parity <= upto; parity++)
        {
            var seekPrn = parity == 0 ? pr : EitherOrProperties.GetNegation(cm, pr);
            if (seekPrn is not null && PropertyPermissions.Find(cm, subj, seekPrn, 1) is not null)
            {
                var pp = PropertyPermissions.Grant(cm, subj, seekPrn, 0);
                Data(cm, pp).VisibilityLevelInParser = level;
                Data(cm, pp).VisibilityCondition = WHENW;
                Data(cm, pp).VisibilitySentence = cm.Syntax.CurrentSentence;
                return 1;
            }
        }
        return 0;
    }

    public static int AnyPropertyVisibleToSubject(CompilerModule cm, InferenceSubject? subj, int allowInheritance)
    {
        foreach (var pr in cm.Foundation.Memory.LoopOver<Property>())
        {
            var pp = PropertyPermissions.Find(cm, subj, pr, allowInheritance);
            if (pp is not null && Data(cm, pp).VisibilityLevelInParser > 0)
                return 1;
        }
        return 0;
    }

    public static int GetLevel(CompilerModule cm, PropertyPermission? pp) => Data(cm, pp).VisibilityLevelInParser;

    public static ParseNode? GetCondition(CompilerModule cm, PropertyPermission? pp)
    {
        var W = Data(cm, pp).VisibilityCondition;
        if (Wordings.Empty(W)) return null;
        ParseNode? spec;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SCondition, W) != 0)
            spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        else spec = Specifications.NewUNKNOWN(cm, W);
        if (Dash.ValidateConditionalClause(cm, spec) == 0)
        {
            cm.Syntax.CurrentSentence = Data(cm, pp).VisibilitySentence;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_BadVisibilityWhen", 97),
                "the condition after 'when' makes no sense to me",
                "although otherwise this worked - it is only the part after 'when' " +
                "which I can't follow.");
            Data(cm, pp).VisibilityCondition = Wordings.EmptyWording;
            return null;
        }
        return spec;
    }

    public static void LogParsingVisibility(CompilerModule cm, InferenceSubject? infs)
    {
        var f = cm.Foundation;
        f.Log("Permissions for $j:\n", infs);
        foreach (var pp in InferenceSubjects.GetPermissions(cm, infs)!)
            f.Log("$Y: visibility %d, condition %W\n",
                PropertyPermissions.GetProperty(cm, pp),
                Data(cm, pp).VisibilityLevelInParser,
                Data(cm, pp).VisibilityCondition);
        if (InferenceSubjects.NarrowestBroaderSubject(cm, infs) is not null)
            LogParsingVisibility(cm, InferenceSubjects.NarrowestBroaderSubject(cm, infs));
    }
}
