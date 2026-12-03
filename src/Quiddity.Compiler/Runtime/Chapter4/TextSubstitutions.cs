// Ported from Inform 7, runtime module: Chapter 4/Text Substitutions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>text_substitution</c>.</summary>
public sealed class TextSubstitution : Allocated
{
    public Wording UnsubstitutedText;
    public int TrDoneAlready;
    public ParseNode? SentenceUsingThis;
    public ParseNode? OwningPoint;
    public int LocalNamesExistedAtUsageTime;
    public StackFrame? UsingFrame;
    public InterName? TsValueIname;
    public InterName? TsFunctionIname;
    public Rule? RespondingToRule;
    public int RespondingToMarker;
}

public sealed partial class RuntimeModule
{
    public int CompilingTextRoutinesMode; // compiling_text_routines_mode
    public TextSubstitution? CurrentTsBeingCompiled; // current_ts_being_compiled
    public int ItIsNotWorthAdding; // it_is_not_worth_adding
}

public static partial class TextSubstitutions
{
    public static void CompileValue(CompilerModule cm, InterName? at, InterName? fn, int makesLocalReferences) =>
        throw Seam.NotPorted("TextSubstitutions__compile_value");

    public static void TextSubstitutionCue(CompilerModule cm, ValueHolster? VH, Wording W) =>
        throw Seam.NotPorted("TextSubstitutions__text_substitution_cue");

    public static InterName? ValueIname(CompilerModule cm, TextSubstitution? ts) =>
        throw Seam.NotPorted("TextSubstitutions__value_iname");

    public static InterName? FunctionIname(CompilerModule cm, TextSubstitution? ts) =>
        throw Seam.NotPorted("TextSubstitutions__function_iname");

    public static TextSubstitution? NewTextSubstitution(CompilerModule cm, Wording W, StackFrame? frame, Rule? R, int marker) =>
        throw Seam.NotPorted("TextSubstitutions__new_text_substitution");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t) =>
        throw Seam.NotPorted("TextSubstitutions__compilation_agent");

    public static int CurrentlyCompiling(CompilerModule cm) =>
        throw Seam.NotPorted("TextSubstitutions__currently_compiling");

    public static int CompileFunction(CompilerModule cm, TextSubstitution? ts) =>
        throw Seam.NotPorted("TextSubstitutions__compile_function");

    public static int IsItWorthAdding(CompilerModule cm) =>
        throw Seam.NotPorted("TextSubstitutions__is_it_worth_adding");

    public static void ItIsWorthAdding(CompilerModule cm) =>
        throw Seam.NotPorted("TextSubstitutions__it_is_worth_adding");

    public static void ItIsNotWorthAdding(CompilerModule cm) =>
        throw Seam.NotPorted("TextSubstitutions__it_is_not_worth_adding");

    public static void AppendTextSubstitutionProviso(CompilerModule cm)
    {
        var rm = cm.Runtime;
        if (rm.ItIsNotWorthAdding != 0) return;
        if (rm.CompilingTextRoutinesMode == 0) return;
        if (rm.CurrentTsBeingCompiled is not null && rm.CurrentTsBeingCompiled.LocalNamesExistedAtUsageTime != 0)
        {
            Frames.Log(cm, Frames.CurrentStackFrame(cm));
            Quiddity.Problems.Problems.QuoteWording(cm.Problems, 9, rm.CurrentTsBeingCompiled.UnsubstitutedText);
            Quiddity.Problems.Problems.IssueProblemSegment(cm.Problems,
                " %PIt may be worth adding that this problem arose in text " +
                "which both contains substitutions and is also being used as " +
                "a value - being put into a variable, or used as one of the " +
                "ingredients in a phrase other than 'say'. Because that means " +
                "it needs to be used in places outside its immediate context, " +
                "it is not allowed to refer to any 'let' values or phrase " +
                "options - those are temporary things, long gone by the time it " +
                "would need to be printed.");
        }
    }
}
