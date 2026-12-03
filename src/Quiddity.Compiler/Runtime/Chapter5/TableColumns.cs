// Ported from Inform 7, runtime module: Chapter 5/Table Columns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>table_column_compilation_data</c>.</summary>
public sealed class TableColumnCompilationData
{
    public ParseNode? WhereFrom;
    public PackageRequest? TcPackage;
    public InterName? IdIname;
    public int Translated;
    public TextStream? TranslatedName;
    public InterName? TranslatedIname;
}

public static partial class RTTableColumns
{
    public static TableColumnCompilationData? NewCompilationData(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("RTTableColumns__new_compilation_data");

    public static PackageRequest? Package(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("RTTableColumns__package");

    public static InterName? IdIname(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("RTTableColumns__id_iname");

    public static InterName? IdTranslated(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("RTTableColumns__id_translated");

    public static void Translate(CompilerModule cm, TableColumn? tc, Wording W) =>
        throw Seam.NotPorted("RTTableColumns__translate");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTTableColumns__compile");
}
