// Ported from Inform 7, inter/building-module: Chapter 1/Large-Scale Structure.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>Upstream's <c>module_request</c>: a module package and its submodules.</summary>
public sealed class ModuleRequest
{
    public PackageRequest WhereFound { get; internal set; } = null!;
    internal readonly List<SubmoduleRequest> Submodules = [];
}

/// <summary>Upstream's <c>submodule_identity</c>: the name of a kind of submodule.</summary>
public sealed class SubmoduleIdentity
{
    public TextStream SubmoduleName { get; internal set; } = null!;
}

/// <summary>Upstream's <c>submodule_request</c>.</summary>
public sealed class SubmoduleRequest
{
    public SubmoduleIdentity WhichSubmodule { get; internal set; } = null!;
    public PackageRequest WhereFound { get; internal set; } = null!;
}

/// <summary>
/// The large-scale structure of an Inter tree: the main, connectors and architectural
/// packages, modules and submodules, and the bubbles at the top of the tree for
/// package types, origins, pragmas and primitives (upstream's <c>LargeScale::</c>).
/// </summary>
public static class LargeScale
{
    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        B.MainPackage = null;
        B.MainRequest = null;
        B.ConnectorsPackage = null;
        B.ConnectorsRequest = null;
        B.ArchitecturePackage = null;
        B.ArchitectureRequest = null;
        Bookmarks.Assign(B.ArchitectureBookmark, InterBookmark.AtStartOfThisRepository(I));
        Bookmarks.Assign(B.PragmasBookmark, InterBookmark.AtStartOfThisRepository(I));
        Bookmarks.Assign(B.OriginsBookmark, InterBookmark.AtStartOfThisRepository(I));
        Bookmarks.Assign(B.PackageTypesBookmark, InterBookmark.AtStartOfThisRepository(I));
        B.ModulesIndexedByName = Dictionaries.New(32, false);
        B.TextLiteralS = null;
    }

    public static void NotePackageName(InterTree I, InterPackage pack, TextStream? N)
    {
        if (Str.Eq(N, Str.Literal("main"))) I.Site.MainPackage = pack;
        if (Str.Eq(N, Str.Literal("connectors"))) I.Site.ConnectorsPackage = pack;
        if (Str.Eq(N, Str.Literal("architectural"))) I.Site.ArchitecturePackage = pack;
    }

    // ------------------------------------------------------------------------
    // The main package

    public static InterPackage? MainPackageIfItExists(InterTree? I) => I?.Site.MainPackage;

    public static InterPackage? MainPackage(InterTree? I)
    {
        if (I is null) return null;
        if (I.Site.MainPackage is null) Packaging.Incarnate(MainRequest(I));
        return I.Site.MainPackage;
    }

    public static PackageRequest MainRequest(InterTree I) =>
        I.Site.MainRequest ??= Packaging.Request(I,
            InterNames.ExplicitlyNamed(Str.Literal("main"), null),
            PackageType(I, Str.Literal("_plain")));

    public static InterSymbolsTable? MainScope(InterTree I) => InterPackage.Scope(MainPackageIfItExists(I));

    public static InterSymbol? FindSymbolInTree(InterTree I, TextStream? S)
    {
        var mainPackage = MainPackageIfItExists(I);
        if (mainPackage is not null) return InterPackage.FindSymbolSlowly(mainPackage, S);
        return null;
    }

    // ------------------------------------------------------------------------
    // The connectors package

    public static InterPackage? ConnectorsPackageIfItExists(InterTree? I) => I?.Site.ConnectorsPackage;

    public static InterPackage? EnsureConnectorsPackage(InterTree? I)
    {
        if (I is null) return null;
        if (I.Site.ConnectorsPackage is null) Packaging.Incarnate(ConnectorsRequest(I));
        return I.Site.ConnectorsPackage;
    }

    public static PackageRequest ConnectorsRequest(InterTree I) =>
        I.Site.ConnectorsRequest ??= Packaging.Request(I,
            InterNames.ExplicitlyNamed(Str.Literal("connectors"), MainRequest(I)),
            PackageType(I, Str.Literal("_linkage")));

    public static InterSymbolsTable? ConnectorsScope(InterTree I) => InterPackage.Scope(ConnectorsPackageIfItExists(I));

    // ------------------------------------------------------------------------
    // The architectural package

    public static InterPackage? ArchitecturePackageIfItExists(InterTree? I) => I?.Site.ArchitecturePackage;

    public static InterPackage? ArchitecturePackage(InterTree? I)
    {
        if (I is null) return null;
        if (I.Site.ArchitecturePackage is null) Packaging.Incarnate(ArchitectureRequest(I));
        return I.Site.ArchitecturePackage;
    }

    public static PackageRequest ArchitectureRequest(InterTree I)
    {
        if (I.Site.ArchitectureRequest is null)
        {
            I.Site.ArchitectureRequest = Packaging.Request(I,
                InterNames.ExplicitlyNamed(Str.Literal("architectural"), MainRequest(I)),
                PackageType(I, Str.Literal("_linkage")));
            var save = Packaging.Enter(I.Site.ArchitectureRequest);
            Bookmarks.Assign(I.Site.ArchitectureBookmark, Packaging.Bubble(I));
            Packaging.Exit(I, save);
        }
        return I.Site.ArchitectureRequest;
    }

    /// <summary>
    /// Upstream's <c>create_these_architectural_symbols_on_demand</c>: a table built once
    /// and never changed.
    /// </summary>
    private static readonly string[] ArchitecturalSymbolsOnDemand =
    [
        "#dictionary_table", "#actions_table", "#grammar_table", "self", "Routine", "String",
        "Class", "Object", "#classes_table", "INDIV_PROP_START", "NUM_ATTR_BYTES", "#cpv__start",
        "#dynam_string_table", "#identifiers_table",
    ];

    private static bool CreatedOnDemand(TextStream? N)
    {
        foreach (var s in ArchitecturalSymbolsOnDemand)
            if (Str.Eq(N, Str.Literal(s))) return true;
        return false;
    }

    public static InterSymbol? FindArchitecturalSymbol(InterTree I, TextStream? N)
    {
        var arch = ArchitecturePackage(I);
        var tab = InterPackage.Scope(arch);
        var S = InterSymbolsTable.SymbolFromName(tab, N);
        if (S is null)
        {
            BuildingModule.Of(I).ArchitecturalDictionaryCreated = true;
            if (CreatedOnDemand(N))
                S = ArchConstantDec(I, N, InterTypes.Unchecked(), 0);
        }
        return S;
    }

    public static bool IsVeneerSymbol(InterSymbol? conName)
    {
        if (conName is not null)
        {
            var home = InterSymbol.Package(conName);
            var I = InterPackage.Tree(home)!;
            if (home == ArchitecturePackage(I))
            {
                var N = InterSymbol.Identifier(conName);
                // Upstream reads its on-demand dictionary, which exists only once
                // find_architectural_symbol has been called; before that, its lookup in a
                // null dictionary finds nothing.
                if (I.Module.Building?.ArchitecturalDictionaryCreated == true && CreatedOnDemand(N))
                    return true;
            }
        }
        return false;
    }

    public static void MakeArchitecturalDefinitions(InterTree I, InterArchitecture? currentArchitecture)
    {
        if (currentArchitecture is null) InternalErrorException.Raise("no architecture set", "inter/building-module/Chapter 1/Large-Scale Structure.w", 267);
        var type = InterTypes.Unchecked();
        if (Architectures.Is16Bit(currentArchitecture!))
        {
            ArchConstantDec(I, Str.Literal("CHARSIZE"), type, 1);
            ArchConstantDec(I, Str.Literal("WORDSIZE"), type, 2);
            ArchConstantHex(I, Str.Literal("NULL"), type, 0xffff);
            ArchConstantHex(I, Str.Literal("WORD_HIGHBIT"), type, 0x8000);
            ArchConstantHex(I, Str.Literal("WORD_NEXTTOHIGHBIT"), type, 0x4000);
            ArchConstantHex(I, Str.Literal("IMPROBABLE_VALUE"), type, 0x7fe3);
            ArchConstantDec(I, Str.Literal("MAX_POSITIVE_NUMBER"), type, 32767);
            ArchConstantSigned(I, Str.Literal("MIN_NEGATIVE_NUMBER"), type, -32768);
            ArchConstantDec(I, Str.Literal("TARGET_ZCODE"), type, 1);
        }
        else
        {
            ArchConstantDec(I, Str.Literal("CHARSIZE"), type, 4);
            ArchConstantDec(I, Str.Literal("WORDSIZE"), type, 4);
            ArchConstantHex(I, Str.Literal("NULL"), type, 0xffffffff);
            ArchConstantHex(I, Str.Literal("WORD_HIGHBIT"), type, 0x80000000);
            ArchConstantHex(I, Str.Literal("WORD_NEXTTOHIGHBIT"), type, 0x40000000);
            ArchConstantHex(I, Str.Literal("IMPROBABLE_VALUE"), type, 0xdeadce11);
            ArchConstantDec(I, Str.Literal("MAX_POSITIVE_NUMBER"), type, 2147483647);
            ArchConstantSigned(I, Str.Literal("MIN_NEGATIVE_NUMBER"), type, -2147483648);
            ArchConstantDec(I, Str.Literal("TARGET_GLULX"), type, 1);
        }

        if (Architectures.DebugEnabled(currentArchitecture!))
            ArchConstantDec(I, Str.Literal("DEBUG"), type, 1);
    }

    public static InterSymbol ArchConstant(InterTree I, TextStream? N, InterType type, InterPair val)
    {
        var arch = ArchitecturePackage(I);
        var tab = InterPackage.Scope(arch);
        var S = InterSymbolsTable.SymbolFromNameCreating(tab, N);
        var IBM = I.Site.ArchitectureBookmark;
        Produce.Guard(I.Module, ConstantInstruction.New(IBM, S, type, val, (uint)InterBookmark.Baseline(IBM) + 1, null));
        return S;
    }

    public static InterSymbol ArchConstantDec(InterTree I, TextStream? N, InterType type, uint val) =>
        ArchConstant(I, N, type, InterValuePairs.NumberInBase(val, 10));

    public static InterSymbol ArchConstantHex(InterTree I, TextStream? N, InterType type, uint val) =>
        ArchConstant(I, N, type, InterValuePairs.NumberInBase(val, 16));

    public static InterSymbol ArchConstantSigned(InterTree I, TextStream? N, InterType type, int val) =>
        ArchConstant(I, N, type, InterValuePairs.SignedNumber(val));

    public static InterSymbol? ArchitecturalSymbol(InterTree I, TextStream? name)
    {
        InterSymbol? symbol = null;
        var P = ArchitecturePackageIfItExists(I);
        if (P is not null) symbol = InterSymbolsTable.SymbolFromName(InterPackage.Scope(P), name);
        if (symbol is not null) return symbol;
        P = MainPackageIfItExists(I);
        if (P is not null) symbol = InterSymbolsTable.SymbolFromName(InterPackage.Scope(P), name);
        return symbol;
    }

    // ------------------------------------------------------------------------
    // Modules and submodules

    public static ModuleRequest ModuleRequest(InterTree I, TextStream? name)
    {
        var D = I.Site.ModulesIndexedByName;
        if (Dictionaries.Find(D, name) is not null)
            return (ModuleRequest)Dictionaries.ReadValue(D, name)!;
        var newModule = new ModuleRequest
        {
            WhereFound = Packaging.Request(I,
                InterNames.ExplicitlyNamed(name, MainRequest(I)),
                PackageType(I, Str.Literal("_module"))),
        };
        Dictionaries.Create(D, name);
        Dictionaries.WriteValue(D, name, newModule);
        return newModule;
    }

    public static SubmoduleIdentity RegisterSubmoduleIdentity(BuildingModule b, TextStream? name)
    {
        foreach (var existing in b.SubmoduleIdentities)
            if (Str.Eq(existing.SubmoduleName, name))
                return existing;
        var sid = new SubmoduleIdentity { SubmoduleName = Str.Duplicate(name) };
        b.SubmoduleIdentities.Add(sid);
        return sid;
    }

    public static PackageRequest GenericSubmodule(InterTree I, SubmoduleIdentity sid) =>
        RequestSubmoduleOf(I, ModuleRequest(I, Str.Literal("generic")), sid);

    public static PackageRequest SynopticSubmodule(InterTree I, SubmoduleIdentity sid) =>
        RequestSubmoduleOf(I, ModuleRequest(I, Str.Literal("synoptic")), sid);

    public static PackageRequest CompletionSubmodule(InterTree I, SubmoduleIdentity sid) =>
        RequestSubmoduleOf(I, ModuleRequest(I, Str.Literal("completion")), sid);

    public static PackageRequest RequestSubmoduleOf(InterTree I, ModuleRequest M, SubmoduleIdentity sid)
    {
        foreach (var existing in M.Submodules)
            if (sid == existing.WhichSubmodule)
                return existing.WhereFound;
        var iname = InterNames.ExplicitlyNamed(sid.SubmoduleName, M.WhereFound);
        var sr = new SubmoduleRequest
        {
            WhichSubmodule = sid,
            WhereFound = Packaging.Request(I, iname, PackageType(I, Str.Literal("_submodule"))),
        };
        M.Submodules.Add(sr);
        return sr.WhereFound;
    }

    // ------------------------------------------------------------------------
    // Pragmas, origins and package types

    public static void EmitPragma(InterTree I, TextStream? target, TextStream? content) =>
        Produce.Guard(I.Module, PragmaInstruction.New(I.Site.PragmasBookmark, target, content, 0, null));

    public static void EmitOrigin(InterTree I, InterSymbol origin, TextStream? fn) =>
        Produce.Guard(I.Module, OriginInstruction.New(I.Site.OriginsBookmark, origin, fn, 0, null));

    public static InterSymbol PackageType(InterTree I, TextStream? name)
    {
        var scope = InterTree.GlobalScope(I);
        var ptype = InterSymbolsTable.SymbolFromName(scope, name);
        if (ptype is null)
        {
            ptype = InterSymbolsTable.CreateWithUniqueName(scope, name);
            Produce.Guard(I.Module, PackageTypeInstruction.New(I.Site.PackageTypesBookmark, ptype, 0, null));
        }
        return ptype;
    }

    public static bool PackageTypeEnclosing(InterSymbol? ptype)
    {
        if (ptype is null) return false;
        if (Str.Eq(InterSymbol.Identifier(ptype), Str.Literal("_code"))) return false;
        return true;
    }

    // ------------------------------------------------------------------------
    // A new tree

    public static void BeginNewTree(InterTree I)
    {
        Packaging.InitialiseState(I);

        Produce.Comment(I, Str.Literal("Package types:"));
        Bookmarks.Assign(I.Site.PackageTypesBookmark, Packaging.Bubble(I));

        Produce.Comment(I, Str.Literal("Origins:"));
        Bookmarks.Assign(I.Site.OriginsBookmark, Packaging.Bubble(I));

        Produce.Comment(I, Str.Literal("Pragmas:"));
        Bookmarks.Assign(I.Site.PragmasBookmark, Packaging.Bubble(I));

        Produce.Comment(I, Str.Literal("Primitives:"));
        Primitives.DeclareStandardSet(I, Packaging.At(I)!);

        PackageType(I, Str.Literal("_plain"));
        PackageType(I, Str.Literal("_code"));
        PackageType(I, Str.Literal("_linkage"));

        Packaging.Enter(MainRequest(I));
    }

    // ------------------------------------------------------------------------
    // The type of text literals

    public static InterType TextLiteralType(InterTree I)
    {
        var textLiteralS = I.Site.TextLiteralS;
        if (textLiteralS is null)
        {
            var pack = InterPackage.FromUrl(I, Str.Literal("/main/generic"));
            if (pack is null) InternalErrorException.Raise("no main/generic", "inter/building-module/Chapter 1/Large-Scale Structure.w", 527);
            var inGeneric = InterBookmark.AtEndOfThisPackage(pack);
            var operands = new uint[2];
            operands[0] = InterTypes.ToTidAt(inGeneric, InterTypes.FromConstructorCode(InterTypes.Int32Itconc));
            operands[1] = InterTypes.ToTidAt(inGeneric, InterTypes.Unchecked());
            textLiteralS = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(inGeneric), Str.Literal("text_literal"));
            TypenameInstruction.New(inGeneric, textLiteralS, InterTypes.StructItconc, null, 2, operands,
                (uint)InterBookmark.Baseline(inGeneric) + 1, null);
            I.Site.TextLiteralS = textLiteralS;
        }
        return InterTypes.FromTypeName(textLiteralS);
    }
}
