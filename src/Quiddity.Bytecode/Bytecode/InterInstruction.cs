// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter Constructs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Upstream's <c>CONSTRUCT_VERIFY_MTID</c> method.</summary>
public delegate void ConstructVerifyMethod(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E);

/// <summary>Upstream's <c>CONSTRUCT_VERIFY_CHILDREN_MTID</c> method.</summary>
public delegate void ConstructVerifyChildrenMethod(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E);

/// <summary>Upstream's <c>CONSTRUCT_XREF_MTID</c> method.</summary>
public delegate void ConstructXrefMethod(InterConstruct IC, InterTreeNode P, ref InterErrorMessage? E);

/// <summary>Upstream's <c>CONSTRUCT_WRITE_MTID</c> method.</summary>
public delegate void ConstructWriteMethod(InterConstruct IC, TextStream? OUT, InterTreeNode P);

/// <summary>Upstream's <c>CONSTRUCT_READ_MTID</c> method.</summary>
public delegate void ConstructReadMethod(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E);

/// <summary>Upstream's <c>CONSTRUCT_TRANSPOSE_MTID</c> method.</summary>
public delegate void ConstructTransposeMethod(InterConstruct IC, InterTreeNode P, uint[] grid, uint max, ref InterErrorMessage? E);

/// <summary>
/// One construct of the Inter language (upstream's <c>inter_construct</c>).
/// Constructs are created through the foundation registry because upstream tries
/// them, when parsing textual Inter, in creation order.
/// </summary>
/// <remarks>
/// Upstream attaches the construct's behavior as a method set, with
/// <c>METHOD_ADD(IC, CONSTRUCT_..._MTID, f)</c>; here each method is a delegate
/// property, set with <c>IC.Verify = f</c> and so on. No construct upstream adds two
/// methods of the same kind, so nothing is lost.
/// </remarks>
public sealed class InterConstruct : Allocated
{
    public BytecodeModule Module { get; internal set; } = null!;
    public uint ConstructId { get; internal set; }
    public TextStream ConstructName { get; internal set; } = null!;

    /// <summary>The regular expression recognizing the construct in textual Inter, or null if it has none.</summary>
    public uint[]? RecognitionRegexp { get; internal set; }

    public TextStream? Syntax { get; internal set; }
    public int MinLevel { get; internal set; }
    public int MaxLevel { get; internal set; }

    /// <summary>A bitmap of the <c>*Icup</c> values.</summary>
    public int UsagePermissions { get; internal set; }

    public int MinExtent { get; internal set; }
    public int MaxExtent { get; internal set; }
    public int SymbolDefnField { get; internal set; }
    public int TidField { get; internal set; }

    public ConstructVerifyMethod? Verify { get; set; }
    public ConstructVerifyChildrenMethod? VerifyChildren { get; set; }
    public ConstructXrefMethod? Xref { get; set; }
    public ConstructWriteMethod? Write { get; set; }
    public ConstructReadMethod? Read { get; set; }
    public ConstructTransposeMethod? Transpose { get; set; }
}

/// <summary>A line of textual Inter being parsed (upstream's <c>inter_line_parse</c>).</summary>
public sealed class InterLineParse
{
    public TextStream Line { get; set; } = null!;
    public MatchResults Mr { get; } = new();
    public InterAnnotationSet Set { get; set; } = null!;
    public int IndentLevel { get; set; }
}

