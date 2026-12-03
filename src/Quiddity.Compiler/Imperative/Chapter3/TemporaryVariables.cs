// Ported from Inform 7, imperative module: Chapter 3/Temporary Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public int FormalParVarsMade; // formal_par_vars_made
    public NonlocalVariable?[] FormalParVar = new NonlocalVariable?[8]; // formal_par_VAR
    public int FormalParBase; // formal_par_base
}

public static partial class TemporaryVariables
{
    public static NonlocalVariable? FromIname(CompilerModule cm, InterName? tempIname, Kind? K) =>
        throw Seam.NotPorted("TemporaryVariables__from_iname");

    public static NonlocalVariable? FromExistingVariable(CompilerModule cm, NonlocalVariable? existing, Kind? K) =>
        throw Seam.NotPorted("TemporaryVariables__from_existing_variable");

    public static NonlocalVariable? FromNve(CompilerModule cm, NonlocalVariableEmission? nve, Kind? K) =>
        throw Seam.NotPorted("TemporaryVariables__from_nve");

    public static int ClaimFormalParameters(CompilerModule cm, int howMany) =>
        throw Seam.NotPorted("TemporaryVariables__claim_formal_parameters");

    public static void ReleaseFormalParameters(CompilerModule cm, int howMany) =>
        throw Seam.NotPorted("TemporaryVariables__release_formal_parameters");

    public static NonlocalVariable? FormalParameter(CompilerModule cm, int i) =>
        throw Seam.NotPorted("TemporaryVariables__formal_parameter");

    public static InterName? InameOfFormalParameter(CompilerModule cm, int n) =>
        throw Seam.NotPorted("TemporaryVariables__iname_of_formal_parameter");

    public static int HlOfFormalParameter(CompilerModule cm, int n) =>
        throw Seam.NotPorted("TemporaryVariables__hl_of_formal_parameter");
}
