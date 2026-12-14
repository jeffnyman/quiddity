// Ported from Inform 7, inter/bytecode-module: Chapter 3/Inter Data Types.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>A type constructor (upstream's <c>inter_type_constructor</c>).</summary>
public sealed class InterTypeConstructor
{
    public uint ConstructorId { get; init; }
    public TextStream ConstructorKeyword { get; init; } = null!;
    public long MinValue { get; init; }
    public long MaxValue { get; init; }
    public bool IsEnumerated { get; init; }
    public bool IsBase { get; init; }
    public int Arity { get; init; }
}

/// <summary>A type: a constructor, and possibly a typename giving more detail (upstream's <c>inter_type</c>, held by value).</summary>
public struct InterType
{
    public uint UnderlyingConstructor;
    public InterSymbol? TypeName;
}

/// <summary>
/// A constructor and its operand types, as parsed from a type description (upstream's
/// <c>inter_semisimple_type_description</c>); <see cref="Arity"/> is the number of operands.
/// </summary>
public sealed class InterSemisimpleTypeDescription
{
    public uint ConstructorCode { get; set; }
    public List<uint> OperandTids { get; } = [];
    public int Arity => OperandTids.Count;
}

/// <summary>Data types in Inter (upstream's <c>InterTypes::</c>).</summary>
public static class InterTypes
{
    public const uint UncheckedItconc = 1;
    public const uint Int32Itconc = 2;
    public const uint Int16Itconc = 3;
    public const uint Int8Itconc = 4;
    public const uint Int2Itconc = 5;
    public const uint RealItconc = 6;
    public const uint TextItconc = 7;
    public const uint EnumItconc = 8;
    public const uint ListItconc = 9;
    public const uint ActivityItconc = 10;
    public const uint ColumnItconc = 11;
    public const uint TableItconc = 12;
    public const uint FunctionItconc = 13;
    public const uint StructItconc = 14;
    public const uint RelationItconc = 15;
    public const uint DescriptionItconc = 16;
    public const uint RuleItconc = 17;
    public const uint RulebookItconc = 18;
    public const uint EquatedItconc = 19;
    public const uint UnaryCovItconc = 20;
    public const uint UnaryConItconc = 21;
    public const uint BinaryCovCovItconc = 22;
    public const uint BinaryCovConItconc = 23;
    public const uint BinaryConCovItconc = 24;
    public const uint BinaryConConItconc = 25;
    public const uint VoidItconc = 26;

    public const uint MinInterTypeConstructor = UncheckedItconc;
    public const uint MaxInterTypeConstructor = VoidItconc;

    public static bool IsValidConstructorCode(uint constructor) =>
        constructor >= MinInterTypeConstructor && constructor <= MaxInterTypeConstructor;

    /// <summary>
    /// Upstream's <c>inter_type_constructors</c>, filled by
    /// <c>InterTypes::initialise_constructors</c>: a table which never changes.
    /// </summary>
    private static readonly InterTypeConstructor?[] InterTypeConstructors = InitialiseConstructors();

