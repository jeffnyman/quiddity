// Ported from Inform 7, assertions module: Chapter 7/Table Columns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>table_column</c>.</summary>
public sealed class TableColumn : Allocated
{
    public Noun? Name;
    public Kind? KindStoredInColumn;
    public Table? TableFromWhichKindInferred;
    public BinaryPredicate? ListedInPredicate;
    public TableColumnCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>table_column_usage</c>.</summary>
public sealed class TableColumnUsage
{
    public TableColumn? ColumnIdentity;
    public ParseNode? Entries;
    public Wording KindDeclarationText;
    public int ActualConstantEntries;
    public ParseNode? ObservedConstantCell;
    public int KindNameEntries;
    public ParseNode? ObservedKindCell;
    public TableColumnUsageCompilationData CompilationData = new();
}

public sealed partial class AssertionsModule
{
    public const int ExistingTc = 1; // EXISTING_TC
    public const int ExistingTcWithoutKind = 2; // EXISTING_TC_WITHOUT_KIND
    public const int NewTc = 3; // NEW_TC
    public const int NewTcWithoutKind = 4; // NEW_TC_WITHOUT_KIND
    public const int NewTcTopic = 5; // NEW_TC_TOPIC
    public const int NewTcProblem = 6; // NEW_TC_PROBLEM
}

public sealed partial class AssertionsNonterminals
{
    private int TableColumnHeadingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_column_heading_NTMC");

    private int TableColumnHeadingBareC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_column_heading_bare_NTMC");

    private int TableColumnNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_column_name_construction_NTMC");
}

public static partial class TablesColumns
{
    public static BinaryPredicate? GetListedInPredicate(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("Tables__Columns__get_listed_in_predicate");

    public static void Log(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("Tables__Columns__log");

    public static TableColumn? NewTableColumn(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Tables__Columns__new_table_column");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Tables__Columns__translates");

    public static Kind? GetKind(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("Tables__Columns__get_kind");

    public static Kind? ToKind(CompilerModule cm, TableColumn? tc) =>
        throw Seam.NotPorted("Tables__Columns__to_kind");

    public static void SetKind(CompilerModule cm, TableColumn? tc, Table? t, Kind? K) =>
        throw Seam.NotPorted("Tables__Columns__set_kind");

    public static TableColumnUsage? AddToTable(CompilerModule cm, Wording W, Table? t) =>
        throw Seam.NotPorted("Tables__Columns__add_to_table");

    public static TableColumn? FindTableColumn(CompilerModule cm, Wording W, Table? t, ref Wording EXPW) =>
        throw Seam.NotPorted("Tables__Columns__find_table_column");

    public static void CheckExplicitHeadings(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu) =>
        throw Seam.NotPorted("Tables__Columns__check_explicit_headings");

    public static void NoteKind(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu, ParseNode? cell, Kind? K, int generic) =>
        throw Seam.NotPorted("Tables__Columns__note_kind");

    public static void ApproveKind(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu) =>
        throw Seam.NotPorted("Tables__Columns__approve_kind");
}
