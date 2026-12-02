using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Text;
using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;
using Quiddity.Index;
using Quiddity.Literate;

namespace Quiddity.Pipeline.Tests;

/// <summary>
/// The Vanilla code-generation strategy (final module, Chapter 2), against the oracle:
/// a C# copy of the "probe" generator in <c>Data/vanilla-probe.c</c>, which writes out
/// every call Vanilla makes to it, is run on each input with the pipeline
/// <c>read &lt;- FILE, generate probe -&gt; -</c>, and the transcript must match the one
/// recorded from the oracle (in <c>Data/vanilla</c>). The inputs are upstream's
/// <c>inter/Tests</c> General and Valid cases, six compiled kits (which Vanilla
/// cannot generate unlinked, so these test its internal errors), and the final Inter
/// of a small story (<c>Data/story</c>), compiled by the reference build's
/// <c>inform7</c> with <c>-variable *tout=story.intert</c>.
/// </summary>
public sealed class VanillaProbeTests
{
    private static readonly string VanillaData = Path.Combine(InterRunner.DataDirectory, "vanilla");

    [Theory]
    [InlineData("General", "Assim")]
    [InlineData("General", "Cons")]
    [InlineData("General", "EasyRCC")]
    [InlineData("General", "IftrueRCC")]
    [InlineData("General", "New")]
    [InlineData("General", "ObjKind")]
    [InlineData("General", "Predeclared")]
    [InlineData("General", "Prepare")]
    [InlineData("General", "Primitives")]
    [InlineData("General", "Redundancies")]
    [InlineData("General", "SimpleKind")]
    [InlineData("General", "SimpleRoutines")]
    [InlineData("Valid", "externing")]
    [InlineData("Valid", "labelling")]
    [InlineData("Valid", "linkage")]
    [InlineData("Valid", "list")]
    [InlineData("Valid", "misc")]
    [InlineData("Valid", "nesting")]
    [InlineData("Valid", "packages")]
    [InlineData("Valid", "predec")]
    [InlineData("Valid", "typedfunction")]
    [InlineData("Valid", "typedstruct")]
    public void InterTestCase(string group, string name)
    {
        var dir = Path.Combine(InterRunner.GoldenMaster, "inter", group);
        Check(dir, name + ".intert", InterRunner.ReadText(Path.Combine(VanillaData, name + ".txt")));
    }

    /// <summary>Real literals, converted to single precision (<c>Data/vanilla/reals.intert</c>, made for this test).</summary>
    [Fact]
    public void Reals() =>
        Check(VanillaData, "reals.intert", InterRunner.ReadText(Path.Combine(VanillaData, "reals.txt")));

    [Theory]
    [InlineData("Architecture32Kit")]
    [InlineData("BasicInformKit")]
    [InlineData("CommandParserKit")]
    [InlineData("DialogueKit")]
    [InlineData("EnglishLanguageKit")]
    [InlineData("WorldModelKit")]
    public void Kit(string name)
    {
        var dir = Path.Combine(InterRunner.RepositoryRoot, "tests", "Quiddity.Bytecode.Tests", "Data", "constructs", "kits");
        var leaf = name + "-arch-32d";
        Check(dir, leaf + ".interb", InterRunner.ReadText(Path.Combine(VanillaData, leaf + ".txt")));
    }

    [Fact]
    public void Story()
    {
        var scratch = InterRunner.ScratchDirectory();
        File.WriteAllBytes(Path.Combine(scratch, "story.intert"),
            Gunzip(Path.Combine(InterRunner.DataDirectory, "story", "story.intert.gz")));
        Check(scratch, "story.intert",
            Encoding.UTF8.GetString(Gunzip(Path.Combine(VanillaData, "story.txt.gz"))));
    }

    /// <summary>
    /// The inventory generator, on the story's Inter, for the whole tree and for one
    /// package, compared with the reference build's <c>inter</c> (run with
    /// <c>-pipeline-text 'read &lt;- story.intert, generate [/main/BasicInformKit] inventory -&gt; -'</c>).
    /// </summary>
    [Theory]
    [InlineData("", "inventory.txt")]
    [InlineData("/main/BasicInformKit ", "inventory-basicinformkit.txt")]
    public void StoryInventory(string package, string expected)
    {
        var scratch = InterRunner.ScratchDirectory();
        var story = Path.Combine(scratch, "story.intert");
        File.WriteAllBytes(story, Gunzip(Path.Combine(InterRunner.DataDirectory, "story", "story.intert.gz")));
        var (exit, output) = InterRunner.Run("-pipeline-text",
            "read <- " + InterRunner.Slashed(story) + ", generate " + package + "inventory -> -");
        Assert.Equal(0, exit);
        Assert.Equal(InterRunner.ReadText(Path.Combine(InterRunner.DataDirectory, "story", expected)), output);
    }

