// Ported from Inform 7, runtime module: Chapter 2/Noun Identifiers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>name_compilation_data</c>.</summary>
public sealed class NameCompilationData
{
    public TextStream? NtIdentifier;
    public InterName? NtIname;
}

public static partial class NounIdentifiers
{
    public static void InitialiseNounCompilation(CompilerModule cm, Noun? t) =>
        throw Seam.NotPorted("NounIdentifiers__initialise_noun_compilation");

    public static TextStream? Identifier(CompilerModule cm, Noun? t) =>
        throw Seam.NotPorted("NounIdentifiers__identifier");

    public static int InameSet(CompilerModule cm, Noun? t) =>
        throw Seam.NotPorted("NounIdentifiers__iname_set");

    public static void SetIname(CompilerModule cm, Noun? t, InterName? iname) =>
        throw Seam.NotPorted("NounIdentifiers__set_iname");

    public static InterName? Iname(CompilerModule cm, Noun? t) =>
        throw Seam.NotPorted("NounIdentifiers__iname");

    public static void NounSetTranslation(CompilerModule cm, Noun? t, TextStream? @new) =>
        throw Seam.NotPorted("NounIdentifiers__noun_set_translation");
}
