// Ported from Inform 7, inter: Chapter 1/Main.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Arch;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Final;
using Quiddity.Foundation;
using Quiddity.Index;
using Quiddity.Literate;
using Quiddity.Pipeline;

namespace Quiddity.InterTool;

/// <summary>
/// The <c>inter</c> tool: a command-line interface for building kits, running
/// pipelines of code-generation stages, and verifying and transcoding Inter. One
/// object is one run of the tool (upstream's globals in <c>Main.w</c>), so a run can
/// be made in-process, as the tests do, with any foundation streams.
/// </summary>
public sealed class InterTool
{
    /// <summary>What the tool says about itself: its name in messages, and its <c>-version</c>.</summary>
    public static readonly ToolIdentity Identity = new("inter", "inter", "1", "Axion", "");

    private const int PipelineClsw = 7;
    private const int PipelineFileClsw = 8;
    private const int PipelineVariableClsw = 9;
    private const int DomainClsw = 10;
    private const int ArchitectureClsw = 11;
    private const int BuildKitClsw = 12;
    private const int InternalClsw = 13;
    private const int ConstructsClsw = 14;
    private const int AnnotationsClsw = 15;
    private const int PrimitivesClsw = 16;
    private const int FormatClsw = 17;
    private const int OClsw = 18;
    private const int TraceClsw = 19;

    private readonly FoundationModule f;
    private BytecodeModule bytecode = null!;
    private PipelineModule pipeline = null!;

    // Settings variables, set at the command line
    private Pathname? pathToInter;
    private Pathname? kitToBuild;
    private Pathname? domainPath;
    private readonly List<Filename> interFileList = [];
    private Filename? outputFile;
    private Dict pipelineVars = null!;
    private Filename? pipelineAsFile;
    private TextStream? pipelineAsText;
    private Pathname? internalPath;
    private TextStream? outputFormat;
    private bool tracing;

    private InterTool(FoundationModule f, Pathname? pathToInter)
    {
        this.f = f;
        this.pathToInter = pathToInter;
    }

    /// <summary>Runs the tool from the console, as its executable does.</summary>
    public static int Main(string[] args)
    {
        var f = FoundationModule.ForConsole(Identity, args);
        return Run(f, args);
    }

    /// <summary>
    /// Runs the tool with the given arguments (excluding the program name), writing
    /// to <paramref name="f"/>'s streams, and returns the exit code. The tool loads its
    /// own pipelines (for <c>-build-kit</c>) from a <c>Pipelines</c> directory in
    /// <paramref name="pathToInter"/>; by default, as upstream, that is where the tool
    /// is installed, or the <c>INTER_PATH</c> environment variable, or <c>inter</c>.
    /// </summary>
    public static int Run(FoundationModule f, IReadOnlyList<string> args, Pathname? pathToInter = null)
    {
        var tool = new InterTool(f, pathToInter);
        int code;
        try
        {
            code = tool.Execute(args);
        }
        catch (Exception e) when (e is FatalErrorException or InternalErrorException)
        {
            code = f.ExitCodeFor(e);
        }
        f.End();
        return code;
    }

    private int Execute(IReadOnlyList<string> args)
    {
        // Start up the modules
        var literate = new LiterateModule(f);
        var arch = new ArchModule(f);
        bytecode = new BytecodeModule(f);
        var building = new BuildingModule(bytecode);
        pipeline = new PipelineModule(building, arch, literate);
        _ = new FinalModule(pipeline);
        _ = new IndexModule(pipeline);

        // Begin with an empty file list and variables dictionary
        pipelineVars = ParsingPipelines.BasicDictionary(Str.Literal("output.i6"));
        // Quiddity: without inform7/Internal here, the copy installed beside the executable
        internalPath = InstalledResources.Fallback(f) ?? Pathnames.FromText(Str.Literal("inform7/Internal"));

        ReadTheCommandLine(args);
        f.SetPathToLPResources(internalPath);
        if (kitToBuild is not null) SelectTheBuildKitPipeline();
        RunThePipeline();

        // Shutting down the modules does nothing.
        if (f.Errors.HaveOccurred) return 1;
        return 0;
    }

    private void AddPipelineVariable(TextStream? name, TextStream? value) =>
        Str.Copy(Dictionaries.CreateText(pipelineVars, name), value);

    private void AddPipelineVariableFromFilename(TextStream name, Filename? F)
    {
        var fullname = Str.New();
        f.WriteTo(fullname, "%f", F);
        AddPipelineVariable(name, fullname);
    }

    private void SelectTheBuildKitPipeline()
    {
        var A = pipeline.GetArchitecture();
        if (A is null) f.Errors.Fatal("no -architecture given");

        var pathToPipelines = Pathnames.Down(pathToInter, Str.Literal("Pipelines"));
        pipelineAsFile = Filenames.In(pathToPipelines, Str.Literal("build-kit.interpipeline"));
        pipelineAsText = null;

        AddPipelineVariable(Str.Literal("*kit"), Pathnames.DirectoryName(kitToBuild));
        AddPipelineVariableFromFilename(Str.Literal("*out"), Architectures.CanonicalBinary(f, kitToBuild, A));
    }

