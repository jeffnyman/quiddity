// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter in Binary Files.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Reading and writing Inter trees as binary files (upstream's <c>BinaryInter::</c>).</summary>
public static class BinaryInter
{
    /// <summary>Upstream's <c>INTER_SHIBBOLETH</c>: the first word of every binary Inter file.</summary>
    public const uint InterShibboleth = 0x696E7472;

    public static bool TestFile(FoundationModule f, Filename F)
    {
        var verdict = true;
        var fh = BinaryFiles.TryToOpenForReading(f, F);
        if (fh is null) return false;
        if (!BinaryFiles.ReadInt32(fh, out var X) || X != InterShibboleth) verdict = false;
        if (!BinaryFiles.ReadInt32(fh, out X) || X != 0) verdict = false;
        BinaryFiles.Close(fh);
        return verdict;
    }

    public static SemanticVersionNumber TestFileVersion(FoundationModule f, Filename F)
    {
        var fh = BinaryFiles.TryToOpenForReading(f, F);
        if (fh is null) return VersionNumbers.Null();
        if (!BinaryFiles.ReadInt32(fh, out var X) || X != InterShibboleth ||
            !BinaryFiles.ReadInt32(fh, out X) || X != 0)
        {
            BinaryFiles.Close(fh);
            return VersionNumbers.Null();
        }
        if (!BinaryFiles.ReadInt32(fh, out var v1) || !BinaryFiles.ReadInt32(fh, out var v2) || !BinaryFiles.ReadInt32(fh, out var v3))
        {
            BinaryFiles.Close(fh);
            return VersionNumbers.Null();
        }
        var V = InterVersion.FromThreeWords(f, v1, v2, v3);
        BinaryFiles.Close(fh);
        return V;
    }

    // ------------------------------------------------------------------------
    // Words

    public static bool ReadWord(BinaryFile binaryFile, out uint result)
    {
        result = 0;
        int c1 = binaryFile.Getc(), c2, c3, c4, c5;
        if (c1 < 0) return false;
        switch (c1 & 0xE0)
        {
            case 0:
            case 0x20:
            case 0x40:
            case 0x60:
                result = (uint)c1;
                break;
            case 0x80:
            case 0xa0:
                c1 &= 0x3f;
                c2 = binaryFile.Getc();
                if (c2 < 0) return false;
                result = ((uint)c1 << 8) + (uint)c2;
                break;
            case 0xc0:
                c1 &= 0x1f;
                c2 = binaryFile.Getc();
                if (c2 < 0) return false;
                c3 = binaryFile.Getc();
                if (c3 < 0) return false;
                result = ((uint)c1 << 16) + ((uint)c2 << 8) + (uint)c3;
                break;
            case 0xe0:
                if (c1 != 0xff)
                {
                    result = 0x40000000 + (uint)(c1 & 0x1f);
                    break;
                }
                c2 = binaryFile.Getc();
                if (c2 < 0) return false;
                c3 = binaryFile.Getc();
                if (c3 < 0) return false;
                c4 = binaryFile.Getc();
                if (c4 < 0) return false;
                c5 = binaryFile.Getc();
                if (c5 < 0) return false;
                result = ((uint)c2 << 24) + ((uint)c3 << 16) + ((uint)c4 << 8) + (uint)c5;
                break;
        }
        return true;
    }

    public static uint ReadNext(BytecodeModule m, BinaryFile binaryFile, InterErrorLocation eloc)
    {
        if (!ReadWord(binaryFile, out var X))
        {
            ReadError(m, eloc, binaryFile.Tell(), Str.Literal("binary Inter file incomplete"));
            return 0;
        }
        return X;
    }

    public static bool WriteWord(BinaryFile binaryFile, uint val)
    {
        if (val < 0x80)
            return binaryFile.Putc((int)val);
        if (val < 0x4000)
            return binaryFile.Putc(0x80 + (int)(val >> 8)) && binaryFile.Putc((int)(val & 0xFF));
        if (val < 0x200000)
            return binaryFile.Putc(0xc0 + (int)(val >> 16)) && binaryFile.Putc((int)((val >> 8) & 0xFF)) &&
                binaryFile.Putc((int)(val & 0xFF));
        if (val >= 0x40000000 && val < 0x4000001f)
            return binaryFile.Putc((int)(0xe0 + val - 0x40000000));
        return binaryFile.Putc(0xff) && binaryFile.Putc((int)((val >> 24) & 0xFF)) &&
            binaryFile.Putc((int)((val >> 16) & 0xFF)) && binaryFile.Putc((int)((val >> 8) & 0xFF)) &&
            binaryFile.Putc((int)(val & 0xFF));
    }

