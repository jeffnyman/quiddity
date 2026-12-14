// Ported from Inform 7, runtime module: Chapter 2/Emit.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public const int MaxKindArity = 128; // MAX_KIND_ARITY
    public InterTree? MainEmissionTree; // main_emission_tree
}

/// <summary>
/// "Emitting" is the process of generating Inter code: this section provides the
/// basic means of making declarations in the emission tree (upstream's <c>Emit::</c>).
/// </summary>
public static partial class Emit
{
    public static InterTree CreateEmissionTree(CompilerModule cm)
    {
        cm.Runtime.MainEmissionTree = InterTree.New(cm.Bytecode);
        LargeScale.BeginNewTree(cm.Runtime.MainEmissionTree);
        return cm.Runtime.MainEmissionTree;
    }

    public static InterTree Tree(CompilerModule cm) => cm.Runtime.MainEmissionTree!;

    public static uint SymbolId(CompilerModule cm, InterSymbol? S) =>
        InterSymbolsTable.IdAtBookmark(At(cm), S);

    public static InterWarehouse Warehouse(CompilerModule cm) => InterTree.Warehouse(Tree(cm));

    public static InterBookmark At(CompilerModule cm) => Packaging.At(Tree(cm))!;

    public static uint Baseline(CompilerModule cm) => Produce.Baseline(At(cm));

    public static InterPackage? Package(CompilerModule cm) => InterBookmark.Package(At(cm));

    public static PackageRequest? CurrentEnclosure(CompilerModule cm) => Packaging.Enclosure(Tree(cm));

    public static PackagingState NewPackagingState(CompilerModule cm) => Packaging.Stateless();

    // ------------------------------------------------------------------------
    // Value pairs

    public static void HolsterIname(CompilerModule cm, ValueHolster? VH, InterName? iname)
    {
        if (Holsters.ValuePairAllowed(VH))
        {
            if (iname is null) InternalErrorException.Raise("no iname to holster", "inform7/runtime-module/Chapter 2/Emit.w", 63);
            Holsters.HolsterPair(VH, ToValuePair(cm, iname));
        }
    }

    public static InterPair SymbolToValuePair(CompilerModule cm, InterSymbol? S) =>
        StvpInner(cm, S, InterBookmark.Package(At(cm)));

    public static InterPair ToValuePair(CompilerModule cm, InterName? iname) =>
        StvpInner(cm, InterNames.ToSymbol(iname!), InterBookmark.Package(At(cm)));

    public static InterPair ToValuePairInContext(CompilerModule cm, InterName? context, InterName? iname)
    {
        var pack = Packaging.Incarnate(InterNames.Location(context));
        var S = InterNames.ToSymbol(iname!);
        return StvpInner(cm, S, pack);
    }

    public static InterPair StvpInner(CompilerModule cm, InterSymbol? S, InterPackage? pack)
    {
        if (S is not null) return InterValuePairs.SymbolicIn(pack, S);
        return InterValuePairs.Number(0);
    }

    // ------------------------------------------------------------------------
    // Kinds

    public static void Kind(CompilerModule cm, InterName? iname, InterName? super, uint constructor, int arity,
        Kind?[]? operandKinds)
    {
        var save = Packaging.EnterHomeOf(iname);
        var S = InterNames.ToSymbol(iname!);
        var SS = super is not null ? InterNames.ToSymbol(super) : null;
        var operands = new uint[MaxKindArityChecked(arity)];
        for (var i = 0; i < arity; i++)
        {
            var ok = operandKinds![i];
            if (ok == cm.Kinds.KNil || ok == cm.Kinds.KVoid) operands[i] = 0;
            else operands[i] = Produce.KindToTid(At(cm), ok);
        }
        Produce.Guard(cm.Bytecode, TypenameInstruction.New(At(cm), S, constructor, SS, arity,
            operands, Baseline(cm), null));
        InterNames.ToSymbol(iname!);
        Packaging.Exit(Tree(cm), save);
    }

    private static int MaxKindArityChecked(int arity)
    {
        if (arity > RuntimeModule.MaxKindArity) InternalErrorException.Raise("kind arity too high", "inform7/runtime-module/Chapter 2/Emit.w", 107);
        return arity;
    }

    // ------------------------------------------------------------------------
    // Pragmas

