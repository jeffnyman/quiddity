// Ported from Inform 7, inter/building-module: Chapter 1/Inter Primitives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// One of the standard Inform 7 primitives (upstream's <c>inform7_primitive</c>), with
/// its signature parsed into term categories.
/// </summary>
public sealed class Inform7Primitive
{
    internal Inform7Primitive(uint bip, string name, string signature)
    {
        Bip = bip;
        Name = Str.Literal(name);
        Signature = Str.Literal(signature);
    }

    public uint Bip { get; }
    public TextStream Name { get; }
    public TextStream Signature { get; }
    public int TermCount { get; internal set; }
    internal readonly int[] TermCategories = new int[8];
    public bool TakesCodeBlocks { get; internal set; }
}

/// <summary>
/// The standard set of Inter primitives, and the record each tree keeps of which
/// primitive symbols it has declared (upstream's <c>Primitives::</c>).
/// </summary>
public static class Primitives
{
    public const int ValPrimCat = 1;
    public const int RefPrimCat = 2;
    public const int LabPrimCat = 3;
    public const int CodePrimCat = 4;

    /// <summary>Upstream's <c>MAX_BIPS</c>.</summary>
    public const int MaxBips = 100;

    /// <summary>
    /// Upstream's <c>LOWEST_XBIP_VALUE</c>, which is <c>HAS_XBIP</c>, the first of the
    /// extra BIPs used only in Inter schemas (see Tokenisation).
    /// </summary>
    public const uint LowestXbipValue = 10000;

    public const uint PlusBip = 1;
    public const uint MinusBip = 2;
    public const uint UnaryminusBip = 3;
    public const uint TimesBip = 4;
    public const uint DivideBip = 5;
    public const uint ModuloBip = 6;
    public const uint BitwiseandBip = 7;
    public const uint BitwiseorBip = 8;
    public const uint BitwisenotBip = 9;
    public const uint SequentialBip = 10;
    public const uint TernarysequentialBip = 11;
    public const uint RandomBip = 12;
    public const uint StoreBip = 13;
    public const uint PreincrementBip = 14;
    public const uint PostincrementBip = 15;
    public const uint PredecrementBip = 16;
    public const uint PostdecrementBip = 17;
    public const uint SetbitBip = 18;
    public const uint ClearbitBip = 19;
    public const uint PushBip = 20;
    public const uint PullBip = 21;
    public const uint LookupBip = 22;
    public const uint LookupbyteBip = 23;
    public const uint PropertyarrayBip = 24;
    public const uint PropertylengthBip = 25;
    public const uint PropertyexistsBip = 26;
    public const uint PropertyvalueBip = 27;
    public const uint MoveBip = 28;
    public const uint RemoveBip = 29;
    public const uint ChildBip = 30;
    public const uint ChildrenBip = 31;
    public const uint SiblingBip = 32;
    public const uint ParentBip = 33;
    public const uint MetaclassBip = 34;
    public const uint NotBip = 35;
    public const uint AndBip = 36;
    public const uint OrBip = 37;
    public const uint EqBip = 38;
    public const uint NeBip = 39;
    public const uint GtBip = 40;
    public const uint GeBip = 41;
    public const uint LtBip = 42;
    public const uint LeBip = 43;
    public const uint OfclassBip = 44;
    public const uint InBip = 45;
    public const uint NotinBip = 46;
    public const uint AlternativeBip = 47;
    public const uint EnableprintingBip = 48;
    public const uint FontBip = 49;
    public const uint StyleBip = 50;
    public const uint PrintBip = 51;
    public const uint PrintnlBip = 52;
    public const uint PrintcharBip = 53;
    public const uint PrintobjBip = 54;
    public const uint PrintnumberBip = 55;
    public const uint PrintdwordBip = 56;
    public const uint PrintstringBip = 57;
    public const uint BoxBip = 58;
    public const uint SpacesBip = 59;
    public const uint IfBip = 60;
    public const uint IfdebugBip = 61;
    public const uint IfstrictBip = 62;
    public const uint IfelseBip = 63;
    public const uint WhileBip = 64;
    public const uint DoBip = 65;
    public const uint ForBip = 66;
    public const uint ObjectloopBip = 67;
    public const uint ObjectloopxBip = 68;
    public const uint BreakBip = 69;
    public const uint ContinueBip = 70;
    public const uint SwitchBip = 71;
    public const uint CaseBip = 72;
    public const uint AlternativecaseBip = 73;
    public const uint DefaultBip = 74;
    public const uint ReturnBip = 75;
    public const uint JumpBip = 76;
    public const uint QuitBip = 77;
    public const uint RestoreBip = 78;
    public const uint Indirect0vBip = 79;
    public const uint Indirect1vBip = 80;
    public const uint Indirect2vBip = 81;
    public const uint Indirect3vBip = 82;
    public const uint Indirect4vBip = 83;
    public const uint Indirect5vBip = 84;
    public const uint Indirect6vBip = 85;
    public const uint Indirect0Bip = 86;
    public const uint Indirect1Bip = 87;
    public const uint Indirect2Bip = 88;
    public const uint Indirect3Bip = 89;
    public const uint Indirect4Bip = 90;
    public const uint Indirect5Bip = 91;
    public const uint Indirect6Bip = 92;
    public const uint Message0Bip = 93;
    public const uint Message1Bip = 94;
    public const uint Message2Bip = 95;
    public const uint Message3Bip = 96;
    public const uint ExternalcallBip = 97;

