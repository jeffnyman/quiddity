// Ported from Inform 7, imperative module: Chapter 3/Functions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>function_under_compilation</c>.</summary>
public sealed class FunctionUnderCompilation
{
    public IdBody? FromIdb;
    public StackFrame? FunctionStackFrame;
    public int CurrentlyCompilingNnp;
    public InterPackage? IntoPackage;
    public InterName? CurrentlyCompilingIname;
    public List<LabelNamespace>? LabelNamespaces;
}

public sealed partial class ImperativeModule
{
    public int FunctionCompilationIsHappeningNow; // function_compilation_is_happening_now
    public FunctionUnderCompilation CurrentFunction = new(); // current_function
}

public static partial class ImperativeFunctions
{
    private const string SourceFile = "inform7/imperative-module/Chapter 3/Functions.w";

    public static PackagingState Begin(CompilerModule cm, InterName? iname) =>
        BeginFromIdb(cm, iname, null, null);

    public static PackagingState BeginFramed(CompilerModule cm, InterName? iname, StackFrame? frame) =>
        BeginFromIdb(cm, iname, frame, null);

    public static int AFunctionIsBeingCompiled(CompilerModule cm) => cm.Imperative.FunctionCompilationIsHappeningNow;

    public static IdBody? DefnBeingCompiled(CompilerModule cm) =>
        cm.Imperative.FunctionCompilationIsHappeningNow != 0 ? cm.Imperative.CurrentFunction.FromIdb : null;

    public static ParseNode? LineBeingCompiled(CompilerModule cm) =>
        cm.Imperative.FunctionCompilationIsHappeningNow != 0 ? cm.Syntax.CurrentSentence : null;

    public static InterPackage? PackageBeingCompiled(CompilerModule cm) =>
        cm.Imperative.FunctionCompilationIsHappeningNow != 0 ? cm.Imperative.CurrentFunction.IntoPackage : null;

    public static List<LabelNamespace>? CurrentLabelNamespaces(CompilerModule cm)
    {
        var im = cm.Imperative;
        if (im.FunctionCompilationIsHappeningNow != 0)
        {
            if (im.CurrentFunction.FromIdb is not null)
                return im.CurrentFunction.FromIdb.CompilationData.LabelNamespaces;
            return im.CurrentFunction.LabelNamespaces;
        }
        return null;
    }

    public static PackagingState BeginFromIdb(CompilerModule cm, InterName? iname, StackFrame? frame, IdBody? idb)
    {
        var im = cm.Imperative;
        var cf = im.CurrentFunction;
        if (iname is null) InternalErrorException.Raise("no iname for function", "inform7/imperative-module/Chapter 3/Functions.w", 93);
        if (im.FunctionCompilationIsHappeningNow != 0)
            InternalErrorException.Raise("functions cannot be compiled simultaneously", "inform7/imperative-module/Chapter 3/Functions.w", 95);
        im.FunctionCompilationIsHappeningNow = 1;

        if (frame is null)
        {
            frame = Frames.NewNonphrasal(cm);
            cf.CurrentlyCompilingNnp = 1;
        }
        else
        {
            cf.CurrentlyCompilingNnp = 0;
        }
        cf.FunctionStackFrame = frame;
        cf.IntoPackage = Produce.FunctionBody(Emit.Tree(cm), out var save, iname!);
        cf.CurrentlyCompilingIname = iname;
        cf.FromIdb = idb;
        if (idb is not null)
        {
            JumpLabels.RestartCounters(cm, idb);
            cf.LabelNamespaces = null;
        }
        else
        {
            cf.LabelNamespaces = new List<LabelNamespace>();
        }
        Frames.MakeCurrent(cm, frame);
        CodeBlocks.BeginCodeBlocks(cm);
        LocalVariableSlates.DeclareAll(cm, frame);
        return save;
    }

    public static void End(CompilerModule cm, PackagingState save)
    {
        var im = cm.Imperative;
        var cf = im.CurrentFunction;
        if (im.FunctionCompilationIsHappeningNow == 0)
            InternalErrorException.Raise("function compilation has not started, so cannot end", "inform7/imperative-module/Chapter 3/Functions.w", 178);

        var frame = cf.FunctionStackFrame!;
        InterName? kernelName = null;
        var publicName = cf.CurrentlyCompilingIname;
        if (Frames.UsesLocalBlockValues(cm, frame) != 0 ||
            KindsBehaviour.UsesBlockValues(cm.Kinds, frame.KindReturned) ||
            frame.NoFormalParametersNeeded > 0)
            kernelName = FunctionKernel(cm, Emit.Tree(cm), publicName);

        var fKind = Frames.DeducedFunctionKind(cm, frame);

        int needed = LocalVariableSlates.Size(cm, frame);
        if (kernelName is not null) needed++;
        if (!TargetVMs.AllowThisManyLocals(Task.Vm(cm), needed))
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TooManyLocals", SourceFile, 297),
                "there are too many temporarily-named values in this phrase",
                "which may be a sign that it is complicated enough to need breaking up " +
                "into smaller phrases making use of each other. " +
                "The limit is 15 at a time for a Z-machine project (see the Settings) " +
                "and 256 at a time for Glulx. That has to include both values created in the " +
                "declaration of a phrase (e.g. the 'N' in 'To deduct (N - a number) points: " +
                "...', or the 'watcher' in 'Instead of taking something in the presence of " +
                "a man (called the watcher): ...'), and also values created with 'let' or " +
                "'repeat' (each 'repeat' loop claiming two such values) - not to mention " +
                "one or two values occasionally needed to work with Tables. Because of all " +
                "this, it's best to keep the complexity to a minimum within any single phrase.");

