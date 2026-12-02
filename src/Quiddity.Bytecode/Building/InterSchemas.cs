// Ported from Inform 7, inter/building-module: Chapter 2/Inter Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// An annotated syntax tree for a stretch of code written in Inform 6 notation
/// (upstream's <c>inter_schema</c>).
/// </summary>
public sealed class InterSchema
{
    /// <summary>
    /// The schema-parsing state which made this schema (not upstream: it lets functions
    /// given a schema or node reach the debugging log and the error count).
    /// </summary>
    public ParsingSchemas Owner { get; }

    public TextStream? ConvertedFrom;
    public InterSchemaNode? NodeTree;
    public bool MidCase;
    public bool DereferenceMode;
    public List<SchemaParsingError>? ParsingErrors;
    public TextProvenance Provenance;

    internal InterSchema(ParsingSchemas owner) => Owner = owner;
}

/// <summary>A node in an <see cref="InterSchema"/> (upstream's <c>inter_schema_node</c>).</summary>
public sealed class InterSchemaNode
{
    public InterSchema? ParentSchema;

    public InterSchemaNode? ParentNode;
    public InterSchemaNode? ChildNode;
    public InterSchemaNode? NextNode;
    public bool NodeMarked;

    public int IsnType;
    public uint IsnClarifier;
    public int DirClarifier;
    public InterSchemaToken? ExpressionTokens;

    public bool SemicolonTerminated;
    public bool Unclosed;
    public bool Unopened;

    public bool BlockedByConditional;

    public TextProvenance Provenance;
}

/// <summary>A token in an expression node of a schema (upstream's <c>inter_schema_token</c>).</summary>
public sealed class InterSchemaToken
{
    public InterSchemaNode? Owner;
    public InterSchemaToken? Next;

    public int IstType;
    public TextStream? Material;

    public uint OperationPrimitive;
    public int ReservedWord;
    public int ConstantNumber;

    /// <summary>
    /// The identified symbol if known, an <c>inter_name</c> upstream; set only when the
    /// core module supplies quoted inames.
    /// </summary>
    public object? AsQuoted;

    public int InlineCommand;
    public int InlineModifiers;
    public int InlineSubcommand;
    public TextStream? Bracing;
    public TextStream? Command;
    public TextStream? Operand;
    public TextStream? Operand2;

    /// <summary>The core module's extremal property (upstream's <c>#ifdef CORE_MODULE</c> field).</summary>
    public object? ExtremalProperty;

    /// <summary>The core module's measurement sign (upstream's <c>#ifdef CORE_MODULE</c> field).</summary>
    public int ExtremalPropertySign;

    public int Preinsert;
    public int Postinsert;
    public int LineOffset;
}

/// <summary>Upstream's <c>InterSchemas::</c> functions.</summary>
public static class InterSchemas
{
    // The *_ISNT node types.
    public const int ExpressionIsnt = 1;
    public const int CodeIsnt = 2;
    public const int EvalIsnt = 3;
    public const int StatementIsnt = 4;
    public const int OperationIsnt = 5;
    public const int SubexpressionIsnt = 6;
    public const int DirectiveIsnt = 7;
    public const int AssemblyIsnt = 8;
    public const int LabelIsnt = 9;
    public const int CallIsnt = 10;
    public const int MessageIsnt = 11;
    public const int CallmessageIsnt = 12;

    // The *_ISTT token types: first those present only during compilation...
    public const int RawIstt = 1;
    public const int WhiteSpaceIstt = 2;
    public const int ReservedIstt = 3;
    public const int OperatorIstt = 4;
    public const int DividerIstt = 5;
    public const int OpenRoundIstt = 6;
    public const int CloseRoundIstt = 7;
    public const int OpenBraceIstt = 8;
    public const int CloseBraceIstt = 9;
    public const int CommaIstt = 10;
    public const int ColonIstt = 11;
    public const int DcolonIstt = 12;

