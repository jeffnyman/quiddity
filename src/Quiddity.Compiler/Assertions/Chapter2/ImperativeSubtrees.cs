// Ported from Inform 7, assertions module: Chapter 2/Imperative Subtrees.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int VerifyExpandedTextSubstitutionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("verify_expanded_text_substitution_NTMC");
}

public static partial class ImperativeSubtrees
{
    public static void AcceptAll(CompilerModule cm) =>
        throw Seam.NotPorted("ImperativeSubtrees__accept_all");

    public static void Accept(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ImperativeSubtrees__accept");

    public static void AcceptBody(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("ImperativeSubtrees__accept_body");

    public static void AcceptInner(CompilerModule cm, ParseNode? p, int acceptHeader) =>
        throw Seam.NotPorted("ImperativeSubtrees__accept_inner");

    public static void PoliceCodeBlock(CompilerModule cm, ParseNode? block, ControlStructurePhrase? context) =>
        throw Seam.NotPorted("ImperativeSubtrees__police_code_block");

    public static void PurgeOtherwiseIf(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__purge_otherwise_if");

    public static void PurgeEndMarkers(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__purge_end_markers");

    public static void PurgeBeginMarkers(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__purge_begin_markers");

    public static void InsertCbNodes(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__insert_cb_nodes");

    public static void ReadInsteadMarkers(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__read_instead_markers");

    public static void BreakUpSays(CompilerModule cm, ParseNode? block) =>
        throw Seam.NotPorted("ImperativeSubtrees__break_up_says");

    public static void UnrollSays(CompilerModule cm, ParseNode? cbNode, Wording W, int depth) =>
        throw Seam.NotPorted("ImperativeSubtrees__unroll_says");

    public static ParseNode? EndNode(CompilerModule cm, ParseNode? opening) =>
        throw Seam.NotPorted("ImperativeSubtrees__end_node");
}