/// <summary>The Inter constructs, and instructions in general (upstream's <c>InterInstruction::</c>).</summary>
public static class InterInstruction
{
    public const uint InvalidIst = 0;
    public const uint CommentIst = 1;
    public const uint ConstantIst = 2;
    public const uint InsertIst = 3;
    public const uint InstanceIst = 4;
    public const uint NopIst = 5;
    public const uint OriginIst = 6;
    public const uint PackageIst = 7;
    public const uint PackagetypeIst = 8;
    public const uint PermissionIst = 9;
    public const uint PragmaIst = 10;
    public const uint PrimitiveIst = 11;
    public const uint PropertyIst = 12;
    public const uint PropertyvalueIst = 13;
    public const uint ProvenanceIst = 14;
    public const uint TypenameIst = 15;
    public const uint VariableIst = 16;
    public const uint AssemblyIst = 17;
    public const uint CastIst = 18;
    public const uint CodeIst = 19;
    public const uint EvaluationIst = 20;
    public const uint InvIst = 21;
    public const uint LabIst = 22;
    public const uint LabelIst = 23;
    public const uint LocalIst = 24;
    public const uint RefIst = 25;
    public const uint ReferenceIst = 26;
    public const uint SplatIst = 27;
    public const uint ValIst = 28;
    public const uint PlugIst = 29;
    public const uint SocketIst = 30;
    public const uint VersionIst = 31;

    /// <summary>Upstream's <c>MAX_INTER_CONSTRUCTS</c>.</summary>
    public const int MaxInterConstructs = 100;

    public const int OutsideOfPackagesIcup = 1;
    public const int InsidePlainPackageIcup = 2;
    public const int InsideCodePackageIcup = 4;
    public const int CanHaveChildrenIcup = 8;

    /// <summary>Upstream's <c>MAX_RECOGNITION_REGEXP_LENGTH</c>.</summary>
    public const int MaxRecognitionRegexpLength = 64;

    /// <summary>Upstream's <c>INFINITELY_DEEP</c>.</summary>
    public const int InfinitelyDeep = 100000000;

    public static InterConstruct CreateConstruct(BytecodeModule m, uint ID, TextStream name)
    {
        var IC = m.Foundation.Memory.Create<InterConstruct>();
        IC.Module = m;
        IC.ConstructId = ID;
        IC.ConstructName = Str.Duplicate(name);
        IC.RecognitionRegexp = null;
        IC.MinLevel = 0;
        IC.MaxLevel = 0;
        IC.UsagePermissions = InsidePlainPackageIcup;
        DataExtentAtLeast(IC, 0);
        IC.SymbolDefnField = -1;
        IC.TidField = -1;
        SetConstructForId(m, ID, IC);
        return IC;
    }

    public static InterConstruct CreateConstruct(BytecodeModule m, uint ID, string name) => CreateConstruct(m, ID, Str.Literal(name));

    public static void DefinesSymbolInFields(InterConstruct IC, int s, int t)
    {
        IC.SymbolDefnField = s;
        IC.TidField = t;
    }

    public static void Permit(InterConstruct IC, int usage) => IC.UsagePermissions |= usage;

    public static void AllowInDepthRange(InterConstruct IC, int l1, int l2)
    {
        IC.MinLevel = l1;
        IC.MaxLevel = l2;
    }

    public static void DataExtentAlways(InterConstruct IC, int l)
    {
        IC.MinExtent = l + Inode.DataIfld;
        IC.MaxExtent = l + Inode.DataIfld;
    }

    public static void DataExtentAtLeast(InterConstruct IC, int l)
    {
        IC.MinExtent = l + Inode.DataIfld;
        IC.MaxExtent = 0x7fffffff;
    }

    public static InterErrorMessage? CheckPermissions(InterConstruct IC, InterPackage? pack, InterErrorLocation? eloc)
    {
        var need = InsidePlainPackageIcup;
        if (pack is null) need = OutsideOfPackagesIcup;
        else if (InterPackage.IsAFunctionBody(pack)) need = InsideCodePackageIcup;
        if ((IC.UsagePermissions & need) != need)
        {
            var f = IC.Module.Foundation;
            var M = Str.New();
            f.WriteTo(M, "construct '%S' cannot be used ", IC.ConstructName);
            switch (need)
            {
                case OutsideOfPackagesIcup:
                    f.WriteTo(M, "outside packages");
                    break;
                case InsidePlainPackageIcup:
                    f.WriteTo(M, "inside non-code package '%S'", InterPackage.Name(pack));
                    break;
                case InsideCodePackageIcup:
                    f.WriteTo(M, "inside code package '%S'", InterPackage.Name(pack));
                    break;
            }
            return InterErrors.Plain(M, eloc);
        }
        return null;
    }

