// Ported from Inform 7, inter/bytecode-module: Chapter 2/Symbols.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// A symbol in an Inter symbols table (upstream's <c>inter_symbol</c>), together with
/// upstream's <c>InterSymbol::</c> functions.
/// </summary>
/// <remarks>
/// Upstream's fields <c>identifier</c>, <c>definition</c>, <c>wiring</c> and
/// <c>transmigration</c> are <see cref="IdentifierText"/>, <see cref="DefinitionNode"/>,
/// <see cref="WiringInfo"/> and <see cref="TransmigrationInfo"/> here, since their
/// upstream names are taken by functions.
/// </remarks>
public sealed class InterSymbol
{
    public const int MiscIsymt = 0x00000000;
    public const int PlugIsymt = 0x00000001;
    public const int SocketIsymt = 0x00000002;
    public const int LabelIsymt = 0x00000003;
    public const int LocalIsymt = 0x00000004;
    public const int SymbolTypeStatusMask = 0x00000007;

    public const int MakeNameUniqueIsymf = 0x00000008;
    public const int PermitNameClashIsymf = 0x00000010;
    public const int MetadataKeyIsymf = 0x00000020;
    public const int SymbolFlagsStatusMask = 0x00000038;

    public const int TraverseMarkIsymf = 0x00000040;
    public const int AttributeMarkIsymf = 0x00000080;
    public const int UsedMarkIsymf = 0x00000100;
    public const int SpeculativeIsymf = 0x00000200;
    public const int AttributePropertyMarkIsymf = 0x00000400;

    public const int NontransientSymbolBits = SymbolFlagsStatusMask + SymbolTypeStatusMask;

    public InterSymbolsTable OwningTable { get; internal set; } = null!;
    public uint SymbolId { get; internal set; }
    public int SymbolStatus { get; internal set; }
    public TextStream IdentifierText { get; internal set; } = null!;
    public InterTreeNode? DefinitionNode { get; internal set; }
    public InterAnnotationSet Annotations { get; internal set; } = null!;
    public WiringData WiringInfo;
    public TransmigrationData TransmigrationInfo;

    /// <summary>Upstream's <c>translation_data</c>, for use by the final module.</summary>
    public object? TranslationData { get; set; }

    internal InterSymbol() { }

    public static InterSymbol NewForSymbolsTable(TextStream? name, InterSymbolsTable T, uint ID)
    {
        if (Str.Len(name) == 0) InternalErrorException.Raise("proposed symbol has empty name", "inter/bytecode-module/Chapter 2/Symbols.w", 60);
        if (ID < InterSymbolsTable.SymbolBaseVal) InternalErrorException.Raise("proposed symbol ID invalid", "inter/bytecode-module/Chapter 2/Symbols.w", 61);

        var S = new InterSymbol
        {
            OwningTable = T,
            SymbolId = ID,
            SymbolStatus = 0,
            IdentifierText = Str.Duplicate(name),
        };

        if (Metadata.ValidKey(name)) MakeMetadataKey(S);
        else MakeMiscellaneous(S);

        S.DefinitionNode = null;
        S.Annotations = SymbolAnnotation.NewAnnotationSet();
        S.WiringInfo = Wiring.NewWiringData(S);
        S.TransmigrationInfo = Transmigration.NewTransmigrationData(S);
        S.TranslationData = null;

        T.Module.LogIf(T.Module.InterSymbolsDA, "Created symbol $3 in $4\n", S, T);
        return S;
    }

    public static InterPackage? Package(InterSymbol? S) => S is null ? null : InterSymbolsTable.Package(S.OwningTable);

    public static bool DefinedInside(InterSymbol? S, InterPackage? M)
    {
        var P = Package(S);
        while (P is not null)
        {
            if (P == M) return true;
            P = InterPackage.Parent(P);
        }
        return false;
    }

