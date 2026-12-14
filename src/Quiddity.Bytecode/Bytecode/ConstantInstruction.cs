// Ported from Inform 7, inter/bytecode-module: Chapter 4/The Constant Construct.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>The constant construct (upstream's <c>ConstantInstruction::</c>).</summary>
public static class ConstantInstruction
{
    public const int DefnConstIfld = Inode.DataIfld + 0;
    public const int TypeConstIfld = Inode.DataIfld + 1;
    public const int FormatConstIfld = Inode.DataIfld + 2;
    public const int DataConstIfld = Inode.DataIfld + 3;

    public const uint ConstListFormatNone = 0;
    public const uint ConstListFormatWords = 1;
    public const uint ConstListFormatWordsByExtent = 2;
    public const uint ConstListFormatBytes = 3;
    public const uint ConstListFormatBytesByExtent = 4;
    public const uint ConstListFormatBWords = 5;
    public const uint ConstListFormatBWordsByExtent = 6;
    public const uint ConstListFormatBBytes = 7;
    public const uint ConstListFormatBBytesByExtent = 8;
    public const uint ConstListFormatGrammar = 9;
    public const uint ConstListFormatInline = 10;
    public const uint ConstListFormatSum = 11;
    public const uint ConstListFormatProduct = 12;
    public const uint ConstListFormatDifference = 13;
    public const uint ConstListFormatQuotient = 14;
    public const uint ConstListFormatStruct = 15;

    public static void DefineConstruct(BytecodeModule m)
    {
        var IC = InterInstruction.CreateConstruct(m, InterInstruction.ConstantIst, "constant");
        InterInstruction.DefinesSymbolInFields(IC, DefnConstIfld, TypeConstIfld);
        InterInstruction.SpecifySyntax(IC, "constant MINTOKENS = TOKENS");
        InterInstruction.DataExtentAtLeast(IC, 3);
        InterInstruction.Permit(IC, InterInstruction.InsidePlainPackageIcup);
        IC.Read = Read;
        IC.Transpose = Transpose;
        IC.Verify = Verify;
        IC.Write = Write;
    }

