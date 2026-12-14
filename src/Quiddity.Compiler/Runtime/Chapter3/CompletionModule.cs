// Ported from Inform 7, runtime module: Chapter 3/Completion Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>heading_compilation_data</c>.</summary>
public sealed class HeadingCompilationData : Allocated
{
    public PackageRequest? HeadingPackage;
    public InterName? HeadingID;
}

/// <summary>Upstream's <c>contents_entry</c>.</summary>
public sealed class ContentsEntry : Allocated
{
    public Heading? HeadingEntered;
    public ContentsEntry? Next;
}

public sealed partial class RuntimeModule
{
    public int HeadingsIndexed; // headings_indexed
}

/// <summary>
/// The completion module of the Inter hierarchy: metadata about the compilation as a
/// whole, such as the compiler version, the headings and the debugging aspects
/// (upstream's <c>CompletionModule::</c>).
/// </summary>
public static partial class CompletionModule
{
    public static void Compile(CompilerModule cm)
    {
        var f = cm.Foundation;
        var settings = cm.Core.GlobalCompilationSettings;
        {
            var vn = Str.New();
            f.WriteTo(vn, "10.2.0");
            var iname = Hierarchy.Find(cm, RuntimeModule.I7VersionNumberHl);
            Emit.TextConstant(cm, iname, vn);
            Hierarchy.MakeAvailable(cm, iname);
        }
        {
            var svn = Str.New();
            f.WriteTo(svn, "10.2.0-beta+6Y13");
            var iname = Hierarchy.Find(cm, RuntimeModule.I7FullVersionNumberHl);
            Emit.TextConstant(cm, iname, svn);
            Hierarchy.MakeAvailable(cm, iname);
        }
        {
            var VM = Quiddity.Supervisor.Supervisor.CurrentVM(cm.Supervisor);
            if (VM is null) InternalErrorException.Raise("target VM not set yet", "inform7/runtime-module/Chapter 3/Completion Module.w", 42);
            var vm = Str.New();
            cm.Arch.TargetVMs.Write(vm, VM);
            var iname = Hierarchy.Find(cm, RuntimeModule.VmMdHl);
            Emit.TextConstant(cm, iname, vm);
            if (Str.Len(VM!.VMImage) > 0)
            {
                var iconIname = Hierarchy.Find(cm, RuntimeModule.VmIconMdHl);
                Emit.TextConstant(cm, iconIname, VM.VMImage);
            }
        }
        {
            var inc = Str.New();
            var exc = Str.New();
            cm.Arch.Features.List(inc, true, cm.Arch.Features.ExperimentalFeature);
            cm.Arch.Features.List(exc, false, cm.Arch.Features.ExperimentalFeature);
            var iname = Hierarchy.Find(cm, RuntimeModule.LanguageElementsUsedMdHl);
            Emit.TextConstant(cm, iname, inc);
            if (Str.Len(exc) > 0)
            {
                var excIname = Hierarchy.Find(cm, RuntimeModule.LanguageElementsNotUsedMdHl);
                Emit.TextConstant(cm, excIname, exc);
            }
        }
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.MemoryEconomyMdHl);
            if (settings.MemoryEconomyInForce != 0) Emit.NumericConstant(cm, iname, 1);
            else Emit.NumericConstant(cm, iname, 0);
        }
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.MaxFrameSizeNeededHl);
            Emit.NumericConstant(cm, iname, (uint)Quiddity.Compiler.Assertions.SharedVariables.SizeOfLargestSet(cm));
            Hierarchy.MakeAvailable(cm, iname);
        }
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.RngSeedAtStartOfPlayHl);
            Emit.NumericConstant(cm, iname, unchecked((uint)Task.RngSeed(cm)));
            Hierarchy.MakeAvailable(cm, iname);
        }
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.MaxIndexedFiguresHl);
            Emit.NumericConstant(cm, iname, unchecked((uint)settings.IndexFigureThumbnails));
        }
        CompileHeadings(cm);
        {
            var proj = Task.Project(cm)!;
            foreach (var kd in proj.KitsToInclude)
            {
                var P = Pathnames.Down(kd.Kit.AsCopy.LocationIfPath, Str.Literal("RTPs"));
                var name = kd.Kit.AsCopy.Edition.Work.Title;
                var identifier = Str.New();
                f.WriteTo(identifier, "%SRTPs", name);
                var at = Str.New();
                WriteRTPPath(cm, at, P);
                var pack = Hierarchy.CompletionPackage(cm, RuntimeModule.RtpsHap);
                var iname = Hierarchy.MakeInameIn(cm, RuntimeModule.RtpSourceHl, pack)!;
                InterNames.SetTranslation(iname, identifier);
                InterNames.ClearFlag(iname, InterSymbol.MakeNameUniqueIsymf);
                Emit.TextConstant(cm, iname, at);
                Hierarchy.MakeAvailable(cm, iname);
            }
        }
        {
            var aspects = f.DebuggingLog.Aspects;
            for (var i = 0; i < aspects.Count; i++)
            {
                var da = aspects[i];
                if (Str.Len(da.UnhyphenatedName) > 0)
                {
                    var pack = Hierarchy.CompletionPackage(cm, RuntimeModule.DebuggingAspectsHap);
                    Hierarchy.ApplyMetadata(cm, pack, RuntimeModule.DebuggingAspectNameMdHl, da.UnhyphenatedName);
                    Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.DebuggingAspectUsedMdHl,
                        f.DebuggingLog.AspectSwitchedOn(i) ? 1u : 0u);
                }
            }
        }
        {
            var iname = Hierarchy.Find(cm, RuntimeModule.CopyrightLicencesHl);
            var licences = Str.New();
            LicenceDeclaration.Describe(cm, licences, AssertionsModule.I6TextLicensesformat, 1);
            if (Str.Len(licences) > 0) Emit.TextConstant(cm, iname, licences);
            else Emit.NumericConstant(cm, iname, 0);
            Hierarchy.MakeAvailable(cm, iname);
        }
    }

    private static HeadingCompilationData Data(Heading h) => (HeadingCompilationData)h.CompilationData!;

    private static void CompileHeadings(CompilerModule cm)
    {
        var mem = cm.Foundation.Memory;
        IndexHeadingRecursively(cm, NameResolution.PseudoHeading(cm)!.ChildHeading);
        var minPositiveLevel = 10;
        foreach (var ce in mem.LoopOver<ContentsEntry>())
            if (ce.HeadingEntered!.Level > 0 && ce.HeadingEntered.Level < minPositiveLevel)
                minPositiveLevel = ce.HeadingEntered.Level;
        foreach (var ce in mem.LoopOver<ContentsEntry>())
        {
            var h = ce.HeadingEntered!;
            var pack = Hierarchy.CompletionPackage(cm, RuntimeModule.HeadingsHap);
            CompileHeadingMetadata(cm, h, pack);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingIndexableMdHl, 1);
            var nextCe = Memory.Next(ce);
            if (h.Level != 0)
                while (nextCe is not null && nextCe.HeadingEntered!.Level > ce.HeadingEntered!.Level)
                    nextCe = Memory.Next(nextCe);
            var startWord = Wordings.FirstWn(Node.GetText(ce.HeadingEntered!.SentenceDeclaring));
            var endWord = nextCe is not null ?
                Wordings.FirstWn(Node.GetText(nextCe.HeadingEntered!.SentenceDeclaring)) :
                TextFromFiles.LastLexedWord(mem.First<SourceFile>()!);
            var N = 0;
            for (var i = startWord; i < endWord; i++)
                N += cm.Words.TextFromFiles.WordCount(i);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingWordCountMdHl, (uint)N);
            var OUT = Str.New();
            var c = 0;
            for (var nt = (Noun?)h.ListOfContents; nt is not null; nt = NameResolution.Data(cm, nt)!.NextUnderHeading)
            {
                var W = Nouns.Nominative(cm.Linguistics, nt, false);
                if (Wordings.Nonempty(W))
                {
                    if (c++ > 0) cm.Foundation.WriteTo(OUT, ", ");
                    cm.Foundation.WriteTo(OUT, "%+W", W);
                }
            }
            if (Str.Len(OUT) > 0)
                Hierarchy.ApplyMetadata(cm, pack, RuntimeModule.HeadingSummaryMdHl, OUT);
        }
        foreach (var h in mem.LoopOver<Heading>())
        {
            if (Data(h).HeadingPackage is null)
            {
                var pack = Hierarchy.CompletionPackage(cm, RuntimeModule.HeadingsHap);
                CompileHeadingMetadata(cm, h, pack);
                Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingIndexableMdHl, 0);
            }
        }
    }

    private static void CompileHeadingMetadata(CompilerModule cm, Heading h, PackageRequest? pack)
    {
        var data = Data(h);
        data.HeadingPackage = pack;
        data.HeadingID = Hierarchy.MakeInameIn(cm, RuntimeModule.HeadingIdHl, pack);
        Emit.NumericConstant(cm, data.HeadingID, 561);
        if (h.Level == 0)
        {
            if (cm.Foundation.Memory.NumberCreated<ContentsEntry>() == 1)
                Hierarchy.ApplyMetadata(cm, pack, RuntimeModule.HeadingTextMdHl, Str.Literal("Source text"));
            else
                Hierarchy.ApplyMetadata(cm, pack, RuntimeModule.HeadingTextMdHl, Str.Literal("Preamble"));
        }
        else
        {
            var NW = Node.GetText(h.SentenceDeclaring);
            Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingTextMdHl, NW);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingAtMdHl, (uint)Wordings.FirstWn(NW));
            var nt = cm.Runtime.Nonterminals.HeadingNameHyphenated;
            cm.Words.Preform.ParseNtAgainstWordRange(nt, NW);
            var mostRecentResult = cm.Words.Nonterminals.MostRecentResult;
            Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingPartsMdHl, unchecked((uint)mostRecentResult));
            switch (mostRecentResult)
            {
                case 1:
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart1MdHl, nt.GetRW(1));
                    break;
                case 2:
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart1MdHl, nt.GetRW(1));
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart2MdHl, nt.GetRW(2));
                    break;
                case 3:
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart1MdHl, nt.GetRW(1));
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart2MdHl, nt.GetRW(2));
                    Hierarchy.ApplyMetadataFromRawWording(cm, pack, RuntimeModule.HeadingPart3MdHl, nt.GetRW(3));
                    break;
            }
        }
        Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingLevelMdHl, unchecked((uint)h.Level));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingIndentationMdHl, unchecked((uint)h.Indentation));
    }

    public static void WriteRTPPath(CompilerModule cm, TextStream? OUT, Pathname? P)
    {
        var f = cm.Foundation;
        var proj = Task.Project(cm);
        var PText = Str.New();
        f.WriteTo(PText, "%/p", P);
        var MText = Str.New();
        f.WriteTo(MText, "%/p", Projects.MaterialsPath(proj));
        var IText = Str.New();
        var installed = Quiddity.Supervisor.Supervisor.InstalledFiles(cm.Supervisor);
        if (installed is not null)
            f.WriteTo(IText, "%/p", installed);
        if (Str.BeginsWith(PText, MText))
        {
            f.WriteTo(OUT, "MATERIALS/");
            Pathnames.ToTextRelativeForwardSlashed(OUT, Projects.MaterialsPath(proj), P);
        }
        else if (Str.Len(IText) > 0 && Str.BeginsWith(PText, IText))
        {
            f.WriteTo(OUT, "INTERNAL/");
            Pathnames.ToTextRelativeForwardSlashed(OUT, installed, P);
        }
        else
        {
            f.WriteTo(OUT, "%S", PText);
        }
    }

    public static HeadingCompilationData NewCompilationData(CompilerModule cm, Heading? h) =>
        new() { HeadingPackage = null, HeadingID = null };

    public static int HasHeadingId(CompilerModule cm, Heading? h)
    {
        if (h is null) return 0;
        if (Data(h).HeadingID is null) return 0;
        return 1;
    }

    public static InterName? HeadingId(CompilerModule cm, Heading? h)
    {
        if (Data(h!).HeadingID is null) InternalErrorException.Raise("heading ID not ready", "inform7/runtime-module/Chapter 3/Completion Module.w", 177);
        return Data(h!).HeadingID;
    }

    public static void IndexHeadingRecursively(CompilerModule cm, Heading? h)
    {
        if (h is null) return;
        var showHeading = true;
        var next = h.ChildHeading;
        if (next is null) next = h.NextHeading;
        if (next is not null &&
            Quiddity.Supervisor.Extensions.CorrespondingTo(next.StartLocation.FileOfOrigin) is not null)
            next = null;
        if (h.Level == 0)
        {
            showHeading = false;
            if (cm.Runtime.HeadingsIndexed == 0 &&
                (next is null ||
                    Wordings.FirstWn(Node.GetText(next.SentenceDeclaring)) !=
                    Wordings.FirstWn(Node.GetText(h.SentenceDeclaring))))
                showHeading = true;
        }
        if (Quiddity.Supervisor.Extensions.CorrespondingTo(h.StartLocation.FileOfOrigin) is not null)
            showHeading = false;
        if (showHeading)
        {
            var ce = cm.Foundation.Memory.Create<ContentsEntry>();
            ce.HeadingEntered = h;
            cm.Runtime.HeadingsIndexed++;
        }
        IndexHeadingRecursively(cm, h.ChildHeading);
        IndexHeadingRecursively(cm, h.NextHeading);
    }
}