    // ...and then those which make it into the compiled schema.
    public const int IdentifierIstt = 13;
    public const int OpcodeIstt = 14;
    public const int DirectiveIstt = 15;
    public const int NumberIstt = 16;
    public const int BinNumberIstt = 17;
    public const int HexNumberIstt = 18;
    public const int RealNumberIstt = 19;
    public const int DquotedIstt = 20;
    public const int SquotedIstt = 21;
    public const int I7Istt = 22;
    public const int InlineIstt = 23;
    public const int AsmArrowIstt = 24;
    public const int AsmSpIstt = 25;
    public const int AsmLabelIstt = 26;
    public const int AsmNegatedLabelIstt = 27;

    // The *_I6RW reserved words.
    public const int IfI6rw = 1;
    public const int ElseI6rw = 2;
    public const int StyleI6rw = 3;
    public const int ReturnI6rw = 4;
    public const int RtrueI6rw = 5;
    public const int RfalseI6rw = 6;
    public const int ForI6rw = 7;
    public const int ObjectloopI6rw = 8;
    public const int WhileI6rw = 9;
    public const int DoI6rw = 10;
    public const int UntilI6rw = 11;
    public const int PrintI6rw = 12;
    public const int PrintretI6rw = 13;
    public const int NewlineI6rw = 14;
    public const int GiveI6rw = 15;
    public const int MoveI6rw = 16;
    public const int RemoveI6rw = 17;
    public const int JumpI6rw = 18;
    public const int SwitchI6rw = 19;
    public const int DefaultI6rw = 20;
    public const int FontI6rw = 21;
    public const int BreakI6rw = 22;
    public const int ContinueI6rw = 23;
    public const int QuitI6rw = 24;
    public const int RestoreI6rw = 25;
    public const int SpacesI6rw = 26;
    public const int ReadI6rw = 27;
    public const int InversionI6rw = 28;

    public const int IfdefI6rw = 29;
    public const int IfndefI6rw = 30;
    public const int IftrueI6rw = 31;
    public const int IffalseI6rw = 32;
    public const int IfnotI6rw = 33;
    public const int EndifI6rw = 34;
    public const int OrigsourceI6rw = 35;

    // The *_ISINC inline commands.
    public const int NoIsinc = 1;
    public const int PrimitiveDefinitionIsinc = 2;
    public const int NewIsinc = 3;
    public const int NewListOfIsinc = 4;
    public const int PrintingRoutineIsinc = 5;
    public const int NextRoutineIsinc = 6;
    public const int PreviousRoutineIsinc = 7;
    public const int RangerRoutineIsinc = 8;
    public const int IndexingRoutineIsinc = 9;
    public const int StrongKindIsinc = 10;
    public const int WeakKindIsinc = 11;
    public const int ObjectKindIsinc = 12;
    public const int BackspaceIsinc = 13;
    public const int EraseIsinc = 14;
    public const int OpenBraceIsinc = 15;
    public const int CloseBraceIsinc = 16;
    public const int LabelIsinc = 17;
    public const int CounterIsinc = 18;
    public const int CounterStorageIsinc = 19;
    public const int CounterUpIsinc = 20;
    public const int CounterDownIsinc = 21;
    public const int CounterMakesArrayIsinc = 22;
    public const int ByReferenceIsinc = 23;
    public const int ByReferenceBlankOutIsinc = 24;
    public const int ReferenceExistsIsinc = 25;
    public const int LvalueByReferenceIsinc = 26;
    public const int ByValueIsinc = 27;
    public const int MakeTrueIsinc = 28;
    public const int BoxQuotationTextIsinc = 29;
    public const int TryActionIsinc = 30;
    public const int TryActionSilentlyIsinc = 31;
    public const int ReturnValueIsinc = 32;
    public const int ReturnValueFromRuleIsinc = 33;
    public const int PropertyHoldsBlockValueIsinc = 34;
    public const int MarkEventUsedIsinc = 35;
    public const int RtpCodeIsinc = 36;
    public const int RtpLocationIsinc = 37;
    public const int MyIsinc = 38;
    public const int UnprotectIsinc = 39;
    public const int CopyIsinc = 40;
    public const int InitialiseIsinc = 41;
    public const int MatchRightRelationDomainIsinc = 42;
    public const int MatchLeftRelationDomainIsinc = 43;
    public const int MatchesDescriptionIsinc = 44;
    public const int NowMatchesDescriptionIsinc = 45;
    public const int ArithmeticOperationIsinc = 46;
    public const int SayIsinc = 47;
    public const int ShowMeIsinc = 48;
    public const int SegmentCountIsinc = 49;
    public const int FinalSegmentMarkerIsinc = 50;
    public const int ListTogetherIsinc = 51;
    public const int RescaleIsinc = 52;
    public const int UnknownIsinc = 53;