    /// <summary>Upstream prints statistics only when compiled with <c>MEASURE_INTER_COMPRESSION</c>, which it never is.</summary>
    public static void WriteCompressionStatistics(TextStream? OUT) { }

    public static void ReadText(BytecodeModule m, BinaryFile binaryFile, TextStream T, InterErrorLocation eloc)
    {
        var L = ReadNext(m, binaryFile, eloc);
        for (uint i = 0; i < L; i++)
        {
            var c = ReadNext(m, binaryFile, eloc);
            Streams.PutC(c, T);
        }
    }

    public static void WriteText(BinaryFile binaryFile, TextStream? T)
    {
        WriteWord(binaryFile, (uint)Str.Len(T));
        for (var i = 0; i < Str.Len(T); i++) WriteWord(binaryFile, Str.GetAt(T, i));
    }

    // ------------------------------------------------------------------------
    // Reading a file

    public static void Read(InterTree I, Filename F)
    {
        var m = I.Module;
        var f = m.Foundation;
        m.LogIf(m.InterFileReadDA, "(Reading binary inter file %f)\n", F);
        var maxOffset = BinaryFiles.Size(f, F);
        var fh = BinaryFiles.OpenForReading(f, F);
        try
        {
            ReadInner(I, F, fh, maxOffset);
        }
        finally
        {
            BinaryFiles.Close(fh);
        }
    }

