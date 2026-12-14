// Ported from Inform 7, runtime module: Chapter 5/Tables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;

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

/// <summary>To compile the tables submodule (upstream's <c>RTTables::</c>).</summary>
public static partial class RTTables
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Tables.w";

    public static TableCompilationData? NewTable(CompilerModule cm, ParseNode? PN, Table? t, Wording W) =>
        new()
        {
            TablePackage = null,
            TableIdentifier = null,
            NameForMetadata = W,
            WhereCreated = PN,
            Translated = 0,
            TranslatedName = null,
            TranslatedIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, Table? t)
    {
        t!.CompilationData.TablePackage ??=
            Hierarchy.LocalPackageTo(cm, TablesHap, t.CompilationData.WhereCreated);
        return t.CompilationData.TablePackage;
    }

    public static InterName? Identifier(CompilerModule cm, Table? t)
    {
        t!.CompilationData.TableIdentifier ??= Hierarchy.MakeInameIn(cm, TableDataHl, Package(cm, t));
        return t.CompilationData.TableIdentifier;
    }

    public static InterName? IdTranslated(CompilerModule cm, Table? t)
    {
        if (Str.Len(t!.CompilationData.TranslatedName) == 0) return null;
        if (t.CompilationData.TranslatedIname is null)
        {
            t.CompilationData.TranslatedIname = InterNames.ExplicitlyNamed(
                t.CompilationData.TranslatedName, Package(cm, t));
            Hierarchy.MakeAvailable(cm, t.CompilationData.TranslatedIname);
        }
        return t.CompilationData.TranslatedIname;
    }

    public static void Translate(CompilerModule cm, Table? t, Wording W)
    {
        if (t!.CompilationData.Translated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesTableAlready", SectionFile, 59),
                "this table has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        t.CompilationData.Translated = 1;
        t.CompilationData.TranslatedName = Str.New();
        cm.Foundation.WriteTo(t.CompilationData.TranslatedName, "%N", Wordings.FirstWn(W));
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var t in cm.Foundation.Memory.LoopOver<Table>())
            if (t.AmendmentOf is null)
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "table '%W'", t.CompilationData.NameForMetadata);
                Sequence.Queue(cm, CompilationAgent, t, desc);
            }
    }

    private static void BlankEntry(CompilerModule cm, Table t, Kind? K)
    {
        if (t.FillInBlanks == 0) EmitArrays.InameEntry(cm, Hierarchy.Find(cm, Quiddity.Pipeline.KitHierarchy.TableNovalueHl));
        else DefaultValues.ArrayEntry(cm, K, Wordings.EmptyWording, "table entry");
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? ct)
    {
        var t = (Table)ct!.Data!;
        cm.Syntax.CurrentSentence = t.TableCreatedAt!.SourceTable;
        var blanksArrayHwm = 0;

        // Compile the data structures for entries
        var wordsUsed = 0;
        cm.Syntax.CurrentSentence = t.TableCreatedAt.SourceTable;
        for (var j = 0; j < t.NoColumns; j++)
        {
            var save = EmitArrays.BeginBounded(cm, TcuIname(cm, t.Columns[j]), cm.Kinds.KValue);
            var tc = t.Columns[j].ColumnIdentity;
            cm.Foundation.LogIf(ValuesModule.TablesDa, "Compiling column: $C\n", tc);
            var K = TablesColumns.GetKind(cm, tc);
            var bits = 0;
            if (KindsBehaviour.CanExchange(K)) bits += TbColumnCanexchange;
            if ((KindsBehaviour.UsesSignedComparisons(K)) ||
                (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, K))) bits += TbColumnSigned;
            if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, K)) bits += TbColumnReal;
            if (KindsBehaviour.UsesBlockValues(cm.Kinds, K)) bits += TbColumnAllocated;
            if ((cm.Kinds.KUnderstanding is not null) && (Quiddity.Kinds.Kinds.Eq(K, cm.Kinds.KUnderstanding)))
                bits = TbColumnTopic;
            if (RequiresBlanksBitmap(cm, K) == 0) bits += TbColumnNoblankbits;
            if (t.PreserveRowOrderAtRunTime != 0) bits += TbColumnDontsortme;

            var bitsIname = Hierarchy.MakeInameIn(cm, ColumnBitsHl, TcuPackage(cm, t.Columns[j]));
            Emit.NumericConstant(cm, bitsIname, (uint)bits);
            EmitArrays.InameEntry(cm, bitsIname);
            var identityIname = Hierarchy.MakeInameIn(cm, ColumnIdentityHl, TcuPackage(cm, t.Columns[j]));
            Emit.InameConstant(cm, identityIname, cm.Kinds.KValue, RTTableColumns.IdIname(cm, tc));
            if ((bits & TbColumnNoblankbits) != 0)
            {
                EmitArrays.NullEntry(cm);
            }
            else
            {
                var blanksIname = Hierarchy.MakeInameIn(cm, ColumnBlanksHl, TcuPackage(cm, t.Columns[j]));
                Emit.NumericConstant(cm, blanksIname, (uint)blanksArrayHwm);
                EmitArrays.InameEntry(cm, blanksIname);
            }
            wordsUsed += 2;

            var e = 0;
            for (var cell = t.Columns[j].Entries!.Down; cell is not null; cell = cell.Next)
            {
                cm.Syntax.CurrentSentence = cell;
                if (Annotations.ReadInt(cell, CoreModule.TableCellUnspecifiedAnnot) != 0)
                {
                    BlankEntry(cm, t, K);
                }
                else
                {
                    if ((bits & TbColumnTopic) != 0)
                    {
                        var W = Node.GetText(cell);
                        EmitArrays.GenericEntry(cm, CompileRvalues.CompileUnderstanding(cm, W));
                    }
                    else
                    {
                        var val = AssertionsNodeAnnotations.Evaluation.Get(cell);
                        if (Specifications.IsKindLike(cm, val) != 0) EmitArrays.NumericEntry(cm, 0);
                        else if (val is null) InternalErrorException.Raise("Valueless cell", "inform7/runtime-module/Chapter 5/Tables.w", 242);
                        else CompileValues.ToArrayEntryOfKind(cm, val, K);
                    }
                }
                wordsUsed++;
                if ((bits & TbColumnNoblankbits) == 0)
                {
                    e++; if ((e % 8) == 0) blanksArrayHwm++;
                }
                wordsUsed++;
            }
            var blankCount = t.BlankRows;
            if ((blankCount == 0) && (t.Columns[j].Entries!.Down is null)) blankCount = 1;
            for (var br = 0; br < blankCount; br++)
            {
                BlankEntry(cm, t, K);
                if ((bits & TbColumnNoblankbits) == 0)
                {
                    e++; if ((e % 8) == 0) blanksArrayHwm++;
                }
                wordsUsed++;
            }
            if ((bits & TbColumnNoblankbits) == 0)
            {
                if ((e % 8) != 0) blanksArrayHwm++;
            }

            EmitArrays.End(cm, save);
            cm.Foundation.LogIf(ValuesModule.TablesDa, "Done column: $C\n", tc);
        }
        var save2 = EmitArrays.BeginBounded(cm, Identifier(cm, t), cm.Kinds.KValue);
        for (var j = 0; j < t.NoColumns; j++)
            EmitArrays.InameEntry(cm, TcuIname(cm, t.Columns[j]));
        EmitArrays.End(cm, save2);
        wordsUsed += t.NoColumns + 1;
        t.ApproximateArraySpaceNeeded = wordsUsed;

        // Compile the metadata
        Hierarchy.ApplyMetadataFromWording(cm, Package(cm, t),
            TableNameMdHl, t.CompilationData.NameForMetadata);
        var iname = Hierarchy.MakeInameIn(cm, TableIdHl, Package(cm, t));
        Emit.NumericConstant(cm, iname, 0);
        var S = Str.New();
        cm.Foundation.WriteTo(S, "%+W", Node.GetText(t.HeadlineFragment));
        Hierarchy.ApplyMetadata(cm, Package(cm, t), TablePnameMdHl, S);
        for (var tcn = t.TableCreatedAt; tcn is not null; tcn = tcn.Next)
        {
            var R = Hierarchy.PackageWithin(cm, TableContributionHap, Package(cm, t));
            Hierarchy.ApplyMetadataFromNumber(cm, R, TableContributionAtMdHl,
                (uint)Wordings.FirstWn(Node.GetText(tcn.SourceTable)));
        }
        Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, t),
            TableRowsMdHl, (uint)Tables.GetNoRows(cm, t));
        Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, t),
            TableBlankRowsMdHl, (uint)t.BlankRows);
        if (Wordings.Nonempty(t.BlankRowsForEachText))
            Hierarchy.ApplyMetadataFromRawWording(cm, Package(cm, t),
                TableBlankRowsForMdHl, t.BlankRowsForEachText);
        if (t.FirstColumnByDefinition != 0)
        {
            Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, t), TableDefinesMdHl, 1);
            Hierarchy.ApplyMetadataFromRawWording(cm, Package(cm, t),
                TableDefinesTextMdHl, Node.GetText(t.WhereUsedToDefine));
            Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, t),
                TableDefinesAtMdHl, (uint)Wordings.FirstWn(Node.GetText(t.WhereUsedToDefine)));
        }

        // Compile the blanks bitmaps
        for (var j = 0; j < t.NoColumns; j++)
        {
            var tc = t.Columns[j].ColumnIdentity;
            if (RequiresBlanksBitmap(cm, TablesColumns.GetKind(cm, tc)) == 0)
                continue;
            var bIname = Hierarchy.MakeInameIn(cm, ColumnBlankDataHl, TcuPackage(cm, t.Columns[j]));
            var save3 = EmitArrays.BeginByte(cm, bIname, cm.Kinds.KNumber);
            int currentBit = 1, byteSoFar = 0;
            for (var cell = t.Columns[j].Entries!.Down; cell is not null; cell = cell.Next)
            {
                if ((Annotations.ReadInt(cell, CoreModule.TableCellUnspecifiedAnnot) != 0)
                    && (t.FillInBlanks == 0))
                    byteSoFar += currentBit;
                currentBit *= 2;
                if (currentBit == 256)
                {
                    EmitArrays.NumericEntry(cm, (uint)byteSoFar);
                    byteSoFar = 0; currentBit = 1;
                }
            }
            for (var k = 0; k < t.BlankRows; k++)
            {
                byteSoFar += currentBit;
                currentBit *= 2;
                if (currentBit == 256)
                {
                    EmitArrays.NumericEntry(cm, (uint)byteSoFar);
                    byteSoFar = 0; currentBit = 1;
                }
            }
            if (currentBit != 1)
            {
                EmitArrays.NumericEntry(cm, (uint)byteSoFar);
                byteSoFar = 0; currentBit = 1;
            }
            EmitArrays.End(cm, save3);
        }
        Hierarchy.ApplyMetadataFromIname(cm, Package(cm, t), TableValueMdHl, Identifier(cm, t));
        if (t == TheScore.RankingTable(cm))
            Hierarchy.ApplyMetadataFromNumber(cm, Package(cm, t), RankingTableMdHl, 1);
        var translated = IdTranslated(cm, t);
        if (translated is not null) Emit.InameConstant(cm, translated, cm.Kinds.KValue, Identifier(cm, t));
    }

    public static int RequiresBlanksBitmap(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) return 0;
        if (KindsBehaviour.IsAnEnumeration(cm.Kinds, K)) return 0;
        return 1;
    }

    public static TableColumnUsageCompilationData? NewTcuCompilationData(CompilerModule cm, Table? t) =>
        new() { OwningTable = t, TcuPackage = null, TcuIname = null };

    public static PackageRequest? TcuPackage(CompilerModule cm, TableColumnUsage? tcu)
    {
        tcu!.CompilationData.TcuPackage ??=
            Hierarchy.PackageWithin(cm, TableColumnUsagesHap, Package(cm, tcu.CompilationData.OwningTable));
        return tcu.CompilationData.TcuPackage;
    }

    public static InterName? TcuIname(CompilerModule cm, TableColumnUsage? tcu)
    {
        tcu!.CompilationData.TcuIname ??= Hierarchy.MakeInameIn(cm, ColumnDataHl, TcuPackage(cm, tcu));
        return tcu.CompilationData.TcuIname;
    }

    public static Table? TableDefiningThis(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        return (Table?)K.Construct!.NamedValuesCreatedWithTable;
    }

    public static void Defines(CompilerModule cm, Table? t, Kind? K)
    {
        if (K is null) InternalErrorException.Raise("no such kind", "inform7/runtime-module/Chapter 5/Tables.w", 401);
        K!.Construct!.NamedValuesCreatedWithTable = t;
    }
}