    public static int SortNumber(InterSymbol? S)
    {
        if (S is null) return 0;
        return unchecked(100000 * S.OwningTable.AllocationId + (int)(S.SymbolId - InterSymbolsTable.SymbolBaseVal));
    }

    // ------------------------------------------------------------------------
    // Types and flags

    public static int GetType(InterSymbol S) => S.SymbolStatus & SymbolTypeStatusMask;

    public static void SetType(InterSymbol S, int V) =>
        S.SymbolStatus = S.SymbolStatus - (S.SymbolStatus & SymbolTypeStatusMask) + V;

    public static bool GetFlag(InterSymbol? S, int f)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 149);
        return (S!.SymbolStatus & f) != 0;
    }

    public static void SetFlag(InterSymbol? S, int f)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 154);
        S!.SymbolStatus |= f;
    }

    public static void ClearFlag(InterSymbol? S, int f)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 159);
        if ((S!.SymbolStatus & f) != 0) S.SymbolStatus -= f;
    }

    public static int GetPersistentFlags(InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 168);
        return S!.SymbolStatus & SymbolFlagsStatusMask;
    }

    public static void SetPersistentFlags(InterSymbol? S, int x)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 173);
        S!.SymbolStatus = (S.SymbolStatus & ~SymbolFlagsStatusMask) | (x & SymbolFlagsStatusMask);
    }

    public static void ClearTransientFlags(InterSymbol S) => S.SymbolStatus &= NontransientSymbolBits;

    public static void MakeMiscellaneous(InterSymbol S) => SetType(S, MiscIsymt);

    public static bool MiscButUndefined(InterSymbol? S) =>
        S is not null && GetType(S) == MiscIsymt && !IsDefined(S);

    public static bool IsMetadataKey(InterSymbol? S) => GetFlag(S, MetadataKeyIsymf);

    public static void MakeMetadataKey(InterSymbol S)
    {
        SetType(S, MiscIsymt);
        SetFlag(S, MetadataKeyIsymf);
    }

    public static bool IsLabel(InterSymbol? S) => S is not null && GetType(S) == LabelIsymt;

    public static void MakeLabel(InterSymbol S)
    {
        if (Str.GetFirstChar(Identifier(S)) != '.') InternalErrorException.Raise("not a label name", "inter/bytecode-module/Chapter 2/Symbols.w", 229);
        SetType(S, LabelIsymt);
        S.DefinitionNode = null;
    }

    public static bool IsLocal(InterSymbol? S) => S is not null && GetType(S) == LocalIsymt;

    public static void MakeLocal(InterSymbol S)
    {
        SetType(S, LocalIsymt);
        S.DefinitionNode = null;
    }

    public static bool IsPlug(InterSymbol? S) => S is not null && GetType(S) == PlugIsymt;

    public static void MakePlug(InterSymbol S)
    {
        SetType(S, PlugIsymt);
        S.DefinitionNode = null;
    }

    public static bool IsSocket(InterSymbol? S) => S is not null && GetType(S) == SocketIsymt;

    public static void MakeSocket(InterSymbol S)
    {
        SetType(S, SocketIsymt);
        S.DefinitionNode = null;
    }

    public static bool IsConnector(InterSymbol? S) => IsPlug(S) || IsSocket(S);

    public static bool Private(InterSymbol S) =>
        GetType(S) == LabelIsymt || GetType(S) == LocalIsymt || IsMetadataKey(S);

    // ------------------------------------------------------------------------
    // Definitions

    public static void Define(InterSymbol? S, InterTreeNode? P)
    {
        if (S is null) InternalErrorException.Raise("tried to define null symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 308);
        S!.DefinitionNode = P;
    }

    public static void Undefine(InterSymbol? S)
    {
        if (S is not null) Define(S, null);
    }

    public static InterTreeNode? Definition(InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("tried to find definition of null symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 317);
        return S!.DefinitionNode;
    }

    public static bool IsDefined(InterSymbol? S) => S is not null && Definition(S) is not null;

    public static void StrikeDefinition(InterSymbol? S)
    {
        if (S is not null)
        {
            var D = Definition(S);
            if (D is not null) NodePlacement.Remove(D);
            Undefine(S);
        }
    }

    public static int EvaluateToInt(InterSymbol S)
    {
        var P = Definition(S);
        if (Inode.Is(P, InterInstruction.ConstantIst)) return ConstantInstruction.EvaluateToInt(S);
        return -1;
    }

    public static void SetInt(InterSymbol S, int N)
    {
        var P = Definition(S);
        if (Inode.Is(P, InterInstruction.ConstantIst) && ConstantInstruction.SetInt(S, N)) return;
        var m = S.OwningTable.Module;
        if (P is null) m.Log("Symbol $3 is undefined\n", S);
        m.Log("Symbol $3 cannot be set to %d\n", S, N);
        InternalErrorException.Raise("unable to set symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 359);
    }

    public static bool DefinedElsewhere(InterSymbol? S)
    {
        if (S is null) return false;
        if (Wiring.IsWired(S)) return true;
        if (GetType(S) == PlugIsymt) return true;
        return false;
    }

    // ------------------------------------------------------------------------
    // Names and annotations

    public static TextStream? Identifier(InterSymbol? S) => S?.IdentifierText;

    public static void SetTranslate(InterSymbol? S, TextStream? identifier)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 430);
        if (!IsMetadataKey(S))
            SymbolAnnotation.SetT(InterPackage.Tree(Package(S))!, Package(S), S!, SymbolAnnotation.TranslationIann, identifier);
    }

    public static TextStream? GetTranslate(InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 437);
        return SymbolAnnotation.GetT(S!, InterPackage.Tree(Package(S)), SymbolAnnotation.TranslationIann);
    }

    public static TextStream? Trans(InterSymbol? S)
    {
        if (S is null) return null;
        if (GetTranslate(S) is { } t) return t;
        return Identifier(S);
    }

    public static void SetReplacement(InterSymbol? S, TextStream? from)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 452);
        if (!IsMetadataKey(S))
            SymbolAnnotation.SetT(InterPackage.Tree(Package(S))!, Package(S), S!, SymbolAnnotation.ReplacingIann, from);
    }

    public static TextStream? GetReplacement(InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 459);
        return SymbolAnnotation.GetT(S!, InterPackage.Tree(Package(S)), SymbolAnnotation.ReplacingIann);
    }

    public static void SetNamespace(InterSymbol? S, TextStream? from)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 468);
        if (!IsMetadataKey(S))
            SymbolAnnotation.SetT(InterPackage.Tree(Package(S))!, Package(S), S!, SymbolAnnotation.NamespaceIann, from);
    }

    public static TextStream? GetNamespace(InterSymbol? S)
    {
        if (S is null) InternalErrorException.Raise("no symbol", "inter/bytecode-module/Chapter 2/Symbols.w", 475);
        return SymbolAnnotation.GetT(S!, InterPackage.Tree(Package(S)), SymbolAnnotation.NamespaceIann);
    }

    /// <summary>
    /// The <c>$3</c> logger. As upstream, the URL goes to the debugging log, whatever
    /// stream the rest of the description goes to.
    /// </summary>
    public static void Log(TextStream OUT, InterSymbol? S)
    {
        if (S is null)
        {
            Writers.WriteLiteral(OUT, "<no-symbol>");
            return;
        }
        var f = S.OwningTable.Module.Foundation;
        InterSymbolsTable.WriteSymbolUrl(f.DebugLog, S);
        f.WriteTo(OUT, "{%d}", S.SymbolId - InterSymbolsTable.SymbolBaseVal);
        var trans = GetTranslate(S);
        if (Str.Len(trans) > 0) f.WriteTo(OUT, "'%S'", trans);
    }
}
