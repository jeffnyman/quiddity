// Ported from Inform 7, runtime module: Chapter 2/Compilation Units.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>compilation_unit</c>.</summary>
public sealed class CompilationUnit : Allocated
{
    public ModuleRequest? ToModule;
    public ParseNode? HeadNode;
    public InterName? ExtensionId;
    public InformExtension? Extension;
}

/// <summary>
/// The division of the source text into compilation units: one for the main source
/// text and one for each extension (upstream's <c>CompilationUnits::</c>).
/// </summary>
public static partial class CompilationUnits
{
    private static readonly ObjectAnnotation<CompilationUnit> UnitAnnotation = new(CoreModule.UnitAnnot);

    public static void Log(CompilerModule cm, CompilationUnit? cu)
    {
        if (cu is null) cm.Foundation.Log("<null>");
        else cm.Foundation.Log("unit'%W'", Node.GetText(cu.HeadNode));
    }

    public static ModuleRequest? ToModulePackage(CompilerModule cm, CompilationUnit? C)
    {
        if (C is null) InternalErrorException.Raise("no unit", "inform7/runtime-module/Chapter 2/Compilation Units.w", 26);
        return C!.ToModule;
    }

    public static void Determine(CompilerModule cm) =>
        SyntaxTree.Traverse(Task.SyntaxTree(cm)!, p => LookForCu(cm, p));

    public static void LookForCu(CompilerModule cm, ParseNode? p)
    {
        if (Node.GetType(p) == NodeType.HeadingNt)
        {
            var h = Headings.FromNode(cm.Supervisor, p);
            if (h is not null && h.Level == 0)
            {
                var sl = cm.Words.Wordings.Location(Node.GetText(p));
                if (sl.FileOfOrigin is not null) MakeNewUnit(cm, p!);
            }
        }
    }