    private static byte[] Gunzip(string path)
    {
        using var input = new GZipStream(File.OpenRead(path), CompressionMode.Decompress);
        using var output = new MemoryStream();
        input.CopyTo(output);
        return output.ToArray();
    }

    private static void Check(string directory, string leaf, string expected)
    {
        var actual = InterRunner.Normalised(Run(InterRunner.Slashed(Path.Combine(directory, leaf))), directory, "");
        if (expected != actual)
        {
            // Report the first differing line, since the transcripts can be long.
            var e = expected.Split('\n');
            var a = actual.Split('\n');
            for (var i = 0; i < Math.Min(e.Length, a.Length); i++)
                Assert.True(e[i] == a[i], $"line {i + 1} differs:\nexpected: {e[i]}\nactual:   {a[i]}");
            Assert.Equal(e.Length, a.Length);
        }
    }

    /// <summary>Does what the probe's <c>main</c> does, writing to one stream for output and errors.</summary>
    private static string Run(string file)
    {
        var output = Streams.NewInMemory();
        var f = new FoundationModule(output, output, InterTool.InterTool.Identity) { PlatformName = "linux" };
        try
        {
            var literate = new LiterateModule(f);
            var arch = new ArchModule(f);
            var bytecode = new BytecodeModule(f);
            var building = new BuildingModule(bytecode);
            var pipeline = new PipelineModule(building, arch, literate);
            var final = new FinalModule(pipeline);
            _ = new IndexModule(pipeline);
            pipeline.SetArchitecture(Str.Literal("32d"));

            Generators.MakeAll(final);
            ProbeGenerator.Create(final);

            var D = ParsingPipelines.BasicDictionary(null);
            Str.Copy(Dictionaries.CreateText(D, Str.Literal("*in")), Str.NewFromWideString(file));
            var SS = ParsingPipelines.FromText(pipeline, Str.Literal("read <- *in, generate probe -> -"), D);
            RunningPipelines.Run(null, SS, InterTree.New(bytecode), null, [], null, false);
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            f.ExitCodeFor(e);
        }
        f.End();
        return Encoding.UTF8.GetString(Streams.AsUtf8String(output));
    }

    /// <summary>The C# copy of the generator in <c>Data/vanilla-probe.c</c>: see the comments there.</summary>
    private static class ProbeGenerator
    {
        private static FoundationModule F(CodeGeneration gen) => gen.Module.Foundation;

        private static void W(CodeGeneration gen, string format, params object?[] args) =>
            F(gen).WriteTo(CodeGen.Current(gen), format, args);

