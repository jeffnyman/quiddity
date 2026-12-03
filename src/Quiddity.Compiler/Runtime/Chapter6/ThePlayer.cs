// Ported from Inform 7, runtime module: Chapter 6/The Player.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTPlayer
{
    public static void CompileGenericConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTPlayer__compile_generic_constants");

    public static void InitialSituation(CompilerModule cm) =>
        throw Seam.NotPorted("RTPlayer__InitialSituation");

    public static void InitialSituationDefine(CompilerModule cm, int id, int val) =>
        throw Seam.NotPorted("RTPlayer__InitialSituation_define");

    public static void PlayerSchema(CompilerModule cm, NonlocalVariable? nlv) =>
        throw Seam.NotPorted("RTPlayer__player_schema");
}