    private static InterTypeConstructor?[] InitialiseConstructors()
    {
        var table = new InterTypeConstructor?[MaxInterTypeConstructor + 1];
        void InitCon(uint ID, string name, int rangeFrom, int rangeTo, bool en, bool isBase, int arity)
        {
            if (!IsValidConstructorCode(ID)) InternalErrorException.Raise("constructor ID out of range", "inter/bytecode-module/Chapter 3/Inter Data Types.w", 113);
            table[ID] = new InterTypeConstructor
            {
                ConstructorId = ID,
                ConstructorKeyword = Str.Literal(name),
                MinValue = rangeFrom,
                MaxValue = rangeTo,
                IsEnumerated = en,
                IsBase = isBase,
                Arity = arity,
            };
        }
        InitCon(UncheckedItconc, "unchecked", int.MinValue, int.MaxValue, false, true, 0);
        InitCon(Int32Itconc, "int32", int.MinValue, int.MaxValue, false, true, 0);
        InitCon(Int16Itconc, "int16", -32768, 32767, false, true, 0);
        InitCon(Int8Itconc, "int8", -128, 127, false, true, 0);
        InitCon(Int2Itconc, "int2", 0, 1, false, true, 0);
        InitCon(RealItconc, "real", int.MinValue, int.MaxValue, false, true, 0);
        InitCon(TextItconc, "text", int.MinValue, int.MaxValue, false, true, 0);
        InitCon(EnumItconc, "enum", int.MinValue, int.MaxValue, true, true, 0);
        InitCon(ListItconc, "list", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(ActivityItconc, "activity", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(ColumnItconc, "column", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(TableItconc, "table", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(FunctionItconc, "function", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(StructItconc, "struct", int.MinValue, int.MaxValue, false, false, 0);
        InitCon(RelationItconc, "relation", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(DescriptionItconc, "description", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(RuleItconc, "rule", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(RulebookItconc, "rulebook", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(EquatedItconc, "", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(UnaryCovItconc, "unary-cov", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(UnaryConItconc, "unary-con", int.MinValue, int.MaxValue, false, false, 1);
        InitCon(BinaryCovCovItconc, "binary-cov-cov", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(BinaryCovConItconc, "binary-cov-con", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(BinaryConCovItconc, "binary-con-cov", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(BinaryConConItconc, "binary-con-con", int.MinValue, int.MaxValue, false, false, 2);
        InitCon(VoidItconc, "void", 1, 0, false, true, 0);
        return table;
    }

    public static InterTypeConstructor? ConstructorFromId(uint ID) =>
        IsValidConstructorCode(ID) ? InterTypeConstructors[ID] : null;

    public static InterTypeConstructor? ConstructorFromName(TextStream? name)
    {
        for (var ID = MinInterTypeConstructor; ID <= MaxInterTypeConstructor; ID++)
        {
            var itc = InterTypeConstructors[ID]!;
            if (Str.Eq(itc.ConstructorKeyword, name)) return itc;
        }
        return null;
    }

    // ------------------------------------------------------------------------
    // Types

    public static InterType FromConstructorCode(uint constructorCode)
    {
        if (!IsValidConstructorCode(constructorCode)) InternalErrorException.Raise("invalid constructor code", "inter/bytecode-module/Chapter 3/Inter Data Types.w", 214);
        return new InterType { UnderlyingConstructor = constructorCode, TypeName = null };
    }

    public static InterType FromTypeName(InterSymbol? S)
    {
        if (S is not null)
            return new InterType { UnderlyingConstructor = TypenameInstruction.Constructor(S), TypeName = S };
        return Unchecked();
    }

    public static InterSymbol? TypeName(InterType type) => type.TypeName;

    public static InterTypeConstructor Constructor(InterType type) =>
        ConstructorFromId(type.UnderlyingConstructor) ?? ConstructorFromId(UncheckedItconc)!;

    public static uint ConstructorCode(InterType type) => Constructor(type).ConstructorId;

    public static InterType Unchecked() => FromConstructorCode(UncheckedItconc);

    public static bool IsUnchecked(InterType type) => ConstructorCode(type) == UncheckedItconc;

    public static bool ArityIsPossible(InterType type, int arity)
    {
        var itc = Constructor(type);
        if (itc.Arity == arity) return true;
        if (itc.ConstructorId == TableItconc && arity == 0) return true;
        if (itc.ConstructorId is FunctionItconc or RuleItconc or StructItconc && itc.Arity <= arity) return true;
        return false;
    }

    public static int TypeArity(InterType type)
    {
        var typeName = TypeName(type);
        if (typeName is not null) return TypenameInstruction.Arity(typeName);
        return Constructor(type).Arity;
    }

    public static InterType TypeOperand(InterType type, int n)
    {
        var typeName = TypeName(type);
        if (typeName is not null) return TypenameInstruction.OperandType(typeName, n);
        return Unchecked();
    }

    // ------------------------------------------------------------------------
    // Type IDs

    public static InterType FromTid(InterSymbolsTable? T, uint TID)
    {
        if (TID >= InterSymbolsTable.SymbolBaseVal) return FromTypeName(InterSymbolsTable.SymbolFromId(T, TID));
        if (IsValidConstructorCode(TID)) return FromConstructorCode(TID);
        return Unchecked();
    }

    public static InterType FromTidInField(InterTreeNode P, int field) =>
        FromTid(InterPackage.Scope(Inode.GetPackage(P)), P.W.Instruction[field]);

    public static uint ToTid(InterSymbolsTable? T, InterType type) =>
        type.TypeName is not null ? InterSymbolsTable.IdFromSymbolInTable(T, type.TypeName) : type.UnderlyingConstructor;

    public static uint ToTidAt(InterBookmark IBM, InterType type) =>
        type.TypeName is not null ? InterSymbolsTable.IdAtBookmark(IBM, type.TypeName) : type.UnderlyingConstructor;

    // ------------------------------------------------------------------------
    // Parsing types

    public static void InitialiseIsstd(InterSemisimpleTypeDescription results)
    {
        results.ConstructorCode = UncheckedItconc;
        results.OperandTids.Clear();
    }

    public static void AddOperandToIsstd(InterSemisimpleTypeDescription results, InterSymbolsTable? T, InterType type) =>
        results.OperandTids.Add(ToTid(T, type));

    public static void DisposeOfIsstd(InterSemisimpleTypeDescription results)
    {
        results.ConstructorCode = UncheckedItconc;
        results.OperandTids.Clear();
    }

    private static readonly (string Pattern, uint Code)[] UnaryForms =
    [
        ("rulebook of (%C+)", RulebookItconc),
        ("list of (%C+)", ListItconc),
        ("activity on (%C+)", ActivityItconc),
        ("column of (%C+)", ColumnItconc),
        ("table of (%C+)", TableItconc),
        ("description of (%C+)", DescriptionItconc),
    ];

    public static InterErrorMessage? ParseSemisimple(TextStream? text, InterSymbolsTable? T, InterErrorLocation? eloc, InterSemisimpleTypeDescription results)
    {
        results.ConstructorCode = UncheckedItconc;
        results.OperandTids.Clear();
        InterErrorMessage? E = null;
        var mr = new MatchResults();

        foreach (var (pattern, code) in UnaryForms)
        {
            if (Regexp.Match(mr, text, pattern))
            {
                results.ConstructorCode = code;
                var contsType = ParseSimple(T, eloc, mr.Exp[0], out E);
                AddOperandToIsstd(results, T, contsType);
                mr.DisposeOf();
                return E;
            }
        }

        if (Regexp.Match(mr, text, "relation of (%C+) to (%C+)"))
        {
            results.ConstructorCode = RelationItconc;
            return ParseTwoOperands(T, eloc, results, mr);
        }

        if (Regexp.Match(mr, text, "(function) (%c+?) -> (%c+)") || Regexp.Match(mr, text, "(rule) (%c+?) -> (%c+)"))
        {
            results.ConstructorCode = Str.Eq(mr.Exp[0], Str.Literal("function")) ? FunctionItconc : RuleItconc;
            var from = mr.Exp[1];
            var to = mr.Exp[2];
            InterErrorMessage? returnedE = null;
            if (Str.Eq(from, Str.Literal("void")))
                AddOperandToIsstd(results, T, FromConstructorCode(VoidItconc));
            else
            {
                var mr3 = new MatchResults();
                while (Regexp.Match(mr3, from, " *(%C+) *(%c*)"))
                {
                    var argType = ParseSimple(T, eloc, mr3.Exp[0], out E);
                    AddOperandToIsstd(results, T, argType);
                    if (E is not null && returnedE is null) returnedE = E;
                    Str.Copy(from, mr3.Exp[1]);
                }
            }
            if (Str.Eq(to, Str.Literal("void")))
                AddOperandToIsstd(results, T, FromConstructorCode(VoidItconc));
            else
            {
                var resType = ParseSimple(T, eloc, to, out E);
                if (E is not null && returnedE is null) returnedE = E;
                AddOperandToIsstd(results, T, resType);
            }
            mr.DisposeOf();
            return returnedE;
        }

        if (Regexp.Match(mr, text, "struct (%c+)"))
        {
            results.ConstructorCode = StructItconc;
            var elements = mr.Exp[0];
            InterErrorMessage? returnedE = null;
            var mr3 = new MatchResults();
            while (Regexp.Match(mr3, elements, " *(%C+) *(%c*)"))
            {
                var argType = ParseSimple(T, eloc, mr3.Exp[0], out E);
                if (E is not null && returnedE is null) returnedE = E;
                Str.Copy(elements, mr3.Exp[1]);
                AddOperandToIsstd(results, T, argType);
            }
            mr.DisposeOf();
            return returnedE;
        }

        if (Regexp.Match(mr, text, "unary-cov (%C+)"))
        {
            results.ConstructorCode = UnaryCovItconc;
            var contsType = ParseSimple(T, eloc, mr.Exp[0], out E);
            AddOperandToIsstd(results, T, contsType);
            mr.DisposeOf();
            return E;
        }
        if (Regexp.Match(mr, text, "unary-con (%C+)"))
        {
            results.ConstructorCode = UnaryConItconc;
            var contsType = ParseSimple(T, eloc, mr.Exp[0], out E);
            AddOperandToIsstd(results, T, contsType);
            mr.DisposeOf();
            return E;
        }
        foreach (var (pattern, code) in (ReadOnlySpan<(string, uint)>)[
            ("binary-cov-cov (%C+) and (%C+)", BinaryCovCovItconc),
            ("binary-cov-con (%C+) and (%C+)", BinaryCovConItconc),
            ("binary-con-cov (%C+) and (%C+)", BinaryConCovItconc),
            ("binary-con-con (%C+) and (%C+)", BinaryConConItconc)])
        {
            if (Regexp.Match(mr, text, pattern))
            {
                results.ConstructorCode = code;
                return ParseTwoOperands(T, eloc, results, mr);
            }
        }

        var itc = ConstructorFromName(text);
        if (itc is not null)
        {
            results.ConstructorCode = itc.ConstructorId;
            if (itc.ConstructorId == VoidItconc)
                return InterErrors.Quoted(Str.Literal("'void' cannot be used as a type"), text, eloc);
            mr.DisposeOf();
            return null;
        }

        InterSymbol? typenameS;
        if (Str.GetFirstChar(text) == '/')
        {
            typenameS = InterSymbolsTable.WireToUrl(InterPackage.Tree(InterSymbolsTable.Package(T))!, text, T);
            if (typenameS is null) return InterErrors.Quoted(Str.Literal("no typename at this URL"), text, eloc);
        }
        else typenameS = TextualInter.FindSymbolInTable(T, eloc, text, InterInstruction.TypenameIst, out E);
        if (typenameS is not null)
        {
            results.ConstructorCode = EquatedItconc;
            AddOperandToIsstd(results, T, FromTypeName(typenameS));
            mr.DisposeOf();
            return null;
        }
        if (E is not null)
        {
            mr.DisposeOf();
            return E;
        }

        mr.DisposeOf();
        return InterErrors.Quoted(Str.Literal("no such data type"), text, eloc);
    }

    private static InterErrorMessage? ParseTwoOperands(InterSymbolsTable? T, InterErrorLocation? eloc, InterSemisimpleTypeDescription results, MatchResults mr)
    {
        var xType = ParseSimple(T, eloc, mr.Exp[0], out var E);
        AddOperandToIsstd(results, T, xType);
        if (E is null)
        {
            var yType = ParseSimple(T, eloc, mr.Exp[1], out E);
            AddOperandToIsstd(results, T, yType);
        }
        else AddOperandToIsstd(results, T, Unchecked());
        mr.DisposeOf();
        return E;
    }

    public static InterType ParseSimple(InterSymbolsTable? T, InterErrorLocation? eloc, TextStream? text, out InterErrorMessage? E)
    {
        E = null;
        if (Str.Len(text) > 0)
        {
            var parsedDescription = new InterSemisimpleTypeDescription();
            InitialiseIsstd(parsedDescription);
            E = ParseSemisimple(text, T, eloc, parsedDescription);
            if (E is not null) return Unchecked();
            if (parsedDescription.ConstructorCode == EquatedItconc)
            {
                var type = FromTid(T, parsedDescription.OperandTids[0]);
                DisposeOfIsstd(parsedDescription);
                return type;
            }
            var overComplex = false;
            for (var i = 0; i < parsedDescription.Arity; i++)
                if (parsedDescription.OperandTids[i] != UncheckedItconc) overComplex = true;
            if (overComplex)
            {
                DisposeOfIsstd(parsedDescription);
                E = InterErrors.Quoted(Str.Literal("type too complex"), text, eloc);
                return Unchecked();
            }
            var result = FromConstructorCode(parsedDescription.ConstructorCode);
            DisposeOfIsstd(parsedDescription);
            return result;
        }
        return Unchecked();
    }

    // ------------------------------------------------------------------------
    // Writing types

    public static void WriteType(TextStream? OUT, InterType type)
    {
        if (type.TypeName is not null) InterSymbolsTable.WriteSymbolUrl(OUT, type.TypeName);
        else WriteTypeLonghand(OUT, type);
    }

    public static void WriteTypenameDefinition(TextStream? OUT, InterSymbol typeName) =>
        WriteTypeLonghand(OUT, FromTypeName(typeName));

    public static void WriteTypeLonghand(TextStream? OUT, InterType type)
    {
        var itc = Constructor(type);
        Str.Concatenate(OUT, itc.ConstructorKeyword);
        switch (itc.ConstructorId)
        {
            case EquatedItconc:
                WriteType(OUT, TypeOperand(type, 0));
                break;
            case DescriptionItconc:
            case ColumnItconc:
            case RulebookItconc:
            case ListItconc:
                Writers.WriteLiteral(OUT, " of ");
                WriteType(OUT, TypeOperand(type, 0));
                break;
            case ActivityItconc:
                Writers.WriteLiteral(OUT, " on ");
                WriteType(OUT, TypeOperand(type, 0));
                break;
            case RelationItconc:
                Writers.WriteLiteral(OUT, " of ");
                WriteType(OUT, TypeOperand(type, 0));
                Writers.WriteLiteral(OUT, " to ");
                WriteType(OUT, TypeOperand(type, 1));
                break;
            case FunctionItconc:
            case RuleItconc:
                {
                    var arity = TypeArity(type);
                    for (var i = 0; i < arity; i++)
                    {
                        Writers.WriteLiteral(OUT, " ");
                        if (i == arity - 1) Writers.WriteLiteral(OUT, "-> ");
                        WriteType(OUT, TypeOperand(type, i));
                    }
                    break;
                }
            case StructItconc:
                {
                    var arity = TypeArity(type);
                    for (var i = 0; i < arity; i++)
                    {
                        Writers.WriteLiteral(OUT, " ");
                        WriteType(OUT, TypeOperand(type, i));
                    }
                    break;
                }
            case UnaryCovItconc:
            case UnaryConItconc:
                WriteType(OUT, TypeOperand(type, 0));
                break;
            case BinaryCovCovItconc:
            case BinaryConCovItconc:
            case BinaryCovConItconc:
            case BinaryConConItconc:
                // As upstream, the first operand is written twice.
                WriteType(OUT, TypeOperand(type, 0));
                Writers.WriteLiteral(OUT, " and ");
                WriteType(OUT, TypeOperand(type, 0));
                break;
        }
    }

    // ------------------------------------------------------------------------
    // Ranges and conformance

    public static bool IsEnumerated(InterType type) => Constructor(type).IsEnumerated;

    public static bool LiteralIsInRange(long N, InterType type)
    {
        var itc = Constructor(type);
        return !(N < itc.MinValue || N > itc.MaxValue);
    }

    public static bool UnsignedLiteralIsInRange(long N, InterType type)
    {
        var itc = Constructor(type);
        return !(N < 0 || N > itc.MaxValue - itc.MinValue);
    }

    private static InterErrorMessage TypeMismatch(InterType A, InterType B, TextStream? S, InterErrorLocation? eloc)
    {
        var err = Str.New();
        Writers.WriteLiteral(err, "value '");
        Str.Concatenate(err, S);
        Writers.WriteLiteral(err, "' has type ");
        WriteType(err, A);
        Writers.WriteLiteral(err, " which is not a ");
        WriteType(err, B);
        return InterErrors.Plain(err, eloc);
    }

    public static InterErrorMessage? CanBeUsedAs(InterType A, InterType B, TextStream? S, InterErrorLocation? eloc)
    {
        var aItc = Constructor(A);
        var bItc = Constructor(B);

        if (aItc.ConstructorId == UncheckedItconc || bItc.ConstructorId == UncheckedItconc) return null;

        if (aItc.IsBase != bItc.IsBase) return TypeMismatch(A, B, S, eloc);

        if (aItc.IsBase)
        {
            if (aItc.ConstructorId != bItc.ConstructorId)
            {
                switch (aItc.ConstructorId)
                {
                    case Int2Itconc:
                        if (bItc.ConstructorId is Int8Itconc or Int16Itconc or Int32Itconc) return null;
                        break;
                    case Int8Itconc:
                        if (bItc.ConstructorId is Int16Itconc or Int32Itconc) return null;
                        break;
                    case Int16Itconc:
                        if (bItc.ConstructorId == Int32Itconc) return null;
                        break;
                }
                return TypeMismatch(A, B, S, eloc);
            }
            if (aItc.ConstructorId == EnumItconc)
            {
                var typenameB = B.TypeName;
                var typenameA = A.TypeName;
                if (typenameB is not null && typenameA is not null && !TypenameInstruction.IsA(typenameA, typenameB))
                    return TypeMismatch(A, B, S, eloc);
            }
            return null;
        }

        if (aItc.ConstructorId != bItc.ConstructorId) return TypeMismatch(A, B, S, eloc);

        InterErrorMessage? operandE;
        switch (aItc.ConstructorId)
        {
            case StructItconc:
            case FunctionItconc:
            case UnaryCovItconc:
            case UnaryConItconc:
            case BinaryCovCovItconc:
            case BinaryCovConItconc:
            case BinaryConCovItconc:
            case BinaryConConItconc:
                {
                    var typenameA = A.TypeName;
                    var typenameB = B.TypeName;
                    if (typenameA is not null && typenameB is not null)
                    {
                        if (TypeArity(A) != TypeArity(B)) return TypeMismatch(A, B, S, eloc);
                        var arity = TypeArity(A);
                        for (var i = 0; i < arity; i++)
                        {
                            var covariant = true;
                            if (aItc.ConstructorId == FunctionItconc && i < arity - 1) covariant = false;
                            if (aItc.ConstructorId == UnaryConItconc) covariant = false;
                            if (aItc.ConstructorId == BinaryConCovItconc && i == 0) covariant = false;
                            if (aItc.ConstructorId == BinaryCovConItconc && i == 1) covariant = false;
                            if (aItc.ConstructorId == BinaryConConItconc) covariant = false;
                            operandE = covariant
                                ? CanBeUsedAs(TypeOperand(A, i), TypeOperand(B, i), S, eloc)
                                : CanBeUsedAs(TypeOperand(B, i), TypeOperand(A, i), S, eloc);
                            if (operandE is not null) return TypeMismatch(A, B, S, eloc);
                        }
                    }
                    break;
                }
            default:
                for (var i = 0; i < aItc.Arity; i++)
                {
                    operandE = CanBeUsedAs(TypeOperand(A, i), TypeOperand(B, i), S, eloc);
                    if (operandE is not null) return TypeMismatch(A, B, S, eloc);
                }
                break;
        }
        return null;
    }

    public static InterType OfSymbol(InterSymbol? symb)
    {
        if (symb is null) return Unchecked();
        var D = InterSymbol.Definition(symb);
        if (D is null) return Unchecked();
        if (InterSymbol.DefinedElsewhere(symb)) return Unchecked();
        if (InterInstruction.GetConstruct(D, out var IC) is not null) return Unchecked();
        if (IC!.TidField >= 0) return FromTidInField(D, IC.TidField);
        return Unchecked();
    }

    public static bool ExpressesValue(InterSymbol symb)
    {
        var D = InterSymbol.Definition(symb);
        if (D is not null)
        {
            if (InterInstruction.GetConstruct(D, out var IC) is not null) return false;
            if (IC!.ConstructId == InterInstruction.TypenameIst) return true;
            if (IC.TidField >= 0) return true;
        }
        return false;
    }
}
