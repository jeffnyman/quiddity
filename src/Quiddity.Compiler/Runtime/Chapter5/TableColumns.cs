// Ported from Inform 7, runtime module: Chapter 5/Table Columns.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;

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

/// <summary>To compile the table columns submodule (upstream's <c>RTTableColumns::</c>).</summary>
public static partial class RTTableColumns
{
    private const string SectionFile = "inform7/runtime-module/Chapter 5/Table Columns.w";

    public static TableColumnCompilationData? NewCompilationData(CompilerModule cm, TableColumn? tc) =>
        new()
        {
            WhereFrom = cm.Syntax.CurrentSentence,
            TcPackage = null,
            IdIname = null,
            Translated = 0,
            TranslatedName = null,
            TranslatedIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, TableColumn? tc)
    {
        tc!.CompilationData.TcPackage ??=
            Hierarchy.LocalPackageTo(cm, TableColumnsHap, tc.CompilationData.WhereFrom);
        return tc.CompilationData.TcPackage;
    }

    public static InterName? IdIname(CompilerModule cm, TableColumn? tc)
    {
        tc!.CompilationData.IdIname ??= Hierarchy.MakeInameIn(cm, TableColumnIdHl, Package(cm, tc));
        return tc.CompilationData.IdIname;
    }

    public static InterName? IdTranslated(CompilerModule cm, TableColumn? tc)
    {
        if (Str.Len(tc!.CompilationData.TranslatedName) == 0) return null;
        if (tc.CompilationData.TranslatedIname is null)
        {
            tc.CompilationData.TranslatedIname = InterNames.ExplicitlyNamed(
                tc.CompilationData.TranslatedName, Package(cm, tc));
            Hierarchy.MakeAvailable(cm, tc.CompilationData.TranslatedIname);
        }
        return tc.CompilationData.TranslatedIname;
    }

    public static void Translate(CompilerModule cm, TableColumn? tc, Wording W)
    {
        if (tc!.CompilationData.Translated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TranslatesTableColumnAlready", SectionFile, 57),
                "this table column has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        tc.CompilationData.Translated = 1;
        tc.CompilationData.TranslatedName = Str.New();
        cm.Foundation.WriteTo(tc.CompilationData.TranslatedName, "%N", Wordings.FirstWn(W));
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var tc in cm.Foundation.Memory.LoopOver<TableColumn>())
        {
            var pack = Package(cm, tc);
            Emit.NumericConstant(cm, IdIname(cm, tc), 0);
            var kindIname = Hierarchy.MakeInameIn(cm, TableColumnKindMdHl, pack);
            RTKindIDs.DefineConstantAsStrongId(cm, kindIname, TablesColumns.GetKind(cm, tc));
            Hierarchy.ApplyMetadataFromRawWording(cm, pack,
                TableColumnNameMdHl, Nouns.NominativeSingular(cm.Linguistics, tc.Name));
            var conts = Str.New();
            KindsTextual.WritePlural(cm.Kinds, conts, TablesColumns.GetKind(cm, tc));
            Hierarchy.ApplyMetadata(cm, pack, TableColumnContentsMdHl, conts);
            var translated = IdTranslated(cm, tc);
            if (translated is not null) Emit.InameConstant(cm, translated, cm.Kinds.KValue, IdIname(cm, tc));
        }
    }
}
