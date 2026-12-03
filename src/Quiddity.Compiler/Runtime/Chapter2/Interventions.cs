// Ported from Inform 7, runtime module: Chapter 2/Interventions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// Inform 6 inclusions in the source text, made into Inter insertions
/// (upstream's <c>Interventions::</c>).
/// </summary>
public static partial class Interventions
{
    public static void MakeAll(CompilerModule cm)
    {
        foreach (var sti in cm.Foundation.Memory.LoopOver<SourceTextIntervention>())
            if (sti.InfsToIncludeWith is null)
            {
                cm.Syntax.CurrentSentence = sti.WhereMade;
                Emit.Intervention(cm, ExpandBracketPlus(cm, sti.Matter), sti.Replacing);
            }
    }

    public static void MakeForSubject(CompilerModule cm, InterName? iname, InferenceSubject? infs)
    {
        foreach (var sti in cm.Foundation.Memory.LoopOver<SourceTextIntervention>())
            if (sti.InfsToIncludeWith == infs)
            {
                cm.Syntax.CurrentSentence = sti.WhereMade;
                Emit.Append(cm, iname, ExpandBracketPlus(cm, sti.Matter));
            }
    }

    /// <summary>
    /// Expands <c>(+ ... +)</c> notations in Inform 6 matter, and rejects any
    /// <c>{-command}</c> notation other than a <c>{-!...}</c> comment.
    /// </summary>
    public static TextStream? ExpandBracketPlus(CompilerModule cm, TextStream? S)
    {
        var OUT = Str.New();
        int col = 1, sfp = 0;
        uint cr;
        var command = Str.New();
        var argument = Str.New();
        do
        {
            Str.Clear(command);
            Str.Clear(argument);
            cr = Next();
        NewCharacter:
            if (cr == TextFiles.EndOfFile) break;
            if (cr == '{')
            {
                cr = Next();
                if (cr == '-')
                {
                    Str.Clear(command);
                    Str.Clear(argument);
                    var comMode = true;
                    while (true)
                    {
                        cr = Next();
                        if (cr == '}' || cr == TextFiles.EndOfFile) break;
                        if (cr == ':' && comMode) { comMode = false; continue; }
                        if (comMode) Streams.PutC(cr, command);
                        else Streams.PutC(cr, argument);
                    }
                    if (Str.GetFirstChar(command) == '!') continue;
                    cm.Foundation.Log("command: <%S> argument: <%S>\n", command, argument);
                    Quiddity.Problems.Problems.QuoteStream(cm.Problems, 1, command);
                    StandardProblems.UnlocatedProblem(cm.Problems, Task.SyntaxTree(cm),
                        new Sigil("PM_TemplateError", "inform7/runtime-module/Chapter 2/Interventions.w", 173),
                        "In an explicit Inform 6 code insertion, I recognise a few special " +
                        "notations in the form '{-command}'. This time, though, the unknown notation " +
                        "{-%1} has been used, and this is an error. (It seems very unlikely indeed " +
                        "that this could be legal Inform 6 which I'm misreading, but if so, try " +
                        "adjusting the spacing to make this problem message go away.)");
                    continue;
                }
                else
                {
                    Streams.PutC('{', OUT);
                    goto NewCharacter;
                }
            }
            if (cr == '(')
            {
                cr = Next();
                if (cr == '+')
                {
                    var i7Exp = Str.New();
                    while (true)
                    {
                        cr = Next();
                        if (cr == TextFiles.EndOfFile) break;
                        if (cr == ')' && Str.GetLastChar(i7Exp) == '+')
                        {
                            Str.DeleteLastCharacter(i7Exp);
                            break;
                        }
                        Streams.PutC(cr, i7Exp);
                    }
                    var W = cm.Words.Feeds.FeedText(i7Exp);
                    CSIInline.EvalBracketPlusToText(cm, OUT, W);
                    continue;
                }
                else
                {
                    Streams.PutC('(', OUT);
                    goto NewCharacter;
                }
            }
            Streams.PutC(cr, OUT);
        } while (cr != TextFiles.EndOfFile);
        return OUT;

        uint Next()
        {
            var c = Str.GetAt(S, sfp);
            if (c == 0) c = TextFiles.EndOfFile; else sfp++;
            col++;
            if (c == 10 || c == 13) col = 0;
            return c;
        }
    }
}
