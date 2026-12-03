// Ported from Inform 7, if module: Chapter 5/Property Visibility.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>parsing_pp_data</c>.</summary>
public sealed class ParsingPpData : Allocated
{
    public int VisibilityLevelInParser;
    public Wording VisibilityCondition;
    public ParseNode? VisibilitySentence;
}

public sealed partial class IFModule
{
    public const int NoVisibilityLevel = 0; // NO_VISIBILITY_LEVEL
    public const int ReferringToVisibilityLevel = 1; // REFERRING_TO_VISIBILITY_LEVEL
    public const int DescribingVisibilityLevel = 2; // DESCRIBING_VISIBILITY_LEVEL
}

public static partial class Visibility
{
    public static ParsingPpData? NewPpData(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("Visibility__new_pp_data");

    public static int NewPermissionNotify(CompilerModule cm, PropertyPermission? newPp) =>
        throw Seam.NotPorted("Visibility__new_permission_notify");

    public static int Set(CompilerModule cm, Property? pr, InferenceSubject? subj, int level, Wording WHENW) =>
        throw Seam.NotPorted("Visibility__set");

    public static int AnyPropertyVisibleToSubject(CompilerModule cm, InferenceSubject? subj, int allowInheritance) =>
        throw Seam.NotPorted("Visibility__any_property_visible_to_subject");

    public static int GetLevel(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("Visibility__get_level");

    public static ParseNode? GetCondition(CompilerModule cm, PropertyPermission? pp) =>
        throw Seam.NotPorted("Visibility__get_condition");

    public static void LogParsingVisibility(CompilerModule cm, InferenceSubject? infs) =>
        throw Seam.NotPorted("Visibility__log_parsing_visibility");
}
