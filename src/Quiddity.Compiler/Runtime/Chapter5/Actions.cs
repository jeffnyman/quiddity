// Ported from Inform 7, runtime module: Chapter 5/Actions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>action_compilation_data</c>.</summary>
public sealed class ActionCompilationData
{
    public Wording MetadataName;
    public int Translated;
    public TextStream? TranslatedName;
    public PackageRequest? AnPackage;
    public InterName? AnBaseIname;
    public InterName? AnDoubleSharpIname;
    public InterName? AnProcessingFnIname;
    public InterName? VariablesId;
    public ParseNode? WhereCreated;
    public int AnSpecificationTextWord;
    public ParseNode? DesignersSpecification;
}

public static partial class RTActions
{
    public static ActionCompilationData? NewData(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("RTActions__new_data");

    public static PackageRequest? Package(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__package");

    public static InterName? VariablesId(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__variables_id");

    public static InterName? BaseIname(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__base_iname");

    public static void Translate(CompilerModule cm, ActionName? an, Wording W) =>
        throw Seam.NotPorted("RTActions__translate");

    public static TextStream? Identifier(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__identifier");

    public static InterName? DoubleSharp(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__double_sharp");

    public static InterName? Sub(CompilerModule cm, ActionName? an) =>
        throw Seam.NotPorted("RTActions__Sub");

    public static void ActionsSetSpecificationText(CompilerModule cm, ActionName? an, int wn) =>
        throw Seam.NotPorted("RTActions__actions_set_specification_text");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTActions__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("RTActions__compilation_agent");

    public static void PrintActionTextTo(CompilerModule cm, Wording W, int start, TextStream? OUT) =>
        throw Seam.NotPorted("RTActions__print_action_text_to");

    public static void PrintNounOrSecond(CompilerModule cm, ActionName? an, int n, InterSymbol? nS, InterSymbol? sS) =>
        throw Seam.NotPorted("RTActions__print_noun_or_second");

    public static void PrintSomething(CompilerModule cm, TextStream? OUT, ActionName? an, int argc) =>
        throw Seam.NotPorted("RTActions__print_something");

    public static void WriteSharedVariableMetadata(CompilerModule cm, PackageRequest? R, SharedVariableSet? set) =>
        throw Seam.NotPorted("RTActions__write_shared_variable_metadata");
}
