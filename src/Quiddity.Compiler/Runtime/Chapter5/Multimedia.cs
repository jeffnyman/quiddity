// Ported from Inform 7, runtime module: Chapter 5/Multimedia.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

using static RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

/// <summary>To compile the multimedia submodules (upstream's <c>RTMultimedia::</c>).</summary>
public static partial class RTMultimedia
{
    private const uint ExternalTextFileNfsmf = 0; // EXTERNAL_TEXT_FILE_NFSMF
    private const uint ExternalBinaryFileNfsmf = 1; // EXTERNAL_BINARY_FILE_NFSMF

    public static void CompileFiles(CompilerModule cm)
    {
        foreach (var exf in cm.Foundation.Memory.LoopOver<FilesData>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "external file '%W'", exf.Name);
            Sequence.Queue(cm, CompilationAgent, exf, desc);
        }
    }

    public static void CompileInternalFiles(CompilerModule cm)
    {
        foreach (var inf in cm.Foundation.Memory.LoopOver<InternalFilesData>())
        {
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "internal file '%W'", inf.Name);
            Sequence.Queue(cm, InternalCompilationAgent, inf, desc);
        }
    }

    public static void CompileFigures(CompilerModule cm)
    {
        foreach (var bf in cm.Foundation.Memory.LoopOver<FiguresData>())
        {
            var pack = RTInstances.Package(cm, bf.AsInstance);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceFigureIdMdHl, (uint)bf.FigureNumber);
            Hierarchy.ApplyMetadataFromFilename(cm, pack, InstanceFigureFilenameMdHl, bf.FilenameOfImageFile);
        }
    }

    public static void CompileSounds(CompilerModule cm)
    {
        foreach (var bs in cm.Foundation.Memory.LoopOver<SoundsData>())
        {
            var pack = RTInstances.Package(cm, bs.AsInstance);
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceSoundIdMdHl, (uint)bs.SoundNumber);
            Hierarchy.ApplyMetadataFromFilename(cm, pack, InstanceSoundFilenameMdHl, bs.FilenameOfSoundFile);
        }
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var exf = (FilesData)t!.Data!;
        var W = exf.Name;
        var P = Hierarchy.LocalPackageTo(cm, ExternalFilesHap, exf.WhereCreated);
        var exfIname = Hierarchy.MakeInameWithMemo(cm, FileHl, P, W);
        InterName? ifidArrayIname = null;
        if (exf.FileOwnership == MultimediaModule.OwnedBySpecificProject)
        {
            ifidArrayIname = Hierarchy.MakeInameWithMemo(cm, IfidHl, P, W);
            var save1 = EmitArrays.BeginByte(cm, ifidArrayIname, cm.Kinds.KValue);
            var II = Str.New();
            EmitArrays.NumericEntry(cm, (uint)(Str.Len(exf.IFIDOfOwner) + 4));
            cm.Foundation.WriteTo(II, "//%S//", exf.IFIDOfOwner);
            for (var i = 0; i < Str.Len(II); i++)
                EmitArrays.NumericEntry(cm, Str.GetAt(II, i));
            EmitArrays.End(cm, save1);
        }

        var save = EmitArrays.BeginWord(cm, exfIname, cm.Kinds.KValue);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, AuxfMagicValueHl));
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, AuxfStatusIsClosedHl));
        if (exf.FileIsBinary != 0) EmitArrays.NumericEntry(cm, ExternalBinaryFileNfsmf);
        else EmitArrays.NumericEntry(cm, ExternalTextFileNfsmf);
        EmitArrays.NumericEntry(cm, 0);
        var WW = Str.New();
        cm.Foundation.WriteTo(WW, "%w", cm.Words.Lexer.WordRawText(exf.UnextendedFilename));
        Str.DeleteFirstCharacter(WW);
        Str.DeleteLastCharacter(WW);
        EmitArrays.TextEntry(cm, WW);
        switch (exf.FileOwnership)
        {
            case MultimediaModule.OwnedByThisProject:
                EmitArrays.InameEntry(cm, RTBibliographicData.IFIDIname(cm)); break;
            case MultimediaModule.OwnedByAnotherProject:
                EmitArrays.NullEntry(cm); break;
            case MultimediaModule.OwnedBySpecificProject:
                EmitArrays.InameEntry(cm, ifidArrayIname); break;
        }
        EmitArrays.End(cm, save);

        var pack = RTInstances.Package(cm, exf.AsInstance);
        Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceFileValueMdHl, exfIname);
        Hierarchy.ApplyMetadataFromRawWording(cm, pack, InstanceLeafnameMdHl,
            Wordings.OneWord(exf.UnextendedFilename));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceFileIsBinaryMdHl, (uint)exf.FileIsBinary);
        switch (exf.FileOwnership)
        {
            case MultimediaModule.OwnedByThisProject:
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceFileOwnedMdHl, 1);
                break;
            case MultimediaModule.OwnedByAnotherProject:
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceFileOwnedByOtherMdHl, 1);
                break;
            case MultimediaModule.OwnedBySpecificProject:
                Hierarchy.ApplyMetadata(cm, pack, InstanceFileOwnerMdHl, exf.IFIDOfOwner);
                break;
        }
    }

    public static void InternalCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var inf = (InternalFilesData)t!.Data!;
        var W = inf.Name;
        var P = Hierarchy.LocalPackageTo(cm, InternalFilesHap, inf.WhereCreated);
        var infIname = Hierarchy.MakeInameWithMemo(cm, InternalFileHl, P, W);

        var pack = RTInstances.Package(cm, inf.AsInstance);
        Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceFileValueMdHl, infIname);
        Hierarchy.ApplyMetadataFromFilename(cm, pack, InstanceLeafnameMdHl, inf.LocalFilename);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceInternalFileFormatMdHl, (uint)inf.FileFormat);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceInternalFileIdMdHl, (uint)inf.ResourceId);

        var save = EmitArrays.BeginWord(cm, infIname, cm.Kinds.KValue);
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, AuxfMagicValueHl));
        EmitArrays.InameEntry(cm, Hierarchy.Find(cm, AuxfStatusIsClosedHl));
        EmitArrays.NumericEntry(cm, (uint)inf.FileFormat);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.TextEntry(cm, Filenames.GetLeafname(inf.LocalFilename));
        EmitArrays.InameEntry(cm, RTBibliographicData.IFIDIname(cm));
        EmitArrays.NumericEntry(cm, (uint)inf.ResourceId);
        EmitArrays.End(cm, save);
    }
}
