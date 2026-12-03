// Ported from Inform 7, runtime module: Chapter 3/Use Options.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>use_option_compilation_data</c>.</summary>
public sealed class UseOptionCompilationData
{
    public PackageRequest? UoPackage;
    public InterName? UoValue;
    public int ValueToUse;
    public ParseNode? ValueDeterminedAt;
}

public static partial class RTUseOptions
{
    public static UseOptionCompilationData? NewCompilationData(CompilerModule cm, UseOption? uo) =>
        throw Seam.NotPorted("RTUseOptions__new_compilation_data");

    public static InterName? UoIname(CompilerModule cm, UseOption? uo) =>
        throw Seam.NotPorted("RTUseOptions__uo_iname");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTUseOptions__compile");

    public static void UoIdentifier(CompilerModule cm, TextStream? OUT, TextStream? kitName, TextStream? symbolName, int flag) =>
        throw Seam.NotPorted("RTUseOptions__uo_identifier");

    public static void DefineConfigConstant(CompilerModule cm, TextStream? UO, uint val) =>
        throw Seam.NotPorted("RTUseOptions__define_config_constant");

    public static int Used(CompilerModule cm, UseOption? uo) =>
        throw Seam.NotPorted("RTUseOptions__used");

    public static void LogPuos(CompilerModule cm, ParsedUseOptionSetting? puos) =>
        throw Seam.NotPorted("RTUseOptions__log_puos");

    public static int CheckDeprecatedDefinition(CompilerModule cm, TextStream? UO) =>
        throw Seam.NotPorted("RTUseOptions__check_deprecated_definition");

    public static int HandleDeprecatedDefinition(CompilerModule cm, TextStream? UO, int active, int N) =>
        throw Seam.NotPorted("RTUseOptions__handle_deprecated_definition");
}