    /// <summary>
    /// Upstream's <c>standard_inform7_primitives</c>, prepared (with signatures parsed)
    /// once: after that it never changes.
    /// </summary>
    private static readonly Inform7Primitive[] StandardInform7Primitives = PrepareStandardSetArray(
    [
        new(PlusBip, "!plus", "val val -> val"),
        new(MinusBip, "!minus", "val val -> val"),
        new(UnaryminusBip, "!unaryminus", "val -> val"),
        new(TimesBip, "!times", "val val -> val"),
        new(DivideBip, "!divide", "val val -> val"),
        new(ModuloBip, "!modulo", "val val -> val"),
        new(BitwiseandBip, "!bitwiseand", "val val -> val"),
        new(BitwiseorBip, "!bitwiseor", "val val -> val"),
        new(BitwisenotBip, "!bitwisenot", "val -> val"),
        new(SequentialBip, "!sequential", "val val -> val"),
        new(TernarysequentialBip, "!ternarysequential", "val val val -> val"),
        new(RandomBip, "!random", "val -> val"),
        new(StoreBip, "!store", "ref val -> val"),
        new(PreincrementBip, "!preincrement", "ref -> val"),
        new(PostincrementBip, "!postincrement", "ref -> val"),
        new(PredecrementBip, "!predecrement", "ref -> val"),
        new(PostdecrementBip, "!postdecrement", "ref -> val"),
        new(SetbitBip, "!setbit", "ref val -> void"),
        new(ClearbitBip, "!clearbit", "ref val -> void"),
        new(PushBip, "!push", "val -> void"),
        new(PullBip, "!pull", "ref -> void"),
        new(LookupBip, "!lookup", "val val -> val"),
        new(LookupbyteBip, "!lookupbyte", "val val -> val"),
        new(PropertyarrayBip, "!propertyarray", "val val val -> val"),
        new(PropertylengthBip, "!propertylength", "val val val -> val"),
        new(PropertyexistsBip, "!propertyexists", "val val val -> val"),
        new(PropertyvalueBip, "!propertyvalue", "val val val -> val"),
        new(MoveBip, "!move", "val val -> void"),
        new(RemoveBip, "!remove", "val -> void"),
        new(ChildBip, "!child", "val -> val"),
        new(ChildrenBip, "!children", "val -> val"),
        new(SiblingBip, "!sibling", "val -> val"),
        new(ParentBip, "!parent", "val -> val"),
        new(MetaclassBip, "!metaclass", "val -> val"),
        new(NotBip, "!not", "val -> val"),
        new(AndBip, "!and", "val val -> val"),
        new(OrBip, "!or", "val val -> val"),
        new(EqBip, "!eq", "val val -> val"),
        new(NeBip, "!ne", "val val -> val"),
        new(GtBip, "!gt", "val val -> val"),
        new(GeBip, "!ge", "val val -> val"),
        new(LtBip, "!lt", "val val -> val"),
        new(LeBip, "!le", "val val -> val"),
        new(OfclassBip, "!ofclass", "val val -> val"),
        new(InBip, "!in", "val val -> val"),
        new(NotinBip, "!notin", "val val -> val"),
        new(AlternativeBip, "!alternative", "val val -> val"),
        new(EnableprintingBip, "!enableprinting", "void -> void"),
        new(FontBip, "!font", "val -> void"),
        new(StyleBip, "!style", "val -> void"),
        new(PrintBip, "!print", "val -> void"),
        new(PrintnlBip, "!printnl", "void -> void"),
        new(PrintcharBip, "!printchar", "val -> void"),
        new(PrintobjBip, "!printobj", "val -> void"),
        new(PrintnumberBip, "!printnumber", "val -> void"),
        new(PrintdwordBip, "!printdword", "val -> void"),
        new(PrintstringBip, "!printstring", "val -> void"),
        new(BoxBip, "!box", "val -> void"),
        new(SpacesBip, "!spaces", "val -> void"),
        new(IfBip, "!if", "val code -> void"),
        new(IfdebugBip, "!ifdebug", "code -> void"),
        new(IfstrictBip, "!ifstrict", "code -> void"),
        new(IfelseBip, "!ifelse", "val code code -> void"),
        new(WhileBip, "!while", "val code -> void"),
        new(DoBip, "!do", "val code -> void"),
        new(ForBip, "!for", "val val val code -> void"),
        new(ObjectloopBip, "!objectloop", "ref val val code -> void"),
        new(ObjectloopxBip, "!objectloopx", "ref val code -> void"),
        new(BreakBip, "!break", "void -> void"),
        new(ContinueBip, "!continue", "void -> void"),
        new(SwitchBip, "!switch", "val code -> void"),
        new(CaseBip, "!case", "val code -> void"),
        new(AlternativecaseBip, "!alternativecase", "val val -> val"),
        new(DefaultBip, "!default", "code -> void"),
        new(ReturnBip, "!return", "val -> void"),
        new(JumpBip, "!jump", "lab -> void"),
        new(QuitBip, "!quit", "void -> void"),
        new(RestoreBip, "!restore", "lab -> void"),
        new(Indirect0vBip, "!indirect0v", "val -> void"),
        new(Indirect1vBip, "!indirect1v", "val val -> void"),
        new(Indirect2vBip, "!indirect2v", "val val val -> void"),
        new(Indirect3vBip, "!indirect3v", "val val val val -> void"),
        new(Indirect4vBip, "!indirect4v", "val val val val val -> void"),
        new(Indirect5vBip, "!indirect5v", "val val val val val val -> void"),
        new(Indirect6vBip, "!indirect6v", "val val val val val val val -> void"),
        new(Indirect0Bip, "!indirect0", "val -> val"),
        new(Indirect1Bip, "!indirect1", "val val -> val"),
        new(Indirect2Bip, "!indirect2", "val val val -> val"),
        new(Indirect3Bip, "!indirect3", "val val val val -> val"),
        new(Indirect4Bip, "!indirect4", "val val val val val -> val"),
        new(Indirect5Bip, "!indirect5", "val val val val val val -> val"),
        new(Indirect6Bip, "!indirect6", "val val val val val val val -> val"),
        new(Message0Bip, "!message0", "val val -> val"),
        new(Message1Bip, "!message1", "val val val -> val"),
        new(Message2Bip, "!message2", "val val val val -> val"),
        new(Message3Bip, "!message3", "val val val val val -> val"),
        new(ExternalcallBip, "!externalcall", "val val -> val"),
    ]);

