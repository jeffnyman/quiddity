// Ported from Inform 6.45: header.h and file-local types
// Copyright (c) Graham Nelson 1993 - 2025. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.


namespace Quiddity.Inform6;


/// <summary>C: <c>brief_location</c> (header.h).</summary>
public struct BriefLocation
{
    public int FileIndex; // int32
    public int LineNumber; // int32
    public int OrigFileIndex; // int32
    public int OrigLineNumber; // int32
}

/// <summary>C: <c>assembly_operand</c> (header.h).</summary>
public struct AssemblyOperand
{
    public int Type; // int
    public int Value; // int32
    public int Symindex; // int
    public int Marker; // int
}

/// <summary>C: <c>variableinfo</c> (header.h).</summary>
public struct Variableinfo
{
    public int Token; // int32
    public int Usage; // int
}

/// <summary>C: <c>verbt</c> (header.h).</summary>
public struct Verbt
{
    public int Lines; // int
    public int[] L; // int *
    public int Size; // int
    public BriefLocation Line; // brief_location
    public int Used; // int
}

/// <summary>C: <c>actioninfo</c> (header.h).</summary>
public struct Actioninfo
{
    public int Symbol; // int32
    public int ByteOffset; // int32
    public int Meta; // int
}

/// <summary>C: <c>actionsort</c> (header.h).</summary>
public struct Actionsort
{
    public int InternalToExt; // int
    public int ExternalToInt; // int
}

/// <summary>C: <c>classinfo</c> (header.h).</summary>
public struct Classinfo
{
    public int ObjectNumber; // int
    public int BeginsAt; // int32
    public int Symbol; // int32
}

/// <summary>C: <c>commonpropinfo</c> (header.h).</summary>
public struct Commonpropinfo
{
    public int DefaultValue; // int32
    public int IsLong; // int
    public int IsAdditive; // int
}

/// <summary>C: <c>prop</c> (header.h).</summary>
public sealed class Prop
{
    public byte L; // uchar
    public byte Num; // uchar
    public AssemblyOperand[] Ao = new AssemblyOperand[32]; // assembly_operand[32]
}

/// <summary>C: <c>fpropt</c> (header.h).</summary>
public sealed class Fpropt
{
    public byte[] Atts = new byte[6]; // uchar[6]
    public int L; // int
    public Prop[] Pp = Inform6Compiler.NewArray<Prop>(64); // prop[64]
    public int Symbol; // int32
}

/// <summary>C: <c>objecttz</c> (header.h).</summary>
public sealed class Objecttz
{
    public byte[] Atts = new byte[6]; // uchar[6]
    public int Parent; // int
    public int Next; // int
    public int Child; // int
    public int Propsize; // int
    public int Symbol; // int32
}

/// <summary>C: <c>propg</c> (header.h).</summary>
public struct Propg
{
    public int Num; // int
    public int Continuation; // int
    public int Flags; // int
    public int Datastart; // int32
    public int Datalen; // int32
}

/// <summary>C: <c>fproptg</c> (header.h).</summary>
public sealed class Fproptg
{
    public byte[] Atts = new byte[39]; // uchar[39]
    public int Numprops; // int
    public Propg[] Props = null!; // propg *
    public MemoryList PropsMemlist = new(); // memory_list
    public int Propdatasize; // int
    public AssemblyOperand[] Propdata = null!; // assembly_operand *
    public MemoryList PropdataMemlist = new(); // memory_list
    public int Finalpropaddr; // int32
    public int Symbol; // int32
}

/// <summary>C: <c>objecttg</c> (header.h).</summary>
public struct Objecttg
{
    public int Shortname; // int32
    public int Parent; // int32
    public int Next; // int32
    public int Child; // int32
    public int Propaddr; // int32
    public int Propsize; // int32
    public int Symbol; // int32
}

/// <summary>C: <c>abbreviation</c> (header.h).</summary>
public struct Abbreviation
{
    public int Value; // int
    public int Quality; // int
    public int Freq; // int
    public int Textpos; // int
    public int Textlen; // int
}

/// <summary>C: <c>maybe_file_position</c> (header.h).</summary>
public struct MaybeFilePosition
{
    public int Valid; // int
    public long Position; // fpos_t
}