        public static void Create(FinalModule m)
        {
            var probe = Generators.New(m, "probe");
            probe.BeginGeneration = Begin;
            probe.EndGeneration = End;
            probe.OfferPragma = (_, gen, _, tag, content) => W(gen, "pragma %S: %S\n", tag, content);
            probe.PredeclareFunction = (_, gen, vf) => W(gen, "predeclare %S\n", vf.Identifier);
            probe.NewAction = (_, gen, name, trueAction, N) => W(gen, "action %S true=%d N=%d\n", name, trueAction, N);
            probe.PseudoObject = (_, gen, name) => W(gen, "pseudo-object %S\n", name);
            probe.DeclareFunction = DeclareFunction;
            probe.BeginArray = BeginArray;
            probe.ArrayEntry = (_, gen, entry, format) => W(gen, "  entry %S (%d)\n", entry, format);
            probe.EndArray = (_, gen, format, zeroCount, saved) =>
            {
                W(gen, "end array %d %d\n", format, zeroCount);
                if (saved is not null) CodeGen.Deselect(gen, saved.Value);
            };
            probe.DeclareConstant = (_, gen, constS, form, val) =>
            {
                W(gen, "constant %S form=%d = ", InterSymbol.Trans(constS), form);
                VanillaConstants.DefinitionValue(gen, form, constS, val);
                W(gen, "\n");
            };
            probe.WordToByte = (_, gen, toWrite, val, b) => F(gen).WriteTo(toWrite, "byte%d(%S)", b, val);
            probe.PlaceLabel = (_, gen, label) => W(gen, "label %S;\n", label);
            probe.EvaluateLabel = (_, gen, label) => W(gen, "@%S", label);
            probe.PlaceProvenance = (_, gen, loc) => W(gen, "provenance %S, %d\n", loc.TextualFilename, loc.LineNumber);
            probe.InvokePrimitive = (_, gen, prim, P, voidContext) =>
                Invoke(gen, InterSymbol.Identifier(prim), null, P, voidContext);
            probe.InvokeFunction = (_, gen, P, vf, voidContext) => Invoke(gen, vf.Identifier, vf, P, voidContext);
            probe.InvokeOpcode = InvokeOpcode;
            probe.AssemblyMarker = (_, gen, marker) => W(gen, "<marker %d>", marker);
            probe.MangleIdentifier = (gtr, OUT, identifier) => gtr.Module.Foundation.WriteTo(OUT, "~%S", identifier);
            probe.DeclareProperty = DeclareProperty;
            probe.DeclareVariables = (_, gen, L) =>
            {
                W(gen, "variables:");
                foreach (var S in L) W(gen, " %S", InterSymbol.Trans(S));
                W(gen, "\n");
            };
            probe.EvaluateVariable = (_, gen, var, asReference) =>
                W(gen, "%s%S", asReference ? "&" : "", InterSymbol.Trans(var));
            probe.DeclareKind = (_, gen, kindS, saved) =>
            {
                if (saved is not null) saved.Value = CodeGen.SelectLayered(gen, 2, 20);
                W(gen, "kind %S weak=%d of-object=%d with-properties=%d\n", InterSymbol.Trans(kindS),
                    VanillaObjects.WeakId(kindS), VanillaObjects.IsKindOfObject(gen, kindS),
                    VanillaObjects.ValueKindWithProperties(gen, kindS));
            };
            probe.EndKind = (_, gen, kindS, saved) =>
            {
                W(gen, "end kind %S\n", InterSymbol.Trans(kindS));
                CodeGen.Deselect(gen, saved);
            };
            probe.DeclareInstance = (_, gen, instS, kindS, enumeration, saved) =>
            {
                if (saved is not null) saved.Value = CodeGen.SelectLayered(gen, 2, 5);
                W(gen, "instance %S of %S enumeration=%d depth=%d\n", InterSymbol.Trans(instS),
                    InterSymbol.Trans(kindS), enumeration, VanillaObjects.SpatialDepth(instS));
            };
            probe.EndInstance = (_, gen, instS, _, saved) =>
            {
                W(gen, "end instance %S\n", InterSymbol.Trans(instS));
                CodeGen.Deselect(gen, saved);
            };
            probe.AssignProperty = (_, gen, prop, val, X) =>
            {
                W(gen, "  with %S = ", InterSymbol.Trans(prop));
                CodeGen.Pair(gen, X, val);
                W(gen, "\n");
            };
            probe.AssignProperties = (_, gen, kind, prop, array) =>
                W(gen, "  properties %S.%S = %S\n", InterSymbol.Trans(kind), InterSymbol.Trans(prop), array);
            probe.CompileDictionaryWord = (_, gen, S, pluralise) =>
            {
                var dw = VanillaIF.TextToNounDword(gen, S, pluralise);
                W(gen, "'%S'%s=%S", S, pluralise ? "//p" : "", dw.Identifier);
            };
            probe.CompileLiteralNumber = (_, gen, val, hexMode) =>
            {
                if (hexMode) W(gen, "$%x", val);
                else W(gen, "%d", val);
            };
            probe.CompileLiteralReal = (_, gen, textual) =>
            {
                var n = VanillaConstants.TextualRealToUint32(F(gen), textual);
                W(gen, "real(%S=$%08x)", textual, n);
            };
            probe.CompileLiteralSymbol = (_, gen, aliased) => W(gen, "%S", InterSymbol.Trans(aliased));
            probe.CompileLiteralText = (_, gen, S, escapeMode) =>
                W(gen, "\"%S\"/%d/%d", S, escapeMode, gen.LiteralTextMode);
        }

