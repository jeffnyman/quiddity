// Ported from Inform 7, imperative module: Chapter 2/Compile Values.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public const int CompileSpecAsConstant = 1; // COMPILE_SPEC_AS_CONSTANT
    public const int CompileSpecAsValue = 2; // COMPILE_SPEC_AS_VALUE
    public const int CompileSpecAsFreshValue = 3; // COMPILE_SPEC_AS_FRESH_VALUE

    public int CompileSpecInConstantMode; // compile_spec_in_constant_mode
    public int VmNonSupportProblemIssued; // VM_non_support_problem_issued
}

public static partial class CompileValues
{
    private const string SourceFile = "inform7/imperative-module/Chapter 2/Compile Values.w";

    public static int CompilingInConstantMode(CompilerModule cm) => cm.Imperative.CompileSpecInConstantMode;

    public static void ToArrayEntryOfKind(CompilerModule cm, ParseNode? value, Kind? kWanted) =>
        ToArrayEntry(cm, CastConstant(cm, value, kWanted));

    public static void ToArrayEntry(CompilerModule cm, ParseNode? value)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        ToHolster(cm, VH, value, ImperativeModule.CompileSpecAsConstant);
        var val = Holsters.UnholsterToPair(VH);
        EmitArrays.GenericEntry(cm, val);
    }

    public static void ConstantToHolster(CompilerModule cm, ValueHolster? VH, ParseNode? value, Kind? kWanted) =>
        ToHolster(cm, VH, CastConstant(cm, value, kWanted), ImperativeModule.CompileSpecAsConstant);

    public static InterPair ConstantToPair(CompilerModule cm, ParseNode? value, Kind? kWanted)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        ConstantToHolster(cm, VH, value, kWanted);
        return Holsters.UnholsterToPair(VH);
    }

    public static InterPair ToPair(CompilerModule cm, ParseNode? spec)
    {
        var VH = Holsters.New(Holsters.InterDataVhmode);
        ToHolster(cm, VH, spec, ImperativeModule.CompileSpecAsValue);
        return Holsters.UnholsterToPair(VH);
    }

    public static void ToCodeVal(CompilerModule cm, ParseNode? value) =>
        ToCodeValInner(cm, value, null, ImperativeModule.CompileSpecAsValue);

    public static void ToCodeValOfKind(CompilerModule cm, ParseNode? value, Kind? K) =>
        ToCodeValInner(cm, value, K, ImperativeModule.CompileSpecAsValue);

    public static void ToFreshCodeValOfKind(CompilerModule cm, ParseNode? value, Kind? K) =>
        ToCodeValInner(cm, value, K, ImperativeModule.CompileSpecAsFreshValue);

    public static void ToCodeValInner(CompilerModule cm, ParseNode? value, Kind? K, int how)
    {
        int down = 0;
        if (K is not null) value = CastNonconstant(cm, value, K, ref down);
        var VH = Holsters.New(Holsters.InterValVhmode);
        ToHolster(cm, VH, value, how);
        if (down != 0) EmitCode.Up(cm);
    }

    public static void ToHolster(CompilerModule cm, ValueHolster? VH, ParseNode? value, int how)
    {
        switch (how)
        {
            case ImperativeModule.CompileSpecAsConstant:
                cm.Foundation.LogIf(ImperativeModule.ExpressionsDa, "Compiling (const): $P\n", value); break;
            case ImperativeModule.CompileSpecAsValue:
                cm.Foundation.LogIf(ImperativeModule.ExpressionsDa, "Compiling (value): $P\n", value); break;
            case ImperativeModule.CompileSpecAsFreshValue:
                cm.Foundation.LogIf(ImperativeModule.ExpressionsDa, "Compiling (fresh): $P\n", value); break;
        }
        int s = cm.Imperative.CompileSpecInConstantMode;
        cm.Imperative.CompileSpecInConstantMode = (how == ImperativeModule.CompileSpecAsConstant) ? 1 : 0;
        Streams.Indent(cm.Foundation.DebugLog);

        value = NonlocalVariables.SubstituteConstants(cm, value);
        var kFound = Specifications.ToKind(cm, value);
        NoteThatKindIsUsed(cm, kFound);
        bool madeFresh = false;
        if (how == ImperativeModule.CompileSpecAsFreshValue)
        {
            if (VH!.VhmodeWanted == Holsters.InterDataVhmode)
                InternalErrorException.Raise("must compile by reference in INTER_DATA_VHMODE", "inform7/imperative-module/Chapter 2/Compile Values.w", 155);
            var K = Specifications.ToKind(cm, value);
            if (K is not null && KindsBehaviour.UsesBlockValues(cm.Kinds, K))
            {
                EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.CopypvHl));
                EmitCode.Down(cm);
                Frames.EmitNewLocalValue(cm, K);
                madeFresh = true;
            }
        }

        if (Lvalues.IsLvalue(cm, value) != 0)
        {
            CompileLvalues.InRvalueContext(cm, VH, value);
        }
        else if (Rvalues.IsRvalue(cm, value) != 0)
        {
            CompileRvalues.Compile(cm, VH, value);
            if (VH!.VhmodeProvided == Holsters.InterDataVhmode && VH.VhmodeWanted == Holsters.InterValVhmode)
                Holsters.UnholsterToCodeVal(Emit.Tree(cm), VH);
        }
        else if (Specifications.IsCondition(cm, value) != 0)
        {
            CompileConditions.Compile(cm, VH, value);
        }

        if (madeFresh) EmitCode.Up(cm);
        Streams.Outdent(cm.Foundation.DebugLog);
        cm.Imperative.CompileSpecInConstantMode = s;
    }

    public static ParseNode? CastConstant(CompilerModule cm, ParseNode? value, Kind? kWanted)
    {
        value = NonlocalVariables.SubstituteConstants(cm, value);
        NoteThatKindIsUsed(cm, kWanted);
        value = LiteralReals.PromoteNumberIfNecessary(cm, value, kWanted);
        var kFound = Specifications.ToKind(cm, value);
        if (cm.Kinds.KUnderstanding is not null &&
            Quiddity.Kinds.Kinds.Eq(kWanted, cm.Kinds.KUnderstanding) && Quiddity.Kinds.Kinds.Eq(kFound, cm.Kinds.KText))
            AssertionsNodeAnnotations.KindOfValue.Set(value!, cm.Kinds.KUnderstanding);
        return value;
    }

    public static ParseNode? CastNonconstant(CompilerModule cm, ParseNode? value, Kind? kWanted, ref int down)
    {
        if (!Node.Is(value, (uint)CoreModule.TableEntryNt))
        {
            value = CastConstant(cm, value, kWanted);
            var kFound = Specifications.ToKind(cm, value);
            NoteThatKindIsUsed(cm, kFound);
            EmitCode.CastingCall(cm, kFound, kWanted, ref down);
        }
        return value;
    }

    public static void NoteThatKindIsUsed(CompilerModule cm, Kind? K)
    {
        if (TargetVMSupportsKind(cm, K) == 0)
        {
            if (cm.Imperative.VmNonSupportProblemIssued == 0)
            {
                cm.Imperative.VmNonSupportProblemIssued = 1;
                var pm = cm.Problems;
                StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm), new Sigil("PM_KindRequiresGlulx", SourceFile, 224));
                PM.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K);
                PM.IssueProblemSegment(pm,
                    "You wrote %1, but with the settings for this project as they are, " +
                    "I'm unable to make use of %2. (Try changing to Glulx on the Settings " +
                    "panel; that should fix it.)");
                PM.IssueProblemEnd(pm);
            }
        }
    }

    public static int TargetVMSupportsKind(CompilerModule cm, Kind? K)
    {
        var VM = Task.Vm(cm);
        if (VM is null) InternalErrorException.Raise("target VM not set yet", "inform7/imperative-module/Chapter 2/Compile Values.w", 239);
        if (KindsFloatingPoint.UsesFloatingPoint(cm.Kinds, K) && !TargetVMs.SupportsFloatingPoint(VM)) return 0;
        return 1;
    }
}
