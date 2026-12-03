// Ported from Inform 7, runtime module: Chapter 5/Conjugations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>verb_conjugation_compilation_data</c>.</summary>
public sealed class VerbConjugationCompilationData
{
    public InterName? VcIname;
    public ParseNode? WhereVcCreated;
}

/// <summary>Upstream's <c>verb_compilation_data</c>.</summary>
public sealed class VerbCompilationData
{
    public PackageRequest? VerbPackage;
}

/// <summary>Upstream's <c>verb_form_compilation_data</c>.</summary>
public sealed class VerbFormCompilationData
{
    public PackageRequest? VfPackage;
    public InterName? VfIname;
    public ParseNode? WhereVfCreated;
}

public static partial class RTVerbs
{
    public static void CompileGenericConstants(CompilerModule cm) =>
        throw Seam.NotPorted("RTVerbs__compile_generic_constants");

    public static void InitialiseVerb(CompilerModule cm, Verb? V) =>
        throw Seam.NotPorted("RTVerbs__initialise_verb");

    public static PackageRequest? Package(CompilerModule cm, Verb? V, ParseNode? where) =>
        throw Seam.NotPorted("RTVerbs__package");

    public static PackageRequest? ModalPackage(CompilerModule cm, ParseNode? where) =>
        throw Seam.NotPorted("RTVerbs__modal_package");

    public static void InitialiseVc(CompilerModule cm, VerbConjugation? vc) =>
        throw Seam.NotPorted("RTVerbs__initialise_vc");

    public static InterName? ConjugationFnIname(CompilerModule cm, VerbConjugation? vc) =>
        throw Seam.NotPorted("RTVerbs__conjugation_fn_iname");

    public static void ShowMeaning(CompilerModule cm, TextStream? OUT, VerbConjugation? vc) =>
        throw Seam.NotPorted("RTVerbs__show_meaning");

    public static void ShowRelation(CompilerModule cm, TextStream? OUT, VerbForm? vf) =>
        throw Seam.NotPorted("RTVerbs__show_relation");

    public static void TabulateUsages(CompilerModule cm, PackageRequest? R, VerbConjugation? vc, int tense, int hl) =>
        throw Seam.NotPorted("RTVerbs__tabulate_usages");

    public static void CompileConjugations(CompilerModule cm) =>
        throw Seam.NotPorted("RTVerbs__compile_conjugations");

    public static void PrepCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTVerbs__prep_compilation_agent");

    public static void VcCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTVerbs__vc_compilation_agent");

    public static void ConjugateVerbInvokeEmit(CompilerModule cm, VerbConjugation? vc, VerbConjugation? modal, int negated) =>
        throw Seam.NotPorted("RTVerbs__ConjugateVerb_invoke_emit");

    public static void InitialiseVerbForm(CompilerModule cm, VerbForm? VF) =>
        throw Seam.NotPorted("RTVerbs__initialise_verb_form");

    public static PackageRequest? FormPackage(CompilerModule cm, VerbForm? vf) =>
        throw Seam.NotPorted("RTVerbs__form_package");

    public static InterName? FormFnIname(CompilerModule cm, VerbForm? vf) =>
        throw Seam.NotPorted("RTVerbs__form_fn_iname");

    public static void CompileForms(CompilerModule cm) =>
        throw Seam.NotPorted("RTVerbs__compile_forms");

    public static int VerbFormIsInstance(CompilerModule cm, VerbForm? vf) =>
        throw Seam.NotPorted("RTVerbs__verb_form_is_instance");

    public static void VfCompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTVerbs__vf_compilation_agent");

    public static void ConjFromWa(CompilerModule cm, ref WordAssemblage wa, VerbConjugation? vc, InterSymbol? modalToS, int mau) =>
        throw Seam.NotPorted("RTVerbs__conj_from_wa");

    public static int TakesContractionForm(CompilerModule cm, ref WordAssemblage wa) =>
        throw Seam.NotPorted("RTVerbs__takes_contraction_form");
}
