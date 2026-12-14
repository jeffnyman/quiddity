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
    private const string TablesW = "inform7/assertions-module/Chapter 7/Tables.w";
    private const int TablesNotApplicable = 2; // NOT_APPLICABLE

    /// <summary>Upstream's Preform variable <c>&lt;&lt;nameforms&gt;&gt;</c>.</summary>
    public int Nameforms;

    /// <summary>Upstream's Preform variable <c>&lt;&lt;each&gt;&gt;</c>.</summary>
    public int Each;

    private int TableHeaderC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = AssertionsModule.TableIsContinued; Nameforms = r[1]; break;
            case 1: x = AssertionsModule.TableIsAmended; Nameforms = r[1]; break;
            case 2: x = AssertionsModule.TableIsReplaced; Nameforms = r[1]; break;
            case 3: x = AssertionsModule.TableIsNew; Nameforms = r[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableNewNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.TableHasNumberAndName; break;
            case 1: x = AssertionsModule.TableHasOnlyNumber; break;
            case 2: x = AssertionsModule.TableHasOnlyName; break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_TableMisnamed", TablesW, 255),
                    "this isn't allowed as the name of a Table",
                    "since a table is required either to have a number, or to be a table 'of' " +
                    "something (or both). For example: 'Table 5', 'Table of Blue Meanies', and " +
                    "'Table 2 - Submarine Hues' are all allowed, but 'Table concerning " +
                    "Pepperland' is not.");
                x = AssertionsModule.TableHasOnlyName;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableNamesConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int TableFooterC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; Each = 0; break;
            case 1: x = 0; Each = TablesNotApplicable; break;
            case 2: x = 0; Each = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableCellC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var a = cm.Assertions;
        switch (r[0])
        {
            case 0: x = AssertionsModule.BlankTableEntry; xp = Specifications.NewUNKNOWN(cm, w); break;
            case 1:
                {
                    var newNode = Specifications.FromKind(cm, (Kind?)rp[1]);
                    Node.SetText(newNode, w);
                    x = AssertionsModule.KindTableEntry;
                    xp = newNode;
                    break;
                }
            case 2: x = AssertionsModule.NamedConstantEntry; xp = rp[1]; break;
            case 3:
                {
                    // Issue a problem message for a variable as a table entry
                    var pm = cm.Problems;
                    var q = Lvalues.GetNonlocalVariableIfAny(cm, (ParseNode?)rp[1]);
                    if (q is null) InternalErrorException.Raise("no such variable", "inform7/assertions-module/Chapter 7/Tables.w", 931);
                    var infs = NonlocalVariables.GetAlias(cm, q);
                    var quotedCol = a.TableCellCol + 1;
                    Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
                    Quiddity.Problems.Problems.QuoteWording(pm, 5, Nouns.NominativeSingular(cm.Linguistics,
                        a.TableBeingExamined!.Columns[a.TableCellCol].ColumnIdentity!.Name));
                    Quiddity.Problems.Problems.QuoteNumber(pm, 6, a.TableCellRow);
                    if (infs is not null)
                    {
                        CoreProblems.QuoteSubject(cm, 7, infs);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TablePlayerEntry", TablesW, 941),
                            a.TableBeingExamined, null, a.TableCellNode,
                            "In %1, the entry %3 in column %4 (%5) of row %6 is the name of a value " +
                            "which varies, not a constant, and can't be stored as a table entry. %P" +
                            "This variable is usually set to the constant value '%7', so you might " +
                            "want to write that instead.");
                    }
                    else
                    {
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableVariableEntry", TablesW, 954),
                            a.TableBeingExamined, null, a.TableCellNode,
                            "In %1, the entry %3 in column %4 (%5) of row %6 is the name of a value " +
                            "which varies, not a constant, so it can't be stored as a table entry.");
                    }
                    x = AssertionsModule.ProblematicTableEntry;
                    break;
                }
            case 4: x = r[1]; xp = rp[1]; break;
            case 5:
                {
                    var newNode = Specifications.FromKind(cm, cm.Kinds.KText);
                    Node.SetText(newNode, w);
                    x = AssertionsModule.TopicTableEntry;
                    xp = newNode;
                    break;
                }
            case 6:
                Tables.TableUnknownEntryProblem(cm);
                x = AssertionsModule.ProblematicTableEntry;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableCellBlankC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int TableCellValueC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = AssertionsModule.ActionTableEntry; xp = rp[1]; break;
            case 1: x = AssertionsModule.ActionTableEntry; xp = rp[1]; break;
            case 2:
            case 3:
                NonconstantActionProblem(cm);
                x = AssertionsModule.ProblematicTableEntry;
                break;
            case 4: x = AssertionsModule.InstanceTableEntry; xp = Rvalues.FromInstance(cm, (Instance?)rp[1]); break;
            case 5: x = AssertionsModule.SpecTableEntry; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private static void NonconstantActionProblem(CompilerModule cm)
    {
        var a = cm.Assertions;
        var pm = cm.Problems;
        var quotedCol = a.TableCellCol + 1;
        Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
        Quiddity.Problems.Problems.QuoteWording(pm, 5, Nouns.NominativeSingular(cm.Linguistics,
            a.TableBeingExamined!.Columns[a.TableCellCol].ColumnIdentity!.Name));
        Quiddity.Problems.Problems.QuoteNumber(pm, 6, a.TableCellRow);
        CoreStandardProblems.TableProblem(cm, new Sigil("PM_NonconstantActionInTable", TablesW, 915),
            a.TableBeingExamined, null, a.TableCellNode,
            "In %1, I'm reading the text %3 in column %4 (%5) of row %6, but this is " +
            "an action involving a variable, that is, a value that might vary in play. " +
            "%PThis often happens if the action mentions 'the player', for example, " +
            "because 'the player' is a variable. If 'the player' is the person " +
            "carrying out the action, simply leave those words out; if 'the player' " +
            "is involved in some other way, try using 'yourself' instead.");
    }

    private int ListOfDoubleQuotesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class Tables
{
    private const string TablesW = "inform7/assertions-module/Chapter 7/Tables.w";
    private const int NotApplicable = 2; // NOT_APPLICABLE

    public static void TraverseToStock(CompilerModule cm)
    {
        for (var phase = 1; phase <= 3; phase++)
        {
            foreach (var t in cm.Foundation.Memory.LoopOver<Table>())
            {
                cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                StockTable(cm, t, phase);
            }
        }
    }

    public static void CheckTablesForKindClashes(CompilerModule cm)
    {
        foreach (var t in cm.Foundation.Memory.LoopOver<Table>())
        {
            if (Wordings.Nonempty(t.TableNameText) &&
                (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKindArticled, t.TableNameText) != 0) &&
                KindsBehaviour.IsSubkindOfObject(cm.Kinds, (Kind?)cm.Words.Nonterminals.MostRecentResultP))
            {
                var pm = cm.Problems;
                CoreProblems.QuoteTable(cm, 1, t);
                Quiddity.Problems.Problems.QuoteWording(pm, 2, t.TableNameText);
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                    new Sigil("PM_TableCoincidesWithKind", TablesW, 91));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "The name %1 will have to be disallowed because '%2' is also the " +
                    "name of a kind, or of the plural of a kind. (For instance, writing " +
                    "'Table of Rooms' is disallowed - it could lead to great confusion.)");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
            }
        }
    }

    public static Table? NewTableStructure(CompilerModule cm, ParseNode? PN, Wording W)
    {
        var t = cm.Foundation.Memory.Create<Table>();
        t.TableNoText = Wordings.EmptyWording;
        t.TableNameText = Wordings.EmptyWording;
        t.HeadlineFragment = Diagrams.NewUnparsedNoun(cm.Linguistics, W);
        t.BlankRows = 0;
        t.BlankRowsText = Wordings.EmptyWording;
        t.BlankRowsForEachText = Wordings.EmptyWording;
        t.FillInBlanks = 0;
        t.FirstColumnByDefinition = 0;
        t.KindDefinedInThisTable = null;
        t.WhereUsedToDefine = null;
        t.ContainsPropertyValuesAtRunTime = 0;
        t.PreserveRowOrderAtRunTime = 0;
        t.AmendmentOf = null;
        t.HasBeenAmended = 0;
        t.ApproximateArraySpaceNeeded = 0;
        t.DisableBlockConstantCorrection = 0;
        t.NoColumns = 0;
        t.TableCreatedAt = null;
        t.CompilationData = RTTables.NewTable(cm, PN, t, W)!;
        AddTableContribution(cm, t, cm.Syntax.CurrentSentence);
        return t;
    }

    public static void AddTableContribution(CompilerModule cm, Table? t, ParseNode? src)
    {
        var tc = new TableContribution { SourceTable = src, Next = null };
        var ltc = t!.TableCreatedAt;
        while ((ltc is not null) && (ltc.Next is not null)) ltc = ltc.Next;
        if (ltc is not null) ltc.Next = tc; else t.TableCreatedAt = tc;
    }

    public static void Log(CompilerModule cm, Table? t) =>
        cm.Foundation.Log("{%n}", RTTables.Identifier(cm, t));

    public static int GetNoColumns(CompilerModule cm, Table? t) => t!.NoColumns;

    public static int GetNoRows(CompilerModule cm, Table? t)
    {
        var c = 0;
        for (var PN = t!.Columns[0].Entries!.Down; PN is not null; PN = PN.Next) c++;
        c += t.BlankRows;
        return c;
    }

    public static ParseNode? CellsInIthColumn(CompilerModule cm, Table? t, int i)
    {
        if (t is null) InternalErrorException.Raise("no such table", "inform7/assertions-module/Chapter 7/Tables.w", 165);
        if ((i < 0) || (i >= t!.NoColumns)) InternalErrorException.Raise("column out of range", "inform7/assertions-module/Chapter 7/Tables.w", 166);
        return t!.Columns[i].Entries!.Down;
    }

    public static int ExpandBlockConstants(CompilerModule cm, Table? t)
    {
        if (t!.AmendmentOf is not null) return 0;
        if (t.DisableBlockConstantCorrection != 0) return 0;
        return 1;
    }

    public static Kind? KindOfIthColumn(CompilerModule cm, Table? t, int i)
    {
        if ((i < 0) || (i >= t!.NoColumns))
            InternalErrorException.Raise("tcdt for column out of range", "inform7/assertions-module/Chapter 7/Tables.w", 181);
        return TablesColumns.GetKind(cm, t!.Columns[i].ColumnIdentity);
    }

    public static ParseNode? GetHeadline(CompilerModule cm, Table? t) => t!.HeadlineFragment;

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SConstantValue, W) != 0)
        {
            var T = Rvalues.ToTable(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
            if (T is not null)
            {
                RTTables.Translate(cm, T, Node.GetText(p2));
                return;
            }
        }
        cm.Foundation.Log("Tried %W\n", W);
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_TranslatesNonTable", TablesW, 206),
            "this is not the name of a table",
            "so cannot be translated.");
    }

    /// <summary>Upstream's macro <c>TABLE_NAMES_MATCH</c>.</summary>
    private static bool NamesMatch(CompilerModule cm, Table t1, Table t2) =>
        (t1 != t2) && Wordings.Nonempty(t1.TableNameText) && Wordings.Nonempty(t2.TableNameText) &&
        cm.Words.Wordings.Match(t2.TableNameText, t1.TableNameText);

    /// <summary>Upstream's macro <c>TABLE_NUMBERS_MATCH</c>.</summary>
    private static bool NumbersMatch(CompilerModule cm, Table t1, Table t2) =>
        (t1 != t2) && Wordings.Nonempty(t1.TableNoText) && Wordings.Nonempty(t2.TableNoText) &&
        cm.Words.Wordings.Match(t2.TableNoText, t1.TableNoText);

    public static void CreateTable(CompilerModule cm, ParseNode? PN)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var nts = cm.Assertions.Nonterminals;
        var preform = cm.Words.Preform;
        var tree = Task.SyntaxTree(cm);
        var W = Node.GetText(PN);
        var connection = AssertionsModule.TableIsNew;

        var HW = Wordings.UpTo(W, cm.Words.Wordings.LastWordOfFormattedText(W, false));
        if (Wordings.Length(HW) == 1)
        {
            // Issue a problem for a table which does not start a paragraph
            StandardProblems.SentenceProblem(pm, tree, new Sigil("BelievedImpossible", TablesW, 327),
                "this table does not strictly speaking start a paragraph",
                "and I'm afraid we need to speak strictly here. Even a comment coming before " +
                "the start of the table is too much.");
            return;
        }

        var t = NewTableStructure(cm, PN, HW)!;
        cm.Syntax.CurrentSentence = t.HeadlineFragment;

        // Parse the table headline
        f.LogIf(ValuesModule.TablesDa, "Parsing table headline %W\n", HW);
        preform.ParseNtAgainstWordRange(nts.TableHeader, HW);
        connection = cm.Words.Nonterminals.MostRecentResult;
        switch (nts.Nameforms)
        {
            case AssertionsModule.TableHasOnlyNumber:
                t.TableNoText = nts.TableNewName.GetRW(1);
                break;
            case AssertionsModule.TableHasOnlyName:
                t.TableNameText = nts.TableNewName.GetRW(1);
                break;
            case AssertionsModule.TableHasNumberAndName:
                t.TableNoText = nts.TableNewName.GetRW(1);
                t.TableNameText = nts.TableNewName.GetRW(2);
                break;
        }
        if ((Wordings.Length(t.TableNoText) > 24) || (Wordings.Length(t.TableNameText) > 24))
        {
            if (Wordings.Length(t.TableNoText) > 24)
                Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, t.TableNoText);
            else
                Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, t.TableNameText);
            StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_TableNameTooLong", TablesW, 357));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "This table has been called %1, but that's just too much text. Tables " +
                "really don't need names longer than 20 words.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            f.Memory.Destroy(t);
            return;
        }

        // Require the table name not to tell us anything
        if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionOrValue, t.TableNameText) != 0)
        {
            Quiddity.Problems.Problems.QuoteWordingAsSource(pm, 1, t.TableNameText);
            StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_TableNameAmbiguous", TablesW, 371));
            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                "The table name %1 will have to be disallowed as it is text which " +
                "already has a meaning to Inform. For instance, creating the 'Table " +
                "of Seven' would be disallowed because of the possible confusion " +
                "with the number 'seven'.");
            Quiddity.Problems.Problems.IssueProblemEnd(pm);
            f.Memory.Destroy(t);
            return;
        }

        Table? existingTableWithSameName = null;
        // Find out if the table name already exists
        if (Wordings.Nonempty(t.TableNameText) && Wordings.Nonempty(t.TableNoText))
        {
            foreach (var t2 in f.Memory.LoopOver<Table>())
                if (NamesMatch(cm, t2, t) && NumbersMatch(cm, t2, t))
                    existingTableWithSameName = t2;
        }
        else if (Wordings.Nonempty(t.TableNameText))
        {
            foreach (var t2 in f.Memory.LoopOver<Table>())
                if (NamesMatch(cm, t2, t))
                {
                    if (Wordings.Nonempty(t.TableNoText) && !NumbersMatch(cm, t2, t))
                        continue;
                    existingTableWithSameName = t2;
                }
        }
        else if (Wordings.Nonempty(t.TableNoText))
        {
            foreach (var t2 in f.Memory.LoopOver<Table>())
                if (NumbersMatch(cm, t2, t))
                    existingTableWithSameName = t2;
        }
        if (connection != AssertionsModule.TableIsNew)
        {
            // Require the table name to have been seen before
            if (existingTableWithSameName is null)
            {
                CoreProblems.QuoteTable(cm, 1, t);
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_TableNotContinuation", TablesW, 428));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "It looks as if %1 is meant to be related to an existing table, " +
                    "but I can't find one if it is. %P" +
                    "Perhaps you've put the new part before the original? The original " +
                    "has to be earlier in the source text.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                f.Memory.Destroy(t);
                return;
            }
        }
        else
        {
            // Require the table name not to have been seen before
            if (existingTableWithSameName is not null)
            {
                CoreProblems.QuoteTable(cm, 1, t);
                CoreProblems.QuoteTable(cm, 2, existingTableWithSameName);
                Quiddity.Problems.Problems.QuoteWording(pm, 3, HW);
                StandardProblems.HandmadeProblem(pm, tree, new Sigil("PM_TableNameDuplicate", TablesW, 445));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "I can't create %1 because its name overlaps with one that already " +
                    "exists: %2. %P" +
                    "It's possible to continue the existing one, if you just want to " +
                    "add more rows, by writing '%3 (continued)' here.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                f.Memory.Destroy(t);
                return;
            }
        }

        if (connection == AssertionsModule.TableIsNew)
        {
            // Register the names of the new table
            if (Wordings.Nonempty(t.TableNoText))
            {
                f.LogIf(ValuesModule.TablesDa, "Registering table by number: table %W\n", t.TableNoText);
                var wa = PreformUtilities.Merge(nts.TableNamesConstruction, 0,
                    cm.Words.WordAssemblages.FromWording(t.TableNoText));
                var AW = cm.Words.WordAssemblages.ToWording(wa);
                Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                    ValuesModule.TableMc, Rvalues.FromTable(cm, t), Task.LanguageOfSyntax(cm));
            }
            if (Wordings.Nonempty(t.TableNameText))
            {
                f.LogIf(ValuesModule.TablesDa, "Registering table by name: table of %W\n", t.TableNameText);
                var wa = PreformUtilities.Merge(nts.TableNamesConstruction, 1,
                    cm.Words.WordAssemblages.FromWording(t.TableNameText));
                var AW = cm.Words.WordAssemblages.ToWording(wa);
                Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                    ValuesModule.TableMc, Rvalues.FromTable(cm, t), Task.LanguageOfSyntax(cm));
            }
            f.LogIf(ValuesModule.TablesDa, "Created: $B\n", t);
        }

        // Parse the table footer
        if (preform.ParseNtAgainstWordRange(nts.TableFooter, W) != 0)
        {
            W = nts.TableFooter.GetRW(1);
            switch (nts.Each)
            {
                case 1: t.BlankRowsForEachText = nts.TableFooter.GetRW(2); break;
                case 0: t.BlankRows = cm.Words.Nonterminals.MostRecentResult; break;
                case NotApplicable:
                    t.BlankRows = 1;
                    t.BlankRowsText = nts.TableFooter.GetRW(2);
                    break;
            }
        }
        var rowCount = 0;
        // Parse the table body
        var pos = Wordings.LastWn(HW) + 1;
        while (pos <= Wordings.LastWn(W))
        {
            var colCount = 0;
            var rowEnd = cm.Words.Wordings.LastWordOfFormattedText(Wordings.From(W, pos), false);
            f.LogIf(ValuesModule.TablesDa, "Row %d is %W\n", rowCount, Wordings.New(pos, rowEnd));
            while (pos <= rowEnd)
            {
                var cellEnd = cm.Words.Wordings.LastWordOfFormattedText(Wordings.New(pos, rowEnd), true);
                f.LogIf(ValuesModule.TablesDa, "Cell (%d, %d) is %W\n",
                    rowCount, colCount, Wordings.New(pos, cellEnd));
                if (rowCount == 0)
                {
                    // Parse a cell of the headings row
                    cm.Syntax.CurrentSentence = PN;
                    var CW = Wordings.New(pos, cellEnd);
                    if (colCount == AssertionsModule.MaxColumnsPerTable)
                    {
                        var overflow = Diagrams.NewUnparsedNoun(cm.Linguistics, CW);
                        var limit = AssertionsModule.MaxColumnsPerTable;
                        Quiddity.Problems.Problems.QuoteNumber(pm, 4, limit);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableTooManyColumns", TablesW, 528),
                            t, null, overflow,
                            "There are %4 columns in %1 already, and that's the absolute limit, " +
                            "so the column %3 can't be added.");
                    }
                    if (colCount < AssertionsModule.MaxColumnsPerTable)
                    {
                        f.LogIf(ValuesModule.TablesDa, "Creating col %d from '%W'\n", t.NoColumns, CW);
                        t.Columns[t.NoColumns] = TablesColumns.AddToTable(cm, CW, t)!;
                        if (t.Columns[t.NoColumns].ColumnIdentity is not null)
                            t.NoColumns++;
                    }
                }
                else
                {
                    // Parse a cell of a body row
                    var CW = Wordings.New(pos, cellEnd);
                    var cell = Diagrams.NewProperNoun(cm.Linguistics, CW);
                    if (colCount >= t.NoColumns)
                    {
                        cm.Syntax.CurrentSentence = PN;
                        Quiddity.Problems.Problems.QuoteNumber(pm, 4, rowCount);
                        var givenCol = colCount + 1;
                        Quiddity.Problems.Problems.QuoteNumber(pm, 5, givenCol);
                        Quiddity.Problems.Problems.QuoteNumber(pm, 6, t.NoColumns);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableRowFull", TablesW, 551),
                            t, null, cell,
                            "In row %4 of the table %1, the entry %3 won't fit, because its row " +
                            "is already full. (This entry would be in column %5 and the table has " +
                            "only %6.)");
                    }
                    else
                    {
                        Annotations.WriteInt(cell, CoreModule.TableCellUnspecifiedAnnot, 0);
                        SyntaxTree.Graft(tree!, cell, t.Columns[colCount].Entries);
                    }
                }
                colCount++;
                pos = cellEnd + 1;
            }
            // Pad out this row with blank cells
            while (colCount < t.NoColumns)
            {
                var cell = EmptyCellNode(cm);
                Annotations.WriteInt(cell, CoreModule.TableCellUnspecifiedAnnot, 1);
                SyntaxTree.Graft(tree!, cell, t.Columns[colCount].Entries);
                colCount++;
            }
            rowCount++;
        }
        if ((rowCount < 2) && (t.BlankRows == 0))
        {
            CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableWithoutRows", TablesW, 513),
                t, null, PN, "%1 has no rows.");
            return;
        }

        if (connection != AssertionsModule.TableIsNew)
            ConnectToExisting(cm, t, existingTableWithSameName!, connection, rowCount);
    }

    /// <summary>Upstream's paragraph "Connect the new table to the one it continues, amends or replaces".</summary>
    private static void ConnectToExisting(CompilerModule cm, Table t, Table oldT, int connection, int rowCount)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        AddTableContribution(cm, oldT, t.HeadlineFragment);
        var newToOld = new int[AssertionsModule.MaxColumnsPerTable];
        var oldToNew = new int[AssertionsModule.MaxColumnsPerTable];
        // Work out the correspondence between columns in the new and old tables
        for (var j = 0; j < oldT.NoColumns; j++) oldToNew[j] = -1;
        for (var i = 0; i < t.NoColumns; i++) newToOld[i] = -1;
        for (var i = 0; i < t.NoColumns; i++)
            for (var j = 0; j < oldT.NoColumns; j++)
                if (t.Columns[i].ColumnIdentity == oldT.Columns[j].ColumnIdentity)
                {
                    newToOld[i] = j; oldToNew[j] = i;
                }
        f.LogIf(ValuesModule.TablesDa, "Column correspondence table:\n  old->new: ");
        for (var j = 0; j < oldT.NoColumns; j++)
            f.LogIf(ValuesModule.TablesDa, "%d (%W) ", oldToNew[j],
                Nouns.NominativeSingular(cm.Linguistics, oldT.Columns[j].ColumnIdentity!.Name));
        f.LogIf(ValuesModule.TablesDa, "\n  new->old: ");
        for (var i = 0; i < t.NoColumns; i++)
            f.LogIf(ValuesModule.TablesDa, "%d (%W) ", newToOld[i],
                Nouns.NominativeSingular(cm.Linguistics, t.Columns[i].ColumnIdentity!.Name));
        f.LogIf(ValuesModule.TablesDa, "\n");

        switch (connection)
        {
            case AssertionsModule.TableIsContinued:
                {
                    // Require the new table to have no columns not found in the old one
                    var missing = 0;
                    for (var i = 0; i < t.NoColumns; i++)
                        if (newToOld[i] == -1)
                            missing++;
                    if (missing > 0)
                    {
                        for (var i = 0; i < t.NoColumns; i++)
                            f.Log("nto[%d] = %d, otn[%d] = %d\n", i, newToOld[i], i, oldToNew[i]);
                        cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                        CoreProblems.QuoteTable(cm, 1, t);
                        CoreProblems.QuoteTable(cm, 2, oldT);
                        if (missing == 1) Quiddity.Problems.Problems.QuoteText(pm, 3, "a column");
                        else Quiddity.Problems.Problems.QuoteText(pm, 3, "columns");
                        StandardProblems.HandmadeProblem(pm, tree,
                            new Sigil("PM_TableContinuationAddsCols", TablesW, 715));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The table %1 won't work as a continuation, because it contains " +
                            "%3 not found in the original %2.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        ShowOldAndNewColumns(cm, t, oldT);
                        f.Memory.Destroy(t);
                        return;
                    }
                    // Adjust blank rows of the old table to take into account the new one
                    oldT.BlankRows += t.BlankRows;
                    if (Wordings.Nonempty(t.BlankRowsForEachText))
                    {
                        if (Wordings.Nonempty(oldT.BlankRowsForEachText))
                        {
                            cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                            CoreProblems.QuoteTable(cm, 1, t);
                            CoreProblems.QuoteTable(cm, 2, oldT);
                            Quiddity.Problems.Problems.QuoteWording(pm, 3, oldT.BlankRowsForEachText);
                            Quiddity.Problems.Problems.QuoteWording(pm, 4, t.BlankRowsForEachText);
                            StandardProblems.HandmadeProblem(pm, tree,
                                new Sigil("PM_TableContinuationContradicts", TablesW, 653));
                            Quiddity.Problems.Problems.IssueProblemSegment(pm,
                                "The table %1 says that it should have a blank row for each " +
                                "%4, but the original %2 already says it has a blank for each " +
                                "%3. It can only be specified once.");
                            Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        }
                        oldT.BlankRowsForEachText = t.BlankRowsForEachText;
                    }
                    if (rowCount >= 2)
                    {
                        for (var j = 0; j < oldT.NoColumns; j++)
                            if (oldToNew[j] >= 0)
                            {
                                SyntaxTree.Graft(tree!, t.Columns[oldToNew[j]].Entries!.Down,
                                    oldT.Columns[j].Entries);
                            }
                            else
                            {
                                for (var i = 1; i < rowCount; i++)
                                {
                                    var blank = EmptyCellNode(cm);
                                    Annotations.WriteInt(blank, CoreModule.TableCellUnspecifiedAnnot, 1);
                                    SyntaxTree.Graft(tree!, blank, oldT.Columns[j].Entries);
                                }
                            }
                    }
                    f.Memory.Destroy(t);
                    break;
                }
            case AssertionsModule.TableIsAmended:
                {
                    // Require the amendment table to have exactly the same columns as the old one
                    var mismatch = false;
                    if (t.NoColumns != oldT.NoColumns) mismatch = true;
                    for (var j = 0; j < oldT.NoColumns; j++)
                        if (oldToNew[j] != j)
                            mismatch = true;
                    if (mismatch)
                    {
                        cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                        CoreProblems.QuoteTable(cm, 1, t);
                        CoreProblems.QuoteTable(cm, 2, oldT);
                        StandardProblems.HandmadeProblem(pm, tree,
                            new Sigil("PM_TableAmendmentMisfit", TablesW, 766));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "Columns in %1 do not exactly match the original %2. I can only " +
                            "make changes to rows in an existing table if the amended versions " +
                            "have the same columns and in the same order.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        ShowOldAndNewColumns(cm, t, oldT);
                        f.Memory.Destroy(t);
                        return;
                    }
                    t.AmendmentOf = oldT;
                    oldT.HasBeenAmended = 1;
                    f.LogIf(ValuesModule.TablesDa, "Amendment table created pro tem\n");
                    break;
                }
            case AssertionsModule.TableIsReplaced:
                {
                    // Require the replacement table to have all the columns of the old one
                    var missing = 0;
                    for (var j = 0; j < oldT.NoColumns; j++)
                        if (oldToNew[j] == -1)
                            missing++;
                    if (missing > 0)
                    {
                        cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                        CoreProblems.QuoteTable(cm, 1, t);
                        CoreProblems.QuoteTable(cm, 2, oldT);
                        if (missing == 1) Quiddity.Problems.Problems.QuoteText(pm, 3, "a column");
                        else Quiddity.Problems.Problems.QuoteText(pm, 3, "columns");
                        StandardProblems.HandmadeProblem(pm, tree,
                            new Sigil("PM_TableReplacementMissesCols", TablesW, 741));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "The table %1 won't work as a replacement, because it's missing " +
                            "%3 found in the original %2.");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        ShowOldAndNewColumns(cm, t, oldT);
                        f.Memory.Destroy(t);
                        return;
                    }
                    // Replace the blank row specifications
                    oldT.BlankRows = t.BlankRows;
                    oldT.BlankRowsText = t.BlankRowsText;
                    oldT.BlankRowsForEachText = t.BlankRowsForEachText;
                    for (var j = 0; j < oldT.NoColumns; j++)
                        if (oldToNew[j] >= 0)
                            oldT.Columns[j].Entries!.Down = t.Columns[oldToNew[j]].Entries!.Down;
                    for (var i = 0; i < t.NoColumns; i++)
                        if (newToOld[i] == -1)
                            oldT.Columns[oldT.NoColumns++] = CopyUsage(t.Columns[i]);
                    f.Memory.Destroy(t);
                    break;
                }
            default: InternalErrorException.Raise("unknown form of table connection", "inform7/assertions-module/Chapter 7/Tables.w", 582); break;
        }
    }

    /// <summary>A copy of a column usage, as upstream's assignment of the structure by value makes.</summary>
    private static TableColumnUsage CopyUsage(TableColumnUsage u) => new()
    {
        ColumnIdentity = u.ColumnIdentity,
        Entries = u.Entries,
        KindDeclarationText = u.KindDeclarationText,
        ActualConstantEntries = u.ActualConstantEntries,
        ObservedConstantCell = u.ObservedConstantCell,
        KindNameEntries = u.KindNameEntries,
        ObservedKindCell = u.ObservedKindCell,
        CompilationData = u.CompilationData,
    };

    /// <summary>Upstream's paragraph "Show the old and new table column names".</summary>
    private static void ShowOldAndNewColumns(CompilerModule cm, Table t, Table oldT)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        Quiddity.Problems.Problems.IssueProblemBegin(pm, tree, "****");
        Quiddity.Problems.Problems.IssueProblemSegment(pm, "The old table has columns: ");
        var oldText = Str.New();
        for (var j = 0; j < oldT.NoColumns; j++)
        {
            if (j > 0) f.WriteTo(oldText, ", ");
            f.WriteTo(oldText, "%+W", Nouns.NominativeSingular(cm.Linguistics, oldT.Columns[j].ColumnIdentity!.Name));
        }
        f.WriteTo(oldText, ". ");
        Quiddity.Problems.Problems.IssueProblemSegmentFromStream(pm, oldText);
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
        Quiddity.Problems.Problems.IssueProblemBegin(pm, tree, "****");
        Quiddity.Problems.Problems.IssueProblemSegment(pm, "The new table has columns: ");
        var newText = Str.New();
        for (var i = 0; i < t.NoColumns; i++)
        {
            if (i > 0) f.WriteTo(newText, ", ");
            f.WriteTo(newText, "%+W", Nouns.NominativeSingular(cm.Linguistics, t.Columns[i].ColumnIdentity!.Name));
        }
        f.WriteTo(newText, ".");
        Quiddity.Problems.Problems.IssueProblemSegmentFromStream(pm, newText);
        Quiddity.Problems.Problems.IssueProblemEnd(pm);
    }

    public static ParseNode? EmptyCellNode(CompilerModule cm) =>
        Diagrams.NewProperNoun(cm.Linguistics, Wordings.EmptyWording);

    public static void StockTable(CompilerModule cm, Table? t, int phase)
    {
        cm.Foundation.LogIf(ValuesModule.TablesDa, "Stocking $B (%d cols): phase %d\n", t, t!.NoColumns, phase);
        cm.Assertions.TableBeingExamined = t;
        var i = 0;
        if (t.FirstColumnByDefinition != 0) i = 1;
        for (; i < t.NoColumns; i++)
        {
            var tcu = t.Columns[i];
            switch (phase)
            {
                case 1:
                    tcu.KindNameEntries = 0;
                    tcu.ActualConstantEntries = 0;
                    tcu.ObservedConstantCell = null;
                    TablesColumns.CheckExplicitHeadings(cm, t, i, tcu);
                    break;
                case 2:
                    {
                        int c;
                        ParseNode? PN;
                        for (PN = t.Columns[i].Entries!.Down, c = 1; PN is not null; PN = PN.Next, c++)
                            if (Wordings.Nonempty(Node.GetText(PN)))
                                StockTableCell(cm, t, PN, c, i);
                        break;
                    }
                case 3:
                    TablesColumns.ApproveKind(cm, t, i, tcu);
                    break;
            }
        }
    }

    /// <summary>Upstream's paragraph "Issue PM_TableUnknownEntry problem".</summary>
    internal static void TableUnknownEntryProblem(CompilerModule cm)
    {
        var a = cm.Assertions;
        var pm = cm.Problems;
        var quotedCol = a.TableCellCol + 1;
        Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
        Quiddity.Problems.Problems.QuoteWording(pm, 5, Nouns.NominativeSingular(cm.Linguistics,
            a.TableBeingExamined!.Columns[a.TableCellCol].ColumnIdentity!.Name));
        Quiddity.Problems.Problems.QuoteNumber(pm, 6, a.TableCellRow);
        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableUnknownEntry", TablesW, 974),
            a.TableBeingExamined, null, a.TableCellNode,
            "In %1, I'm reading the text %3 in column %4 (%5) of row %6, but I don't " +
            "know what this means. %PThis should usually be a value, like a number " +
            "or a piece of text, or a blank entry marker '--', but in some circumstances " +
            "it can also be an action (such as 'taking the box'), or a kind (such as " +
            "'a number') to show what sort of values will go into an otherwise blank " +
            "row.");
    }

    public static void StockTableCell(CompilerModule cm, Table? t, ParseNode? cell, int rowCount, int colCount)
    {
        var a = cm.Assertions;
        cm.Syntax.CurrentSentence = cell;
        var topicException = false;
        a.TableCellNode = cell;
        a.TableCellRow = rowCount;
        a.TableCellCol = colCount;

        // Parse the table cell and give it an evaluation
        cm.Words.Preform.ParseNtAgainstWordRange(a.Nonterminals.TableCell, Node.GetText(cell));
        var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case AssertionsModule.BlankTableEntry:
                Annotations.WriteInt(cell, CoreModule.TableCellUnspecifiedAnnot, 1);
                return;
            case AssertionsModule.SpecTableEntry:
                Refiner.GiveSpecToNoun(cm, cell, spec);
                break;
            case AssertionsModule.NamedConstantEntry:
                topicException = true;
                Refiner.GiveSpecToNoun(cm, cell, spec);
                break;
            case AssertionsModule.InstanceTableEntry:
                Refiner.GiveSpecToNoun(cm, cell, spec);
                break;
            case AssertionsModule.KindTableEntry:
                {
                    Annotations.WriteInt(cell, CoreModule.TableCellUnspecifiedAnnot, 1);
                    var K = Specifications.ToKind(cm, spec);
                    TablesColumns.NoteKind(cm, t, colCount, t!.Columns[colCount], cell, K, 1);
                    return;
                }
            case AssertionsModule.ActionTableEntry:
                Refiner.GiveSpecToNoun(cm, cell, spec);
                break;
            case AssertionsModule.TopicTableEntry:
                Refiner.GiveSpecToNoun(cm, cell, spec);
                topicException = true;
                break;
            case AssertionsModule.ProblematicTableEntry:
                return;
        }
        var evaluation = AssertionsNodeAnnotations.Evaluation.Get(cell);
        cm.Foundation.LogIf(ValuesModule.TablesDa, "Cell evaluates to: $P\n", evaluation);

        if (!topicException)
        {
            // Require the cell to evaluate to a definite constant value
            if ((Specifications.IsKindLike(cm, evaluation) != 0) ||
                (Specifications.IsDescription(cm, evaluation) != 0))
            {
                cm.Foundation.Log("Evaluation is $P\n", evaluation);
                var pm = cm.Problems;
                var quotedCol = a.TableCellCol + 1;
                Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
                Quiddity.Problems.Problems.QuoteWording(pm, 5, Nouns.NominativeSingular(cm.Linguistics,
                    a.TableBeingExamined!.Columns[a.TableCellCol].ColumnIdentity!.Name));
                Quiddity.Problems.Problems.QuoteNumber(pm, 6, a.TableCellRow);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableDescriptionEntry", TablesW, 1045),
                    t, null, cell,
                    "In %1, the entry %3 in column %4 (%5) of row %6 is a general description " +
                    "of things with no definite value, and can't be stored as a table entry.");
                return;
            }
            if (!Node.Is(evaluation, (uint)CoreModule.ConstantNt))
            {
                cm.Foundation.Log("Evaluation is $P\n", evaluation);
                TableUnknownEntryProblem(cm);
            }
        }

        TablesColumns.NoteKind(cm, t, colCount, t!.Columns[colCount], cell,
            Specifications.ToKind(cm, evaluation), 0);
    }

    public static void Complete(CompilerModule cm)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        // Perform any amendments
        foreach (var t in f.Memory.LoopOver<Table>())
            if (t.AmendmentOf is not null)
                AmendTable(cm, t.AmendmentOf, t);
        // Work out how many blank rows to add
        foreach (var t in f.Memory.LoopOver<Table>())
            if (t.AmendmentOf is null)
            {
                cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                var W = t.BlankRowsText;
                var N = -1;
                if (Wordings.Nonempty(W))
                {
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SNamedConstant, W) != 0)
                    {
                        var val = NonlocalVariables.SubstituteConstants(cm,
                            (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
                        N = Rvalues.ToInt(cm, val);
                    }
                    if (N >= 0) t.BlankRows = N;
                    else
                    {
                        Quiddity.Problems.Problems.QuoteWording(pm, 4, t.BlankRowsText);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableUnknownBlanks", TablesW, 1089),
                            t, null, cm.Syntax.CurrentSentence,
                            "%1 asked to have '%4' extra blank rows, but that would " +
                            "only make sense for a literal number like '15' or a " +
                            "name for a constant number. (The number must of course " +
                            "be 0 or more.)");
                    }
                }
            }
        // Work out how many blank rows to add for each instance of a kind
        foreach (var t in f.Memory.LoopOver<Table>())
            if (t.AmendmentOf is null)
            {
                cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
                if (Wordings.Nonempty(t.BlankRowsForEachText))
                {
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind,
                        t.BlankRowsForEachText) != 0)
                    {
                        var K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                        t.BlankRows += Instances.Count(cm, K);
                    }
                    else
                    {
                        Quiddity.Problems.Problems.QuoteWording(pm, 4, t.BlankRowsForEachText);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableKindlessBlanks", TablesW, 1111),
                            t, null, cm.Syntax.CurrentSentence,
                            "%1 asked to have extra blank rows for each '%4', but that " +
                            "isn't a kind, so I can't see how many blank rows to make.");
                    }
                }
            }
    }

    public static void AmendTable(CompilerModule cm, Table? mainTable, Table? amendments)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        f.LogIf(ValuesModule.TablesDa, "Amending table $B according to $B\n", mainTable, amendments);
        var amendmentProblemOpened = false;
        var amendRow = 1;
        for (var leftmostAmendCell = amendments!.Columns[0].Entries!.Down;
            leftmostAmendCell is not null;
            amendRow++, leftmostAmendCell = leftmostAmendCell.Next)
        {
            // Amend the row in the main table which this amendment row matches
            var matchesInLastRound = 0;
            // Start with all rows in the main table amendable
            for (var leftmostCell = mainTable!.Columns[0].Entries!.Down;
                leftmostCell is not null;
                leftmostCell = leftmostCell.Next)
            {
                Annotations.WriteInt(leftmostCell, CoreModule.RowAmendableAnnot, 1);
                matchesInLastRound++;
            }
            for (var col = 0; col < mainTable.NoColumns; col++)
            {
                // Find the amendment cell in this column
                var amendCell = amendments.Columns[col].Entries!.Down;
                for (var i = 1; (amendCell is not null) && (i < amendRow); i++) amendCell = amendCell.Next;
                if (amendCell is null) InternalErrorException.Raise("columns in amendments aren't equal in length", "inform7/assertions-module/Chapter 7/Tables.w", 1200);
                if (Annotations.ReadInt(amendCell, CoreModule.TableCellUnspecifiedAnnot) != 0) continue;
                var onlyRowLeft = -1;
                // Look for rows which match on this column
                var amendKey = AssertionsNodeAnnotations.Evaluation.Get(amendCell);
                f.LogIf(ValuesModule.TablesDa, "Amend row %d, col %d, key $P: $T\n", amendRow, col, amendKey, amendCell);
                if (!Node.Is(amendKey, (uint)CoreModule.ConstantNt))
                    InternalErrorException.Raise("bad key in amendments table", "inform7/assertions-module/Chapter 7/Tables.w", 1215);
                var matches = 0;
                {
                    var row = 1;
                    var leftmostCell = mainTable.Columns[0].Entries!.Down;
                    for (var mainCell = mainTable.Columns[col].Entries!.Down;
                        mainCell is not null;
                        row++, mainCell = mainCell.Next, leftmostCell = leftmostCell!.Next)
                    {
                        var mainValue = AssertionsNodeAnnotations.Evaluation.Get(mainCell);
                        if (Annotations.ReadInt(leftmostCell, CoreModule.RowAmendableAnnot) != 0)
                        {
                            f.Log("Key in row %d is $P\n", row, mainValue);
                            if (Node.Is(mainValue, (uint)CoreModule.ConstantNt) &&
                                (Rvalues.CompareCONSTANT(cm, amendKey, mainValue) != 0))
                            {
                                matches++;
                                onlyRowLeft = row;
                            }
                            else
                            {
                                Annotations.WriteInt(leftmostCell, CoreModule.RowAmendableAnnot, 0);
                            }
                        }
                    }
                }
                if (matches == 0)
                {
                    // Issue a problem for an amendment row matching nothing
                    if (!amendmentProblemOpened)
                    {
                        amendmentProblemOpened = true;
                        cm.Syntax.CurrentSentence = amendments.TableCreatedAt!.SourceTable;
                        CoreProblems.QuoteTable(cm, 1, mainTable);
                        CoreProblems.QuoteTable(cm, 2, amendments);
                        StandardProblems.HandmadeProblem(pm, tree,
                            new Sigil("PM_TableAmendmentMismatch", TablesW, 1294));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "I'm currently trying to amend rows in %1 according to the instructions " +
                            "in %2. To do that, I have to match each amendment row in turn, which " +
                            "I do by trying to match up entries in the leftmost column(s).");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                        Quiddity.Problems.Problems.IssueProblemBegin(pm, tree, "****");
                        Quiddity.Problems.Problems.IssueProblemSegment(pm, "But I ran into problems:");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                    var quotedCol = col + 1;
                    Quiddity.Problems.Problems.QuoteNumber(pm, 1, amendRow);
                    Quiddity.Problems.Problems.QuoteNumber(pm, 2, quotedCol);
                    Quiddity.Problems.Problems.QuoteSource(pm, 3, amendCell);
                    Quiddity.Problems.Problems.QuoteWording(pm, 4, Nouns.NominativeSingular(cm.Linguistics,
                        mainTable.Columns[col].ColumnIdentity!.Name));
                    CoreProblems.QuoteTable(cm, 5, mainTable);
                    Quiddity.Problems.Problems.QuoteNumber(pm, 6, matchesInLastRound);
                    if (matchesInLastRound > 2) Quiddity.Problems.Problems.QuoteText(pm, 7, "any");
                    else Quiddity.Problems.Problems.QuoteText(pm, 7, "either");
                    Quiddity.Problems.Problems.IssueProblemBegin(pm, tree, "****");
                    if (col == 0)
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "(Amendment %1). I can't match this to any row - there's nothing with " +
                            "an entry of %3 in the lefthand column (%4).");
                    else
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "(Amendment %1). I can't decide which row this should replace. " +
                            "It matches %6 rows until I get up to column %2 (%4), but then " +
                            "it reads %3, which is different from %7 of them.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    break;
                }
                if (matches > 1)
                {
                    if (col < mainTable.NoColumns - 1)
                        onlyRowLeft = -1;
                }
                matchesInLastRound = matches;
                if (onlyRowLeft >= 0)
                {
                    SpliceTableRow(cm, mainTable, amendments, onlyRowLeft, amendRow);
                    break;
                }
            }
        }
    }

    public static void SpliceTableRow(CompilerModule cm, Table? tableTo, Table? tableFrom, int rowTo, int rowFrom)
    {
        for (var i = 0; i < tableTo!.NoColumns; i++)
        {
            var cellTo = tableTo.Columns[i].Entries!.Down;
            for (var row = 1; (cellTo is not null) && (row < rowTo); row++) cellTo = cellTo.Next;
            var cellFrom = tableFrom!.Columns[i].Entries!.Down;
            for (var row = 1; (cellFrom is not null) && (row < rowFrom); row++) cellFrom = cellFrom.Next;
            if ((cellTo is not null) && (cellFrom is not null))
            {
                Refiner.CopyNounDetails(cm, cellTo, cellFrom);
                Annotations.WriteInt(cellTo, CoreModule.TableCellUnspecifiedAnnot,
                    Annotations.ReadInt(cellFrom, CoreModule.TableCellUnspecifiedAnnot));
            }
            else InternalErrorException.Raise("bad table row splice", "inform7/assertions-module/Chapter 7/Tables.w", 1322);
        }
    }

    public static void UseToDefine(CompilerModule cm, Table? t, int definingObjects, ParseNode? where)
    {
        if (t is null) InternalErrorException.Raise("no table", "inform7/assertions-module/Chapter 7/Tables.w", 1330);
        if (definingObjects == 0)
        {
            t!.ContainsPropertyValuesAtRunTime = 1;
            t.FillInBlanks = 1;
            t.PreserveRowOrderAtRunTime = 1;
            t.DisableBlockConstantCorrection = 1;
        }
        if ((t!.HasBeenAmended != 0) && (definingObjects != 0))
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TableCantDefineAndAmend", TablesW, 1339),
                "you can't use 'defined by' to define objects using a table " +
                "which is amended by another table",
                "since that could too easily lead to ambiguities about what " +
                "the property values are.");
        t.FirstColumnByDefinition = 1;
        t.WhereUsedToDefine = where;
    }
}