        LocalVariableSlates.DeclareAll(cm, frame);
        Produce.EndFunctionBody(Emit.Tree(cm));

        if (kernelName is not null) CompileOuterShell(cm, frame, kernelName, publicName!, fKind);

        CodeBlocks.EndCodeBlocks(cm);
        if (cf.CurrentlyCompilingNnp != 0) Frames.RemoveNonphraseStackFrame(cm);
        Frames.RemoveCurrent(cm);
        Packaging.Exit(Emit.Tree(cm), save);
        JumpLabels.CompileNecessaryStorage(cm);

        im.FunctionCompilationIsHappeningNow = 0;
        cf.CurrentlyCompilingNnp = 0;
        cf.FunctionStackFrame = null;
        cf.IntoPackage = null;
        cf.CurrentlyCompilingIname = null;
        cf.FromIdb = null;
    }

    private static void CompileOuterShell(CompilerModule cm, StackFrame frame, InterName kernelName,
        InterName publicName, Kind? fKind)
    {
        var I = Emit.Tree(cm);
        var KNumber = cm.Kinds.KNumber;
        bool returnsBlockValue = KindsBehaviour.UsesBlockValues(cm.Kinds, frame.KindReturned);
        var kernelS = InterNames.ToSymbol(kernelName);
        var publicS = InterNames.ToSymbol(publicName);
        var kernelPackage = PackageInstruction.Which(publicS);
        PackageInstruction.SetNameSymbol(kernelPackage, kernelS);
        PackageInstruction.SetDataType(kernelPackage, InterTypes.Unchecked());

        var shellPackage = Produce.FunctionBody(I, publicName);
        InterSymbol? rvSymbol = null;

        if (returnsBlockValue)
            rvSymbol = Produce.Local(I, KNumber, Str.Literal("BRV"), Str.Literal("block return value"));
        LocalVariableSlates.DeclareAllParameters(cm, frame);
        if (!returnsBlockValue)
            rvSymbol = Produce.Local(I, KNumber, Str.Literal("RV"), Str.Literal("return value"));

        Frames.CompileLbvSetup(cm, frame);
        for (int i = 0; i < frame.NoFormalParametersNeeded; i++)
        {
            var nlv = TemporaryVariables.FormalParameter(cm, i);
            EmitCode.Push(cm, RTVariables.Iname(cm, nlv));
        }

        if (returnsBlockValue)
        {
            var iname = Hierarchy.Find(cm, KitHierarchy.CopypvHl);
            EmitCode.Call(cm, iname);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KNumber, rvSymbol);
            EmitCode.Call(cm, kernelName);
            EmitCode.Down(cm);
            LocalVariableSlates.EmitAllParameters(cm, frame);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Inv(cm, Primitives.StoreBip);
            EmitCode.Down(cm);
            EmitCode.RefSymbol(cm, cm.Kinds.KValue, rvSymbol);
            EmitCode.Call(cm, kernelName);
            EmitCode.Down(cm);
            LocalVariableSlates.EmitAllParameters(cm, frame);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }

        for (int i = frame.NoFormalParametersNeeded - 1; i >= 0; i--)
        {
            var nlv = TemporaryVariables.FormalParameter(cm, i);
            EmitCode.Pull(cm, RTVariables.Iname(cm, nlv));
        }
        Frames.CompileLbvTeardown(cm, frame);

        EmitCode.Inv(cm, Primitives.ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, rvSymbol);
        EmitCode.Up(cm);
        Produce.EndFunctionBody(I);

        PackageInstruction.SetNameSymbol(shellPackage, publicS);
        PackageInstruction.SetDataType(shellPackage, Produce.KindToType(I, fKind));
    }

    public static InterName? FunctionKernel(CompilerModule cm, InterTree? I, InterName? publicName)
    {
        if (!Packaging.HousedInFunction(I!, publicName))
            InternalErrorException.Raise("routine not housed in function", "inform7/imperative-module/Chapter 3/Functions.w", 315);
        var P = InterNames.Location(publicName);
        var kernelName = Packaging.MakeInameWithin(P, Str.Literal("kernel"));
        InterNames.SetFlag(kernelName, InterSymbol.MakeNameUniqueIsymf);
        return kernelName;
    }
}