    public static InterErrorMessage? New(InterBookmark IBM, InterSymbol? S, InterType type, InterPair val, uint level,
        InterErrorLocation? eloc)
    {
        var P = Inode.NewWith5DataFields(IBM, InterInstruction.ConstantIst,
            InterSymbolsTable.IdAtBookmark(IBM, S),
            InterTypes.ToTidAt(IBM, type),
            ConstListFormatNone,
            InterValuePairs.ToWord1(val),
            InterValuePairs.ToWord2(val),
            eloc, level);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), P);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(P, IBM);
        return null;
    }

    public static bool IsAGenuineListFormat(uint format) =>
        format >= ConstListFormatWords && format <= ConstListFormatInline;

    public static bool IsAByteFormat(uint format) =>
        format == ConstListFormatBytes || format == ConstListFormatBytesByExtent ||
        format == ConstListFormatBBytes || format == ConstListFormatBBytesByExtent;

    public static bool IsAByExtentFormat(uint format) =>
        format == ConstListFormatWordsByExtent || format == ConstListFormatBytesByExtent ||
        format == ConstListFormatBWordsByExtent || format == ConstListFormatBBytesByExtent;

    public static bool IsABoundedFormat(uint format) =>
        format >= ConstListFormatBWords && format <= ConstListFormatBBytesByExtent;

    public static InterErrorMessage? NewList(InterBookmark IBM, InterSymbol? S, InterType type, uint format,
        int noPairs, InterPair[]? valArray, uint level, InterErrorLocation? eloc)
    {
        if (format == ConstListFormatNone) InternalErrorException.Raise("not a list", "inter/bytecode-module/Chapter 4/The Constant Construct.w", 110);
        var AP = Inode.NewWith3DataFields(IBM, InterInstruction.ConstantIst,
            InterSymbolsTable.IdAtBookmark(IBM, S),
            InterTypes.ToTidAt(IBM, type),
            format,
            eloc, level);
        var pos = AP.W.Extent;
        Inode.ExtendInstructionBy(AP, (uint)(2 * noPairs));
        for (var i = 0; i < noPairs; i++, pos += 2) InterValuePairs.Set(AP, pos, valArray![i]);
        var E = VerifyingInter.Instruction(InterBookmark.Package(IBM), AP);
        if (E is not null) return E;
        NodePlacement.MoveToMovingBookmark(AP, IBM);
        return null;
    }

    private static void Transpose(InterConstruct IC, InterTreeNode P, uint[] grid, uint gridExtent, ref InterErrorMessage? E)
    {
        for (var i = DataConstIfld; i < P.W.Extent; i += 2)
            InterValuePairs.Set(P, i, InterValuePairs.Transpose(InterValuePairs.Get(P, i), grid, gridExtent, ref E));
    }

    private static void Verify(InterConstruct IC, InterTreeNode P, InterPackage? owner, ref InterErrorMessage? E)
    {
        if (P.W.Extent % 2 != 1)
        {
            E = Inode.Error(P, "extent not an odd number", null);
            return;
        }
        var dataFields = (P.W.Extent - DataConstIfld) / 2;
        var format = P.W.Instruction[FormatConstIfld];
        if (format == ConstListFormatNone && dataFields != 1)
        {
            E = Inode.Error(P, "extent wrong", null);
            return;
        }

        E = VerifyingInter.TidField(owner, P, TypeConstIfld);
        if (E is not null) return;

        if (format > ConstListFormatStruct)
        {
            E = Inode.Error(P, "no such constant format", null);
            return;
        }

        var type = InterTypes.FromTidInField(P, TypeConstIfld);
        if (format == ConstListFormatStruct)
        {
            if (dataFields != InterTypes.TypeArity(type))
            {
                E = Inode.Error(P, "extent not same as struct length", null);
                return;
            }
            for (int i = DataConstIfld, counter = 0; i < P.W.Extent; i += 2)
            {
                var fieldType = InterTypes.TypeOperand(type, counter++);
                E = VerifyingInter.DataPairFields(owner, P, i, fieldType);
                if (E is not null) return;
            }
        }
        else
        {
            var verifyType = type;
            if (IsAGenuineListFormat(format)) verifyType = InterTypes.TypeOperand(type, 0);
            for (var i = DataConstIfld; i < P.W.Extent; i += 2)
            {
                E = VerifyingInter.DataPairFields(owner, P, i, verifyType);
                if (E is not null) return;
            }
        }
    }

    private static void Read(InterConstruct IC, InterBookmark IBM, InterLineParse ilp, InterErrorLocation eloc, ref InterErrorMessage? E)
    {
        TextStream? nameText = ilp.Mr.Exp[0], valueText = ilp.Mr.Exp[1];

        InterType conType;
        InterSymbol? conName = null;
        // Parse the name and type of the constant
        {
            TextStream? typeText = null;
            var mr = new MatchResults();
            if (Regexp.Match(mr, nameText, "%((%c+)%) (%c+)"))
            {
                typeText = mr.Exp[0];
                nameText = mr.Exp[1];
            }
            conType = InterTypes.ParseSimple(InterBookmark.Scope(IBM), eloc, typeText, out E);
            if (E is null) conName = TextualInter.NewSymbol(eloc, InterBookmark.Scope(IBM), nameText, out E);
            mr.DisposeOf();
        }
        if (E is not null) return;

        SymbolAnnotation.CopySetToSymbol(ilp.Set, conName!);

        var pairs = new List<InterPair>();
        var tokens = new List<TextStream>();
        var fmt = ConstListFormatNone;
        var S = valueText;
        // Work out the format of the constant, splitting any list into tokens
        {
            var mr2 = new MatchResults();
            if (Regexp.Match(mr2, S, "sum{ *(%c*?) *}")) fmt = ConstListFormatSum;
            else if (Regexp.Match(mr2, S, "product{ *(%c*) *}")) fmt = ConstListFormatProduct;
            else if (Regexp.Match(mr2, S, "difference{ *(%c*) *}")) fmt = ConstListFormatDifference;
            else if (Regexp.Match(mr2, S, "quotient{ *(%c*) *}")) fmt = ConstListFormatQuotient;
            else if (Regexp.Match(mr2, S, "grammar{ *(%c*) *}")) fmt = ConstListFormatGrammar;
            else if (Regexp.Match(mr2, S, "inline{ *(%c*) *}")) fmt = ConstListFormatInline;
            else if (Regexp.Match(mr2, S, "{ *(%c*?) *}")) fmt = ConstListFormatWords;
            else if (Regexp.Match(mr2, S, "bytes{ *(%c*?) *}")) fmt = ConstListFormatBytes;
            else if (Regexp.Match(mr2, S, "list of *(%c*?) bytes")) fmt = ConstListFormatBytesByExtent;
            else if (Regexp.Match(mr2, S, "list of *(%c*?) words")) fmt = ConstListFormatWordsByExtent;
            else if (Regexp.Match(mr2, S, "bounded { *(%c*?) *}")) fmt = ConstListFormatBWords;
            else if (Regexp.Match(mr2, S, "bounded bytes{ *(%c*?) *}")) fmt = ConstListFormatBBytes;
            else if (Regexp.Match(mr2, S, "bounded list of *(%c*?) bytes")) fmt = ConstListFormatBBytesByExtent;
            else if (Regexp.Match(mr2, S, "bounded list of *(%c*?) words")) fmt = ConstListFormatBWordsByExtent;
            else if (Regexp.Match(mr2, S, "struct{ *(%c*?) *}")) fmt = ConstListFormatStruct;
            if (fmt != ConstListFormatNone)
            {
                S = null;
                var conts = mr2.Exp[0];
                var mr3 = new MatchResults();
                while (Regexp.Match(mr3, conts, "(%c+?), *(%c+)"))
                {
                    pairs.Add(InterValuePairs.Undef());
                    tokens.Add(Str.Duplicate(mr3.Exp[0]));
                    Str.Copy(conts, mr3.Exp[1]);
                }
                if (Regexp.Match(mr3, conts, " *(%c+?) *"))
                {
                    pairs.Add(InterValuePairs.Undef());
                    tokens.Add(Str.Duplicate(mr3.Exp[0]));
                }
                mr3.DisposeOf();
            }
        }

        if (S is not null)
        {
            E = TextualInter.ParsePair(ilp.Line, eloc, IBM, conType, S, out var val);
            if (E is null) E = New(IBM, conName, conType, val, (uint)ilp.IndentLevel, eloc);
        }
        else
        {
            var pairArray = pairs.ToArray();
            for (var i = 0; i < tokens.Count; i++)
            {
                var termType = conType;
                if (IsAGenuineListFormat(fmt)) termType = InterTypes.TypeOperand(conType, 0);
                if (fmt == ConstListFormatStruct) termType = InterTypes.TypeOperand(conType, i);
                E = TextualInter.ParsePair(ilp.Line, eloc, IBM, termType, tokens[i], out pairArray[i]);
                if (E is not null) break;
            }
            if (E is null)
                E = NewList(IBM, conName, conType, fmt, tokens.Count, pairArray, (uint)ilp.IndentLevel, eloc);
        }
    }

    private static void Write(InterConstruct IC, TextStream? OUT, InterTreeNode P)
    {
        var f = P.Tree.Module.Foundation;
        var conName = Symbol(P);
        Writers.WriteLiteral(OUT, "constant ");
        TextualInter.WriteOptionalTypeMarker(OUT, P, TypeConstIfld);
        f.WriteTo(OUT, "%S = ", InterSymbol.Identifier(conName));
        var fmt = P.W.Instruction[FormatConstIfld];
        switch (fmt)
        {
            case ConstListFormatSum: Writers.WriteLiteral(OUT, "sum"); break;
            case ConstListFormatProduct: Writers.WriteLiteral(OUT, "product"); break;
            case ConstListFormatDifference: Writers.WriteLiteral(OUT, "difference"); break;
            case ConstListFormatQuotient: Writers.WriteLiteral(OUT, "quotient"); break;
            case ConstListFormatGrammar: Writers.WriteLiteral(OUT, "grammar"); break;
            case ConstListFormatInline: Writers.WriteLiteral(OUT, "inline"); break;
            case ConstListFormatStruct: Writers.WriteLiteral(OUT, "struct"); break;
            case ConstListFormatBytes: Writers.WriteLiteral(OUT, "bytes"); break;
            case ConstListFormatWordsByExtent: Writers.WriteLiteral(OUT, "list of "); break;
            case ConstListFormatBytesByExtent: Writers.WriteLiteral(OUT, "list of "); break;
            case ConstListFormatBWords: Writers.WriteLiteral(OUT, "bounded "); break;
            case ConstListFormatBBytes: Writers.WriteLiteral(OUT, "bounded bytes"); break;
            case ConstListFormatBWordsByExtent: Writers.WriteLiteral(OUT, "bounded list of "); break;
            case ConstListFormatBBytesByExtent: Writers.WriteLiteral(OUT, "bounded list of "); break;
        }
        var braced = fmt != ConstListFormatNone && !IsAByExtentFormat(fmt);
        if (braced) Writers.WriteLiteral(OUT, "{");
        for (var i = DataConstIfld; i < P.W.Extent; i += 2)
        {
            if (i > DataConstIfld) Writers.WriteLiteral(OUT, ",");
            if (braced) Writers.WriteLiteral(OUT, " ");
            TextualInter.WritePair(OUT, P, InterValuePairs.Get(P, i));
        }
        if (braced) Writers.WriteLiteral(OUT, " }");
        if (IsAByExtentFormat(fmt))
        {
            if (IsAByteFormat(fmt)) Writers.WriteLiteral(OUT, " bytes");
            else Writers.WriteLiteral(OUT, " words");
        }
    }

    public static InterSymbol? Symbol(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.ConstantIst)) return InterSymbolsTable.SymbolFromIdAtNode(P!, DefnConstIfld);
        return null;
    }

    public static uint ListFormat(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.ConstantIst)) return P!.W.Instruction[FormatConstIfld];
        return ConstListFormatNone;
    }

    public static InterPair Constant(InterTreeNode? P)
    {
        if (Inode.Is(P, InterInstruction.ConstantIst) && P!.W.Instruction[FormatConstIfld] == ConstListFormatNone)
            return InterValuePairs.Get(P, DataConstIfld);
        return InterValuePairs.Undef();
    }

    public static void SetConstant(InterTreeNode? P, InterPair val)
    {
        if (Inode.Is(P, InterInstruction.ConstantIst) && P!.W.Instruction[FormatConstIfld] == ConstListFormatNone)
            InterValuePairs.Set(P, DataConstIfld, val);
        else InternalErrorException.Raise("tried to set value for non-constant", "inter/bytecode-module/Chapter 4/The Constant Construct.w", 360);
    }

    public static void SetType(InterTreeNode P, InterType type) =>
        P.W.Instruction[TypeConstIfld] = InterTypes.ToTid(InterPackage.Scope(Inode.GetPackage(P)), type);

    public static int ListLen(InterTreeNode? P)
    {
        if (P is null || Inode.Isnt(P, InterInstruction.ConstantIst) ||
            P.W.Instruction[FormatConstIfld] == ConstListFormatNone)
            return 0;
        return (P.W.Extent - DataConstIfld) / 2;
    }

    public static InterPair ListEntry(InterTreeNode? P, int i)
    {
        if (P is null || Inode.Isnt(P, InterInstruction.ConstantIst) ||
            P.W.Instruction[FormatConstIfld] == ConstListFormatNone)
            return InterValuePairs.Undef();
        var field = DataConstIfld + i * 2;
        // Upstream computes, but does not return, an undefined pair when the field is out of range.
        return InterValuePairs.Get(P, field);
    }

    public static bool IsInline(InterSymbol? constS) =>
        constS is not null && constS.DefinitionNode is not null &&
        ListFormat(constS.DefinitionNode) == ConstListFormatInline;

    public static int ConstantDepth(InterSymbol? con)
    {
        if (con is null) return 1;
        var m = con.OwningTable.Module;
        var f = m.Foundation;
        Streams.Indent(f.DebugLog);
        var d = ConstantDepthR(con);
        f.LogIf(m.ConstantDepthCalculationDA, "%S has depth %d\n", InterSymbol.Identifier(con), d);
        Streams.Outdent(f.DebugLog);
        return d;
    }

    public static int ConstantDepthR(InterSymbol con)
    {
        var total = 1;
        var D = InterSymbol.Definition(con);
        if (Inode.Is(D, InterInstruction.ConstantIst))
            for (var i = DataConstIfld; i < D!.W.Extent; i += 2)
            {
                var val = InterValuePairs.Get(D, i);
                if (InterValuePairs.IsSymbolic(val))
                {
                    var alias = InterValuePairs.ToSymbolAt(val, D);
                    total += ConstantDepth(alias);
                }
                else total++;
            }
        return total;
    }

    public static int EvaluateToInt(InterSymbol S)
    {
        var P = InterSymbol.Definition(S);
        if (Inode.Is(P, InterInstruction.ConstantIst) && P!.W.Instruction[FormatConstIfld] == ConstListFormatNone)
        {
            var val = InterValuePairs.Get(P, DataConstIfld);
            if (InterValuePairs.IsNumber(val)) return unchecked((int)InterValuePairs.ToNumber(val));
            if (InterValuePairs.IsSymbolic(val))
            {
                var scope = S.OwningTable;
                var aliasTo = InterValuePairs.ToSymbol(val, scope);
                return InterSymbol.EvaluateToInt(aliasTo!);
            }
        }
        return -1;
    }

    public static uint Evaluate(InterSymbolsTable? T, InterPair val)
    {
        if (InterValuePairs.IsNumber(val)) return InterValuePairs.ToNumber(val);
        if (InterValuePairs.IsSymbolic(val))
        {
            var aliased = InterValuePairs.ToSymbol(val, T);
            if (aliased is null) InternalErrorException.Raise("bad aliased symbol", "inter/bytecode-module/Chapter 4/The Constant Construct.w", 466);
            var D = aliased!.DefinitionNode;
            if (D is null) InternalErrorException.Raise("undefined symbol", "inter/bytecode-module/Chapter 4/The Constant Construct.w", 468);
            var fmt = D!.W.Instruction[FormatConstIfld];
            switch (fmt)
            {
                case ConstListFormatNone:
                    {
                        var dval = Constant(D);
                        return Evaluate(InterPackage.ScopeOf(D), dval);
                    }
                case ConstListFormatSum:
                case ConstListFormatProduct:
                case ConstListFormatDifference:
                case ConstListFormatQuotient:
                    {
                        uint result = 0;
                        for (var i = DataConstIfld; i < D.W.Extent; i += 2)
                        {
                            var operand = InterValuePairs.Get(D, i);
                            var extra = Evaluate(InterPackage.ScopeOf(D), operand);
                            if (i == DataConstIfld) result = extra;
                            else
                            {
                                unchecked
                                {
                                    if (fmt == ConstListFormatSum) result += extra;
                                    if (fmt == ConstListFormatProduct) result *= extra;
                                    if (fmt == ConstListFormatDifference) result -= extra;
                                }
                                if (fmt == ConstListFormatQuotient) result /= extra;
                            }
                        }
                        return result;
                    }
            }
        }
        return 0;
    }

    public static bool SetInt(InterSymbol S, int N)
    {
        var P = InterSymbol.Definition(S);
        if (Inode.Is(P, InterInstruction.ConstantIst) && P!.W.Instruction[FormatConstIfld] == ConstListFormatNone)
        {
            var val = InterValuePairs.Get(P, DataConstIfld);
            if (InterValuePairs.IsNumber(val))
            {
                SetConstant(P, InterValuePairs.Number(unchecked((uint)N)));
                return true;
            }
            if (InterValuePairs.IsSymbolic(val))
            {
                var scope = S.OwningTable;
                var aliasTo = InterValuePairs.ToSymbol(val, scope);
                InterSymbol.SetInt(aliasTo!, N);
                return true;
            }
        }
        return false;
    }
}
