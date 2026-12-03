// Ported from Inform 7, runtime module: Chapter 5/Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>table_column_usage_compilation_data</c>.</summary>
public sealed class TableColumnUsageCompilationData
{
    public Table? OwningTable;
    public PackageRequest? TcuPackage;
    public InterName? TcuIname;
}

/// <summary>Upstream's <c>table_compilation_data</c>.</summary>
public sealed class TableCompilationData
{
    public PackageRequest? TablePackage;
    public InterName? TableIdentifier;
    public Wording NameForMetadata;
    public ParseNode? WhereCreated;
    public int Translated;
    public TextStream? TranslatedName;
    public InterName? TranslatedIname;
}

public sealed partial class RuntimeModule
{
    public const int TbColumnReal = 32768; // TB_COLUMN_REAL
    public const int TbColumnSigned = 16384; // TB_COLUMN_SIGNED
    public const int TbColumnTopic = 8192; // TB_COLUMN_TOPIC
    public const int TbColumnDontsortme = 4096; // TB_COLUMN_DONTSORTME
    public const int TbColumnNoblankbits = 2048; // TB_COLUMN_NOBLANKBITS
    public const int TbColumnCanexchange = 1024; // TB_COLUMN_CANEXCHANGE
    public const int TbColumnAllocated = 512; // TB_COLUMN_ALLOCATED
}

public static partial class RTTables
{
    public static TableCompilationData? NewTable(CompilerModule cm, ParseNode? PN, Table? t, Wording W) =>
        throw Seam.NotPorted("RTTables__new_table");

    public static PackageRequest? Package(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("RTTables__package");

    public static InterName? Identifier(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("RTTables__identifier");

    public static InterName? IdTranslated(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("RTTables__id_translated");

    public static void Translate(CompilerModule cm, Table? t, Wording W) =>
        throw Seam.NotPorted("RTTables__translate");

    public static void Compile(CompilerModule cm) =>
        throw Seam.NotPorted("RTTables__compile");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? ct) =>
        throw Seam.NotPorted("RTTables__compilation_agent");

    public static int RequiresBlanksBitmap(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTTables__requires_blanks_bitmap");

    public static TableColumnUsageCompilationData? NewTcuCompilationData(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("RTTables__new_tcu_compilation_data");

    public static PackageRequest? TcuPackage(CompilerModule cm, TableColumnUsage? tcu) =>
        throw Seam.NotPorted("RTTables__tcu_package");

    public static InterName? TcuIname(CompilerModule cm, TableColumnUsage? tcu) =>
        throw Seam.NotPorted("RTTables__tcu_iname");

    public static Table? TableDefiningThis(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("RTTables__table_defining_this");

    public static void Defines(CompilerModule cm, Table? t, Kind? K) =>
        throw Seam.NotPorted("RTTables__defines");
}