    private void RunThePipeline()
    {
        if (pipelineAsFile is not null && pipelineAsText is not null)
            f.Errors.Fatal("-pipeline-text and -pipeline-file are mutually exclusive");
        if (Str.Len(outputFormat) == 0) outputFormat = Str.Literal("Text");
        var VM = pipeline.Arch.TargetVMs.Find(outputFormat);
        if (VM is null) f.Errors.Fatal("unrecognised compilation -format");
        var A = pipeline.GetArchitecture();
        if (A is null)
            pipeline.SetArchitecture(Architectures.ToCodename(TargetVMs.GetArchitecture(VM)));

        var I = InterTree.New(bytecode);
        if (interFileList.Count > 0)
        {
            if (interFileList.Count > 1) f.Errors.Fatal("only one file of Inter can be supplied");
            foreach (var F in interFileList) AddPipelineVariableFromFilename(Str.Literal("*in"), F);
        }
        if (outputFile is not null) AddPipelineVariableFromFilename(Str.Literal("*out"), outputFile);

        // Compile the pipeline
        InterPipeline? SS = null;
        if (pipelineAsFile is not null)
        {
            SS = ParsingPipelines.FromFile(pipeline, pipelineAsFile, pipelineVars, null);
            if (SS is null) f.Errors.Fatal("pipeline could not be parsed");
        }
        else if (pipelineAsText is not null)
        {
            SS = ParsingPipelines.FromText(pipeline, pipelineAsText, pipelineVars);
            if (SS is null) f.Errors.Fatal("pipeline could not be parsed");
        }
        else if (outputFile is not null)
        {
            SS = ParsingPipelines.FromText(pipeline, Str.Literal("read <- *in, generate -> *out"), pipelineVars);
            if (SS is null) f.Errors.Fatal("pipeline could not be parsed");
        }
        else if (interFileList.Count > 0)
        {
            SS = ParsingPipelines.FromText(pipeline, Str.Literal("read <- *in"), pipelineVars);
            if (SS is null) f.Errors.Fatal("pipeline could not be parsed");
        }

        if (SS is not null)
            RunningPipelines.Run(domainPath, SS, I, kitToBuild, [], VM, tracing);
    }

    // ------------------------------------------------------------------------
    // Command line

    private void ReadTheCommandLine(IReadOnlyList<string> args)
    {
        var cl = f.CommandLine;
        cl.DeclareHeading("For handling intermediate Inform code.\n\nusage: inter file1 file2 ... [options]\n");

        cl.DeclareSwitch(OClsw, "o", 2, "code-generate to file X");
        cl.DeclareTextualSwitch(FormatClsw, "format", 1, "code-generate -o output to format X (default is Text)");
        cl.DeclareSwitch(PipelineClsw, "pipeline-text", 2,
            "specify pipeline textually, with X being a comma-separated list of stages");
        cl.DeclareSwitch(PipelineFileClsw, "pipeline-file", 2, "specify pipeline as file X");
        cl.DeclareSwitch(PipelineVariableClsw, "variable", 2, "set pipeline variable X (in form name=value)");
        cl.DeclareSwitch(DomainClsw, "domain", 2, "specify folder to read/write inter files from/to");
        cl.DeclareSwitch(InternalClsw, "internal", 2, "specify folder of internal Inform resources");
        cl.DeclareSwitch(ArchitectureClsw, "architecture", 2, "generate Inter with architecture X");
        cl.DeclareSwitch(BuildKitClsw, "build-kit", 2, "build Inter kit X for the current architecture");
        cl.DeclareSwitch(ConstructsClsw, "constructs", 1, "print out table of all constructs in the Inter language");
        cl.DeclareSwitch(AnnotationsClsw, "annotations", 1,
            "print out table of all symbol annotations in the Inter language");
        cl.DeclareSwitch(PrimitivesClsw, "primitives", 1,
            "print out table of all primitive invocations in the Inter language");
        cl.DeclareBooleanSwitch(TraceClsw, "trace", 1, "print out all pipeline steps as they are followed", false);

        cl.Read(args, Respond, AddFile);

        pathToInter ??= f.InstallationPath("INTER_PATH", Str.Literal("inter"));
    }

    private void Respond(int id, int val, TextStream? arg)
    {
        switch (id)
        {
            case OClsw: outputFile = Filenames.FromText(arg); break;
            case FormatClsw: outputFormat = Str.Duplicate(arg); break;
            case PipelineClsw: pipelineAsText = Str.Duplicate(arg); break;
            case PipelineFileClsw: pipelineAsFile = Filenames.FromText(arg); break;
            case PipelineVariableClsw: AddAPipelineVariable(arg); break;
            case DomainClsw: domainPath = Pathnames.FromText(arg); break;
            case BuildKitClsw: kitToBuild = Pathnames.FromText(arg); break;
            case InternalClsw: internalPath = Pathnames.FromText(arg); break;
            case ArchitectureClsw:
                if (!pipeline.SetArchitecture(arg)) f.Errors.Fatal("no such -architecture");
                break;
            case ConstructsClsw: InterInstruction.ShowConstructs(bytecode, f.StdOut); break;
            case AnnotationsClsw: SymbolAnnotation.ShowAnnotations(bytecode, f.StdOut); break;
            case PrimitivesClsw: Primitives.ShowPrimitives(f, f.StdOut); break;
            case TraceClsw: tracing = val != 0; break;
        }
    }

    private void AddAPipelineVariable(TextStream? arg)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, arg, "(%c+)=(%c+)"))
        {
            if (Str.GetFirstChar(arg) != '*') f.Errors.Fatal("-variable names must begin with '*'");
            else AddPipelineVariable(mr.Exp[0], mr.Exp[1]);
        }
        else
        {
            f.Errors.Fatal("-variable should take the form 'name=value'");
        }
    }

    private void AddFile(int id, TextStream arg) => interFileList.Add(Filenames.FromText(arg));
}