    public static bool Allows(InterConstruct IC, int icup) => (IC.UsagePermissions & icup) != 0;

    public static InterErrorMessage? CheckLevelInPackage(InterBookmark IBM, InterConstruct proposed, int level, InterErrorLocation? eloc)
    {
        var pack = InterBookmark.Package(IBM);
        var actual = level;
        if (pack is not null && !InterPackage.IsARootPackage(pack))
            actual = level - InterBookmark.Baseline(IBM) - 1;
        if (actual < 0) return InterErrors.Plain(Str.Literal("impossible level"), eloc);
        if (actual < proposed.MinLevel || actual > proposed.MaxLevel)
            return InterErrors.Plain(Str.Literal("indentation error"), eloc);
        return CheckPermissions(proposed, pack, eloc);
    }

    // ------------------------------------------------------------------------
    // Linting a whole tree

    private sealed class TreeLintState
    {
        public InterPackage? Package;
        public uint PackageLevel;
    }

    public static void TreeLint(InterTree I)
    {
        var tls = new TreeLintState { Package = I.RootPackage, PackageLevel = 0 };
        TreeLintR(I, I.RootNode, tls);
    }

    private static void TreeLintR(InterTree I, InterTreeNode P, TreeLintState tls)
    {
        var m = I.Module;
        var f = m.Foundation;
        foreach (var C in InterTree.Children(P))
        {
            if (Inode.GetPackage(C) != tls.Package)
            {
                f.WriteTo(f.StdErr, "Node gives package as ");
                InterPackage.WriteUrl(f.StdErr, Inode.GetPackage(C));
                f.WriteTo(f.StdErr, " but it is actually in ");
                InterPackage.WriteUrl(f.StdErr, tls.Package);
                f.WriteTo(f.StdErr, "\n");
                InternalErrorException.Raise("node in wrong package", "inter/bytecode-module/Chapter 3/Inter Constructs.w", 170);
            }
            var E = GetConstruct(C, out var IC);
            if (E is not null) InterErrors.Issue(m, E);
            if (IC is null) continue;
            var eloc = Inode.GetErrorLocation(C);
            E = CheckPermissions(IC, tls.Package, eloc);
            if (E is not null) InterErrors.Issue(m, E);
            E = VerifyChildrenOf(C);
            if (E is not null)
            {
                InterErrors.Issue(m, E);
                InterErrors.Backtrace(f.StdErr, C);
            }
            var level = unchecked((uint)Inode.GetLevel(C));
            var levelInPackage = level;
            if (tls.Package is not null) levelInPackage -= tls.PackageLevel;

            if (IC.ConstructId != PackageIst &&
                (unchecked((int)levelInPackage) < IC.MinLevel || unchecked((int)levelInPackage) > IC.MaxLevel))
            {
                var M = Str.New();
                f.WriteTo(M, "construct '%S' used at level %d in its package, not %d to %d",
                    IC.ConstructName, levelInPackage, IC.MinLevel, IC.MaxLevel);
                InterErrors.Issue(m, InterErrors.Plain(M, eloc));
            }
            if (Inode.Is(C, PackageIst))
            {
                var innerTls = new TreeLintState { Package = PackageInstruction.AtThisHead(C), PackageLevel = level + 1 };
                TreeLintR(I, C, innerTls);
                foreach (var S in InterSymbolsTable.Symbols(InterPackage.Scope(innerTls.Package)))
                    if (InterSymbol.GetFlag(S, InterSymbol.SpeculativeIsymf) && !InterSymbol.IsDefined(S))
                        InterErrors.Issue(m, InterErrors.Quoted(Str.Literal("symbol undefined in package"), InterSymbol.Identifier(S), eloc));
            }
            else TreeLintR(I, C, tls);
        }
    }