    private static Inform7Primitive[] PrepareStandardSetArray(Inform7Primitive[] table)
    {
        for (uint i = 0; i < table.Length; i++)
        {
            if (i >= MaxBips) InternalErrorException.Raise("MAX_BIPS set too low", "inter/building-module/Chapter 1/Inter Primitives.w", 275);
            if (table[i].Bip != i + 1) InternalErrorException.Raise("primitives table disordered", "inter/building-module/Chapter 1/Inter Primitives.w", 277);
            ParseSignature(table[i]);
        }
        return table;
    }

    private static void ParseSignature(Inform7Primitive prim)
    {
        int p = 0, inputs = 0, outputs = 0;
        bool beforeArrow = true, preVoid = false;
        var S = prim.Signature;
        var term = Str.New();
        while (p <= Str.Len(S))
        {
            var c = Str.GetAt(S, p);
            if (Characters.IsWhitespace(c) || c == 0)
            {
                if (Str.Eq(term, Str.Literal("->")) && beforeArrow) beforeArrow = false;
                else
                {
                    var category = -1;
                    if (Str.Eq(term, Str.Literal("void")))
                    {
                        category = -2;
                        if (beforeArrow) preVoid = true;
                    }
                    if (Str.Eq(term, Str.Literal("val"))) category = ValPrimCat;
                    if (Str.Eq(term, Str.Literal("ref"))) category = RefPrimCat;
                    if (Str.Eq(term, Str.Literal("lab"))) category = LabPrimCat;
                    if (Str.Eq(term, Str.Literal("code"))) category = CodePrimCat;
                    if (category == -1) InternalErrorException.Raise("unknown term category in primitive", "inter/building-module/Chapter 1/Inter Primitives.w", 313);
                    if (beforeArrow)
                    {
                        if (category != -2)
                        {
                            if (inputs >= 8) InternalErrorException.Raise("too many terms in primitive", "inter/building-module/Chapter 1/Inter Primitives.w", 316);
                            prim.TermCategories[inputs] = category;
                            inputs++;
                        }
                    }
                    else
                    {
                        if (category != -2 && category != ValPrimCat)
                            InternalErrorException.Raise("bad term after -> in primitive", "inter/building-module/Chapter 1/Inter Primitives.w", 322);
                        outputs++;
                    }
                }
                Str.Clear(term);
            }
            else
            {
                Streams.PutC(c, term);
            }
            p++;
        }
        if (outputs > 1 || (preVoid && inputs > 0))
            InternalErrorException.Raise("malformed signature in primitive", "inter/building-module/Chapter 1/Inter Primitives.w", 334);
        prim.TermCount = inputs;
        prim.TakesCodeBlocks = false;
        for (var t = 0; t < inputs; t++)
            if (prim.TermCategories[t] == CodePrimCat)
                prim.TakesCodeBlocks = true;
    }

