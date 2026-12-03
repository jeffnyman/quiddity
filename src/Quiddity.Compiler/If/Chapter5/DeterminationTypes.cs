// Ported from Inform 7, if module: Chapter 5/Determination Types.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>determination_type_term</c>.</summary>
public sealed class DeterminationTypeTerm
{
    public ParseNode? What;
    public int Multiplicity;
}

/// <summary>Upstream's <c>determination_type</c>.</summary>
public sealed class DeterminationType
{
    public int NoValuesDescribed;
    public DeterminationTypeTerm[] Term = CArrays.New<DeterminationTypeTerm>(2);
}

public sealed partial class IFModule
{
    public const int MaxDeterminationTypeTerms = 2; // MAX_DETERMINATION_TYPE_TERMS
}

public static partial class DeterminationTypes
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Determination Types.w", line);

    public static int GetNoValuesDescribed(CompilerModule cm, DeterminationType? gty) => gty!.NoValuesDescribed;

    public static void Log(CompilerModule cm, DeterminationType? dt)
    {
        var f = cm.Foundation;
        if (dt is null) f.Log("<no-dt>");
        else if (dt.NoValuesDescribed == 0) f.Log("void");
        else
            for (var t = 0; t < dt.NoValuesDescribed; t++)
                f.Log("%s%d:$P%s", t > 0 ? " " : "", t, dt.Term[t].What,
                    dt.Term[t].Multiplicity != 0 ? "(multiple)" : "");
    }

    public static DeterminationType? New(CompilerModule cm)
    {
        var gty = new DeterminationType();
        for (var t = 0; t < IFModule.MaxDeterminationTypeTerms; t++)
        {
            gty.Term[t].What = null;
            gty.Term[t].Multiplicity = 0;
        }
        gty.NoValuesDescribed = 0;
        return gty;
    }

    /// <summary>A copy of a determination type, as upstream's assignment of the structure makes.</summary>
    public static DeterminationType Copy(DeterminationType from)
    {
        var gty = new DeterminationType { NoValuesDescribed = from.NoValuesDescribed };
        for (var t = 0; t < IFModule.MaxDeterminationTypeTerms; t++)
        {
            gty.Term[t].What = from.Term[t].What;
            gty.Term[t].Multiplicity = from.Term[t].Multiplicity;
        }
        return gty;
    }

    public static void AddTerm(CompilerModule cm, DeterminationType? gty, ParseNode? spec, int multipleFlag)
    {
        if (gty!.NoValuesDescribed >= IFModule.MaxDeterminationTypeTerms)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ThreeValuedLine", 65),
                "there can be at most two varying parts to a line of grammar",
                "so 'put [something] in [a container]' is allowed but 'put " +
                "[something] in [something] beside [a door]' is not.");
        }
        else
        {
            gty.Term[gty.NoValuesDescribed].What = spec;
            gty.Term[gty.NoValuesDescribed].Multiplicity = multipleFlag;
            gty.NoValuesDescribed++;
        }
    }

    public static ParseNode? GetSingleTerm(CompilerModule cm, DeterminationType? gty)
    {
        if (gty!.NoValuesDescribed == 1) return gty.Term[0].What;
        return null;
    }

    public static Kind? GetSingleKind(CompilerModule cm, DeterminationType? gty)
    {
        if (gty!.NoValuesDescribed == 1 && gty.Term[0].What is not null)
            return Specifications.ToKind(cm, gty.Term[0].What);
        return null;
    }

    public static void SetSingleTerm(CompilerModule cm, DeterminationType? gty, ParseNode? spec)
    {
        if (spec is null)
        {
            gty!.NoValuesDescribed = 0;
        }
        else
        {
            gty!.NoValuesDescribed = 1;
            gty.Term[0].What = spec;
            gty.Term[0].Multiplicity = 0;
        }
    }

    public static int MustPrecede(CompilerModule cm, DeterminationType? gty1, DeterminationType? gty2)
    {
        if (gty1!.NoValuesDescribed < gty2!.NoValuesDescribed) return 1;
        if (gty1.NoValuesDescribed > gty2.NoValuesDescribed) return 0;

        for (var t = 0; t < IFModule.MaxDeterminationTypeTerms; t++)
        {
            if (gty1.NoValuesDescribed == t) return 2; // NOT_APPLICABLE
            var cs = Specifications.CompareSpecificity(cm, gty1.Term[t].What, gty2.Term[t].What);
            if (cs == 1) return 1;
            if (cs == -1) return 0;
            if (gty1.Term[t].Multiplicity != 0 && gty2.Term[t].Multiplicity == 0)
                return 0;
            if (gty1.Term[t].Multiplicity == 0 && gty2.Term[t].Multiplicity != 0)
                return 1;
        }

        return 2; // NOT_APPLICABLE
    }
}