    // ------------------------------------------------------------------------
    // Syntax

    public static void SpecifySyntax(InterConstruct IC, TextStream syntax)
    {
        IC.Syntax = syntax;
        var regexp = Str.New();
        for (var i = 0; i < Str.Len(syntax); i++)
        {
            if (Str.IncludesWideStringAt(syntax, "OPTIONALIDENTIFIER", i)) { i += 17; Writers.WriteLiteral(regexp, "*(%i*)"); }
            else if (Str.IncludesWideStringAt(syntax, "WHITESPACE", i)) { i += 9; Writers.WriteLiteral(regexp, " *"); }
            else if (Str.IncludesWideStringAt(syntax, "IDENTIFIER", i)) { i += 9; Writers.WriteLiteral(regexp, "(%C+)"); }
            else if (Str.IncludesWideStringAt(syntax, "_IDENTIFIER", i)) { i += 10; Writers.WriteLiteral(regexp, "(_%i+)"); }
            else if (Str.IncludesWideStringAt(syntax, ".IDENTIFIER", i)) { i += 10; Writers.WriteLiteral(regexp, "(.%i+)"); }
            else if (Str.IncludesWideStringAt(syntax, "!IDENTIFIER", i)) { i += 10; Writers.WriteLiteral(regexp, "(!%i+)"); }
            else if (Str.IncludesWideStringAt(syntax, "NUMBER", i)) { i += 5; Writers.WriteLiteral(regexp, "(%d+)"); }
            else if (Str.IncludesWideStringAt(syntax, "TOKENS", i)) { i += 5; Writers.WriteLiteral(regexp, "(%c+)"); }
            else if (Str.IncludesWideStringAt(syntax, "MINTOKENS", i)) { i += 8; Writers.WriteLiteral(regexp, "(%c+?)"); }
            else if (Str.IncludesWideStringAt(syntax, "TOKEN", i)) { i += 4; Writers.WriteLiteral(regexp, "(%C+)"); }
            else if (Str.IncludesWideStringAt(syntax, "TEXT", i)) { i += 3; Streams.PutC('"', regexp); Writers.WriteLiteral(regexp, "(%c*)"); Streams.PutC('"', regexp); }
            else if (Str.IncludesWideStringAt(syntax, "ANY", i)) { i += 2; Writers.WriteLiteral(regexp, "(%c*)"); }
            else
            {
                var c = Str.GetAt(syntax, i);
                if (c == '\'') c = '"';
                Streams.PutC(c, regexp);
            }
        }
        if (Str.Len(regexp) >= MaxRecognitionRegexpLength - 1) InternalErrorException.Raise("too much syntax", "inter/bytecode-module/Chapter 3/Inter Constructs.w", 272);
        var pattern = new uint[Str.Len(regexp) + 1];
        for (var j = 0; j < Str.Len(regexp); j++) pattern[j] = Str.GetAt(regexp, j);
        pattern[^1] = 0;
        IC.RecognitionRegexp = pattern;
    }

    public static void SpecifySyntax(InterConstruct IC, string syntax) => SpecifySyntax(IC, Str.Literal(syntax));

    public static void DefineInvalidConstruct(BytecodeModule m)
    {
        var IC = CreateConstruct(m, InvalidIst, "invalid");
        AllowInDepthRange(IC, 0, -1);
    }

    public static void SetConstructForId(BytecodeModule m, uint ID, InterConstruct IC)
    {
        if (!m.InterConstructByIdReady)
        {
            m.InterConstructByIdReady = true;
            Array.Clear(m.InterConstructById);
        }
        if (ID >= MaxInterConstructs) InternalErrorException.Raise("too many constructs", "inter/bytecode-module/Chapter 3/Inter Constructs.w", 352);
        m.InterConstructById[ID] = IC;
    }

