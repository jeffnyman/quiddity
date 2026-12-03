// Ported from Inform 7, assertions module: Chapter 8/Adjective Meaning Domains.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>adjective_domain_data</c>.</summary>
public sealed class AdjectiveDomainData
{
    public Wording DomainText;
    public InferenceSubject? DomainInfs;
    public Kind? DomainKind;
    public int CurrentlyDetermining;
    public int ProblemsThrown;
}

public static partial class AdjectiveMeaningDomains
{
    public static void Log(CompilerModule cm, AdjectiveDomainData? domain) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__log");

    public static void SetFromText(CompilerModule cm, AdjectiveMeaning? am, Wording W) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__set_from_text");

    public static AdjectiveDomainData? NewFromText(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__new_from_text");

    public static void SetFromKind(CompilerModule cm, AdjectiveMeaning? am, Kind? K) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__set_from_kind");

    public static AdjectiveDomainData? NewFromKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__new_from_kind");

    public static void SetFromInstance(CompilerModule cm, AdjectiveMeaning? am, Instance? I) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__set_from_instance");

    public static AdjectiveDomainData? NewFromInstance(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__new_from_instance");

    public static void DetermineAll(CompilerModule cm) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__determine_all");

    public static void Determine(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__determine");

    public static void DetermineIfPossible(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__determine_if_possible");

    public static int DetermineAvoidingCircularity(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__determine_avoiding_circularity");

    public static void DetermineInner(CompilerModule cm, AdjectiveMeaning? am, int suppressProblems) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__determine_inner");

    public static Kind? GetKind(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__get_kind");

    public static InferenceSubject? GetSubject(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__get_subject");

    public static int WeakMatch(CompilerModule cm, Kind? K1, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__weak_match");

    public static int StrongMatch(CompilerModule cm, Kind? K1, InferenceSubject? infs, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__strong_match");

    public static int Cmp(CompilerModule cm, AdjectiveDomainData? domain1, AdjectiveDomainData? domain2) =>
        throw Seam.NotPorted("AdjectiveMeaningDomains__cmp");
}
