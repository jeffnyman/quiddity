// Ported from Inform 7, core module: Chapter 2/Supplementary Quotes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public static partial class CoreProblems
{
    public static void QuoteSpec(CompilerModule cm, int t, ParseNode? p) =>
        throw Seam.NotPorted("Problems__quote_spec");

    public static void ExpandSpec(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_spec");

    public static void QuoteRelation(CompilerModule cm, int t, BinaryPredicate? p) =>
        throw Seam.NotPorted("Problems__quote_relation");

    public static void ExpandRelation(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_relation");

    public static void QuotePhrase(CompilerModule cm, int t, IdBody? p) =>
        throw Seam.NotPorted("Problems__quote_phrase");

    public static void ExpandPhrase(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_phrase");

    public static void QuoteExtension(CompilerModule cm, int t, InformExtension? p) =>
        throw Seam.NotPorted("Problems__quote_extension");

    public static void ExpandExtension(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_extension");

    public static void QuoteCopy(CompilerModule cm, int t, InbuildCopy? p) =>
        throw Seam.NotPorted("Problems__quote_copy");

    public static void ExpandCopy(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_copy");

    public static void QuoteWork(CompilerModule cm, int t, InbuildWork? p) =>
        throw Seam.NotPorted("Problems__quote_work");

    public static void ExpandWork(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_work");

    public static void QuoteObject(CompilerModule cm, int t, Instance? p) =>
        throw Seam.NotPorted("Problems__quote_object");

    public static void ExpandObject(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_object");

    public static void QuoteSubject(CompilerModule cm, int t, InferenceSubject? infs) =>
        throw Seam.NotPorted("Problems__quote_subject");

    public static void QuoteInvocation(CompilerModule cm, int t, ParseNode? p) =>
        throw Seam.NotPorted("Problems__quote_invocation");

    public static void ExpandInvocation(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_invocation");

    public static void QuoteExtensionId(CompilerModule cm, int t, InbuildWork? p) =>
        throw Seam.NotPorted("Problems__quote_extension_id");

    public static void ExpandExtensionId(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_extension_id");

    public static void QuoteProperty(CompilerModule cm, int t, Property? p) =>
        throw Seam.NotPorted("Problems__quote_property");

    public static void QuoteTable(CompilerModule cm, int t, Table? tab) =>
        throw Seam.NotPorted("Problems__quote_table");

    public static void QuoteKind(CompilerModule cm, int t, Kind? K) =>
        throw Seam.NotPorted("Problems__quote_kind");

    public static void ExpandKind(CompilerModule cm, TextStream? OUT, object? p) =>
        throw Seam.NotPorted("Problems__expand_kind");

    public static void QuoteKindOf(CompilerModule cm, int t, ParseNode? spec) =>
        throw Seam.NotPorted("Problems__quote_kind_of");
}