    public static InterConstruct? GetConstructForId(BytecodeModule m, uint ID)
    {
        if (ID == InvalidIst || ID >= MaxInterConstructs || !m.InterConstructByIdReady) return null;
        return m.InterConstructById[ID];
    }

    public static InterErrorMessage? GetConstruct(InterTreeNode? P, out InterConstruct? to)
    {
        to = null;
        if (P is null) return Inode.Error(P, "invalid node", null);
        var IC = GetConstructForId(P.Tree.Module, Inode.GetConstructId(P));
        if (IC is null) return Inode.Error(P, "no such construct", null);
        to = IC;
        return null;
    }

    public static void CreateLanguage(BytecodeModule m)
    {
        SymbolAnnotation.DeclareCanonicalAnnotations(m);
        DefineInvalidConstruct(m);
        NopInstruction.DefineConstruct(m);
        CommentInstruction.DefineConstruct(m);
        OriginInstruction.DefineConstruct(m);
        ProvenanceInstruction.DefineConstruct(m);
        PlugInstruction.DefineConstruct(m);
        SocketInstruction.DefineConstruct(m);
        VersionInstruction.DefineConstruct(m);
        PragmaInstruction.DefineConstruct(m);
        InsertInstruction.DefineConstruct(m);
        TypenameInstruction.DefineConstruct(m);
        ConstantInstruction.DefineConstruct(m);
        InstanceInstruction.DefineConstruct(m);
        VariableInstruction.DefineConstruct(m);
        PropertyInstruction.DefineConstruct(m);
        PermissionInstruction.DefineConstruct(m);
        PropertyValueInstruction.DefineConstruct(m);
        PrimitiveInstruction.DefineConstruct(m);
        PackageInstruction.DefineConstruct(m);
        PackageTypeInstruction.DefineConstruct(m);
        LabelInstruction.DefineConstruct(m);
        LocalInstruction.DefineConstruct(m);
        InvInstruction.DefineConstruct(m);
        RefInstruction.DefineConstruct(m);
        ValInstruction.DefineConstruct(m);
        LabInstruction.DefineConstruct(m);
        AssemblyInstruction.DefineConstruct(m);
        CodeInstruction.DefineConstruct(m);
        EvaluationInstruction.DefineConstruct(m);
        ReferenceInstruction.DefineConstruct(m);
        CastInstruction.DefineConstruct(m);
        SplatInstruction.DefineConstruct(m);
    }

