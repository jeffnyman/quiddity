// Ported from Inform 7, runtime module: Chapter 5/Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>equation_compilation_data</c>.</summary>
public sealed class EquationCompilationData
{
    public ParseNode? EqnCreatedAt;
    public PackageRequest? EqnPackage;
    public InterName? EqnIname;
}

public static partial class RTEquations
{
    public static EquationCompilationData? NewCompilationData(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("RTEquations__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("RTEquations__package");

    public static InterName? Identifier(CompilerModule cm, Equation? eqn) =>
        throw Seam.NotPorted("RTEquations__identifier");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTEquations__compile");
}
