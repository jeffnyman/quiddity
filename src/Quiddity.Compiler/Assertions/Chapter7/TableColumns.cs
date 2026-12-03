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
    private const string TableColumnsW = "inform7/assertions-module/Chapter 7/Table Columns.w";

    private int TableColumnHeadingC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnBracketed", TableColumnsW, 241),
                    cm.Assertions.TableBeingExamined, null, cm.Assertions.TableCellNode,
                    "In %1, the column name %3 cannot be used, because it is in brackets. " +
                    "(Perhaps you intended to use the brackets to give the kind of the " +
                    "entries, but forgot to put a name before the opening bracket.)");
                x = AssertionsModule.NewTcProblem;
                break;
            case 1:
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TopicText", TableColumnsW, 234),
                    cm.Assertions.TableBeingExamined, null, cm.Assertions.TableCellNode,
                    "In %1, the column name 'topic' is not allowed to have a clarifying kind " +
                    "in brackets after it. Just say 'topic' and leave it at that.");
                x = AssertionsModule.NewTcProblem;
                break;
            case 2: x = AssertionsModule.ExistingTc; xp = rp[1]; break;
            case 3: x = (r[1] == AssertionsModule.NewTcProblem) ? r[1] : AssertionsModule.NewTc; break;
            case 4: x = AssertionsModule.ExistingTcWithoutKind; xp = rp[1]; break;
            case 5: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableColumnHeadingBareC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 4, w);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnArticle", TableColumnsW, 219),
                    cm.Assertions.TableBeingExamined, null, cm.Assertions.TableCellNode,
                    "In %1, the column name %3 cannot be used, because there would be too " +
                    "much ambiguity arising from its ordinary meaning as an article. (It " +
                    "would be quite awkward talking about the '%4 entry', for example.)");
                x = AssertionsModule.NewTcProblem;
                break;
            case 1: x = AssertionsModule.NewTcTopic; break;
            case 2: x = AssertionsModule.NewTcWithoutKind; break;
            case 3:
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnAlready", TableColumnsW, 227),
                    cm.Assertions.TableBeingExamined, null, cm.Assertions.TableCellNode,
                    "In %1, the column name %3 cannot be used, because it already means " +
                    "something else.");
                x = AssertionsModule.NewTcProblem;
                break;
            case 4: x = AssertionsModule.NewTcWithoutKind; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int TableColumnNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class TablesColumns
{
    private const string TableColumnsW = "inform7/assertions-module/Chapter 7/Table Columns.w";

    public static BinaryPredicate? GetListedInPredicate(CompilerModule cm, TableColumn? tc) => tc!.ListedInPredicate;

    public static void Log(CompilerModule cm, TableColumn? tc)
    {
        var f = cm.Foundation;
        f.Log("'%W'/", Nouns.NominativeSingular(cm.Linguistics, tc!.Name));
        if (tc.KindStoredInColumn is null) f.Log("unknown");
        else f.Log("%u", tc.KindStoredInColumn);
    }

    public static TableColumn? NewTableColumn(CompilerModule cm, Wording W)
    {
        var tc = cm.Foundation.Memory.Create<TableColumn>();
        tc.Name = null;
        tc.KindStoredInColumn = null;
        tc.TableFromWhichKindInferred = null;
        if (Wordings.Nonempty(W))
        {
            tc.Name = Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.TableColumnMc, Rvalues.FromTableColumn(cm, tc), Task.LanguageOfSyntax(cm));
            var wa = PreformUtilities.Merge(cm.Assertions.Nonterminals.TableColumnNameConstruction, 0,
                cm.Words.WordAssemblages.FromWording(W));
            var AW = cm.Words.WordAssemblages.ToWording(wa);
            Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                ValuesModule.TableColumnMc, Rvalues.FromTableColumn(cm, tc), Task.LanguageOfSyntax(cm));
        }
        tc.CompilationData = RTTableColumns.NewCompilationData(cm, tc)!;
        tc.ListedInPredicate = TablesRelations.MakeListedInPredicate(cm, tc);
        return tc;
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, W) != 0)
        {
            var tc = Rvalues.ToTableColumn(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
            if (tc is not null)
            {
                RTTableColumns.Translate(cm, tc, Node.GetText(p2));
                return;
            }
        }
        cm.Foundation.Log("Tried %W\n", W);
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
            new Sigil("PM_TranslatesNonTableColumn", TableColumnsW, 86),
            "this is not the name of a table column",
            "so cannot be translated.");
    }

    public static Kind? GetKind(CompilerModule cm, TableColumn? tc) => tc!.KindStoredInColumn;

    public static Kind? ToKind(CompilerModule cm, TableColumn? tc) =>
        Quiddity.Kinds.Kinds.UnaryCon(cm.Kinds, cm.Kinds.ConTableColumn!, tc!.KindStoredInColumn);

    public static void SetKind(CompilerModule cm, TableColumn? tc, Table? t, Kind? K)
    {
        var f = cm.Foundation;
        if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConDescription)
        {
            // Issue a problem message for a table column of descriptions
            CoreProblems.QuoteKind(cm, 4, K);
            CoreProblems.QuoteKind(cm, 5, K);
            CoreProblems.QuoteTable(cm, 6, t);
            CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnDescription", TableColumnsW, 133),
                t, tc, null,
                "In %1, you've written the heading of the column '%2' to say that each entry " +
                "should be %4. But descriptions aren't allowed as table entries - tables " +
                "have to hold values, not descriptions of values.");
        }
        if (Quiddity.Kinds.Kinds.Eq(tc!.KindStoredInColumn, K))
        {
            f.LogIf(ValuesModule.TablesDa, "Table column $C continues to have kind %u, according to $B\n",
                tc, K, t);
        }
        else
        {
            f.LogIf(ValuesModule.TablesDa, "Table column $C set to kind %u, according to $B\n",
                tc, K, t);
            tc.KindStoredInColumn = K;
        }
        tc.TableFromWhichKindInferred = t;
        if ((cm.Kinds.KUnderstanding is not null) && Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KUnderstanding))
            TablesRelations.SupplyKindForListedInTc(cm, tc.ListedInPredicate, cm.Kinds.KSnippet);
        else TablesRelations.SupplyKindForListedInTc(cm, tc.ListedInPredicate, K);
    }

    public static TableColumnUsage? AddToTable(CompilerModule cm, Wording W, Table? t)
    {
        var EXPW = Wordings.EmptyWording;
        var tcu = new TableColumnUsage();
        var tc = FindTableColumn(cm, W, t, ref EXPW);
        for (var i = 0; i < t!.NoColumns; i++)
            if (t.Columns[i].ColumnIdentity == tc)
            {
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 4, W);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_DuplicateColumnName", TableColumnsW, 165),
                    t, null, null,
                    "In %1, the column name %4 cannot be used, because there's already " +
                    "a column of the same name. (You can't have two columns with the " +
                    "same name in the same table.)");
            }
        tcu.ColumnIdentity = tc;
        tcu.Entries = Diagrams.NewProperNoun(cm.Linguistics, W);
        tcu.KindDeclarationText = EXPW;
        tcu.ActualConstantEntries = 0;
        tcu.ObservedConstantCell = null;
        tcu.KindNameEntries = 0;
        tcu.ObservedKindCell = null;
        tcu.CompilationData = RTTables.NewTcuCompilationData(cm, t)!;
        return tcu;
    }

    public static TableColumn? FindTableColumn(CompilerModule cm, Wording W, Table? t, ref Wording EXPW)
    {
        var a = cm.Assertions;
        var nts = a.Nonterminals;
        var preform = cm.Words.Preform;
        a.TableCellNode = Diagrams.NewProperNoun(cm.Linguistics, W);
        a.TableCellRow = -1;
        a.TableCellCol = -1;
        a.TableBeingExamined = t;
        EXPW = Wordings.EmptyWording;
        preform.ParseNtAgainstWordRange(nts.TableColumnHeading, W);
        TableColumn? tc = null;
        Kind? K = null;
        switch (cm.Words.Nonterminals.MostRecentResult)
        {
            case AssertionsModule.ExistingTcWithoutKind:
                EXPW = Wordings.New(-1, -1);
                tc = Rvalues.ToTableColumn(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
                break;
            case AssertionsModule.ExistingTc:
                EXPW = nts.TableColumnHeading.GetRW(1);
                tc = Rvalues.ToTableColumn(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
                break;
            case AssertionsModule.NewTcTopic: K = cm.Kinds.KUnderstanding; break;
            case AssertionsModule.NewTc: EXPW = nts.TableColumnHeading.GetRW(1); break;
            case AssertionsModule.NewTcWithoutKind: break;
            case AssertionsModule.NewTcProblem: return null;
        }
        // Make K the kind specified by the EXPW text, if that's a kind
        if ((K is null) && Wordings.Nonempty(EXPW) &&
            (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKindArticled, EXPW) != 0))
        {
            K = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
            EXPW = Wordings.EmptyWording;
        }
        if (tc is null)
        {
            // Make a new table column with this name
            W = nts.TableColumnHeadingBare.GetRW(1);
            if (AssertionsCreator.VetName(cm, W) != 0) tc = NewTableColumn(cm, W);
            else return null;
        }
        if (K is not null) SetKind(cm, tc, t, K);
        return tc;
    }

    public static void CheckExplicitHeadings(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu)
    {
        var f = cm.Foundation;
        var K = GetKind(cm, tcu!.ColumnIdentity);
        if (Wordings.Nonempty(tcu.KindDeclarationText))
        {
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKindArticled,
                tcu.KindDeclarationText) != 0)
            {
                var EK = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                f.LogIf(ValuesModule.TablesDa, "$B col %d '%W' claims %u\n", t, i, tcu.KindDeclarationText, EK);
                if (K is null)
                    SetKind(cm, tcu.ColumnIdentity, t, EK);
                else if (!Quiddity.Kinds.Kinds.Eq(K, EK))
                {
                    // Issue a problem message for an inconsistent column kind
                    CoreProblems.QuoteKind(cm, 4, EK);
                    CoreProblems.QuoteKind(cm, 5, K);
                    CoreProblems.QuoteTable(cm, 6, tcu.ColumnIdentity!.TableFromWhichKindInferred);
                    CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnInconsistent", TableColumnsW, 331),
                        t, tcu.ColumnIdentity, tcu.Entries,
                        "In %1, you've written the heading of the column %3 to say that each entry " +
                        "should be %4. But a column with the same name also appears in %6, and each " +
                        "entry there is %5. Inform doesn't allow this - the same column name always " +
                        "has to have the same kind of entry, whichever tables it appears in.");
                }
            }
            else
            {
                // Issue a problem message for a bracketed heading which is not a kind
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnBrackets", TableColumnsW, 339),
                    t, tcu.ColumnIdentity, tcu.Entries,
                    "In %1, I can't use the column heading %3. Brackets are only allowed in " +
                    "table column names when giving the kind of value which will be stored in " +
                    "the column. So 'poems (text)' is legal, but not 'poems (chiefly lyrical)'.");
            }
        }
        else
        {
            f.LogIf(ValuesModule.TablesDa, "Column %d has no explicit kind named in $B\n", i, t);
        }
    }

    public static void NoteKind(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu, ParseNode? cell, Kind? K, int generic)
    {
        var pm = cm.Problems;
        var km = cm.Kinds;
        if (generic != 0)
        {
            tcu!.KindNameEntries++;
            if (tcu.ObservedKindCell is null) tcu.ObservedKindCell = cell;
            if (tcu.KindNameEntries == 2)
            {
                // Issue a problem for a second kind name in the column
                var quotedCol = i + 1;
                Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, cm.Assertions.TableCellRow);
                Quiddity.Problems.Problems.QuoteSource(pm, 6, tcu.ObservedKindCell);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableKindTwice", TableColumnsW, 424),
                    t, tcu.ColumnIdentity, cell,
                    "In %1, column %4 (%2), the entry %3 (row %5) is the name of a kind. " +
                    "This isn't a specific value. You're allowed to write in the name " +
                    "of a kind like this if the column starts out with blank entries - to " +
                    "tell me what might eventually go there - but only once; and " +
                    "this is the second time. (The first was %6.)");
            }
            else if (tcu.ActualConstantEntries > 0)
            {
                // Issue a problem for a kind name lower in the column than a value
                var quotedCol = i + 1;
                Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, cm.Assertions.TableCellRow);
                Quiddity.Problems.Problems.QuoteSource(pm, 6, tcu.ObservedConstantCell);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableKindBelowValue", TableColumnsW, 408),
                    t, tcu.ColumnIdentity, cell,
                    "In %1, column %4 (%2), the entry %3 (row %5) is the name of a kind. " +
                    "This isn't a specific value. You're allowed to write in the name " +
                    "of a kind like this if the column otherwise has blank entries - to " +
                    "tell Inform what might eventually go there - but here the column " +
                    "already contains a genuine value higher up: %6. %P" +
                    "So the kind name has to go. You can either let me deduce the kind by " +
                    "myself, working it out from the actual values in the column, or you " +
                    "can put the kind in brackets after the column's name, at the top.)");
            }
            else
            {
                var CK0 = GetKind(cm, tcu.ColumnIdentity);
                if (CK0 is null)
                {
                    SetKind(cm, tcu.ColumnIdentity, t, K);
                    return;
                }
                else if (!Quiddity.Kinds.Kinds.Eq(K, CK0))
                {
                    // Issue a problem for an inconsistent kind for this column
                    CoreProblems.QuoteTable(cm, 6, tcu.ColumnIdentity!.TableFromWhichKindInferred);
                    Quiddity.Problems.Problems.QuoteWording(pm, 7,
                        Nouns.NominativeSingular(cm.Linguistics, tcu.ColumnIdentity.Name));
                    CoreProblems.QuoteKind(cm, 4, K);
                    CoreProblems.QuoteKind(cm, 5, CK0);
                    CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnIncompatible", TableColumnsW, 481),
                        t, tcu.ColumnIdentity, cell,
                        "In %1, the column '%2' is declared as holding %4, but when the same " +
                        "column appeared in table %6, the contents were said there to be %5. %P" +
                        "The entries under a given column name must be values of the same " +
                        "kind as each other, and this applies even to columns in different tables " +
                        "if they have the same name.");
                }
            }
        }
        else
        {
            tcu!.ActualConstantEntries++;
            if (tcu.ObservedConstantCell is null) tcu.ObservedConstantCell = cell;
            if (tcu.KindNameEntries > 0)
            {
                // Issue a problem for a value lower in the column than a kind name
                var quotedCol = i + 1;
                Quiddity.Problems.Problems.QuoteNumber(pm, 4, quotedCol);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, cm.Assertions.TableCellRow);
                Quiddity.Problems.Problems.QuoteSource(pm, 6, tcu.ObservedKindCell);
                CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableValueBelowKind", TableColumnsW, 437),
                    t, tcu.ColumnIdentity, cell,
                    "In %1, column %4 (%2), the entry %3 (row %5) is a genuine, non-blank " +
                    "entry: it's a specific value. That's fine, of course - the whole " +
                    "idea of a table is to contain values - but this is a column which " +
                    "already contains a name of a kind: %6. %P" +
                    "Names of kinds are only allowed at the top of otherwise blank columns: " +
                    "they tell me what might eventually go there. So the kind name has to go. " +
                    "You can replace it with a blank '--', and then either let me deduce the " +
                    "kind by myself, working it out from the actual values in the column, or " +
                    "you can put the kind in brackets after the column's name, at the top.)");
            }
        }
        var CK = Quiddity.Kinds.Kinds.Weaken(km, GetKind(cm, tcu.ColumnIdentity), km.KObject);
        K = Quiddity.Kinds.Kinds.Weaken(km, K, km.KObject);
        if ((cm.Assertions.GlobalPassState.Pass >= 2) && (CK is not null) && !KindsBehaviour.Definite(km, CK))
            CK = null;
        if (CK is null)
        {
            SetKind(cm, tcu.ColumnIdentity, t, K);
        }
        else
        {
            var allowRefinement = true;
            if ((km.KUnderstanding is not null) && Quiddity.Kinds.Kinds.Eq(CK, km.KUnderstanding))
            {
                CK = km.KText;
                allowRefinement = false;
            }
            if (!Quiddity.Kinds.Kinds.Eq(K, CK))
            {
                var maxK = Latticework.Join(km, K, CK);
                if (!KindsBehaviour.Definite(km, maxK))
                {
                    CoreProblems.QuoteKind(cm, 4, K);
                    CoreProblems.QuoteKind(cm, 5, CK);
                    if (t == tcu.ColumnIdentity!.TableFromWhichKindInferred)
                    {
                        // Issue a problem for an incompatible entry in this table
                        var quotedCol = i + 1;
                        Quiddity.Problems.Problems.QuoteNumber(pm, 6, quotedCol);
                        Quiddity.Problems.Problems.QuoteNumber(pm, 7, cm.Assertions.TableCellRow);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableIncompatibleEntry", TableColumnsW, 453),
                            t, tcu.ColumnIdentity, cell,
                            "In %1, column %6 (%2), the entry %3 (row %7) doesn't fit what I know " +
                            "about '%2' - it's %4, whereas I think every entry ought to be %5.");
                    }
                    else
                    {
                        // Issue a problem for an entry incompatible with another table
                        var quotedCol = i + 1;
                        CoreProblems.QuoteTable(cm, 6, tcu.ColumnIdentity.TableFromWhichKindInferred);
                        Quiddity.Problems.Problems.QuoteWording(pm, 7,
                            Nouns.NominativeSingular(cm.Linguistics, tcu.ColumnIdentity.Name));
                        Quiddity.Problems.Problems.QuoteNumber(pm, 8, quotedCol);
                        Quiddity.Problems.Problems.QuoteNumber(pm, 9, cm.Assertions.TableCellRow);
                        CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableIncompatibleEntry2", TableColumnsW, 464),
                            t, tcu.ColumnIdentity, cell,
                            "In %1, column %8 (%2), the entry %3 (row %9) has the wrong kind to be in " +
                            "the '%2' column - it's %4, whereas I think every entry ought to be %5. %P" +
                            "The entries under a given column name must be blanks or values of the same " +
                            "kind as each other, and this applies even to columns in different tables " +
                            "if they have the same name. Compare the table %6, where there's also a " +
                            "column called '%7'.");
                    }
                    allowRefinement = false;
                }
                if (allowRefinement)
                    SetKind(cm, tcu.ColumnIdentity, t, maxK);
            }
        }
    }

    public static void ApproveKind(CompilerModule cm, Table? t, int i, TableColumnUsage? tcu)
    {
        var km = cm.Kinds;
        var K = GetKind(cm, tcu!.ColumnIdentity);
        cm.Foundation.LogIf(ValuesModule.TablesDa, "Column %d '%W' has kind %u with data:\n$T",
            i, Nouns.NominativeSingular(cm.Linguistics, tcu.ColumnIdentity!.Name), K, tcu.Entries);
        if ((Quiddity.Kinds.Kinds.GetConstruct(K) == km.ConListOf) &&
            Quiddity.Kinds.Kinds.Eq(Quiddity.Kinds.Kinds.UnaryConstructionMaterial(K), km.KNil))
        {
            CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableColumnEmptyLists", TableColumnsW, 498),
                t, null, tcu.Entries,
                "In %1, the column %3 seems to consist only of empty lists. " +
                "This means that I can't tell what kind of value it should hold - " +
                "are they to be lists of numbers, for instance, or lists of texts, " +
                "or some other possibility? Either one of the entries must contain a " +
                "non-empty list - so that I can deduce the answer by looking at what " +
                "is in it - or else the column heading must say, e.g., by calling it " +
                "'exceptions (list of texts)' with the kind of value in brackets after " +
                "the name.");
        }
        if (K is null)
        {
            var quotedCol = i + 1;
            Quiddity.Problems.Problems.QuoteNumber(cm.Problems, 4, quotedCol);
            CoreStandardProblems.TableProblem(cm, new Sigil("PM_TableKindlessColumn", TableColumnsW, 512),
                t, tcu.ColumnIdentity, null,
                "Column %4 (%2) of %1 contains no values and doesn't tell me " +
                "anything about its kind%S.%L, " +
                "which means that I don't know how to deal with it. You should " +
                "either put a value into the column somewhere, or else write " +
                "the kind in as part of the heading: '%2 (a number)', say.");
            SetKind(cm, tcu.ColumnIdentity, t, km.KNumber);
        }
    }
}
