// Ported from Inform 7, if module: Chapter 4/Named Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>named_action_pattern</c>.</summary>
public sealed class NamedActionPattern : Allocated
{
    public Noun? AsNoun;
    public List<ActionPattern>? Patterns;
    public Wording TextOfDeclaration;
    public NapCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>named_action_pattern_entry</c>.</summary>
public sealed class NamedActionPatternEntry : Allocated
{
    public ActionPattern? Behaviour;
    public ParseNode? WhereDecided;
}

public sealed partial class IFNonterminals
{
    private int NamedActionPatternR(Wording w, ref int x, ref object? xp) =>
        throw Seam.NotPorted("named_action_pattern_NTMR");
}

public static partial class NamedActionPatterns
{
    public static void Characterise(CompilerModule cm, ActionPattern? ap, Wording W) =>
        throw Seam.NotPorted("NamedActionPatterns__characterise");

    public static NamedActionPattern? Add(CompilerModule cm, ActionPattern? ap, Wording W) =>
        throw Seam.NotPorted("NamedActionPatterns__add");

    public static NamedActionPattern? ByName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("NamedActionPatterns__by_name");

    public static NamedActionPattern? New(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("NamedActionPatterns__new");

    public static int CoversAction(CompilerModule cm, NamedActionPattern? nap, ActionName? an) =>
        throw Seam.NotPorted("NamedActionPatterns__covers_action");
}