    private static uint StandardInform7PrimitivesExtent => (uint)StandardInform7Primitives.Length;

    public static TextStream BipToName(uint bip)
    {
        if (bip >= 1 && bip <= StandardInform7PrimitivesExtent)
            return StandardInform7Primitives[bip - 1].Name;
        return Str.Literal("<none>");
    }

    public static uint NameToBip(TextStream? name)
    {
        for (uint i = 0; i < StandardInform7PrimitivesExtent; i++)
            if (Str.Eq(name, StandardInform7Primitives[i].Name))
                return i + 1;
        return 0;
    }

    public static void ShowPrimitives(FoundationModule f, TextStream? OUT)
    {
        f.WriteTo(OUT, "  Code     Primitive           Signature\n");
        for (uint i = 0; i < StandardInform7PrimitivesExtent; i++)
        {
            var prim = StandardInform7Primitives[i];
            f.WriteTo(OUT, "  %4x     %S", (int)prim.Bip, prim.Name);
            for (var j = Str.Len(prim.Name); j < 20; j++) Streams.PutC(' ', OUT);
            f.WriteTo(OUT, "%S\n", prim.Signature);
        }
    }

    public static bool ArityTooGreatForIndirection(int arity) => arity > 6;

    public static uint BipForIndirectCallReturningValue(int arity)
    {
        switch (arity)
        {
            case 0: return Indirect0Bip;
            case 1: return Indirect1Bip;
            case 2: return Indirect2Bip;
            case 3: return Indirect3Bip;
            case 4: return Indirect4Bip;
            case 5: return Indirect5Bip;
            case 6: return Indirect6Bip;
            default: InternalErrorException.Raise("indirect function call with too many arguments", "inter/building-module/Chapter 1/Inter Primitives.w", 398); break;
        }
        return 0;
    }

    public static uint BipForVoidIndirectCall(int arity)
    {
        switch (arity)
        {
            case 0: return Indirect0vBip;
            case 1: return Indirect1vBip;
            case 2: return Indirect2vBip;
            case 3: return Indirect3vBip;
            case 4: return Indirect4vBip;
            case 5: return Indirect5vBip;
            case 6: return Indirect6vBip;
            default: InternalErrorException.Raise("indirectv function call with too many arguments", "inter/building-module/Chapter 1/Inter Primitives.w", 412); break;
        }
        return 0;
    }

    public static uint BipForMessageSend(int arity)
    {
        switch (arity)
        {
            case 2: return Message0Bip;
            case 3: return Message1Bip;
            case 4: return Message2Bip;
            case 5: return Message3Bip;
            default: InternalErrorException.Raise("message call must have arity 2 to 5", "inter/building-module/Chapter 1/Inter Primitives.w", 423); break;
        }
        return 0;
    }

    public static bool IsBipForIndirectCallReturningValue(uint s) =>
        s == Indirect0Bip || s == Indirect1Bip || s == Indirect2Bip || s == Indirect3Bip ||
        s == Indirect4Bip || s == Indirect5Bip || s == Indirect6Bip;

