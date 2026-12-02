// Ported from Inform 7, inter/building-test: Chapter 1/Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Bytecode.Tests;

/// <summary>
/// Upstream's <c>building-test -test FILE</c>: the file holds tests introduced by
/// <c>schema</c>, <c>schema-workings</c> or <c>annotation</c> and ended by <c>end</c>,
/// and each is reported on the debugging log, which is standard output.
/// </summary>
internal sealed class BuildingUnitTests(FoundationModule f, BytecodeModule m, ParsingSchemas schemas)
{
    private const int NoIut = 0;
    private const int SchemaIut = 1;
    private const int SchemaWorkingsIut = 2;
    private const int I6AnnotationIut = 3;

    private sealed class InterUnitTest
    {
        public int ToPerform;
        public TextStream TestInput = Str.New();
    }

    public void Run(Filename F)
    {
        var dummy = InterTree.New(m);
        var IBM = InterBookmark.AtStartOfThisRepository(dummy);
        Primitives.DeclareStandardSet(dummy, IBM);
        Streams.EnableDebugging(f.StdOut);
        var formerDL = f.DebugLog;
        f.DebugLog = f.StdOut;
        var iut = new InterUnitTest { ToPerform = NoIut };
        TextFiles.Read(f, F, false, "unable to read tests file", true, TestHarvester, null, iut);
        Streams.DisableDebugging(f.StdOut);
        f.DebugLog = formerDL;
    }

    private void TestHarvester(TextStream text, TextFilePosition tfp, InterUnitTest iut)
    {
        if (Str.Eq(text, Str.Literal("schema")))
        {
            iut.ToPerform = SchemaIut;
            Str.Clear(iut.TestInput);
        }
        else if (Str.Eq(text, Str.Literal("schema-workings")))
        {
            iut.ToPerform = SchemaWorkingsIut;
            Str.Clear(iut.TestInput);
        }
        else if (Str.Eq(text, Str.Literal("annotation")))
        {
            iut.ToPerform = I6AnnotationIut;
            Str.Clear(iut.TestInput);
        }
        else if (Str.Eq(text, Str.Literal("end")))
        {
            switch (iut.ToPerform)
            {
                case SchemaWorkingsIut:
                    f.DebuggingLog.SetAspect(schemas.SchemaCompilationDetailsDA, true);
                    PerformTheSchemaTest(iut);
                    f.DebuggingLog.SetAspect(schemas.SchemaCompilationDetailsDA, false);
                    break;
                case SchemaIut:
                    PerformTheSchemaTest(iut);
                    break;
                case I6AnnotationIut:
                    PerformTheAnnotationTest(iut);
                    break;
                default:
                    f.Errors.InTextFile("unimplemented test", tfp);
                    break;
            }
            iut.ToPerform = NoIut;
        }
        else
        {
            if (iut.ToPerform == NoIut)
            {
                if (Str.Len(text) == 0) return;
                f.Errors.InTextFile("content outside of test", tfp);
            }
            else
            {
                f.WriteTo(iut.TestInput, "%S\n", text);
            }
        }
    }

    private void PerformTheSchemaTest(InterUnitTest iut)
    {
        f.Log("Test: parse schema from:\n%S\n", iut.TestInput);
        Str.TrimWhiteSpace(iut.TestInput);
        var sch = schemas.FromText(iut.TestInput,
            Provenance.AtFileAndLine(Str.Literal("hypothetical.txt"), 1));
        if (sch.NodeTree is null) f.Log("<nodeless scheme\n");
        else InterSchemas.Log(f, f.DebugLog, sch);
        f.Log("=========\n");
    }

    private void PerformTheAnnotationTest(InterUnitTest iut)
    {
        f.Log("Test: parse annotation from:\n%S\n", iut.TestInput);
        var verdict = I6Annotations.Check(iut.TestInput);
        if (verdict == -1)
        {
            f.Log("Malformed\n");
        }
        else
        {
            var A = Str.New();
            for (var i = 0; i < verdict; i++) Streams.PutC(Str.GetAt(iut.TestInput, i), A);
            for (var IA = I6Annotations.Parse(A); IA is not null; IA = IA.Next)
            {
                f.Log("Annotation: %S\n", IA.Identifier);
                if (IA.Terms is not null)
                {
                    var i = 0;
                    foreach (var term in IA.Terms)
                        f.Log("%d: %S = <%S>\n", i++, term.Key, term.Value);
                }
            }
            if (verdict < Str.Len(iut.TestInput))
            {
                f.Log("Residue: ");
                for (var i = verdict; i < Str.Len(iut.TestInput); i++)
                    f.Log("%c", Str.GetAt(iut.TestInput, i));
            }
        }
        f.Log("=========\n");
    }
}