        private static bool Begin(CodeGenerator gtr, CodeGeneration gen)
        {
            CodeGen.CreateSegments(gen, null, [1, 2, -1]);
            CodeGen.Select(gen, 1);
            W(gen, "BEGIN generation for VM %d\n", gen.ForVM is not null ? 1 : 0);
            return false;
        }

        private static bool End(CodeGenerator gtr, CodeGeneration gen)
        {
            W(gen, "END random=%d resolution=%d actions=%d/%d dwords=%d verbs=%d\n",
                gen.DefinesRandom, gen.DictionaryResolution, gen.TrueActionCount,
                gen.FakeActionCount, gen.DwordCount, gen.VerbCount);
            VanillaIF.CompileDictionaryTable(gen);
            VanillaIF.CompileVerbTable(gen);
            VanillaIF.CompileActionsTable(gen);
            return false;
        }

        private static void DeclareFunction(CodeGenerator gtr, CodeGeneration gen, VanillaFunction vf)
        {
            var OUT = CodeGen.Current(gen);
            var f = F(gen);
            f.WriteTo(OUT, "function %S (", vf.Identifier);
            foreach (var L in vf.Locals) f.WriteTo(OUT, " %S", L);
            f.WriteTo(OUT, " ) varargs=%d max=%d formal=%d syntax='%S' synopsis='",
                vf.TakesVariableArguments, vf.MaxArity, vf.FormalArity, vf.PhraseSyntax);
            VanillaFunctions.SyntaxSynopsis(OUT, vf);
            f.WriteTo(OUT, "'\n{\n");
            Vanilla.Node(gen, vf.FunctionBody);
            W(gen, "\n}\n");
        }

        private static bool BeginArray(CodeGenerator gtr, CodeGeneration gen, TextStream? arrayName,
            InterSymbol? arrayS, InterTreeNode? P, int format, int zeroCount, StrongBox<SegmentationPos>? saved)
        {
            W(gen, "array %S symbol=%S format=%d zero_count=%d saved=%d\n", arrayName,
                arrayS is not null ? InterSymbol.Identifier(arrayS) : null, format, zeroCount, saved is not null);
            if (P is not null && ConstantInstruction.ListFormat(P) == ConstantInstruction.ConstListFormatGrammar)
            {
                if (saved is not null) saved.Value = CodeGen.Select(gen, 2);
                VanillaIF.VerbGrammar(gtr, gen, arrayS, P);
                return false;
            }
            if (saved is not null) saved.Value = CodeGen.SelectLayered(gen, 1, 2);
            return true;
        }

        private static void Invoke(CodeGeneration gen, TextStream? name, VanillaFunction? vf, InterTreeNode P,
            bool voidContext)
        {
            if (vf is null) W(gen, "%S(", name);
            else W(gen, "call %S[%d](", name, vf.MaxArity);
            var n = 0;
            foreach (var C in InterTree.Children(P))
            {
                if (n++ > 0) W(gen, ", ");
                Vanilla.Node(gen, C);
            }
            W(gen, ")");
            if (voidContext) W(gen, ";\n");
        }

        private static void InvokeOpcode(CodeGenerator gtr, CodeGeneration gen, TextStream? opcode, int operandCount,
            InterTreeNode[] operands, InterTreeNode? label, int labelSense)
        {
            W(gen, "%S", opcode);
            for (var i = 0; i < operandCount; i++)
            {
                W(gen, " [");
                Vanilla.Node(gen, operands[i]);
                W(gen, "]");
            }
            if (label is not null)
            {
                W(gen, " ?%d ", labelSense);
                Vanilla.Node(gen, label);
            }
            W(gen, ";\n");
        }

        private static void DeclareProperty(CodeGenerator gtr, CodeGeneration gen, InterSymbol prop,
            List<InterSymbol> allForms)
        {
            W(gen, "property %S inner=%S either-or=%d of-values=%d forms:", InterSymbol.Identifier(prop),
                VanillaObjects.InnerPropertyName(gen, prop), VanillaObjects.IsEitherOrProperty(prop),
                VanillaObjects.IsPropertyOfValues(gen, prop));
            foreach (var S in allForms) W(gen, " %S", InterSymbol.Identifier(S));
            W(gen, "\n");
            Generators.ArrayEntry(gen, Str.Literal("first"), Generators.WordArrayFormat);
            Generators.ArrayEntry(gen, Str.Literal("second"), Generators.WordArrayFormat);
        }
    }
}