    private static void ReadInner(InterTree I, Filename F, BinaryFile fh, long maxOffset)
    {
        var m = I.Module;
        var f = m.Foundation;
        var eloc = InterErrors.InterbLocation(F, 0);
        var at = InterBookmark.AtStartOfThisRepository(I);
        var warehouse = InterTree.Warehouse(I);
        uint[]? grid = null;
        uint gridExtent = 0;
        InterInstruction.SuspendCrossReferencing(I);

        // Read the header
        if (!BinaryFiles.ReadInt32(fh, out var X) || X != InterShibboleth || !BinaryFiles.ReadInt32(fh, out X) || X != 0)
        {
            ReadError(m, eloc, 0, Str.Literal("not a binary inter file"));
            return;
        }
        if (!BinaryFiles.ReadInt32(fh, out var v1) || !BinaryFiles.ReadInt32(fh, out var v2) || !BinaryFiles.ReadInt32(fh, out var v3))
        {
            ReadError(m, eloc, 0, Str.Literal("header breaks off"));
            return;
        }
        var fileVersion = InterVersion.FromThreeWords(f, v1, v2, v3);
        if (!InterVersion.CheckReadable(fileVersion))
        {
            var currentVersion = InterVersion.Current();
            var erm = Str.New();
            f.WriteTo(erm, "file '%f' holds Inter written for specification v%v, but I expect v%v",
                F, fileVersion, currentVersion);
            ReadError(m, eloc, 0, erm);
        }

        // Read the annotations
        while (ReadWord(fh, out var ID))
        {
            if (ID == SymbolAnnotation.InvalidIann) break;
            var keyword = Str.New();
            ReadText(m, fh, keyword, eloc);
            var iatype = ReadNext(m, fh, eloc);
            if (!SymbolAnnotation.Declare(m, ID, keyword, (int)iatype))
            {
                var err = Str.New();
                f.WriteTo(err, "conflicting annotation name '%S'", keyword);
                ReadError(m, eloc, fh.Tell(), err);
            }
        }

        // Read the resources
        var count = ReadNext(m, fh, eloc);
        gridExtent = ReadNext(m, fh, eloc);
        if (gridExtent > 0)
        {
            grid = new uint[gridExtent];
            for (uint i = 0; i < count; i++)
            {
                var originalId = ReadNext(m, fh, eloc);
                var n = i switch
                {
                    0 => InterTree.GlobalScope(I)!.ResourceId,
                    1 => InterTree.RootPackageOf(I)!.ResourceId,
                    _ => InterWarehouse.CreateResource(warehouse),
                };
                if (originalId >= gridExtent)
                {
                    originalId = gridExtent - 1;
                    ReadError(m, eloc, fh.Tell(), Str.Literal("max incorrect"));
                }
                grid[originalId] = n;
            }
        }
        for (uint i = 0; i < count; i++)
        {
            var originalId = ReadNext(m, fh, eloc);
            if (originalId == 0 || originalId >= gridExtent)
            {
                ReadError(m, eloc, fh.Tell(), Str.Literal("warehouse ID out of range"));
                originalId = gridExtent - 1;
            }
            var ID = grid![originalId];
            var RT = ReadNext(m, fh, eloc);
            switch (RT)
            {
                case InterWarehouse.TextIrsrc:
                    {
                        var txt = Str.New();
                        InterWarehouse.CreateRefAt(warehouse, ID, txt, null);
                        ReadText(m, fh, txt, eloc);
                        break;
                    }
                case InterWarehouse.SymbolsTableIrsrc:
                    ReadSymbolsTable(I, fh, eloc, ID, grid);
                    break;
                case InterWarehouse.NodeListIrsrc:
                    if (InterWarehouse.GetNodeList(warehouse, ID) is null)
                        InterWarehouse.CreateRefAt(warehouse, ID, InterNodeList.New(), null);
                    break;
                case InterWarehouse.PackageRefIrsrc:
                    {
                        var parentPackageResourceId = ReadNext(m, fh, eloc);
                        var flags = ReadNext(m, fh, eloc);
                        var symbolsTableResourceId = ReadNext(m, fh, eloc);
                        if (parentPackageResourceId != 0)
                        {
                            if (grid is not null) parentPackageResourceId = grid[parentPackageResourceId];
                            _ = InterWarehouse.GetPackage(warehouse, parentPackageResourceId);
                        }
                        var storedPackage = InterWarehouse.GetPackage(warehouse, ID);
                        if (storedPackage is null)
                        {
                            storedPackage = InterPackage.New(I, ID);
                            InterWarehouse.CreateRefAt(warehouse, ID, storedPackage, storedPackage);
                        }
                        InterPackage.SetPersistentFlags(storedPackage, (int)flags);
                        if (symbolsTableResourceId != 0)
                        {
                            if (grid is not null) symbolsTableResourceId = grid[symbolsTableResourceId];
                            InterPackage.SetScope(storedPackage, InterWarehouse.GetSymbolsTable(warehouse, symbolsTableResourceId));
                        }
                        var N = Str.New();
                        ReadText(m, fh, N, eloc);
                        LargeScale.NotePackageName(I, storedPackage, N);
                        break;
                    }
                default:
                    ReadError(m, eloc, fh.Tell(), Str.Literal("unknown resource type"));
                    break;
            }
        }

        // Read the wiring
        while (ReadWord(fh, out var s1TableId))
        {
            if (s1TableId == 0) break;
            if (grid is not null) s1TableId = grid[s1TableId];
            var s1Table = InterWarehouse.GetSymbolsTable(warehouse, s1TableId);
            if (s1Table is null) ReadError(m, eloc, fh.Tell(), Str.Literal("invalid symbols table in wiring"));
            while (ReadWord(fh, out var s1SymbolId))
            {
                if (s1SymbolId == 0) break;
                var s2TableId = ReadNext(m, fh, eloc);
                if (grid is not null) s2TableId = grid[s2TableId];
                var s2SymbolId = ReadNext(m, fh, eloc);
                var s2Table = InterWarehouse.GetSymbolsTable(warehouse, s2TableId);
                if (s1Table is null) ReadError(m, eloc, fh.Tell(), Str.Literal("invalid symbols table in wiring"));
                var S1 = InterSymbolsTable.SymbolFromId(s1Table, s1SymbolId);
                var S2 = InterSymbolsTable.SymbolFromId(s2Table, s2SymbolId);
                if (S1 is null || S2 is null) ReadError(m, eloc, fh.Tell(), Str.Literal("invalid symbols in wiring"));
                Wiring.WireTo(S1, S2);
            }
        }

        // Read the bytecode
        while (ReadWord(fh, out var extentWord))
        {
            InterPackage? owner = null;
            var extent = (int)extentWord;
            eloc.ErrorOffset = fh.Tell() - Inode.PreframeSize;
            if (extent < 2 || extent >= maxOffset)
                ReadError(m, eloc, fh.Tell(), Str.Literal("wildly overlarge instruction frame"));
            if (ReadWord(fh, out var PID))
            {
                if (grid is not null) PID = grid[PID];
                if (PID != 0) owner = InterWarehouse.GetPackage(warehouse, PID);
            }
            var P = Inode.NewNode(warehouse, I, extent - 1, eloc, owner);
            for (var i = 0; i < extent - 1; i++) P.W.Instruction[i] = ReadNext(m, fh, eloc);

            InterErrorMessage? E = null;
            if (grid is not null) E = InterInstruction.TransposeConstruct(owner, P, grid, gridExtent);
            if (E is not null)
            {
                InterErrors.Issue(m, E);
                throw new FatalErrorException(1);
            }
            E = VerifyingInter.Instruction(owner, P);
            if (E is not null)
            {
                InterErrors.Issue(m, E);
                throw new FatalErrorException(1);
            }
            NodePlacement.MoveToMovingBookmark(P, at);
        }

        Primitives.IndexPrimitivesInTree(I);
        InterInstruction.ResumeCrossReferencing(I);
        InterInstruction.TreeLint(I);
    }

