// Ported from Inform 7, if module: Chapter 4/Explicit Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>explicit_action</c>.</summary>
public sealed class ExplicitAction
{
    public int Request;
    public ActionName? Action;
    public ParseNode? Actor;
    public ParseNode? FirstNoun;
    public ParseNode? SecondNoun;
    public ActionPattern? AsDescribed;
}

public sealed partial class IFModule
{
    public const int UnderspecificEaFailure = 1; // UNDERSPECIFIC_EA_FAILURE
    public const int OverspecificEaFailure = 2; // OVERSPECIFIC_EA_FAILURE
}

public static partial class ExplicitActions
{
    public static ExplicitAction? FromActionPattern(CompilerModule cm, ActionPattern? ap, ref int reason) =>
        throw Seam.NotPorted("ExplicitActions__from_action_pattern");

    public static int ApUnderspecific(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ExplicitActions__ap_underspecific");

    public static int ClauseUnspecific(CompilerModule cm, ActionPattern? ap, int C) =>
        throw Seam.NotPorted("ExplicitActions__clause_unspecific");

    public static int ApOverspecific(CompilerModule cm, ActionPattern? ap) =>
        throw Seam.NotPorted("ExplicitActions__ap_overspecific");
}