    public static void Pragma(CompilerModule cm, TextStream? target, TextStream? text)
    {
        var I = Tree(cm);
        LargeScale.EmitPragma(I, target, text);
        cm.Foundation.LogIf(RuntimeModule.UseOptionsDa, "Pragma set for target '%S': '%S'\n", target, text);
    }

    // ------------------------------------------------------------------------
    // Constants

    public static InterName? NumericConstant(CompilerModule cm, InterName? conIname, uint val) =>
        NumericConstantInner(cm, conIname, InterValuePairs.NumberInBase(val, 10), InterTypes.Int32Itconc);

    public static InterName? NamedNumericConstantHex(CompilerModule cm, InterName? conIname, uint val) =>
        NumericConstantInner(cm, conIname, InterValuePairs.NumberInBase(val, 16), InterTypes.Int32Itconc);

    public static InterName? NamedUncheckedConstantHex(CompilerModule cm, InterName? conIname, uint val) =>
        NumericConstantInner(cm, conIname, InterValuePairs.NumberInBase(val, 16), InterTypes.UncheckedItconc);

    public static InterName? NamedNumericConstantSigned(CompilerModule cm, InterName? conIname, int val) =>
        NumericConstantInner(cm, conIname, InterValuePairs.SignedNumber(val), InterTypes.Int32Itconc);

    public static InterName? UncheckedNumericConstant(CompilerModule cm, InterName? conIname, uint val) =>
        NumericConstantInner(cm, conIname, InterValuePairs.NumberInBase(val, 10), InterTypes.UncheckedItconc);