    private static void ReadSymbolsTable(InterTree I, BinaryFile fh, InterErrorLocation eloc, uint ID, uint[]? grid)
    {
        var m = I.Module;
        var warehouse = InterTree.Warehouse(I);
        var tab = InterWarehouse.GetSymbolsTable(warehouse, ID);
        if (tab is null)
        {
            tab = InterSymbolsTable.New(m, ID);
            InterWarehouse.CreateRefAt(warehouse, ID, tab, null);
        }
        while (ReadWord(fh, out var symbolId))
        {
            if (symbolId == 0) break;
            var identifier = Str.New();
            var st = ReadNext(m, fh, eloc);
            var flags = ReadNext(m, fh, eloc);
            ReadText(m, fh, identifier, eloc);
            var S = InterSymbolsTable.SymbolFromNameCreatingAtId(tab, identifier, symbolId);
            InterSymbol.SetType(S, (int)st);
            InterSymbol.SetPersistentFlags(S, (int)flags);

            var bm = ReadNext(m, fh, eloc);
            S.Annotations.BooleanAnnotations |= (int)(bm / 0x20);
            var L = bm & 0x1f;
            for (uint i = 0; i < L; i++)
            {
                var c1 = ReadNext(m, fh, eloc);
                var c2 = ReadNext(m, fh, eloc);
                var IA = SymbolAnnotation.FromPair(m, c1, c2);
                if (SymbolAnnotation.IsInvalid(IA)) ReadError(m, eloc, fh.Tell(), Str.Literal("invalid annotation"));
                if (grid is not null && IA.Annot!.Iatype == SymbolAnnotation.TextualIatype)
                    IA.AnnotValue = grid[IA.AnnotValue];
                SymbolAnnotation.Set(-1, S, IA);
            }

            if (InterSymbol.IsPlug(S))
            {
                var N = Str.New();
                ReadText(m, fh, N, eloc);
                Wiring.WireToName(S, N);
            }
            m.LogIf(m.InterBinaryDA, "Read symbol $3\n", S);
        }
    }

    // ------------------------------------------------------------------------
    // Writing a file