/// <summary>C: <c>debug_location</c> (header.h).</summary>
public struct DebugLocation
{
    public int FileIndex; // int32
    public int BeginningByteIndex; // int32
    public int EndByteIndex; // int32
    public int BeginningLineNumber; // int32
    public int EndLineNumber; // int32
    public int BeginningCharacterNumber; // int32
    public int EndCharacterNumber; // int32
    public int OrigFileIndex; // int32
    public int OrigBegLineNumber; // int32
    public int OrigBegCharNumber; // int32
}

/// <summary>C: <c>debug_locations</c> (header.h).</summary>
public sealed class DebugLocations
{
    public DebugLocation Location; // debug_location
    public DebugLocations? Next; // struct debug_locations_s *
    public int ReferenceCount; // int
}

/// <summary>C: <c>debug_location_beginning</c> (header.h).</summary>
public struct DebugLocationBeginning
{
    public DebugLocations? Head; // debug_locations *
    public int BeginningByteIndex; // int32
    public int BeginningLineNumber; // int32
    public int BeginningCharacterNumber; // int32
    public int OrigFileIndex; // int32
    public int OrigBegLineNumber; // int32
    public int OrigBegCharNumber; // int32
}

/// <summary>C: <c>keyword_group</c> (header.h).</summary>
public sealed class KeywordGroup
{
    public CStr[] Keywords = new CStr[160]; // char *[160]
    public int ChangeTokenType; // int
    public int Enabled; // int
    public int CaseSensitive; // int
}

/// <summary>C: <c>lexeme_data</c> (header.h).</summary>
public struct LexemeData
{
    public CStr Text; // char *
    public int Value; // int32
    public int Type; // int
    public int Newsymbol; // int
    public DebugLocation Location; // debug_location
    public int Lextext; // int
    public int Context; // int
}

/// <summary>C: <c>token_data</c> (header.h).</summary>
public struct TokenData
{
    public CStr Text; // char *
    public int Value; // int32
    public int Type; // int
    public int Symindex; // int
    public int Symtype; // int
    public int Symflags; // int
    public int Marker; // int
}

/// <summary>C: <c>symbolinfo</c> (header.h).</summary>
public struct Symbolinfo
{
    public CStr Name; // char *
    public int Value; // int32
    public int Marker; // int
    public BriefLocation Line; // brief_location
    public uint Flags; // unsigned int
    public byte Type; // uchar
    public int NextEntry; // int
}

/// <summary>C: <c>symboldebuginfo</c> (header.h).</summary>
public struct Symboldebuginfo
{
    public MaybeFilePosition BackpatchPos; // maybe_file_position
    public MaybeFilePosition ReplacementBackpatchPos; // maybe_file_position
}

/// <summary>C: <c>arrayinfo</c> (header.h).</summary>
public struct Arrayinfo
{
    public int Symbol; // int32
    public int Size; // int
    public int Type; // int
    public int Loc; // int
}

/// <summary>C: <c>labelinfo</c> (header.h).</summary>
public struct Labelinfo
{
    public int Offset; // int32
    public int Symbol; // int32
    public int NeverReaches; // int
    public int Next; // int
    public int Prev; // int
}

/// <summary>C: <c>sequencepointinfo</c> (header.h).</summary>
public struct Sequencepointinfo
{
    public int Label; // int
    public DebugLocation Location; // debug_location
}

/// <summary>C: <c>FileId</c> (header.h).</summary>
public struct FileId
{
    public CStr Filename; // char *
    public CFile Handle; // FILE *
    public int IsInput; // int
    public int InitialBuffering; // int
}

/// <summary>C: <c>ErrorPosition</c> (header.h).</summary>
public struct ErrorPosition
{
    public int FileNumber; // int
    public CStr Source; // char *
    public int LineNumber; // int
    public int MainFlag; // int
    public int OrigFile; // int
    public CStr OrigSource; // char *
    public int OrigLine; // int32
    public int OrigChar; // int32
}