    public const int SubstituteIsinc = 54;
    public const int CombineIsinc = 55;

    // The *_ISINSC inline subcommands.
    public const int NoIsinsc = 1;
    public const int UnarticledIsinsc = 2;
    public const int ArticledIsinsc = 3;
    public const int RepeatThroughIsinsc = 4;
    public const int RepeatThroughListIsinsc = 5;
    public const int NumberOfIsinsc = 6;
    public const int RandomOfIsinsc = 7;
    public const int TotalOfIsinsc = 8;
    public const int ExtremalIsinsc = 9;
    public const int FunctionApplicationIsinsc = 10;
    public const int DescriptionApplicationIsinsc = 11;
    public const int SolveEquationIsinsc = 12;
    public const int SwitchIsinsc = 13;
    public const int BreakIsinsc = 14;
    public const int VerboseCheckingIsinsc = 15;

    // ------------------------------------------------------------------------

    public static InterSchema New(ParsingSchemas owner, TextStream? source, TextProvenance provenance) =>
        new(owner)
        {
            ConvertedFrom = Str.Duplicate(source),
            NodeTree = null,
            MidCase = false,
            DereferenceMode = false,
            ParsingErrors = null,
            Provenance = provenance,
        };

    public static InterSchemaNode NewNode(InterSchema? sch, int isnt, InterSchemaToken? nearHere)
    {
        var isn = new InterSchemaNode
        {
            ParentSchema = sch,
            IsnType = isnt,
            ExpressionTokens = null,
            IsnClarifier = 0,
            DirClarifier = -1,
            Provenance = sch is not null ? sch.Provenance : Bytecode.Provenance.Nowhere(),
        };
        if (nearHere is not null) Bytecode.Provenance.AdvanceLine(ref isn.Provenance, nearHere.LineOffset);
        return isn;
    }

    public static InterSchemaNode NewNodeNearNode(InterSchema? sch, int isnt, InterSchemaNode? nearHere)
    {
        var isn = NewNode(sch, isnt, null);
        if (nearHere is not null) isn.Provenance = nearHere.Provenance;
        return isn;
    }

    public static void MarkUnclosed(InterSchemaNode? isn)
    {
        while (isn is not null)
        {
            if (isn.IsnType == CodeIsnt) isn.Unclosed = true;
            isn = isn.ParentNode;
        }
    }

    public static void MarkUnopened(InterSchemaNode? isn)
    {
        while (isn is not null)
        {
            if (isn.IsnType == CodeIsnt)
            {
                isn.Unopened = true;
                return;
            }
            if (isn.ParentNode is null)
            {
                var sch = isn.ParentSchema!;
                var top = sch.NodeTree;
                var codeIsn = NewNode(isn.ParentSchema, CodeIsnt, null);
                codeIsn.ChildNode = top;
                sch.NodeTree = codeIsn;
                for (var n = top; n is not null; n = n.NextNode)
                    n.ParentNode = codeIsn;
                codeIsn.Unopened = true;
                return;
            }
            isn = isn.ParentNode;
        }
    }

    public static void MarkCaseClosed(InterSchemaNode? isn)
    {
        if (isn is not null) isn.ParentSchema!.MidCase = true;
    }

    public static InterSchemaToken NewToken(int type, TextStream? material, uint operationPrimitive,
        int reservedWord, int n, int offset) =>
        new()
        {
            IstType = type,
            Material = Str.Duplicate(material),
            Bracing = null,
            Command = null,
            Operand = null,
            Operand2 = null,
            ExtremalProperty = null,
            ExtremalPropertySign = ParsingSchemas.MeasureTExactly,
            InlineCommand = NoIsinc,
            InlineSubcommand = NoIsinsc,
            Next = null,
            Owner = null,
            OperationPrimitive = operationPrimitive,
            AsQuoted = null,
            ReservedWord = reservedWord,
            ConstantNumber = n,
            Preinsert = 0,
            Postinsert = 0,
            LineOffset = offset,
        };

