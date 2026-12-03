// Ported from Inform 7, imperative module: Chapter 3/Compile Imperative Definitions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>id_compilation_data</c>.</summary>
public sealed class IdCompilationData
{
    public StackFrame IdStackFrame = new();
    public int AtLeastOneCompiledFormNeeded;
    public int InlineMor;
    public int InlineWn;
    public InterSchema? InlineFrontSchema;
    public InterSchema? InlineBackSchema;
    public int InterDefnConverted;
    public PackageRequest? RequestsPackage;
    public List<LabelNamespace>? LabelNamespaces;
    public int CompileWithRunTimeDebugging;
    public InterName? PhIname;
}

public static partial class CompileImperativeDefn
{
    public static void NotFromPhrase(CompilerModule cm, IdBody? idb, ref int i, int maxI, SharedVariableAccessList? legible, Rule? R) =>
        throw Seam.NotPorted("CompileImperativeDefn__not_from_phrase");

    public static void AdvanceProgressBar(CompilerModule cm, IdBody? idb, ref int i, int maxI) =>
        throw Seam.NotPorted("CompileImperativeDefn__advance_progress_bar");

    public static void Go(CompilerModule cm, IdBody? idb, SharedVariableAccessList? legible, ToPhraseRequest? req, Rule? R) =>
        throw Seam.NotPorted("CompileImperativeDefn__go");

    public static IdCompilationData? NewData(CompilerModule cm, ParseNode? p) =>
        throw Seam.NotPorted("CompileImperativeDefn__new_data");

    public static void SetIname(CompilerModule cm, IdBody? idb, InterName? iname) =>
        throw Seam.NotPorted("CompileImperativeDefn__set_iname");

    public static InterName? Iname(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__iname");

    public static int IsInline(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__is_inline");

    public static void MakeInline(CompilerModule cm, IdBody? idb, int inlineWn, int mor) =>
        throw Seam.NotPorted("CompileImperativeDefn__make_inline");

    public static WideText GetInlineDefinition(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__get_inline_definition");

    public static InterSchema? GetFrontSchema(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__get_front_schema");

    public static InterSchema? GetBackSchema(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__get_back_schema");

    public static void IssueSchemaErrors(CompilerModule cm, ParseNode? from, InterSchema? sch1, InterSchema? sch2) =>
        throw Seam.NotPorted("CompileImperativeDefn__issue_schema_errors");

    public static void PrepareForRequests(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__prepare_for_requests");

    public static PackageRequest? RequestsPackage(CompilerModule cm, IdBody? idb) =>
        throw Seam.NotPorted("CompileImperativeDefn__requests_package");

    public static void InitialiseStackFrame(CompilerModule cm, IdBody? body) =>
        throw Seam.NotPorted("CompileImperativeDefn__initialise_stack_frame");

    public static void SetUpStackFrameForCompilation(CompilerModule cm, StackFrame? frame, IdTypeData? idtd, Kind? kindInThisCompilation, int first) =>
        throw Seam.NotPorted("CompileImperativeDefn__set_up_stack_frame_for_compilation");
}