    public static InterName? NumericConstantInner(CompilerModule cm, InterName? conIname, InterPair val, uint constructorCode)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname!);
        Produce.Guard(cm.Bytecode, ConstantInstruction.New(At(cm), conS,
            InterTypes.FromConstructorCode(constructorCode), val, Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
        return conIname;
    }

    public static void TextConstant(CompilerModule cm, InterName? conIname, TextStream? contents)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname!);
        Produce.Guard(cm.Bytecode, ConstantInstruction.New(At(cm), conS,
            InterTypes.FromConstructorCode(InterTypes.TextItconc),
            InterValuePairs.FromText(At(cm), contents), Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
    }

    public static void TextConstantLiteral(CompilerModule cm, InterName? conIname, TextStream? contents)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname!);
        Produce.Guard(cm.Bytecode, ConstantInstruction.New(At(cm), conS,
            LargeScale.TextLiteralType(Tree(cm)),
            InterValuePairs.FromText(At(cm), contents), Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
    }

    public static InterName? InameConstant(CompilerModule cm, InterName? conIname, Kind? K, InterName? valIname)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname!);
        var valS = valIname is not null ? InterNames.ToSymbol(valIname) : null;
        if (valS is null)
        {
            if (KindsBehaviour.IsObject(cm.Kinds, K))
                valS = InterNames.ToSymbol(Hierarchy.Find(cm, KitHierarchy.NothingHl)!);
            else
                InternalErrorException.Raise("can't handle a null alias", "inform7/runtime-module/Chapter 2/Emit.w", 204);
        }
        Produce.Guard(cm.Bytecode, ConstantInstruction.New(At(cm), conS,
            Produce.KindToType(Tree(cm), K), SymbolToValuePair(cm, valS),
            Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
        return conIname;
    }

    public static void TextConstantFromWideString(CompilerModule cm, InterName? conIname, WideText str)
    {
        var iname = TextLiterals.ToValue(cm, cm.Words.Feeds.FeedWideStringFull(str, false, null, false));
        NamedGenericConstant(cm, conIname, ToValuePairInContext(cm, conIname, iname));
    }

    public static void SerialNumber(CompilerModule cm, InterName? conIname, TextStream? serial)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var val = InterValuePairs.FromText(At(cm), serial);
        NamedGenericConstant(cm, conIname, val);
        Packaging.Exit(Tree(cm), save);
    }

    public static void InitialValueAsConstant(CompilerModule cm, InterName? conIname, NonlocalVariable? var) =>
        NamedGenericConstant(cm, conIname, RTVariables.InitialValueAsPair(cm, conIname, var));

    public static void InitialValueAsRawText(CompilerModule cm, InterName? conIname, NonlocalVariable? var)
    {
        var W = NonlocalVariables.InitialValueAsPlainText(cm, var);
        var CONTENT = Str.New();
        BibliographicData.CompileBibliographicText(cm, CONTENT,
            cm.Words.Lexer.WordText(Wordings.FirstWn(W)), IFModule.XmlBibtextMode);
        TextConstant(cm, conIname, CONTENT);
    }

    public static void NamedGenericConstant(CompilerModule cm, InterName? conIname, InterPair val)
    {
        var save = Packaging.EnterHomeOf(conIname);
        var conS = InterNames.ToSymbol(conIname!);
        Produce.Guard(cm.Bytecode, ConstantInstruction.New(At(cm), conS,
            InterTypes.Unchecked(), val, Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
    }

    // ------------------------------------------------------------------------
    // Instances, variables, properties and interventions

    public static void Instance(CompilerModule cm, InterName? instIname, Kind? K, uint v, int hasValue)
    {
        var save = Packaging.EnterHomeOf(instIname);
        var instS = InterNames.ToSymbol(instIname!);
        var val = hasValue != 0 ? InterValuePairs.Number(v) : InterValuePairs.Undef();
        Produce.Guard(cm.Bytecode, InstanceInstruction.New(At(cm), instS,
            Produce.KindToSymbol(cm.Building, K), val, Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
    }

    public static InterSymbol? Variable(CompilerModule cm, InterName? varIname, Kind? K, InterPair val)
    {
        var save = Packaging.EnterHomeOf(varIname);
        var varS = InterNames.ToSymbol(varIname!);
        var type = InterTypes.Unchecked();
        if (K is not null && K != cm.Kinds.KValue)
            type = InterTypes.FromTypeName(Produce.KindToSymbol(cm.Building, K));
        Produce.Guard(cm.Bytecode, VariableInstruction.New(At(cm), varS, type, val, Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
        return varS;
    }

    public static void Property(CompilerModule cm, InterName? propIname, Kind? K)
    {
        var save = Packaging.EnterHomeOf(propIname);
        var propS = InterNames.ToSymbol(propIname!);
        var type = InterTypes.Unchecked();
        if (K is not null && K != cm.Kinds.KValue)
            type = InterTypes.FromTypeName(Produce.KindToSymbol(cm.Building, K));
        Produce.Guard(cm.Bytecode, PropertyInstruction.New(At(cm), propS, type, Baseline(cm), null));
        Packaging.Exit(Tree(cm), save);
    }

    public static void Permission(CompilerModule cm, Property? prn, InterSymbol? ownerS, InterName? storageIname)
    {
        var propIname = RTProperties.Iname(cm, prn);
        var storeS = storageIname is not null ? InterNames.ToSymbol(storageIname) : null;
        var propS = InterNames.ToSymbol(propIname!);
        Produce.Guard(cm.Bytecode, PermissionInstruction.New(At(cm), propS, ownerS, storeS, Baseline(cm), null));
    }

    public static void Propertyvalue(CompilerModule cm, Property? P, InterName? owner, InterPair val)
    {
        var propS = InterNames.ToSymbol(RTProperties.Iname(cm, P)!);
        var ownerS = InterNames.ToSymbol(owner!);
        Produce.Guard(cm.Bytecode, PropertyValueInstruction.New(At(cm), propS, ownerS, val, Baseline(cm), null));
    }

    public static void Intervention(CompilerModule cm, TextStream? rawMatter, TextStream? replacing)
    {
        Filename? F = null;
        uint lc = 0;
        var cs = cm.Syntax.CurrentSentence;
        if (cs is not null)
        {
            var W = cs.TextParsed;
            var sf = cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(W));
            if (sf is not null) F = TextFromFiles.GetFilename(sf);
            lc = (uint)cm.Words.Lexer.LineOfOrigin(Wordings.FirstWn(W));
        }
        Produce.Guard(cm.Bytecode,
            InsertInstruction.New(At(cm), rawMatter, replacing, F, lc, Baseline(cm), null));
    }

    public static void Append(CompilerModule cm, InterName? iname, TextStream? text)
    {
        var symbol = InterNames.ToSymbol(iname!);
        SymbolAnnotation.SetT(InterPackage.Tree(InterSymbol.Package(symbol))!,
            InterSymbol.Package(symbol), symbol, SymbolAnnotation.AppendIann, text);
    }
}