    // ------------------------------------------------------------------------
    // Token insertion

    public static void AddToken(InterSchema sch, InterSchemaToken t)
    {
        sch.NodeTree ??= NewNode(sch, ExpressionIsnt, t);
        AddTokenToNode(sch.NodeTree, t);
    }

    public static void AddTokenToNode(InterSchemaNode isn, InterSchemaToken t)
    {
        if (isn.ExpressionTokens is null) isn.ExpressionTokens = t;
        else
        {
            var p = isn.ExpressionTokens;
            while (p is not null && p.Next is not null) p = p.Next;
            p!.Next = t;
        }
        t.Owner = isn;
    }

    public static void AddTokenAfter(InterSchemaToken t, InterSchemaToken? existing)
    {
        if (existing is null) throw new InternalErrorException("can't add after null element");
        var was = existing.Next;
        existing.Next = t;
        t.Next = was;
        t.Owner = existing.Owner;
    }

    public static void ChangedTokensOn(InterSchemaNode? isn)
    {
        if (isn is not null)
            for (var l = isn.ExpressionTokens; l is not null; l = l.Next)
                l.Owner = isn;
    }

    public static int OpeningReservedWord(InterSchemaNode? node)
    {
        var f = FirstDarkToken(node);
        if (f is not null && f.IstType == ReservedIstt) return f.ReservedWord;
        return 0;
    }

    public static int OpeningDirectiveWord(InterSchemaNode? node)
    {
        var f = FirstDarkToken(node);
        if (f is not null && f.IstType == DirectiveIstt) return f.ReservedWord;
        return 0;
    }

    public static InterSchemaToken? FirstDarkToken(InterSchemaNode? node)
    {
        if (node is null) return null;
        var n = node.ExpressionTokens;
        while (n is not null && n.IstType == WhiteSpaceIstt) n = n.Next;
        return n;
    }

    public static InterSchemaToken? NextDarkToken(InterSchemaToken? t)
    {
        if (t is null) return null;
        var n = t.Next;
        while (n is not null && n.IstType == WhiteSpaceIstt) n = n.Next;
        return n;
    }

    public static InterSchemaToken? SecondDarkToken(InterSchemaNode? node) => NextDarkToken(FirstDarkToken(node));

    // ------------------------------------------------------------------------
    // Logging. Upstream's LOG writes to the debugging log whatever stream the logger
    // was given, so these do too.

    public static void Log(FoundationModule f, TextStream? OUT, InterSchema? sch)
    {
        if (sch is null) f.Log("<null schema>\n");
        else if (sch.NodeTree is null) f.Log("<schema without nodes>\n");
        else LogDepth(f, sch.NodeTree, 0);
    }

    public static void LogDepth(FoundationModule f, InterSchemaNode? isn, int depth)
    {
        for (; isn is not null; isn = isn.NextNode)
            LogJust(f, isn, depth);
    }

