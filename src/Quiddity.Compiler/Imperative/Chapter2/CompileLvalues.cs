// Ported from Inform 7, imperative module: Chapter 2/Compile Lvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int CompileLvalueAsRvalue = 0; // COMPILE_LVALUE_AS_RVALUE
    public const int CompileLvalueAsLvalue = 1; // COMPILE_LVALUE_AS_LVALUE
    public const int CompileLvalueAsFunction = 2; // COMPILE_LVALUE_AS_FUNCTION
    public const int StoreWordToWord = 1; // STORE_WORD_TO_WORD
    public const int StoreWordToPointer = 2; // STORE_WORD_TO_POINTER
    public const int StorePointerToPointer = 3; // STORE_POINTER_TO_POINTER
    public const int IncreaseByWord = 4; // INCREASE_BY_WORD
    public const int IncreaseByPointer = 5; // INCREASE_BY_POINTER
    public const int DecreaseByWord = 6; // DECREASE_BY_WORD
    public const int DecreaseByPointer = 7; // DECREASE_BY_POINTER
}

public static partial class CompileLvalues
{
    public static void InRvalueContext(CompilerModule cm, ValueHolster? VH, ParseNode? specFound) =>
        throw Seam.NotPorted("CompileLvalues__in_rvalue_context");

    public static void CompileInMode(CompilerModule cm, ValueHolster? VH, ParseNode? specFound, int storageMode) =>
        throw Seam.NotPorted("CompileLvalues__compile_in_mode");

    public static void CompileTableReference(CompilerModule cm, ValueHolster? VH, ParseNode? specFound, int exists, int blankOut, int storageMode) =>
        throw Seam.NotPorted("CompileLvalues__compile_table_reference");

    public static void InterpretStore(CompilerModule cm, TextStream? OUT, uint storageClass, Kind? left, Kind? right, int inc) =>
        throw Seam.NotPorted("CompileLvalues__interpret_store");

    public static void StorageSchema(CompilerModule cm, TextStream? OUT, uint storageClass, int kindOfStore, Kind? K) =>
        throw Seam.NotPorted("CompileLvalues__storage_schema");
}
