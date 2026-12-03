// Ported from Inform 7, if module: Chapter 6/Performance Styles.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>performance_style</c>.</summary>
public sealed class PerformanceStyle : Allocated
{
    public Instance? AsInstance;
    public Wording StemOfName;
}

public sealed partial class IFModule
{
    public const int ConstantPerformanceStyleAnnot = 131; // constant_performance_style_ANNOT
    public const int NoDefinedAnnotValues = 131; // NO_DEFINED_ANNOT_VALUES

    public Kind? KPerformanceStyle; // K_performance_style
    public PerformanceStyle? PsSpokenNormally; // PS_spoken_normally
}

public sealed partial class IFNonterminals
{
    private int PerformanceStyleNameConventionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int NotablePerformanceStylesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class PerformanceStyles
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 6/Performance Styles.w", line);

    // The shape of a COMPARE_CONSTANT_PLUG function, whose int * result is by reference.
    private delegate int CompareConstantFn(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv);

    public static void Start(CompilerModule cm)
    {
        DeclareAnnotations(cm);
        PluginCalls.Plug(cm, CoreModule.NewInstanceNotifyPlug, (Func<CompilerModule, Instance?, int>)NewNamedInstanceNotify);
        PluginCalls.Plug(cm, CoreModule.NewBaseKindNotifyPlug,
            (Func<CompilerModule, Kind?, TextStream?, Wording, int>)NewBaseKindNotify);
        PluginCalls.Plug(cm, CoreModule.CompareConstantPlug, (CompareConstantFn)CompareCONSTANT);
    }

    public static int NewBaseKindNotify(CompilerModule cm, Kind? newBase, TextStream? name, Wording W)
    {
        if (Str.EqWideString(name, "PERFORMANCE_STYLE_TY"))
        {
            cm.If.KPerformanceStyle = newBase; return 1;
        }
        return 0;
    }

    public static int NewNamedInstanceNotify(CompilerModule cm, Instance? I)
    {
        if (cm.If.KScene is not null && Quiddity.Kinds.Kinds.Eq(Instances.ToKind(cm, I), cm.If.KPerformanceStyle))
        {
            New(cm, I);
            return 1;
        }
        return 0;
    }

    public static ParseNode? RvalueFromPerformanceStyle(CompilerModule cm, PerformanceStyle? val)
    {
        var spec = Node.New(cm.Syntax, (uint)CoreModule.ConstantNt);
        AssertionsNodeAnnotations.KindOfValue.Set(spec, cm.If.KPerformanceStyle);
        AssertionsNodeAnnotations.ConstantPerformanceStyle.Set(spec, val);
        return spec;
    }

    public static PerformanceStyle? RvalueToPerformanceStyle(CompilerModule cm, ParseNode? spec) =>
        spec is null ? null : AssertionsNodeAnnotations.ConstantPerformanceStyle.Get(spec);

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2, ref int rv)
    {
        var K = AssertionsNodeAnnotations.KindOfValue.Get(spec1!);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KPerformanceStyle))
        {
            if (RvalueToPerformanceStyle(cm, spec1) == RvalueToPerformanceStyle(cm, spec2))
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
        Annotations.DeclareType(cm.Syntax, IFModule.ConstantPerformanceStyleAnnot,
            (output, p) => WriteConstantPerformanceStyleANNOT(cm, output, p));
        Annotations.Allow(cm.Syntax, (uint)CoreModule.ConstantNt, IFModule.ConstantPerformanceStyleAnnot);
    }

    public static void WriteConstantPerformanceStyleANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        var ps = AssertionsNodeAnnotations.ConstantPerformanceStyle.Get(p!);
        if (ps is not null)
            cm.Foundation.WriteTo(OUT, " {performance_style: %I}", ps.AsInstance);
    }

    public static Wording GetName(CompilerModule cm, PerformanceStyle? ps) => Instances.GetName(cm, ps!.AsInstance, 0);

    public static PerformanceStyle? Default(CompilerModule cm) => cm.If.PsSpokenNormally;

    public static void New(CompilerModule cm, Instance? I)
    {
        var ps = cm.Foundation.Memory.Create<PerformanceStyle>();
        // Initialise the performance style
        ps.AsInstance = I;
        I!.AsSubject!.AdditionalDataForFeatures[cm.If.PerformanceStylesFeature!.AllocationId] = ps;
        var W = Instances.GetName(cm, I, 0);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotablePerformanceStyles, W) != 0)
            cm.If.PsSpokenNormally = ps;
        ps.StemOfName = Wordings.EmptyWording;
        var N = Instances.GetName(cm, I, 0);
        var pm = cm.Problems;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.PerformanceStyleNameConvention, N) != 0)
        {
            ps.StemOfName = cm.If.Nonterminals.PerformanceStyleNameConvention.GetRW(1);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.DialogueLineClause, ps.StemOfName) != 0 &&
                cm.Words.Nonterminals.MostRecentResult != IFModule.StyleDlc)
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, ps.StemOfName);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    P("PM_AmbiguousPerformanceStyle", 125));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The sentence %1 creates a performance style which would have " +
                    "to be used by marking a line as '(%2)', but that already has " +
                    "a meaning as a line annotation, so this would be ambiguous. " +
                    "Call it something else?");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
        else
        {
            Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
            Quiddity.Problems.Problems.QuoteWording(pm, 2, N);
            StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                P("PM_NonspokenPerformanceStyle", 137));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The sentence %1 creates a performance style called '%2', " +
                "but all performance style names have to begin with 'spoken' " +
                "(for example, 'spoken quickly').");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
        }
    }

    public static PerformanceStyle? FromNamedConstant(CompilerModule cm, Instance? I)
    {
        if (cm.If.KPerformanceStyle is null) return null;
        var K = Instances.ToKind(cm, I);
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KPerformanceStyle))
            return (PerformanceStyle?)I!.AsSubject!.AdditionalDataForFeatures[cm.If.PerformanceStylesFeature!.AllocationId];
        return null;
    }

    public static PerformanceStyle? ParseStyle(CompilerModule cm, Wording CW)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionUncached, CW) != 0)
        {
            var desc = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            var K = Specifications.ToKind(cm, desc);
            if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KPerformanceStyle))
            {
                var I = Rvalues.ToInstance(cm, desc);
                if (I is not null)
                {
                    var found = FromNamedConstant(cm, I);
                    if (found is not null) return found;
                }
            }
        }

        foreach (var ps in cm.Foundation.Memory.LoopOver<PerformanceStyle>())
            if (cm.Words.Wordings.Match(CW, ps.StemOfName))
                return ps;

        var pm = cm.Problems;
        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
        Quiddity.Problems.Problems.QuoteWording(pm, 2, CW);
        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
            P("PM_LineInUnknownPerformanceStyle", 209));
        Quiddity.Problems.Problems.IssueProblemSegment(pm,
            "The dialogue line %1 is apparently spoken in the style '%2', but that " +
            "doesn't seem to correspond to any style I know of.");
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.If.Nonterminals.ActionPattern, CW) != 0)
        {
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                " (I notice that this text looks like an action, though. Maybe " +
                "you missed out the word 'before' or 'after' before the action, " +
                "to say whether the line is delivered before or after it takes place?)");
        }
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
        return null;
    }
}