    public static void LogJust(FoundationModule f, InterSchemaNode? isn, int depth)
    {
        if (isn is null)
        {
            f.Log("<null inter_schema_node>\n");
            return;
        }
        if (Bytecode.Provenance.IsSomewhere(isn.Provenance))
            f.Log("%04d ", Bytecode.Provenance.GetLine(isn.Provenance));
        else
            f.Log(".... ");
        if (isn.BlockedByConditional) f.Log("XX"); else f.Log("  ");
        for (var d = 0; d < depth; d++) f.Log("    ");
        switch (isn.IsnType)
        {
            case StatementIsnt:
                f.Log("* (statement) %S\n", Primitives.BipToName(isn.IsnClarifier));
                break;
            case OperationIsnt:
                f.Log("* (operation) %S\n", Primitives.BipToName(isn.IsnClarifier));
                break;
            case CodeIsnt:
                f.Log("* (code)");
                if (isn.Unclosed) f.Log(" <");
                if (isn.Unopened) f.Log(" >");
                f.Log("\n");
                break;
            case EvalIsnt:
                f.Log("* (eval)\n");
                break;
            case AssemblyIsnt:
                f.Log("* (assembly)\n");
                break;
            case DirectiveIsnt:
                f.Log("* (directive) ");
                switch (isn.DirClarifier)
                {
                    case IfdefI6rw: f.Log("#ifdef"); break;
                    case IfndefI6rw: f.Log("#ifndef"); break;
                    case IftrueI6rw: f.Log("#iftrue"); break;
                    case IffalseI6rw: f.Log("#iffalse"); break;
                    case IfnotI6rw: f.Log("#ifnot"); break;
                    case EndifI6rw: f.Log("#endif"); break;
                    case OrigsourceI6rw: f.Log("#origsource"); break;
                    default: f.Log("<unknown>"); break;
                }
                f.Log("\n");
                break;
            case LabelIsnt:
                f.Log("* (label)\n");
                break;
            case CallIsnt:
                f.Log("* (call)\n");
                break;
            case MessageIsnt:
                f.Log("* (message)\n");
                break;
            case CallmessageIsnt:
                f.Log("* (call-message)\n");
                break;
            case SubexpressionIsnt:
                f.Log("* (subexpression)\n");
                break;
            case ExpressionIsnt:
                f.Log("* (expr)");
                if (isn.SemicolonTerminated) f.Log(" ;");
                if (isn.Unclosed) f.Log(" <");
                if (isn.Unopened) f.Log(" >");
                if (isn.ExpressionTokens is null) f.Log(" - empty");
                f.Log("\n");
                for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
                {
                    if (Bytecode.Provenance.IsSomewhere(isn.Provenance))
                        f.Log("%04d ", Bytecode.Provenance.GetLine(isn.Provenance));
                    else
                        f.Log(".... ");
                    for (var d = 0; d < depth + 1; d++) f.Log("    ");
                    LogIst(f, t);
                    if (isn != t.Owner) f.Log(" !!! ownership incorrect here");
                    f.Log("\n");
                }
                break;
        }
        LogDepth(f, isn.ChildNode, depth + 1);
    }

    public static void LogIst(FoundationModule f, InterSchemaToken? t)
    {
        if (t is null)
        {
            f.Log("<NULL-IST>");
            return;
        }
        switch (t.IstType)
        {
            case RawIstt: f.Log("RAW         "); break;
            case OperatorIstt: f.Log("OPERATOR    "); break;
            case OpcodeIstt: f.Log("OPCODE      "); break;
            case DirectiveIstt: f.Log("DIRECTIVE   "); break;
            case IdentifierIstt: f.Log("IDENTIFIER  "); break;
            case ReservedIstt: f.Log("RESERVED    "); break;
            case NumberIstt: f.Log("NUMBER      "); break;
            case BinNumberIstt: f.Log("BIN_NUMBER  "); break;
            case HexNumberIstt: f.Log("HEX_NUMBER  "); break;
            case RealNumberIstt: f.Log("REAL_NUMBER "); break;
            case DquotedIstt: f.Log("DQUOTED     "); break;
            case SquotedIstt: f.Log("SQUOTED     "); break;
            case WhiteSpaceIstt: f.Log("WHITE_SPACE "); break;
            case DividerIstt: f.Log("DIVIDER     "); break;
            case OpenRoundIstt: f.Log("OPEN_ROUND  "); break;
            case CloseRoundIstt: f.Log("CLOSE_ROUND "); break;
            case OpenBraceIstt: f.Log("OPEN_BRACE  "); break;
            case CloseBraceIstt: f.Log("CLOSE_BRACE "); break;
            case CommaIstt: f.Log("COMMA       "); break;
            case ColonIstt: f.Log("COLON       "); break;
            case DcolonIstt: f.Log("DCOLON      "); break;
            case I7Istt: f.Log("I7          "); break;
            case InlineIstt: f.Log("INLINE      "); break;
            case AsmArrowIstt: f.Log("ASM_ARROW   "); break;
            case AsmSpIstt: f.Log("ASM_SP      "); break;
            case AsmLabelIstt: f.Log("ASM_LABEL   "); break;
            case AsmNegatedLabelIstt: f.Log("NEGASM_LABEL "); break;
            default: f.Log("<unknown>"); break;
        }
        f.Log("%S", t.Material);
        if ((t.InlineModifiers & Tokenisation.GiveKindIdIssbm) != 0) f.Log(" GIVE_KIND_ID");
        if ((t.InlineModifiers & Tokenisation.GiveComparisonRoutineIssbm) != 0) f.Log(" GIVE_COMPARISON_ROUTINE");
        if ((t.InlineModifiers & Tokenisation.DereferencePropertyIssbm) != 0) f.Log(" DEREFERENCE_PROPERTY");
        if ((t.InlineModifiers & Tokenisation.AdoptLocalStackFrameIssbm) != 0) f.Log(" ADOPT_LOCAL_STACK_FRAME");
        if ((t.InlineModifiers & Tokenisation.CastToKindOfOtherTermIssbm) != 0) f.Log(" CAST_TO_KIND_OF_OTHER_TERM");
        if ((t.InlineModifiers & Tokenisation.ByReferenceIssbm) != 0) f.Log(" BY_REFERENCE");
    }