    private static void MakeNewUnit(CompilerModule cm, ParseNode p)
    {
        var f = cm.Foundation;
        var ext = Quiddity.Supervisor.Extensions.CorrespondingTo(
            cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(p))));

        var pname = Str.New();
        if (ext is null)
        {
            f.WriteTo(pname, "source_text");
        }
        else
        {
            f.WriteTo(pname, "%X", ext.AsCopy.Edition.Work);
            for (var i = 0; i < Str.Len(pname); i++)
            {
                if (Str.GetAt(pname, i) == ' ') Str.PutAt(pname, i, '_');
                else Str.PutAt(pname, i, Characters.ToLower(Str.GetAt(pname, i)));
            }
        }
        var M = LargeScale.ModuleRequest(Emit.Tree(cm), pname);
        InterName? idIname = null;
        if (ext is not null) idIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ExtensionIdHl, M.WhereFound);

        uint cat = 1;
        if (ext is not null) cat = 2;
        if (Quiddity.Supervisor.Extensions.IsStandard(ext)) cat = 3;
        Hierarchy.ApplyMetadataFromNumber(cm, M.WhereFound, RuntimeModule.ExtCategoryMdHl, cat);

        var C = f.Memory.Create<CompilationUnit>();
        C.HeadNode = p;
        C.ToModule = M;
        C.Extension = ext;
        C.ExtensionId = idIname;
        Join(cm, p, C);

        if (ext is not null)
        {
            var desc = Str.New();
            f.WriteTo(desc, "extension metadata for %S", ext.AsCopy.Edition.Work.RawTitle);
            Sequence.Queue(cm, CompilationAgent, C, desc);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var f = cm.Foundation;
        var CU = (CompilationUnit)t!.Data!;
        var ext = CU.Extension!;
        var M = CU.ToModule!;
        var work = ext.AsCopy.Edition.Work;
        Hierarchy.ApplyMetadata(cm, M.WhereFound, RuntimeModule.ExtAuthorMdHl, work.RawAuthorName);
        Hierarchy.ApplyMetadata(cm, M.WhereFound, RuntimeModule.ExtTitleMdHl, work.RawTitle);
        var V = Str.New();
        var N = ext.AsCopy.Edition.Version;
        f.WriteTo(V, "%v", N);
        Hierarchy.ApplyMetadata(cm, M.WhereFound, RuntimeModule.ExtVersionMdHl, V);
        Emit.NumericConstant(cm, CU.ExtensionId, 0);
        var C = Str.New();
        f.WriteTo(C, "%S", work.RawTitle);
        if (!VersionNumbers.IsNull(N)) f.WriteTo(C, " version %v", N);
        f.WriteTo(C, " by %S", work.RawAuthorName);
        if (Str.Len(ext.ExtraCreditAsLexed) > 0)
            f.WriteTo(C, " (%S)", ext.ExtraCreditAsLexed);
        Hierarchy.ApplyMetadata(cm, M.WhereFound, RuntimeModule.ExtCreditMdHl, C);
        if (Str.Len(ext.ExtraCreditAsLexed) > 0)
            Hierarchy.ApplyMetadata(cm, M.WhereFound, RuntimeModule.ExtExtraCreditMdHl, ext.ExtraCreditAsLexed);
        var theAuthorName = Str.New();
        f.WriteTo(theAuthorName, "%S", work.AuthorName);
        var selfPenned = false;
        if (BibliographicData.StoryAuthorIs(cm, theAuthorName) != 0) selfPenned = true;
        uint modesty = 1;
        if (!ext.AuthorialModesty &&
            !Quiddity.Supervisor.Extensions.IsStandard(ext) &&
            (!cm.Supervisor.GeneralAuthorialModesty || !selfPenned))
            modesty = 0;
        Hierarchy.ApplyMetadataFromNumber(cm, M.WhereFound, RuntimeModule.ExtModestyMdHl, modesty);
        Hierarchy.ApplyMetadataFromNumber(cm, M.WhereFound, RuntimeModule.ExtWordCountMdHl,
            (uint)TextFromFiles.TotalWordCount(ext.ReadIntoFile));
    }

    public static void CompleteMetadata(CompilerModule cm)
    {
        foreach (var C in cm.Foundation.Memory.LoopOver<CompilationUnit>())
        {
            var ext = C.Extension;
            if (ext is null) continue;
            var pack = C.ToModule!.WhereFound;
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.ExtAtMdHl,
                (uint)Wordings.FirstWn(ext.BodyText));
            var inc = Quiddity.Supervisor.Extensions.GetInclusionSentence(ext);
            if (Wordings.Nonempty(Node.GetText(inc)))
            {
                Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.ExtIncludedAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(inc)));
                InformExtension? owner;
                var sl = cm.Words.Wordings.Location(Node.GetText(inc));
                if (sl.FileOfOrigin is null) owner = null;
                else owner = Quiddity.Supervisor.Extensions.CorrespondingTo(
                    cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(inc))));
                if (owner is not null)
                {
                    var ownerId = ExtensionId(cm, owner);
                    if (ownerId is not null)
                        Hierarchy.ApplyMetadataFromIname(cm, pack, RuntimeModule.ExtIncludedByMdHl, ownerId);
                }
                else
                {
                    if (cm.Words.Lexer.WordLocation(Wordings.FirstWn(Node.GetText(inc))).FileOfOrigin is null)
                        Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.ExtAutoIncludedMdHl, 1);
                }
            }
            if (Quiddity.Supervisor.Extensions.IsStandard(ext))
                Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.ExtStandardMdHl, 1);
        }
    }

    public static InterName? ExtensionId(CompilerModule cm, InformExtension? owner)
    {
        foreach (var ownerC in cm.Foundation.Memory.LoopOver<CompilationUnit>())
            if (ownerC.Extension == owner)
                return ownerC.ExtensionId;
        return null;
    }

    public static void Join(CompilerModule cm, ParseNode? p, CompilationUnit? C)
    {
        if (UnitAnnotation.Get(p) is null)
        {
            UnitAnnotation.Set(p!, C);
            for (var d = p!.Down; d is not null; d = d.Next)
                Join(cm, d, C);
        }
    }

    public static void AssignToSameUnit(CompilerModule cm, ParseNode? to, ParseNode? from) =>
        Join(cm, to, UnitAnnotation.Get(from));

    public static CompilationUnit? Find(CompilerModule cm, ParseNode? from)
    {
        if (from is not null) return UnitAnnotation.Get(from);
        return null;
    }
}