    public static void Write(Filename F, InterTree I)
    {
        var m = I.Module;
        var f = m.Foundation;
        m.LogIf(m.InterFileReadDA, "(Writing binary inter file %f)\n", F);
        var fh = BinaryFiles.OpenForWriting(f, F);
        try
        {
            var warehouse = InterTree.Warehouse(I);

            BinaryFiles.WriteInt32(fh, InterShibboleth);
            BinaryFiles.WriteInt32(fh, 0);
            InterVersion.ToThreeWords(out var v1, out var v2, out var v3);
            BinaryFiles.WriteInt32(fh, v1);
            BinaryFiles.WriteInt32(fh, v2);
            BinaryFiles.WriteInt32(fh, v3);

            foreach (var IAF in f.Memory.LoopOver<InterAnnotationForm>())
                if (IAF.AnnotationId != SymbolAnnotation.InvalidIann)
                {
                    WriteWord(fh, IAF.AnnotationId);
                    WriteText(fh, IAF.AnnotationKeyword);
                    WriteWord(fh, (uint)IAF.Iatype);
                }
            WriteWord(fh, SymbolAnnotation.InvalidIann);

            uint count = 0;
            foreach (var _ in InterWarehouse.ResourceIds(I)) count++;
            WriteWord(fh, count);
            uint max = 0;
            foreach (var n in InterWarehouse.ResourceIds(I))
                if (n + 1 > max) max = n + 1;
            WriteWord(fh, max);
            foreach (var n in InterWarehouse.ResourceIds(I)) WriteWord(fh, n);

            foreach (var ID in InterWarehouse.ResourceIds(I))
            {
                var RT = InterWarehouse.ResourceTypeCode(warehouse, ID);
                WriteWord(fh, ID);
                WriteWord(fh, RT);
                switch (RT)
                {
                    case InterWarehouse.TextIrsrc:
                        WriteText(fh, InterWarehouse.GetText(warehouse, ID));
                        break;
                    case InterWarehouse.SymbolsTableIrsrc:
                        {
                            var T = InterWarehouse.GetSymbolsTable(warehouse, ID);
                            foreach (var S in InterSymbolsTable.Symbols(T))
                            {
                                WriteWord(fh, S.SymbolId);
                                WriteWord(fh, (uint)InterSymbol.GetType(S));
                                WriteWord(fh, (uint)InterSymbol.GetPersistentFlags(S));
                                WriteText(fh, InterSymbol.Identifier(S));
                                var set = S.Annotations;
                                WriteWord(fh, unchecked(0x20 * (uint)set.BooleanAnnotations + (uint)(set.OtherAnnotations?.Count ?? 0)));
                                if (set.OtherAnnotations is not null)
                                    foreach (var A in set.OtherAnnotations)
                                    {
                                        SymbolAnnotation.ToPair(A, out var c1, out var c2);
                                        WriteWord(fh, c1);
                                        WriteWord(fh, c2);
                                    }
                                if (InterSymbol.IsPlug(S)) WriteText(fh, Wiring.WiredToName(S));
                            }
                            WriteWord(fh, 0);
                            break;
                        }
                    case InterWarehouse.PackageRefIrsrc:
                        {
                            var P = InterWarehouse.GetPackage(warehouse, ID);
                            if (P is null) InternalErrorException.Raise("no package for warehouse ID", "inter/bytecode-module/Chapter 3/Inter in Binary Files.w", 665);
                            var par = InterPackage.Parent(P);
                            WriteWord(fh, par is null ? 0 : par.ResourceId);
                            WriteWord(fh, (uint)InterPackage.GetPersistentFlags(P));
                            WriteWord(fh, P!.PackageScope!.ResourceId);
                            WriteText(fh, InterPackage.Name(P));
                            break;
                        }
                    case InterWarehouse.NodeListIrsrc:
                        break;
                    default:
                        InternalErrorException.Raise("unimplemented resource type", "inter/bytecode-module/Chapter 3/Inter in Binary Files.w", 506);
                        break;
                }
            }

            foreach (var ID in InterWarehouse.ResourceIds(I))
            {
                var fromT = InterWarehouse.GetSymbolsTable(warehouse, ID);
                if (fromT is null) continue;
                var tableNeeded = false;
                foreach (var S in InterSymbolsTable.Symbols(fromT))
                {
                    if (!Wiring.IsWired(S)) continue;
                    if (!tableNeeded)
                    {
                        WriteWord(fh, ID);
                        tableNeeded = true;
                    }
                    var W = Wiring.WiredTo(S)!;
                    WriteWord(fh, S.SymbolId);
                    WriteWord(fh, W.OwningTable.ResourceId);
                    WriteWord(fh, W.SymbolId);
                }
                if (tableNeeded) WriteWord(fh, 0);
            }
            WriteWord(fh, 0);

            InterTree.TraverseRootOnly(I, FrameWriter, fh, -(int)InterInstruction.PackageIst);
            InterTree.Traverse(I, FrameWriter, fh, null, 0);
        }
        finally
        {
            BinaryFiles.Close(fh);
        }
        WriteCompressionStatistics(f.StdOut);
    }

    private static void FrameWriter(InterTree I, InterTreeNode P, object? state)
    {
        var fh = (BinaryFile)state!;
        WriteWord(fh, (uint)(P.W.Extent + 1));
        WriteWord(fh, Inode.GetPackage(P)!.ResourceId);
        for (var i = 0; i < P.W.Extent; i++) WriteWord(fh, P.W.Instruction[i]);
    }

    public static void ReadError(BytecodeModule m, InterErrorLocation eloc, long at, TextStream err)
    {
        eloc.ErrorOffset = at;
        InterErrors.Issue(m, InterErrors.Plain(err, eloc));
        throw new FatalErrorException(1);
    }
}