/// <summary>C: <c>assembly_instruction</c> (header.h).</summary>
public sealed class AssemblyInstruction
{
    public int InternalNumber; // int
    public int StoreVariableNumber; // int
    public int BranchLabelNumber; // int32
    public int BranchFlag; // int
    public CStr Text; // char *
    public int OperandCount; // int
    public AssemblyOperand[] Operand = new AssemblyOperand[8]; // assembly_operand[8]
}

/// <summary>C: <c>expression_tree_node</c> (header.h).</summary>
public struct ExpressionTreeNode
{
    public int Up; // int
    public int Down; // int
    public int Right; // int
    public int OperatorNumber; // int
    public AssemblyOperand Value; // assembly_operand
    public int MustProduceValue; // int
    public int LabelAfter; // int
    public int ToExpression; // int
    public int TrueLabel; // int
    public int FalseLabel; // int
}

/// <summary>C: <c>operator</c> (header.h).</summary>
public struct Operator
{
    public int Precedence; // int
    public int TokenType; // int
    public int TokenValue; // int
    public int Usage; // int
    public int Associativity; // int
    public int RequiresLvalue; // int
    public int OpcodeNumberZ; // int
    public int OpcodeNumberG; // int
    public int SideEffect; // int
    public int Negation; // int
    public CStr Description; // char *
}

/// <summary>C: <c>unicode_usage_t</c> (header.h).</summary>
public struct UnicodeUsage
{
    public int Ch; // int32
    public int Next; // int
}

/// <summary>C: <c>huffbitlist_t</c> (header.h).</summary>
public sealed class Huffbitlist
{
    public byte[] B = new byte[4]; // uchar[4]
}

/// <summary>C: <c>huffentity_t</c> (header.h).</summary>
public sealed class Huffentity
{
    public int Count; // int
    public int Type; // int
    /// <summary>
    /// C: the union <c>u</c>, whose members share storage: <c>u.branch</c> is
    /// <see cref="Branch"/>, <c>u.val</c> is <c>Branch[0]</c>, and <c>u.ch</c> is the low byte of
    /// <c>Branch[0]</c> (as on the little-endian reference platform).
    /// </summary>
    public int[] Branch = new int[2];

    /// <summary>C: <c>u.val</c>.</summary>
    public int Val { get => Branch[0]; set => Branch[0] = value; }

    /// <summary>C: <c>u.ch</c>.</summary>
    public byte Ch { get => (byte)Branch[0]; set => Branch[0] = (Branch[0] & ~0xFF) | value; }
    public int Depth; // int
    public int Addr; // int32
    public Huffbitlist Bits = new(); // huffbitlist_t
}

/// <summary>C: <c>opcodez</c> (asm.c).</summary>
public struct Opcodez
{
    public CStr Name; // uchar *
    public int Version1; // int
    public int Version2; // int
    public int Extension; // int
    public int Code; // int
    public int Flags; // int
    public int OpRules; // int
    public int Flags2Set; // int
    public int No; // int
}

/// <summary>C: <c>opcodeg</c> (asm.c).</summary>
public struct Opcodeg
{
    public CStr Name; // uchar *
    public int Code; // int32
    public int Flags; // int
    public int OpRules; // int
    public int No; // int
}

/// <summary>C: <c>condclass</c> (expressc.c).</summary>
public struct Condclass
{
    public int Posform; // int32
    public int Negform; // int32
}

/// <summary>C: <c>emitterstackinfo</c> (expressp.c).</summary>
public struct Emitterstackinfo
{
    public AssemblyOperand Op; // assembly_operand
    public int Marker; // int
    public int BracketCount; // int
}

/// <summary>C: <c>value_and_backpatch_position</c> (files.c).</summary>
public struct ValueAndBackpatchPosition
{
    public int Value; // int32
    public long BackpatchPosition; // fpos_t
}

/// <summary>C: <c>debug_backpatch_accumulator</c> (files.c).</summary>
public sealed class DebugBackpatchAccumulator
{
    public int NumberOfValuesToBackpatch; // int32
    public int NumberOfAvailableBackpatches; // int32
    public ValueAndBackpatchPosition[] ValuesAndBackpatchPositions = null!; // value_and_backpatch_position *
    public Func<int, int> BackpatchingFunction = null!; // int32 (*)(int32)
}