    public static bool IsBipForVoidIndirectCall(uint s) =>
        s == Indirect0vBip || s == Indirect1vBip || s == Indirect2vBip || s == Indirect3vBip ||
        s == Indirect4vBip || s == Indirect5vBip || s == Indirect6vBip;

    public static int TermCount(uint bip)
    {
        if (bip >= LowestXbipValue) return 2;
        return StandardInform7Primitives[bip - 1].TermCount;
    }

    public static int TermCategory(uint bip, int i)
    {
        if (i < 0 || i >= 8) InternalErrorException.Raise("term out of range", "inter/building-module/Chapter 1/Inter Primitives.w", 473);
        if (bip >= LowestXbipValue) return ValPrimCat;
        return StandardInform7Primitives[bip - 1].TermCategories[i];
    }

    public static bool TakesCodeBlocks(uint bip)
    {
        if (bip >= LowestXbipValue) return false;
        return StandardInform7Primitives[bip - 1].TakesCodeBlocks;
    }

    // ------------------------------------------------------------------------
    // Primitives in a tree

    public static void ClearSiteData(InterTree I)
    {
        var B = I.Site;
        for (var i = 0; i < MaxBips; i++) B.PrimitivesByBip[i] = null;
    }

    public static void IndexPrimitivesInTree(InterTree I) =>
        InterTree.TraverseRootOnly(I, ScanVisitor, null, (int)InterInstruction.PrimitiveIst);

    private static void ScanVisitor(InterTree I, InterTreeNode P, object? state)
    {
        var prim = PrimitiveInstruction.Primitive(P);
        var bip = ToBip(I, prim);
        if (bip != 0) I.Site.PrimitivesByBip[bip] = prim;
    }

    public static void DeclareStandardSet(InterTree I, InterBookmark IBM)
    {
        for (uint i = 0; i < StandardInform7PrimitivesExtent; i++)
            DeclareOne(I, IBM, StandardInform7Primitives[i]);
    }

    public static InterSymbol? DeclareOne(InterTree I, InterBookmark IBM, Inform7Primitive prim)
    {
        var f = I.Module.Foundation;
        var primCommand = Str.New();
        f.WriteTo(primCommand, "primitive %S %S", prim.Name, prim.Signature);
        Produce.Guard(I.Module, TextualInter.ParseSingleLine(primCommand, null!, IBM));
        var S = TextualInter.FindGlobalSymbol(IBM, null, prim.Name, InterInstruction.PrimitiveIst, out var E);
        var bip = ToBip(I, S);
        if (bip == 0) InternalErrorException.Raise("missing bip", "inter/building-module/Chapter 1/Inter Primitives.w", 541);
        if (bip != prim.Bip) InternalErrorException.Raise("wrong BIP", "inter/building-module/Chapter 1/Inter Primitives.w", 542);
        if (bip >= MaxBips) InternalErrorException.Raise("unsafely high bip", "inter/building-module/Chapter 1/Inter Primitives.w", 543);
        I.Site.PrimitivesByBip[bip] = S;
        Produce.Guard(I.Module, E);
        return S;
    }

    public static InterSymbol? DeclareOneNamed(InterTree I, InterBookmark IBM, TextStream? name)
    {
        for (uint i = 0; i < StandardInform7PrimitivesExtent; i++)
        {
            var prim = StandardInform7Primitives[i];
            if (Str.Eq(prim.Name, name)) return DeclareOne(I, IBM, prim);
        }
        return null;
    }

    public static InterSymbol FromBip(InterTree? I, uint bip)
    {
        if (I is null) InternalErrorException.Raise("no tree", "inter/building-module/Chapter 1/Inter Primitives.w", 568);
        if (bip < 1 || bip >= MaxBips) InternalErrorException.Raise("bip out of range", "inter/building-module/Chapter 1/Inter Primitives.w", 569);
        var prim = I!.Site.PrimitivesByBip[bip];
        if (prim is null)
        {
            I.Module.Foundation.WriteTo(I.Module.Foundation.StdErr, "BIP = %d\n", (int)bip);
            InternalErrorException.Raise("undefined primitive", "inter/building-module/Chapter 1/Inter Primitives.w", 573);
        }
        return prim!;
    }

    public static uint ToBip(InterTree I, InterSymbol? symb)
    {
        if (symb is null) return 0;
        var B = PrimitiveInstruction.GetBip(symb);
        if (B == 0)
        {
            B = NameToBip(InterSymbol.Identifier(symb));
            if (B != 0) PrimitiveInstruction.SetBip(symb, B);
        }
        return B;
    }
}
