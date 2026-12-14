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
        CompileInMode(cm, VH, specFound, ImperativeModule.CompileLvalueAsRvalue);

    public static void CompileInMode(CompilerModule cm, ValueHolster? VH, ParseNode? specFound, int storageMode)
    {
        switch ((long)Node.GetType(specFound))
        {
            case CoreModule.LocalVariableNt:
                {
                    var lvar = AssertionsNodeAnnotations.ConstantLocalVariable.Get(specFound);
                    var lvarS = LocalVariables.Declare(cm, lvar);
                    if (lvar is null) InternalErrorException.Raise("Compiled never-specified LOCAL VARIABLE SP", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 51);
                    EmitCode.ValSymbol(cm, cm.Kinds.KValue, lvarS);
                    return;
                }
            case CoreModule.NonlocalVariableNt:
                {
                    var nlv = AssertionsNodeAnnotations.ConstantNonlocalVariable.Get(specFound);
                    RTVariables.CompileNVEAsVal(cm, nlv, nlv!.CompilationData.LvalueNve);
                    return;
                }
            case CoreModule.PropertyValueNt:
                {
                    if (Node.NoChildren(specFound) != 2) InternalErrorException.Raise("malformed PROPERTY_OF SP", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 62);
                    if (specFound!.Down is null) InternalErrorException.Raise("PROPERTY_OF with null arg 0", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 63);
                    if (specFound.Down!.Next is null) InternalErrorException.Raise("PROPERTY_OF with null arg 1", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 64);
                    var prn = Rvalues.ToProperty(cm, specFound.Down);
                    if (prn is null) InternalErrorException.Raise("PROPERTY_OF with null property", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 66);
                    var propSpec = specFound.Down;
                    var owner = specFound.Down.Next;
                    var ownerKind = Specifications.ToKind(cm, owner);

                    if (Rvalues.IsSelfObjectConstant(cm, owner) != 0)
                    {
                        var infs = ConditionsOfSubjects.OfWhat(cm, prn);
                        var I = InstanceSubjects.ToObjectInstance(cm, infs);
                        if (I is not null) owner = Rvalues.FromInstance(cm, I);
                    }

                    if (storageMode == ImperativeModule.CompileLvalueAsFunction)
                    {
                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KitHierarchy.GpropertyHl));
                    }
                    else
                    {
                        if (storageMode != 1)
                        {
                            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.GpropertyHl));
                            EmitCode.Down(cm);
                        }
                        RTKindIDs.EmitWeakIDAsVal(cm, ownerKind);
                        if (Annotations.ReadInt(specFound, CoreModule.RecordAsSelfAnnot) != 0)
                        {
                            EmitCode.Inv(cm, Primitives.StoreBip);
                            EmitCode.Down(cm);
                            EmitCode.RefIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, RuntimeModule.SelfHl));
                            CompileValues.ToCodeVal(cm, owner);
                            EmitCode.Up(cm);
                        }
                        else
                        {
                            CompileValues.ToCodeVal(cm, owner);
                        }
                        CompileValues.ToCodeVal(cm, propSpec);
                        if (storageMode != 1) EmitCode.Up(cm);
                    }
                    return;
                }
            case CoreModule.ListEntryNt:
                {
                    if (Node.NoChildren(specFound) != 2) InternalErrorException.Raise("malformed LIST_OF SP", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 136);
                    if (specFound!.Down is null) InternalErrorException.Raise("LIST_OF with null arg 0", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 137);
                    if (specFound.Down!.Next is null) InternalErrorException.Raise("LIST_OF with null arg 1", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 138);

                    if (storageMode == ImperativeModule.CompileLvalueAsFunction)
                    {
                        EmitCode.ValIname(cm, cm.Kinds.KValue, Hierarchy.Find(cm, KitHierarchy.ListOfTyGetitemHl));
                    }
                    else
                    {
                        if (storageMode != ImperativeModule.CompileLvalueAsLvalue)
                        {
                            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.ListOfTyGetitemHl));
                            EmitCode.Down(cm);
                        }
                        CompileValues.ToCodeVal(cm, specFound.Down);
                        CompileValues.ToCodeVal(cm, specFound.Down.Next);
                        if (storageMode != ImperativeModule.CompileLvalueAsLvalue) EmitCode.Up(cm);
                    }
                    return;
                }
            case CoreModule.TableEntryNt:
                CompileTableReference(cm, VH, specFound, 0, 0, storageMode);
                return;
            default:
                cm.Foundation.Log("Offender: $P\n", specFound);
                InternalErrorException.Raise("unable to compile this lvalue", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 43);
                break;
        }
    }

    public static void CompileTableReference(CompilerModule cm, ValueHolster? VH, ParseNode? specFound, int exists, int blankOut, int storageMode)
    {
        var lookup = Hierarchy.Find(cm, KitHierarchy.TablelookupentryHl);
        var lookupCorr = Hierarchy.Find(cm, KitHierarchy.TablelookupcorrHl);
        if (exists != 0)
        {
            lookup = Hierarchy.Find(cm, KitHierarchy.ExiststablelookupentryHl);
            lookupCorr = Hierarchy.Find(cm, KitHierarchy.ExiststablelookupcorrHl);
        }
        var KV = cm.Kinds.KValue;
        switch (Node.NoChildren(specFound))
        {
            case 1:
                if (storageMode == ImperativeModule.CompileLvalueAsFunction)
                {
                    EmitCode.ValIname(cm, KV, lookup);
                }
                else
                {
                    LocalVariables.UsedCtLocals(cm);
                    LocalVariables.AddTableLookup(cm);
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue)
                    {
                        EmitCode.Call(cm, lookup);
                        EmitCode.Down(cm);
                    }
                    var ct0Lv = LocalVariables.FindInternal(cm, Str.Literal("ct_0"));
                    var ct0S = LocalVariables.Declare(cm, ct0Lv);
                    var ct1Lv = LocalVariables.FindInternal(cm, Str.Literal("ct_1"));
                    var ct1S = LocalVariables.Declare(cm, ct1Lv);
                    EmitCode.ValSymbol(cm, KV, ct0S);
                    CompileValues.ToCodeVal(cm, specFound!.Down);
                    EmitCode.ValSymbol(cm, KV, ct1S);
                    if (blankOut != 0) EmitCode.ValNumber(cm, 4);
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue) EmitCode.Up(cm);
                }
                break;
            case 2:
                EmitCode.ValFalse(cm);
                break;
            case 3:
                if (storageMode == ImperativeModule.CompileLvalueAsFunction)
                {
                    EmitCode.ValIname(cm, KV, lookup);
                }
                else
                {
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue)
                    {
                        EmitCode.Call(cm, lookup);
                        EmitCode.Down(cm);
                    }
                    CompileValues.ToCodeVal(cm, specFound!.Down!.Next!.Next);
                    CompileValues.ToCodeVal(cm, specFound.Down);
                    CompileValues.ToCodeVal(cm, specFound.Down.Next);
                    if (blankOut != 0) EmitCode.ValNumber(cm, 4);
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue) EmitCode.Up(cm);
                }
                break;
            case 4:
                if (storageMode == ImperativeModule.CompileLvalueAsFunction)
                {
                    EmitCode.ValIname(cm, KV, lookupCorr);
                }
                else
                {
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue)
                    {
                        EmitCode.Call(cm, lookupCorr);
                        EmitCode.Down(cm);
                    }
                    CompileValues.ToCodeVal(cm, specFound!.Down!.Next!.Next!.Next);
                    CompileValues.ToCodeVal(cm, specFound.Down);
                    CompileValues.ToCodeVal(cm, specFound.Down.Next);
                    CompileValues.ToCodeVal(cm, specFound.Down.Next.Next);
                    if (blankOut != 0) EmitCode.ValNumber(cm, 4);
                    if (storageMode != ImperativeModule.CompileLvalueAsLvalue) EmitCode.Up(cm);
                }
                break;
            default:
                InternalErrorException.Raise("TABLE REFERENCE with bad number of args", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 239);
                break;
        }
    }

    public static void InterpretStore(CompilerModule cm, TextStream? OUT, uint storageClass, Kind? left, Kind? right, int inc)
    {
        cm.Foundation.LogIf(cm.Kinds.KindCheckingDA, "Interpreting assignment of kinds %u, %u\n", left, right);
        KindConstructor? L = null, R = null;
        if (left is not null && right is not null) { L = left.Construct; R = right.Construct; }
        int form = ImperativeModule.StoreWordToWord;
        if (inc > 0) form = ImperativeModule.IncreaseByWord;
        if (inc < 0) form = ImperativeModule.DecreaseByWord;
        if (KindConstructors.UsesBlockValues(cm.Kinds, L))
        {
            if (KindConstructors.AllowWordAsPointer(cm.Kinds, L, R))
            {
                form = ImperativeModule.StoreWordToPointer;
                if (inc > 0) form = ImperativeModule.IncreaseByPointer;
                if (inc < 0) form = ImperativeModule.DecreaseByPointer;
            }
            else
            {
                form = ImperativeModule.StorePointerToPointer;
                if (inc > 0) form = ImperativeModule.IncreaseByPointer;
                if (inc < 0) form = ImperativeModule.DecreaseByPointer;
            }
        }
        StorageSchema(cm, OUT, storageClass, form, left);
    }

    public static void StorageSchema(CompilerModule cm, TextStream? OUT, uint storageClass, int kindOfStore, Kind? K)
    {
        long sc = storageClass;
        void W(string s) => cm.Foundation.WriteTo(OUT, "%s", s);
        switch (kindOfStore)
        {
            case ImperativeModule.StoreWordToWord:
                switch (sc)
                {
                    case CoreModule.LocalVariableNt: W("*=-*1 = *<2"); break;
                    case CoreModule.NonlocalVariableNt: W("*=-*1 = *<2"); break;
                    case CoreModule.TableEntryNt: W("*=-*$1(*%1,1,*<2)"); break;
                    case CoreModule.PropertyValueNt: W("*=-WriteGProperty(*|1,*<2)"); break;
                    case CoreModule.ListEntryNt: W("*=-WriteLIST_OF_TY_GetItem(*%1,*<2)"); break;
                }
                break;
            case ImperativeModule.StoreWordToPointer:
                switch (sc)
                {
                    case CoreModule.LocalVariableNt: W("*=-CastPV(*1, *#2, *2)"); break;
                    case CoreModule.NonlocalVariableNt: W("*=-CastPV(*1, *#2, *2)"); break;
                    case CoreModule.TableEntryNt: W("*=-CastPV(*$1(*%1, 5), *#2, *2)"); break;
                    case CoreModule.PropertyValueNt: W("*=-CastPV(*+1, *#2, *2)"); break;
                    case CoreModule.ListEntryNt: W("*=-CastPV(*1, *#2, *2)"); break;
                }
                break;
            case ImperativeModule.StorePointerToPointer:
                switch (sc)
                {
                    case CoreModule.LocalVariableNt: W("*=-CopyPV(*1, *<2)"); break;
                    case CoreModule.NonlocalVariableNt: W("*=-CopyPV(*1, *<2)"); break;
                    case CoreModule.TableEntryNt: W("*=-CopyPV(*$1(*%1, 5), *<2)"); break;
                    case CoreModule.PropertyValueNt: W("*=-CopyPV(*+1, *<2)"); break;
                    case CoreModule.ListEntryNt: W("*=-CopyPV(*1, *<2)"); break;
                }
                break;
            case ImperativeModule.IncreaseByWord:
            case ImperativeModule.DecreaseByWord:
                {
                    bool close = false;
                    switch (sc)
                    {
                        case CoreModule.LocalVariableNt: W("*=-*1 = "); break;
                        case CoreModule.NonlocalVariableNt: W("*=-*1 = "); break;
                        case CoreModule.TableEntryNt: W("*=-*$1(*%1,1,"); close = true; break;
                        case CoreModule.PropertyValueNt: W("*=-WriteGProperty(*|1,"); close = true; break;
                        case CoreModule.ListEntryNt: W("*=-WriteLIST_OF_TY_GetItem(*%1,"); close = true; break;
                    }
                    int operation = KindsDimensions.PlusOperation;
                    if (kindOfStore == ImperativeModule.DecreaseByWord) operation = KindsDimensions.MinusOperation;
                    CompileArithmetic.Schema(cm, OUT, K, K, operation, Str.Literal("*1"), Str.Literal("*<2"));
                    if (close) cm.Foundation.WriteTo(OUT, ")");
                    break;
                }
            case ImperativeModule.IncreaseByPointer:
                InternalErrorException.Raise("pointer value increments not implemented", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 336);
                break;
            case ImperativeModule.DecreaseByPointer:
                InternalErrorException.Raise("pointer value decrements not implemented", "inform7/imperative-module/Chapter 2/Compile Lvalues.w", 339);
                break;
        }
    }
}
