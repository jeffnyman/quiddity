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
    public static int GetNoValuesDescribed(CompilerModule cm, DeterminationType? gty) =>
        throw Seam.NotPorted("DeterminationTypes__get_no_values_described");

    public static void Log(CompilerModule cm, DeterminationType? dt) =>
        throw Seam.NotPorted("DeterminationTypes__log");

    public static DeterminationType? New(CompilerModule cm) =>
        throw Seam.NotPorted("DeterminationTypes__new");

    public static void AddTerm(CompilerModule cm, DeterminationType? gty, ParseNode? spec, int multipleFlag) =>
        throw Seam.NotPorted("DeterminationTypes__add_term");

    public static ParseNode? GetSingleTerm(CompilerModule cm, DeterminationType? gty) =>
        throw Seam.NotPorted("DeterminationTypes__get_single_term");

    public static Kind? GetSingleKind(CompilerModule cm, DeterminationType? gty) =>
        throw Seam.NotPorted("DeterminationTypes__get_single_kind");

    public static void SetSingleTerm(CompilerModule cm, DeterminationType? gty, ParseNode? spec) =>
        throw Seam.NotPorted("DeterminationTypes__set_single_term");

    public static int MustPrecede(CompilerModule cm, DeterminationType? gty1, DeterminationType? gty2) =>
        throw Seam.NotPorted("DeterminationTypes__must_precede");
}
