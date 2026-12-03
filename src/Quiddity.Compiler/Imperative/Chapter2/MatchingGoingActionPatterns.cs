// Ported from Inform 7, imperative module: Chapter 2/Matching Going Action Patterns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int NowhereCpmc = 26; // NOWHERE_CPMC
    public const int SomewhereCpmc = 27; // SOMEWHERE_CPMC
    public const int NotNowhereCpmc = 28; // NOT_NOWHERE_CPMC
    public const int NoDefinedCpmcValues = 28; // NO_DEFINED_CPMC_VALUES
}

public static partial class RTGoing
{
    public static int SetPatternMatchRequirements(CompilerModule cm, ActionPattern? ap, ref int cpm, ref int needed, ref ApClause? neededApoc) =>
        throw Seam.NotPorted("RTGoing__set_pattern_match_requirements");

    public static int CompilePatternMatchClause(CompilerModule cm, ActionPattern? ap, int cpmc) =>
        throw Seam.NotPorted("RTGoing__compile_pattern_match_clause");
}
