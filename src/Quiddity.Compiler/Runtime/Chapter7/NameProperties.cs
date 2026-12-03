// Ported from Inform 7, runtime module: Chapter 7/Name Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>parsing_compilation_data</c>.</summary>
public sealed class ParsingCompilationData
{
    public PackageRequest? ParsingPackage;
    public InterName? NameArrayIname;
    public InterName? ParseNameFnIname;
}

public static partial class Name
{
    public static ParsingCompilationData? NewCompilationData(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Name__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Name__package");

    public static InterName? GetNameArrayIname(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Name__get_name_array_iname");

    public static InterName? GetParseNameFnIname(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("Name__get_parse_name_fn_iname");

    public static ParseNode? NamePropertyArray(CompilerModule cm, Instance? I, Wording W, Wording PW, int fromKind) =>
        throw Seam.NotPorted("Name__name_property_array");
}
