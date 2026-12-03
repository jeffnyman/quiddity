// Ported from Inform 7, runtime module: Chapter 4/Box Quotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>box_quotation</c>.</summary>
public sealed class BoxQuotation : Allocated
{
    public InterName? FunctionIname;
    public InterName? SeenFlagIname;
    public TextStream? Content;
    public int FunctionCompiled;
}

public static partial class BoxQuotations
{
    private const string W_ = "inform7/runtime-module/Chapter 4/Box Quotations.w";

    public static void New(CompilerModule cm, ValueHolster? VH, Wording W)
    {
        var bq = cm.Foundation.Memory.Create<BoxQuotation>();
        bq.FunctionIname = Enclosures.NewIname(cm, RuntimeModule.BoxQuotationsHap, RuntimeModule.BoxQuotationFnHl);
        bq.SeenFlagIname = Enclosures.NewIname(cm, RuntimeModule.BoxQuotationsHap, RuntimeModule.BoxFlagHl);
        bq.FunctionCompiled = 0;
        bq.Content = Str.New();
        TranscodeText.BqFromWideString(cm, bq.Content, cm.Words.Lexer.WordText(Wordings.FirstWn(W)));
        if (Str.Len(bq.Content) == 0)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_EmptyQuotationBox", W_, 28),
                "a boxed quotation can't be empty",
                "though I suppose you could make it consist of just a few spaces " +
                "to get a similar effect if you really needed to.");
        var desc = Str.New();
        cm.Foundation.WriteTo(desc, "box quotation '%W'", W);
        Sequence.Queue(cm, CompilationAgent, bq, desc);
        if (VH is not null) Emit.HolsterIname(cm, VH, bq.FunctionIname);
    }

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var bq = (BoxQuotation)t!.Data!;
        var KValue = cm.Kinds.KValue;
        var save = EmitArrays.BeginWord(cm, bq.SeenFlagIname, cm.Kinds.KNumber);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.NumericEntry(cm, 0);
        EmitArrays.End(cm, save);
        save = ImperativeFunctions.Begin(cm, bq.FunctionIname);
        EmitCode.Inv(cm, Primitives.IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.EqBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, bq.SeenFlagIname);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.StoreBip);
        EmitCode.Down(cm);
        EmitCode.Reference(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, Primitives.LookupBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, bq.SeenFlagIname);
        EmitCode.ValNumber(cm, 0);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, Primitives.BoxBip);
        EmitCode.Down(cm);
        EmitCode.ValText(cm, bq.Content);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        ImperativeFunctions.End(cm, save);
    }
}