    // ------------------------------------------------------------------------
    // Lint

    public static void Lint(InterSchema? sch)
    {
        if (sch is not null && sch.ParsingErrors is null)
        {
            var err = LintIsn(sch.NodeTree, 0);
            if (err is not null)
            {
                var f = sch.Owner.Foundation;
                f.Log("Lint fail: %S\n$1\n", err, sch);
                f.WriteTo(f.StdErr, "Lint fail: %S\n%S\n", err, sch.ConvertedFrom);
                throw new InternalErrorException("inter schema failed lint");
            }
        }
    }

    public static TextStream? LintIsn(InterSchemaNode? isn, int depth)
    {
        for (; isn is not null; isn = isn.NextNode)
        {
            if (isn.IsnType == ExpressionIsnt)
            {
                var asm = false;
                for (var t = isn.ExpressionTokens; t is not null; t = t.Next)
                {
                    switch (t.IstType)
                    {
                        case OpcodeIstt:
                            if (t == isn.ExpressionTokens) asm = true;
                            else return Str.Literal("contains loose assembler");
                            break;
                        case RawIstt: return Str.Literal("contains raw node");
                        case OpenBraceIstt: return Str.Literal("contains open-brace node");
                        case CloseBraceIstt: return Str.Literal("contains close-brace node");
                        case OpenRoundIstt: return Str.Literal("contains open-round node");
                        case CloseRoundIstt: return Str.Literal("contains close-round node");
                        case CommaIstt: return Str.Literal("contains comma node");
                        case DividerIstt: return Str.Literal("contains divider node");
                        case ReservedIstt: return Str.Literal("contains reserved word node");
                        case ColonIstt: return Str.Literal("contains colon node");
                        case DcolonIstt: return Str.Literal("contains double-colon node");
                        case OperatorIstt: return Str.Literal("contains operator node");
                    }
                    if (t.IstType == InlineIstt && t.InlineCommand == OpenBraceIsinc)
                        return Str.Literal("contains manual open-brace");
                    if (t.IstType == InlineIstt && t.InlineCommand == CloseBraceIsinc)
                        return Str.Literal("contains manual close-brace");
                    if (t.IstType == NumberIstt && t.Next is not null &&
                        t.Next.IstType == NumberIstt && !asm)
                        return Str.Literal("two consecutive numbers");
                    if (isn != t.Owner)
                        return Str.Literal("ownership linkage broken");
                }
                if (isn.ChildNode is not null) return Str.Literal("expression has child nodes");
            }
            else
            {
                if (isn.ExpressionTokens is not null) return Str.Literal("non-expression has elements");
            }
            if (isn.ChildNode is not null && isn.ChildNode.ParentNode != isn)
                return Str.Literal("child-parent linkage broken");
            if (isn.IsnClarifier != 0 && isn.ExpressionTokens is not null)
                return Str.Literal("ambiguous is-node");
            var R = LintIsn(isn.ChildNode, depth + 1);
            if (R is not null) return R;
        }
        return null;
    }
}