/// <summary>C: <c>lextext</c> (lexer.c).</summary>
public struct Lextext
{
    public CStr Text; // char *
    public int Size; // size_t
}

/// <summary>C: <c>LexicalBlock</c> (lexer.c).</summary>
public sealed class LexicalBlock
{
    public CStr Filename; // char *
    public int MainFlag; // int
    public int SysFlag; // int
    public int SourceLine; // int
    public int LineStart; // int
    public int CharsRead; // int
    public int FileNo; // int
    public CStr OrigSource; // char *
    public int OrigFile; // int
    public int OrigLine; // int32
    public int OrigChar; // int32
}

/// <summary>C: <c>Sourcefile</c> (lexer.c).</summary>
public sealed class Sourcefile
{
    public CStr Buffer; // char *
    public int ReadPos; // int
    public int Size; // int
    public int La; // int
    public int La2; // int
    public int La3; // int
    public int FileNo; // int
    public LexicalBlock LB = new(); // LexicalBlock
}

/// <summary>C: <c>optionlimitt</c> (options.c).</summary>
public struct Optionlimitt
{
    public int Limittype; // enum optionlimit
    public int Maxval; // int32
}

/// <summary>C: <c>platformval</c> (options.c).</summary>
public struct Platformval
{
    public int Z; // int32
    public int G; // int32
    public CStr S; // char *
}

/// <summary>C: <c>optiont</c> (options.c).</summary>
public struct Optiont
{
    public CStr Name; // char *
    public CStr Desc; // char *
    public int Use; // enum optionuse
    public Optionlimitt Limit; // optionlimitt
    public Platformval Val; // platformval
    public int Precedence; // int
}

/// <summary>C: <c>value_pair_t</c> (symbols.c).</summary>
public struct ValuePair
{
    public int OriginalSymbol; // int
    public int RenamedSymbol; // int
}

/// <summary>C: <c>keyvalue_pair_t</c> (symbols.c).</summary>
public struct KeyvaluePair
{
    public CStr Symbol; // char *
    public int Value; // int32
}

/// <summary>C: <c>df_function_t</c> (symbols.c).</summary>
public sealed class DfFunction
{
    public CStr Name; // char *
    public BriefLocation SourceLine; // brief_location
    public int Sysfile; // int
    public uint Address; // uint32
    public uint Newaddress; // uint32
    public uint Length; // uint32
    public int Usage; // int
    public DfReference? Refs; // df_reference_t *
    public int Processed; // int
    public DfFunction? Funcnext; // df_function_t *
    public DfFunction? Todonext; // df_function_t *
    public DfFunction? Next; // df_function_t *
}

/// <summary>C: <c>df_reference_t</c> (symbols.c).</summary>
public sealed class DfReference
{
    public uint Address; // uint32
    public int Symbol; // int
    public DfReference? Refsnext; // df_reference_t *
    public DfReference? Next; // df_reference_t *
}

/// <summary>C: <c>tlb</c> (text.c).</summary>
public sealed class Tlb
{
    public byte[] Text = new byte[4]; // char[4]
    public int Intab; // int32
    public int Occurrences; // int32
}

/// <summary>C: <c>optab</c> (text.c).</summary>
public struct Optab
{
    public int Length; // int32
    public int Popularity; // int32
    public int Score; // int32
    public int Location; // int32
    public CStr Text; // char *
    public int Textsize; // int32
}

/// <summary>C: <c>dict_tree_node</c> (text.c).</summary>
public sealed class DictTreeNode
{
    public int[] Branch = new int[2]; // int[2]
    public sbyte Colour; // char
}

/// <summary>C: <c>VeneerRoutine</c> (veneer.c).</summary>
public struct VeneerRoutine
{
    public CStr Name; // char *
    public CStr Source1; // char *
    public CStr Source2; // char *
    public CStr Source3; // char *
    public CStr Source4; // char *
    public CStr Source5; // char *
    public CStr Source6; // char *
}

/// <summary>C: <c>English_verb_t</c> (verbs.c).</summary>
public struct EnglishVerb
{
    public int Textpos; // int
    public int Dictword; // int
    public int Verbnum; // int
}