    public static void ShowConstructs(BytecodeModule m, TextStream? OUT)
    {
        var f = m.Foundation;
        f.WriteTo(OUT, "  Code     Construct           Syntax\n");
        for (var ID = 0; ID < MaxInterConstructs; ID++)
        {
            var IC = m.InterConstructById[ID];
            if (IC is not null && ID != InvalidIst)
            {
                f.WriteTo(OUT, "  %4x     %S", ID, IC.ConstructName);
                for (var j = Str.Len(IC.ConstructName); j < 20; j++) Streams.PutC(' ', OUT);
                f.WriteTo(OUT, "%S\n", IC.Syntax);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Verification and cross-referencing

    public static InterErrorMessage? Verify(InterPackage? owner, InterConstruct IC, InterTreeNode P)
    {
        InterErrorMessage? E = null;
        IC.Verify?.Invoke(IC, P, owner, ref E);
        if (E is not null) return E;
        if (!Inode.Tree(P)!.CrossReferencingSuspended) E = Xref(P);
        return E;
    }

    /// <summary>Upstream's <c>InterInstruction::verify_children</c>.</summary>
    public static InterErrorMessage? VerifyChildrenOf(InterTreeNode P)
    {
        var E = GetConstruct(P, out var IC);
        if (E is not null) return E;
        var PL = Inode.GetLevel(P);
        foreach (var C in InterTree.Children(P))
            if (Inode.GetLevel(C) != PL + 1)
                return Inode.Error(P, "child node has incorrect level", null);
        IC!.VerifyChildren?.Invoke(IC, P, ref E);
        return E;
    }

    public static InterErrorMessage? Xref(InterTreeNode P)
    {
        InterErrorMessage? E = null;
        GetConstruct(P, out var IC);
        IC?.Xref?.Invoke(IC, P, ref E);
        return E;
    }

    public static void SuspendCrossReferencing(InterTree I) => I.CrossReferencingSuspended = true;

    public static void ResumeCrossReferencing(InterTree I)
    {
        I.CrossReferencingSuspended = false;
        InterTree.Traverse(I, XrefNode, null, null, (int)PermissionIst);
        InterTree.Traverse(I, XrefNode, null, null, -(int)PermissionIst);
    }

    public static void XrefNode(InterTree I, InterTreeNode P, object? state)
    {
        var E = Xref(P);
        if (E is not null) InterErrors.Issue(I.Module, E);
    }

    // ------------------------------------------------------------------------
    // Writing and reading textual Inter

    public static InterErrorMessage? WriteConstructText(TextStream? OUT, InterTreeNode P)
    {
        if (Inode.Is(P, NopIst)) return null;
        return WriteConstructTextAllowingNop(OUT, P);
    }

    public static InterErrorMessage? WriteConstructTextAllowingNop(TextStream? OUT, InterTreeNode P)
    {
        var E = GetConstruct(P, out var IC);
        if (E is not null) return E;
        for (uint L = 0; L < (uint)Inode.GetLevel(P); L++) Streams.PutC('\t', OUT);
        IC!.Write?.Invoke(IC, OUT, P);
        if (IC.SymbolDefnField >= 0)
        {
            var conName = InterSymbolsTable.SymbolFromIdAtNode(P, IC.SymbolDefnField);
            SymbolAnnotation.WriteAnnotations(OUT, P, conName);
        }
        Streams.PutC('\n', OUT);
        if (Inode.Is(P, PackageIst)) PackageInstruction.WritePlugsAndSockets(OUT, P);
        return null;
    }

    /// <summary>The <c>%F</c> writer.</summary>
    public static void InstructionWriter(TextStream OUT, InterTreeNode? F)
    {
        if (F is null)
        {
            Writers.WriteLiteral(OUT, "<no frame>");
            return;
        }
        var f = F.Tree.Module.Foundation;
        f.WriteTo(OUT, "%05d -> ", F.W.Index);
        f.WriteTo(OUT, "%d {", F.W.Extent);
        for (var i = 0; i < F.W.Extent; i++) f.WriteTo(OUT, " %08x", F.W.Instruction[i]);
        Writers.WriteLiteral(OUT, " }");
    }

    public static InterErrorMessage? Match(InterLineParse ilp, InterErrorLocation eloc, InterBookmark IBM)
    {
        var m = InterBookmark.Tree(IBM)!.Module;
        foreach (var IC in m.Foundation.Memory.LoopOver<InterConstruct>())
        {
            if (IC.RecognitionRegexp is null || IC.RecognitionRegexp[0] == 0) continue;
            if (Regexp.Match(ilp.Mr, ilp.Line, IC.RecognitionRegexp))
            {
                var E = CheckLevelInPackage(IBM, IC, ilp.IndentLevel, eloc);
                if (E is not null) return E;
                if (SymbolAnnotation.Nonempty(ilp.Set) && IC.SymbolDefnField < 0)
                    return InterErrors.Plain(Str.Literal("__annotations are not allowed"), eloc);
                IC.Read?.Invoke(IC, IBM, ilp, eloc, ref E);
                return E;
            }
        }
        return InterErrors.Plain(Str.Literal("bad inter line"), eloc);
    }

    public static InterErrorMessage? TransposeConstruct(InterPackage? owner, InterTreeNode P, uint[] grid, uint max)
    {
        var E = GetConstruct(P, out var IC);
        if (E is not null) return E;
        IC!.Transpose?.Invoke(IC, P, grid, max, ref E);
        return E;
    }
}
