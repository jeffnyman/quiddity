// Ported from Inform 7, inter/pipeline-module: Chapter 2/Pipeline Errors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// Errors in parsing or running pipelines (upstream's <c>PipelineErrors::</c>). Upstream
/// issues them as problem messages when the core module is present; here that is the
/// hook <see cref="PipelineModule.SyntaxProblem"/> or
/// <see cref="PipelineModule.ExecutionProblem"/>, and without it they are errors
/// against the pipeline file, or fatal errors, as in the <c>inter</c> tool.
/// </summary>
public static class PipelineErrors
{
    public static void Syntax(PipelineModule m, TextFilePosition? tfp, TextStream? syntax, string erm)
    {
        if (m.SyntaxProblem is { } problem)
        {
            var full = Str.New();
            m.Foundation.WriteTo(full, "%s", erm);
            problem(tfp, syntax, erm, full);
            return;
        }
        m.Foundation.Errors.InTextFile(erm, tfp);
    }

    public static void SyntaxWith(PipelineModule m, TextFilePosition? tfp, TextStream? syntax, string erm,
        TextStream? quoted)
    {
        var full = Str.New();
        m.Foundation.WriteTo(full, erm, quoted);
        if (m.SyntaxProblem is { } problem)
        {
            problem(tfp, syntax, erm, full);
            return;
        }
        m.Foundation.Errors.InTextFileS(full, tfp);
    }

    public static void Error(PipelineModule m, PipelineStep? step, string erm)
    {
        if (m.ExecutionProblem is { } problem)
        {
            var full = Str.New();
            m.Foundation.WriteTo(full, "%s", erm);
            problem(step, erm, full);
            return;
        }
        m.Foundation.Errors.Fatal(erm);
    }

    public static void ErrorWith(PipelineModule m, PipelineStep? step, string erm, TextStream? quoted)
    {
        if (m.ExecutionProblem is { } problem)
        {
            var full = Str.New();
            m.Foundation.WriteTo(full, erm, quoted);
            problem(step, erm, full);
            return;
        }
        m.Foundation.Errors.FatalWithText(erm, quoted);
    }
}
