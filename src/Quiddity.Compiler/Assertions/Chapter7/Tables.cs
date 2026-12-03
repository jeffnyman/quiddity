// Ported from Inform 7, assertions module: Chapter 7/Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>table</c>.</summary>
public sealed class Table : Allocated
{
    public Wording TableNoText;
    public Wording TableNameText;
    public TableContribution? TableCreatedAt;
    public ParseNode? HeadlineFragment;
    public int BlankRows;
    public Wording BlankRowsForEachText;
    public Wording BlankRowsText;
    public int FillInBlanks;
    public int FirstColumnByDefinition;
    public Kind? KindDefinedInThisTable;
    public int ContainsPropertyValuesAtRunTime;
    public ParseNode? WhereUsedToDefine;
    public int PreserveRowOrderAtRunTime;
    public Table? AmendmentOf;
    public int HasBeenAmended;
    public int ApproximateArraySpaceNeeded;
    public int DisableBlockConstantCorrection;
    public int NoColumns;
    public TableColumnUsage[] Columns = CArrays.New<TableColumnUsage>(99);
    public TableCompilationData CompilationData = new();
}

/// <summary>Upstream's <c>table_contribution</c>.</summary>
public sealed class TableContribution
{
    public ParseNode? SourceTable;
    public TableContribution? Next;
}

public sealed partial class AssertionsModule
{
    public const int MaxColumnsPerTable = 99; // MAX_COLUMNS_PER_TABLE
    public const int TableIsNew = 1; // TABLE_IS_NEW
    public const int TableIsContinued = 2; // TABLE_IS_CONTINUED
    public const int TableIsAmended = 3; // TABLE_IS_AMENDED
    public const int TableIsReplaced = 4; // TABLE_IS_REPLACED
    public const int TableHasOnlyNumber = 1; // TABLE_HAS_ONLY_NUMBER
    public const int TableHasOnlyName = 2; // TABLE_HAS_ONLY_NAME
    public const int TableHasNumberAndName = 3; // TABLE_HAS_NUMBER_AND_NAME
    public const int BlankTableEntry = 1; // BLANK_TABLE_ENTRY
    public const int SpecTableEntry = 2; // SPEC_TABLE_ENTRY
    public const int ActionTableEntry = 3; // ACTION_TABLE_ENTRY
    public const int TopicTableEntry = 4; // TOPIC_TABLE_ENTRY
    public const int InstanceTableEntry = 5; // INSTANCE_TABLE_ENTRY
    public const int KindTableEntry = 6; // KIND_TABLE_ENTRY
    public const int NamedConstantEntry = 7; // NAMED_CONSTANT_ENTRY
    public const int ProblematicTableEntry = -1; // PROBLEMATIC_TABLE_ENTRY

    public ParseNode? TableCellNode; // table_cell_node
    public int TableCellRow = -1; // table_cell_row
    public int TableCellCol = -1; // table_cell_col
    public Table? TableBeingExamined; // table_being_examined
}

public sealed partial class AssertionsNonterminals
{
    private int TableHeaderC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_header_NTMC");

    private int TableNewNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_new_name_NTMC");

    private int TableNamesConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_names_construction_NTMC");

    private int TableFooterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_footer_NTMC");

    private int TableCellC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_cell_NTMC");

    private int TableCellBlankC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_cell_blank_NTMC");

    private int TableCellValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("table_cell_value_NTMC");

    private int ListOfDoubleQuotesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("list_of_double_quotes_NTMC");
}

public static partial class Tables
{
    public static void TraverseToStock(CompilerModule cm) =>
        throw Seam.NotPorted("Tables__traverse_to_stock");

    public static void CheckTablesForKindClashes(CompilerModule cm) =>
        throw Seam.NotPorted("Tables__check_tables_for_kind_clashes");

    public static Table? NewTableStructure(CompilerModule cm, ParseNode? PN, Wording W) =>
        throw Seam.NotPorted("Tables__new_table_structure");

    public static void AddTableContribution(CompilerModule cm, Table? t, ParseNode? src) =>
        throw Seam.NotPorted("Tables__add_table_contribution");

    public static void Log(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Tables__log");

    public static int GetNoColumns(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Tables__get_no_columns");

    public static int GetNoRows(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Tables__get_no_rows");

    public static ParseNode? CellsInIthColumn(CompilerModule cm, Table? t, int i) =>
        throw Seam.NotPorted("Tables__cells_in_ith_column");

    public static int ExpandBlockConstants(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Tables__expand_block_constants");

    public static Kind? KindOfIthColumn(CompilerModule cm, Table? t, int i) =>
        throw Seam.NotPorted("Tables__kind_of_ith_column");

    public static ParseNode? GetHeadline(CompilerModule cm, Table? t) =>
        throw Seam.NotPorted("Tables__get_headline");

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2) =>
        throw Seam.NotPorted("Tables__translates");

    public static void CreateTable(CompilerModule cm, ParseNode? PN) =>
        throw Seam.NotPorted("Tables__create_table");

    public static ParseNode? EmptyCellNode(CompilerModule cm) =>
        throw Seam.NotPorted("Tables__empty_cell_node");

    public static void StockTable(CompilerModule cm, Table? t, int phase) =>
        throw Seam.NotPorted("Tables__stock_table");

    public static void StockTableCell(CompilerModule cm, Table? t, ParseNode? cell, int rowCount, int colCount) =>
        throw Seam.NotPorted("Tables__stock_table_cell");

    public static void Complete(CompilerModule cm) =>
        throw Seam.NotPorted("Tables__complete");

    public static void AmendTable(CompilerModule cm, Table? mainTable, Table? amendments) =>
        throw Seam.NotPorted("Tables__amend_table");

    public static void SpliceTableRow(CompilerModule cm, Table? tableTo, Table? tableFrom, int rowTo, int rowFrom) =>
        throw Seam.NotPorted("Tables__splice_table_row");

    public static void UseToDefine(CompilerModule cm, Table? t, int definingObjects, ParseNode? where) =>
        throw Seam.NotPorted("Tables__use_to_define");
}
