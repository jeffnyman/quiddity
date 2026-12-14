// Ported from Inform 7, inter/pipeline-module: Chapter 3/Compile Splats Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// A function body waiting to be compiled from I6 notation (upstream's
/// <c>function_body_request</c>).
/// </summary>
public sealed class FunctionBodyRequest
{
    public InterBookmark Position = null!;
    public InterBookmark BlockBookmark = null!;
    public PackageRequest? Enclosure;
    public InterPackage? BlockPackage;
    public int Pass2Offset;
    public TextStream Body = null!;
    public TextStream Identifier = null!;
    public TextStream Namespace = null!;
    public TextProvenance Provenance;
}

/// <summary>
/// The <c>compile-splats</c> stage, which replaces each splat node with pure Inter
/// having the same meaning (upstream's <c>CompileSplatsStage::</c>).
/// </summary>
public static class CompileSplatsStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "compile-splats", Run, ParsingPipelines.NoStageArg, false);
    }

    /// <summary>Upstream's <c>compile_splats_state</c>.</summary>
    private sealed class CompileSplatsState
    {
        public PipelineStep FromStep = null!;
        public int NoAssimilatedActions;
        public int NoAssimilatedDirectives;
        public readonly List<FunctionBodyRequest> FunctionBodiesToCompile = [];
    }

    public static bool Run(PipelineStep step)
    {
        var errors = step.Pipeline.Module.Building.Schemas.Errors;
        errors.ResetCount();
        var css = new CompileSplatsState { FromStep = step };
        var I = step.Ephemera.Tree!;
        InterTree.Traverse(I, Visitor1, css, null, (int)InterInstruction.SplatIst);
        InterTree.Traverse(I, Visitor2, css, null, 0);
        errors.ClearCurrentLocation();
        var errorsFound = FunctionBodies(step, css, I);
        if (errorsFound) return false;
        InterTree.Traverse(I, Visitor3, css, null, (int)InterInstruction.SplatIst);
        errors.ClearCurrentLocation();
        if (errors.ErrorsOccurred()) return false;
        return true;
    }

    private static void NoteModule(PipelineStep step, InterTreeNode P)
    {
        if (Inode.Is(P, InterInstruction.PackageIst))
        {
            var pack = PackageInstruction.AtThisHead(P);
            var ptype = InterPackage.Type(pack);
            if (Str.Eq(InterSymbol.Identifier(ptype), Str.Literal("_module")))
                step.Pipeline.Ephemera.AssimilationModules[step.TreeArgument] = pack;
        }
    }

    private static void Visitor1(InterTree I, InterTreeNode P, object? state)
    {
        var css = (CompileSplatsState)state!;
        NoteModule(css.FromStep, P);
        if (Inode.Is(P, InterInstruction.SplatIst))
        {
            var directive = SplatInstruction.Plm(P);
            switch (directive)
            {
                case SplatInstruction.PropertyPlm:
                case SplatInstruction.AttributePlm:
                    AssimilateDefinition(css, I, P, directive);
                    break;
                case SplatInstruction.RoutinePlm:
                case SplatInstruction.StubPlm:
                    AssimilateRoutine(css, I, P);
                    break;
                case SplatInstruction.OrigsourcePlm:
                    AssimilateOrigsource(css, P);
                    break;
            }
        }
    }

    private static void Visitor2(InterTree I, InterTreeNode P, object? state)
    {
        var css = (CompileSplatsState)state!;
        NoteModule(css.FromStep, P);
        if (Inode.Is(P, InterInstruction.SplatIst))
        {
            var directive = SplatInstruction.Plm(P);
            switch (directive)
            {
                case SplatInstruction.ArrayPlm:
                case SplatInstruction.DefaultPlm:
                case SplatInstruction.ConstantPlm:
                case SplatInstruction.FakeactionPlm:
                case SplatInstruction.ObjectPlm:
                case SplatInstruction.VerbPlm:
                    AssimilateDefinition(css, I, P, directive);
                    break;
            }
        }
    }

    private static void Visitor3(InterTree I, InterTreeNode P, object? state)
    {
        var css = (CompileSplatsState)state!;
        NoteModule(css.FromStep, P);
        if (Inode.Is(P, InterInstruction.SplatIst))
        {
            var directive = SplatInstruction.Plm(P);
            if (directive == SplatInstruction.GlobalPlm) AssimilateDefinition(css, I, P, directive);
        }
    }

    // ------------------------------------------------------------------------
    // How OrigSource definitions are assimilated

    private static void AssimilateOrigsource(CompileSplatsState css, InterTreeNode P)
    {
        var m = css.FromStep.Pipeline.Module;
        var errors = m.Building.Schemas.Errors;
        errors.SetCurrentLocationNearSplat(P);
        var mr = new MatchResults();
        TextStream? origfilestr = null;
        var origline = 0;
        var proceed = true;
        var S = SplatInstruction.Splatter(P);
        if (Regexp.Match(mr, S, " *%C+ \"(%C*)\" (%d+) *; *"))
        {
            origfilestr = mr.Exp[0];
            origline = Str.Atoi(mr.Exp[1], 0);
        }
        else if (Regexp.Match(mr, S, " *%C+ \"(%C*)\" *; *"))
        {
            origfilestr = mr.Exp[0];
        }
        else if (Regexp.Match(mr, S, " *%C+ *; *"))
        {
            // bare "Origsource;" is okay
        }
        else
        {
            errors.Issue("Unable to parse ORIGSOURCE_PLM: '%S'", S);
            proceed = false;
        }
        if (proceed)
        {
            var IBM = InterBookmark.AfterThisNode(P);
            var B = (uint)InterBookmark.Baseline(IBM) + 1;
            var prov = Provenance.AtFileAndLine(origfilestr, origline);
            Produce.Guard(m.Bytecode, ProvenanceInstruction.NewFromProvenance(IBM, prov, B, null));
            NodePlacement.Remove(P);
        }
    }

    // ------------------------------------------------------------------------
    // How definitions are assimilated

    private const int MaxAssimilatedArrayEntries = 10000;

    private static void AssimilateDefinition(CompileSplatsState css, InterTree I, InterTreeNode P, uint directive)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var errors = m.Building.Schemas.Errors;
        errors.SetCurrentLocationNearSplat(P);
        var mr = new MatchResults();
        TextStream? rawIdentifier = null, value = null;
        var proceed = true;

        // Parse text of splat for identifier and value
        var S = SplatInstruction.Splatter(P);
        if (directive == SplatInstruction.VerbPlm)
        {
            if (Regexp.Match(mr, S, " *%C+ (%c*?) *; *"))
            {
                rawIdentifier = Str.Literal("assim_gv"); value = mr.Exp[0];
            }
            else
            {
                f.Log("Unable to parse start of VERB_PLM: '%S'\n", S); proceed = false;
            }
        }
        else
        {
            if (Regexp.Match(mr, S, " *%C+ *(%C+?)(--> *%c*?) *; *"))
            {
                rawIdentifier = mr.Exp[0]; value = mr.Exp[1];
            }
            else if (Regexp.Match(mr, S, " *%C+ *(%C+?)(-> *%c*?) *; *"))
            {
                rawIdentifier = mr.Exp[0]; value = mr.Exp[1];
            }
            else if (Regexp.Match(mr, S, " *%C+ (%C*?) *; *"))
            {
                rawIdentifier = mr.Exp[0];
            }
            else if (Regexp.Match(mr, S, " *%C+ (%C*) *= *(%c*?) *; *"))
            {
                rawIdentifier = mr.Exp[0]; value = mr.Exp[1];
            }
            else if (Regexp.Match(mr, S, " *%C+ (%C*) (%c*?) *; *"))
            {
                rawIdentifier = mr.Exp[0]; value = mr.Exp[1];
            }
            else
            {
                f.Log("Unable to parse start of constant: '%S'\n", S); proceed = false;
            }
            if (directive == SplatInstruction.ObjectPlm) value = null;
        }
        Str.TrimAllWhiteSpaceAtEnd(rawIdentifier);

        if (!proceed) return;

        // Insert sharps in front of fake action identifiers
        if (directive == SplatInstruction.FakeactionPlm)
        {
            var old = rawIdentifier;
            rawIdentifier = Str.New();
            f.WriteTo(rawIdentifier, "##%S", old);
        }
        var identifier = Str.New();
        var NS = SplatInstruction.Namespace(P);
        if (Str.Len(NS) > 0) f.WriteTo(identifier, "%S`", NS);
        f.WriteTo(identifier, "%S", rawIdentifier);

        // Perhaps compile something from this splat
        if (directive == SplatInstruction.DefaultPlm)
        {
            if (Wiring.FindSocket(I, identifier) is null)
                DefinitelyCompile(css, I, P, SplatInstruction.ConstantPlm, identifier, value);
        }
        else
        {
            DefinitelyCompile(css, I, P, directive, identifier, value);
        }
        NodePlacement.Remove(P);
    }

    private static void DefinitelyCompile(CompileSplatsState css, InterTree I, InterTreeNode P, uint directive,
        TextStream identifier, TextStream? value)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var f = m.Foundation;

        // Work out where in the Inter tree to put the material we are making
        InterBookmark contentAt;
        TextStream? submoduleName = null;
        TextStream? suffix = null;
        InterSymbol? subpackageType = null;
        switch (directive)
        {
            case SplatInstruction.VerbPlm:
                subpackageType = RunningPipelines.GetSymbol(step, RunningPipelines.CommandPtypeRpsym);
                submoduleName = Str.Literal("commands"); suffix = null; break;
            case SplatInstruction.ArrayPlm:
                submoduleName = Str.Literal("arrays"); suffix = Str.Literal("arr"); break;
            case SplatInstruction.ConstantPlm:
            case SplatInstruction.FakeactionPlm:
            case SplatInstruction.ObjectPlm:
                submoduleName = Str.Literal("constants"); suffix = Str.Literal("con"); break;
            case SplatInstruction.GlobalPlm:
                submoduleName = Str.Literal("variables"); suffix = Str.Literal("var"); break;
            case SplatInstruction.AttributePlm:
            case SplatInstruction.PropertyPlm:
                subpackageType = RunningPipelines.GetSymbol(step, RunningPipelines.PropertyPtypeRpsym);
                submoduleName = Str.Literal("properties"); suffix = Str.Literal("prop"); break;
        }
        if (Str.Len(submoduleName) > 0 && subpackageType is null)
            subpackageType = RunningPipelines.GetSymbol(step, RunningPipelines.PlainPtypeRpsym);
        if (Str.Len(submoduleName) > 0)
        {
            contentAt = MakeSubmodule(I, step, submoduleName, P);
            // Create a little package within that submodule to hold the content
            var subpackageName = Str.New();
            if (suffix is not null)
                f.WriteTo(subpackageName, "%S_%S", identifier, suffix);
            else
                f.WriteTo(subpackageName, "assimilated_directive_%d", ++css.NoAssimilatedDirectives);
            var subpackage = Produce.MakeSubpackage(contentAt, subpackageName, subpackageType);
            InterBookmark.MoveIntoPackage(contentAt, subpackage);
        }
        else
        {
            contentAt = InterBookmark.AfterThisNode(P);
        }

        // Declare the Inter symbol for what we will shortly make
        var madeS = MakeSocketedSymbol(contentAt, identifier);
        if (Wiring.IsWired(madeS))
        {
            var externalName = Wiring.WiredTo(madeS);
            Wiring.WireTo(externalName, madeS);
            Wiring.WireTo(madeS, null);
        }
        SymbolAnnotation.SetB(madeS, SymbolAnnotation.AssimilatedIann, 1);
        if (directive == SplatInstruction.FakeactionPlm) SymbolAnnotation.SetB(madeS, SymbolAnnotation.FakeActionIann, 1);
        if (directive == SplatInstruction.ObjectPlm) SymbolAnnotation.SetB(madeS, SymbolAnnotation.ObjectIann, 1);
        if (directive == SplatInstruction.VerbPlm) InterSymbol.SetFlag(madeS, InterSymbol.MakeNameUniqueIsymf);
        ApplyAnnotations(m, SplatInstruction.I6Annotation(P), SplatInstruction.Namespace(P), madeS);
        if (directive == SplatInstruction.AttributePlm || directive == SplatInstruction.PropertyPlm)
        {
            // Declare a property ID symbol to go with it
            var idS = MakeSocketedSymbol(contentAt, Str.Literal("property_id"));
            InterSymbol.SetFlag(idS, InterSymbol.MakeNameUniqueIsymf);
            Produce.Guard(m.Bytecode, ConstantInstruction.New(contentAt, idS,
                InterTypes.Unchecked(), InterValuePairs.Number(0),
                (uint)InterBookmark.Baseline(contentAt) + 1, null));
        }

        // Make a definition for made_s
        var IBM = contentAt;
        switch (directive)
        {
            case SplatInstruction.ConstantPlm:
            case SplatInstruction.FakeactionPlm:
            case SplatInstruction.ObjectPlm:
                {
                    var B = (uint)InterBookmark.Baseline(IBM) + 1;
                    var val = AssimilateValue(step, IBM, value, directive, null);
                    Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, madeS, InterTypes.Unchecked(), val, B, null));
                    break;
                }
            case SplatInstruction.GlobalPlm:
                {
                    var B = (uint)InterBookmark.Baseline(IBM) + 1;
                    var val = AssimilateValue(step, IBM, value, directive, null);
                    Produce.Guard(m.Bytecode, VariableInstruction.New(IBM, madeS, InterTypes.Unchecked(), val, B, null));
                    break;
                }
            case SplatInstruction.PropertyPlm:
                {
                    var B = (uint)InterBookmark.Baseline(IBM) + 1;
                    Produce.Guard(m.Bytecode, PropertyInstruction.New(IBM, madeS, InterTypes.Unchecked(), B, null));
                    break;
                }
            case SplatInstruction.AttributePlm:
                {
                    var B = (uint)InterBookmark.Baseline(IBM) + 1;
                    Produce.Guard(m.Bytecode, PropertyInstruction.New(IBM, madeS,
                        InterTypes.FromConstructorCode(InterTypes.Int2Itconc), B, null));
                    break;
                }
            case SplatInstruction.VerbPlm:
            case SplatInstruction.ArrayPlm:
                MakeListConstant(css, I, P, IBM, directive, identifier, value, madeS);
                break;
        }
    }

    /// <summary>Upstream's paragraphs "Assimilate a value" and "Assimilate a value in grammar".</summary>
    private static InterPair AssimilateValue(PipelineStep step, InterBookmark IBM, TextStream? value, uint directive,
        StrongMarker? marker)
    {
        if (Str.Len(value) > 0)
            return Value(step, IBM, value!, directive == SplatInstruction.VerbPlm, marker);
        return InterValuePairs.Number(0);
    }

    /// <summary>Upstream's <c>int *marker</c>, which may be null: NOT_APPLICABLE, TRUE or FALSE.</summary>
    private sealed class StrongMarker
    {
        public int Value = -1;
    }

    /// <summary>The pile of values making up a list constant, with its count.</summary>
    private sealed class ValuePile
    {
        public readonly InterPair[] Values = new InterPair[MaxAssimilatedArrayEntries];
        public int Count;

        /// <summary>Upstream's paragraph "Add value to the entry pile": false if the pile overflows.</summary>
        public bool Add(I6Errors errors, InterPair val)
        {
            if (Count >= MaxAssimilatedArrayEntries)
            {
                errors.Issue("excessively long Verb or Extend", null);
                return false;
            }
            Values[Count] = val;
            Count++;
            return true;
        }
    }

    private static void MakeListConstant(CompileSplatsState css, InterTree I, InterTreeNode P, InterBookmark IBM,
        uint directive, TextStream identifier, TextStream? value, InterSymbol madeS)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var errors = m.Building.Schemas.Errors;
        var mr = new MatchResults();
        TextStream? conts = null;
        bool asBytes = false, bounded = false, grammatical = false;
        var annot = SymbolAnnotation.InvalidIann;

        // Work out the format of the array and the string of contents
        if (directive == SplatInstruction.ArrayPlm)
        {
            if (Regexp.Match(mr, value, " *--> *(%c*?) *"))
            {
                conts = mr.Exp[0];
            }
            else if (Regexp.Match(mr, value, " *-> *(%c*?) *"))
            {
                conts = mr.Exp[0]; asBytes = true;
            }
            else if (Regexp.Match(mr, value, " *table *(%c*?) *"))
            {
                conts = mr.Exp[0]; bounded = true;
            }
            else if (Regexp.Match(mr, value, " *buffer *(%c*?) *"))
            {
                conts = mr.Exp[0]; asBytes = true; bounded = true;
            }
            else if (Regexp.Match(mr, value, " *string *(%c*?) *"))
            {
                errors.Issue("cannot make array '%S': the 'string' initialiser is unsupported", identifier);
            }
            else
            {
                errors.Issue("cannot make array '%S': the initial value syntax is unrecognised", identifier);
            }
        }
        else
        {
            conts = value; grammatical = true;
        }
        if (annot != SymbolAnnotation.InvalidIann) SymbolAnnotation.SetB(madeS, annot, 1);

        var pile = new ValuePile();
        if (directive == SplatInstruction.ArrayPlm)
            CompileArrayContents(step, IBM, conts, directive, identifier, pile);
        else
            CompileGrammarContents(css, I, P, IBM, conts, directive, pile);

        var B = (uint)InterBookmark.Baseline(IBM) + 1;
        uint format;
        if (grammatical)
        {
            format = ConstantInstruction.ConstListFormatGrammar;
        }
        else if (pile.Count == 1 && directive == SplatInstruction.ArrayPlm)
        {
            if (asBytes)
                format = bounded ? ConstantInstruction.ConstListFormatBBytesByExtent
                    : ConstantInstruction.ConstListFormatBytesByExtent;
            else
                format = bounded ? ConstantInstruction.ConstListFormatBWordsByExtent
                    : ConstantInstruction.ConstListFormatWordsByExtent;
        }
        else
        {
            if (asBytes)
                format = bounded ? ConstantInstruction.ConstListFormatBBytes : ConstantInstruction.ConstListFormatBytes;
            else
                format = bounded ? ConstantInstruction.ConstListFormatBWords : ConstantInstruction.ConstListFormatWords;
        }
        Produce.Guard(m.Bytecode, ConstantInstruction.NewList(IBM, madeS,
            InterTypes.FromConstructorCode(InterTypes.ListItconc), format,
            pile.Count, pile.Values, B, null));
    }

    /// <summary>Upstream's paragraph "Compile the string of array contents into the pile of values".</summary>
    private static void CompileArrayContents(PipelineStep step, InterBookmark IBM, TextStream? conts, uint directive,
        TextStream identifier, ValuePile pile)
    {
        var errors = step.Pipeline.Module.Building.Schemas.Errors;
        var mr = new MatchResults();
        if (Regexp.Match(mr, conts, " *%[ *(%c*?) *%] *"))
        {
            // Parse the new-style I6 array entry notation
            var entries = mr.Exp[0];
            bool sq = false, dq = false;
            var from = 0;
            for (var i = 0; i < Str.Len(entries); i++)
            {
                var c = Str.GetAt(entries, i);
                if (c == ';' && !sq && !dq)
                {
                    var to = i - 1;
                    EatOffAChunk(step, IBM, entries, from, to, directive, identifier, pile);
                    from = i + 1;
                }
                if (c == '\'' && !dq)
                {
                    if (!sq) sq = true;
                    else if (sq && Str.GetAt(entries, i - 1) != '\\') sq = false;
                }
                if (c == '"' && !sq)
                {
                    dq = !dq;
                }
            }
            if (Str.Len(entries) > from)
            {
                var to = Str.Len(entries) - 1;
                EatOffAChunk(step, IBM, entries, from, to, directive, identifier, pile);
            }
        }
        else
        {
            ParseOldStyleArrayEntries(step, IBM, conts, directive, identifier, pile);
        }
    }

    private static void EatOffAChunk(PipelineStep step, InterBookmark IBM, TextStream? entries, int from, int to,
        uint directive, TextStream identifier, ValuePile pile)
    {
        var errors = step.Pipeline.Module.Building.Schemas.Errors;
        var countBefore = pile.Count;
        var conts = Str.New();
        for (var j = from; j <= to; j++) Streams.PutC(Str.GetAt(entries, j), conts);
        ParseOldStyleArrayEntries(step, IBM, conts, directive, identifier, pile);
        if (pile.Count == countBefore)
            errors.Issue("array '%S' contains empty entry", identifier);
        if (pile.Count > countBefore + 1)
            errors.Issue("multiple entries between ';' markers in array '%S'", identifier);
    }

    /// <summary>Upstream's paragraph "Parse the old-style I6 array entry notation".</summary>
    private static void ParseOldStyleArrayEntries(PipelineStep step, InterBookmark IBM, TextStream? conts,
        uint directive, TextStream identifier, ValuePile pile)
    {
        var errors = step.Pipeline.Module.Building.Schemas.Errors;
        var spos = Str.Start(conts);
        var finished = false;
        while (!finished)
        {
            var value = Str.New();
            ExtractToken(ref spos, value);
            if (Str.Len(value) > 0)
            {
                // Process the token
                if (Str.Eq(value, Str.Literal("+")))
                    errors.Issue("array '%S' gives its size using operator '+' " +
                        "(use brackets '(' ... ')' around the size for a calculated array size)", identifier);
                else if (Str.Eq(value, Str.Literal("-")))
                    errors.Issue("array '%S' gives its size using operator '-' " +
                        "(use brackets '(' ... ')' around the size for a calculated array size)", identifier);
                else if (Str.Eq(value, Str.Literal("*")))
                    errors.Issue("array '%S' gives its size using operator '*' " +
                        "(use brackets '(' ... ')' around the size for a calculated array size)", identifier);
                else if (Str.Eq(value, Str.Literal("/")))
                    errors.Issue("array '%S' gives its size using operator '/' " +
                        "(use brackets '(' ... ')' around the size for a calculated array size)", identifier);
                else
                {
                    var val = AssimilateValue(step, IBM, value, directive, null);
                    if (!pile.Add(errors, val)) break;
                }
            }
            else finished = true;
        }
    }

    /// <summary>Upstream's paragraph "Compile the string of command grammar contents into the pile of values".</summary>
    private static void CompileGrammarContents(CompileSplatsState css, InterTree I, InterTreeNode P, InterBookmark IBM,
        TextStream? conts, uint directive, ValuePile pile)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var errors = m.Building.Schemas.Errors;
        var spos = Str.Start(conts);
        int NT = 0;
        bool nextIsAction = false, finished = false;
        while (!finished)
        {
            var value = Str.New();
            if (nextIsAction) m.Foundation.WriteTo(value, "##");
            ExtractToken(ref spos, value);
            if (nextIsAction) EnsureActionSocket(css, I, P, value);
            nextIsAction = false;
            if (NT++ == 0 && Str.Eq(value, Str.Literal("meta")))
            {
                var val = InterValuePairs.Symbolic(IBM,
                    RunningPipelines.EnsureSymbol(step, RunningPipelines.VerbDirectiveMetaRpsym,
                        Str.Literal("VERB_DIRECTIVE_META")));
                if (!pile.Add(errors, val)) break;
            }
            else if (Str.Len(value) > 0)
            {
                var marker = new StrongMarker();
                var val = AssimilateValue(step, IBM, value, directive, marker);
                if (marker.Value == 1)
                {
                    var v2 = InterValuePairs.Symbolic(IBM,
                        RunningPipelines.EnsureSymbol(step, RunningPipelines.VerbDirectiveNounFilterRpsym,
                            Str.Literal("VERB_DIRECTIVE_NOUN_FILTER")));
                    if (!pile.Add(errors, v2)) break;
                }
                else if (marker.Value == 0)
                {
                    var v2 = InterValuePairs.Symbolic(IBM,
                        RunningPipelines.EnsureSymbol(step, RunningPipelines.VerbDirectiveScopeFilterRpsym,
                            Str.Literal("VERB_DIRECTIVE_SCOPE_FILTER")));
                    if (!pile.Add(errors, v2)) break;
                }
                if (!pile.Add(errors, val)) break;
                if (Str.Eq(value, Str.Literal("->"))) nextIsAction = true;
            }
            else finished = true;
        }
    }

    /// <summary>Upstream's paragraph "Ensure that a socket exists for this action name".</summary>
    private static void EnsureActionSocket(CompileSplatsState css, InterTree I, InterTreeNode P, TextStream value)
    {
        if (Wiring.FindSocket(I, value) is not null) return;
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var IBM = MakeSubmodule(I, step, Str.Literal("actions"), P);

        // Make a package for the new action, inside the actions submodule
        var ptype = RunningPipelines.GetSymbol(step, RunningPipelines.ActionPtypeRpsym)
            ?? RunningPipelines.GetSymbol(step, RunningPipelines.PlainPtypeRpsym);
        var an = Str.New();
        f.WriteTo(an, "assim_action_%d", ++css.NoAssimilatedActions);
        var actionPackage = Produce.MakeSubpackage(IBM, an, ptype);
        InterBookmark.MoveIntoPackage(IBM, actionPackage);

        // Make an action_id symbol in the action package
        var actionIdS = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), Str.Literal("action_id"));
        var B = (uint)InterBookmark.Baseline(IBM) + 1;
        Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, actionIdS,
            InterTypes.Unchecked(), InterValuePairs.Number(0), B, null));
        InterSymbol.SetFlag(actionIdS, InterSymbol.MakeNameUniqueIsymf);
        var assimS = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), Str.Literal("^action_assimilated"));
        B = (uint)InterBookmark.Baseline(IBM) + 1;
        Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, assimS,
            InterTypes.Unchecked(), InterValuePairs.Number(1), B, null));

        // Make the actual double-sharped action symbol
        var actionS = MakeSocketedSymbol(IBM, value);
        B = (uint)InterBookmark.Baseline(IBM) + 1;
        Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, actionS,
            InterTypes.Unchecked(), InterValuePairs.Number(10000), B, null));
        var metadataS = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), Str.Literal("^double_sharp"));
        Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, metadataS,
            InterTypes.Unchecked(), InterValuePairs.Symbolic(IBM, actionS), B, null));

        // Make a symbol equated to the function carrying out the action
        var fnName = Str.New();
        f.WriteTo(fnName, "%SSub", value);
        Str.DeleteFirstCharacter(fnName);
        Str.DeleteFirstCharacter(fnName);
        var fnS = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), fnName);
        var existingFnS = Wiring.FindSocket(I, fnName);
        if (existingFnS is not null) Wiring.WireTo(fnS, existingFnS);
    }

    /// <summary>Upstream's paragraph "Extract a token".</summary>
    private static void ExtractToken(ref StringPosition spos, TextStream value)
    {
        bool squoted = false, dquoted = false;
        var bracketed = 0;
        while (Str.InRange(spos) && Characters.IsWhitespace(Str.Get(spos)))
            spos = Str.Forward(spos);
        while (Str.InRange(spos))
        {
            var c = Str.Get(spos);
            if (Characters.IsWhitespace(c) && !squoted && !dquoted && bracketed == 0) break;
            if (c == '\'' && !dquoted) squoted = !squoted;
            if (c == '"' && !squoted) dquoted = !dquoted;
            if (c == '(' && !dquoted && !squoted) bracketed++;
            if (c == ')' && !dquoted && !squoted) bracketed--;
            Streams.PutC(c, value);
            spos = Str.Forward(spos);
        }
    }

    // ------------------------------------------------------------------------
    // How functions are assimilated

    private static void AssimilateRoutine(CompileSplatsState css, InterTree I, InterTreeNode P)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var errors = m.Building.Schemas.Errors;
        errors.SetCurrentLocationNearSplat(P);
        TextStream? rawIdentifier = null, localVarNames = null, body = null;
        var mr = new MatchResults();
        var lineOffset = 0;
        if (SplatInstruction.Plm(P) == SplatInstruction.RoutinePlm)
        {
            // Parse the routine header
            var S = SplatInstruction.Splatter(P);
            var pos = 0;
            if (Regexp.Match(mr, S, " *%[ *([A-Za-z0-9_`]+) *; *(%c*)"))
            {
                rawIdentifier = mr.Exp[0]; body = mr.Exp[1]; pos = mr.ExpAt[1];
            }
            else if (Regexp.Match(mr, S, " *%[ *([A-Za-z0-9_`]+) *(%c*?); *(%c*)"))
            {
                rawIdentifier = mr.Exp[0]; localVarNames = mr.Exp[1]; body = mr.Exp[2]; pos = mr.ExpAt[2];
            }
            else if (Regexp.Match(mr, S, " *%[ *(%c+?) *; *(%c*)"))
            {
                errors.Issue("invalid Inform 6 routine declaration: '%S'", mr.Exp[0]);
            }
            else
            {
                var start = Str.Duplicate(S);
                Str.Truncate(start, 50);
                errors.Issue("invalid Inform 6 routine declaration: '%S'", start);
            }
            for (var i = 0; i < pos; i++)
                if (Str.GetAt(S, i) == '\n')
                    lineOffset++;
        }
        if (SplatInstruction.Plm(P) == SplatInstruction.StubPlm)
        {
            // Parse the stub directive
            var S = SplatInstruction.Splatter(P);
            if (Regexp.Match(mr, S, " *%C+ *([A-Za-z0-9_`]+) (%d+);%c*"))
            {
                rawIdentifier = mr.Exp[0];
                localVarNames = Str.New();
                var N = Str.Atoi(mr.Exp[1], 0);
                if (N < 0 || N > 15) N = 1;
                for (var i = 1; i <= N; i++) f.WriteTo(localVarNames, "x%d ", i);
                body = Str.Duplicate(Str.Literal("rfalse; ];"));
            }
            else
            {
                var start = Str.Duplicate(S);
                Str.Truncate(start, 50);
                errors.Issue("invalid #Stub declaration: '%S'", start);
            }
        }
        if (rawIdentifier is not null)
        {
            var identifier = Str.New();
            var NS = SplatInstruction.Namespace(P);
            if (Str.Len(NS) > 0) f.WriteTo(identifier, "%S`", NS);
            f.WriteTo(identifier, "%S", rawIdentifier);
            TurnIntoFunctionPackage(css, I, P, identifier, localVarNames, body, lineOffset);
            NodePlacement.Remove(P);
        }
    }

    /// <summary>Upstream's paragraph "Turn this into a function package".</summary>
    private static void TurnIntoFunctionPackage(CompileSplatsState css, InterTree I, InterTreeNode P,
        TextStream identifier, TextStream? localVarNames, TextStream? body, int lineOffset)
    {
        var step = css.FromStep;
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var errors = m.Building.Schemas.Errors;
        var IBM = MakeSubmodule(I, step, Str.Literal("functions"), P);

        // Create the outer function package
        var fnt = RunningPipelines.GetSymbol(step, RunningPipelines.FunctionPtypeRpsym)
            ?? RunningPipelines.GetSymbol(step, RunningPipelines.PlainPtypeRpsym);
        var fname = Str.New();
        f.WriteTo(fname, "%S_fn", identifier);
        var OP = Produce.MakeSubpackage(IBM, fname, fnt);

        // Create an inner package for the code
        InterBookmark.MoveIntoPackage(IBM, OP);
        var IP = Produce.MakeSubpackage(IBM, identifier,
            RunningPipelines.GetSymbol(step, RunningPipelines.CodePtypeRpsym));
        if (Wiring.FindSocket(InterBookmark.Tree(IBM)!, identifier) is null)
            Wiring.Socket(InterBookmark.Tree(IBM)!, identifier, PackageInstruction.NameSymbol(IP));
        ApplyAnnotations(m, SplatInstruction.I6Annotation(P), SplatInstruction.Namespace(P),
            PackageInstruction.NameSymbol(IP)!);

        var innerSave = InterBookmark.Snapshot(IBM);
        InterBookmark.MoveIntoPackage(IBM, IP);
        var blockBookmark = InterBookmark.Snapshot(IBM);
        if (localVarNames is not null)
        {
            // Create local variables within the inner package
            var spos = Str.Start(localVarNames);
            while (true)
            {
                var value = Str.New();
                ExtractToken(ref spos, value);
                if (Str.Len(value) == 0) break;
                var invalid = false;
                for (var i = 0; i < Str.Len(value); i++)
                {
                    var c = Str.GetAt(value, i);
                    if (i == 0 && Characters.IsDigit(c)) invalid = true;
                    if (c != '_' && !Characters.IsAlnum(c) && !Characters.IsDigit(c)) invalid = true;
                }
                if (invalid)
                {
                    var err = Str.New();
                    f.WriteTo(err, "'%S' in function '%S'", value, identifier);
                    errors.Issue("invalid Inform 6 local variable name: %S", err);
                }
                var locName = InterSymbolsTable.CreateWithUniqueName(InterPackage.Scope(IP), value);
                InterSymbol.MakeLocal(locName);
                var B = (uint)InterBookmark.Baseline(IBM) + 1;
                Produce.Guard(m.Bytecode, LocalInstruction.New(IBM, locName, InterTypes.Unchecked(), B, null));
            }
        }

        // Create the outermost code block inside the inner package
        Produce.Guard(m.Bytecode, CodeInstruction.New(IBM, (int)((uint)InterBookmark.Baseline(IBM) + 1), null));

        if (Str.Len(body) > 0)
        {
            // Compile actual code into this code block
            var L = Str.Len(body) - 1;
            while (L > 0 && Str.GetAt(body, L) != ']') L--;
            while (L > 0 && Characters.IsWhitespace(Str.GetAt(body, L - 1))) L--;
            Str.Truncate(body, L);
            var B = (uint)InterBookmark.Baseline(IBM) + 1;
            var prov = errors.GetCurrentLocation();
            Provenance.AdvanceLine(ref prov, lineOffset);
            FunctionBody(css, IBM, IP, B, body!, blockBookmark, identifier, SplatInstruction.Namespace(P), prov);
        }
        IBM.R = innerSave.R;
        IBM.PlacementWrtR = innerSave.PlacementWrtR;
    }

    // ------------------------------------------------------------------------
    // Inform 6 annotations

    public static void ApplyAnnotations(PipelineModule m, TextStream? A, TextStream? NS, InterSymbol S)
    {
        var f = m.Foundation;
        var errors = m.Building.Schemas.Errors;
        var connectorsDA = m.Bytecode.InterConnectorsDA;
        int applyPrivate = -1; // NOT_APPLICABLE
        var L = Str.Len(NS);
        if (Str.GetLastChar(NS) == '+') applyPrivate = 0;
        if (Str.GetLastChar(NS) == '-') applyPrivate = 1;
        if (applyPrivate != -1) L--;
        var N = Str.New();
        if (L > 0)
        {
            for (var i = 0; i < L; i++) Streams.PutC(Str.GetAt(NS, i), N);
            f.LogIf(connectorsDA, "Assign namespace '%S' to $3\n", N, S);
            InterSymbol.SetNamespace(S, N);
        }
        if (Str.Len(A) > 0)
        {
            f.LogIf(connectorsDA, "Trying to apply '%S' to $3\n", A, S);
            for (var IA = I6Annotations.Parse(A); IA is not null; IA = IA.Next)
            {
                if (Str.EqInsensitive(IA.Identifier, Str.Literal("private")))
                {
                    if (IA.Terms is null || IA.Terms.Count == 0)
                    {
                        if (applyPrivate == 1)
                            errors.Issue("the +private annotation is redundant in namespace '%S'", N);
                        applyPrivate = 1;
                    }
                    else
                    {
                        errors.Issue("the +private annotation does not take any terms", null);
                    }
                }
                else if (Str.EqInsensitive(IA.Identifier, Str.Literal("public")))
                {
                    if (IA.Terms is null || IA.Terms.Count == 0)
                    {
                        if (applyPrivate == 0)
                            errors.Issue("the +public annotation is redundant in namespace '%S'", N);
                        applyPrivate = 0;
                    }
                    else
                    {
                        errors.Issue("the +public annotation does not take any terms", null);
                    }
                }
                else if (Str.EqInsensitive(IA.Identifier, Str.Literal("replacing")))
                {
                    var from = Str.Literal("_");
                    var keeping = false;
                    if (IA.Terms is not null)
                    {
                        foreach (var term in IA.Terms)
                        {
                            if (Str.EqInsensitive(term.Key, Str.Literal("from")))
                            {
                                from = term.Value!;
                            }
                            else if (Str.EqInsensitive(term.Key, Str.Literal("_")))
                            {
                                if (Str.Eq(term.Value, Str.Literal("keeping"))) keeping = true;
                                else
                                    errors.Issue("expected 'from K' or 'keeping' in '+replacing(...)', not '%S'",
                                        term.Value);
                            }
                            else
                            {
                                errors.Issue("the +replacing annotation does not take the term '%S'", term.Key);
                            }
                        }
                    }
                    InterSymbol.SetReplacement(S, from);
                    if (keeping) SymbolAnnotation.SetB(S, SymbolAnnotation.KeepingIann, 1);
                }
                else if (Str.EqInsensitive(IA.Identifier, Str.Literal("namespace")))
                {
                    errors.Issue("the annotation '%S' must be followed by a ';'", A);
                }
                else
                {
                    errors.Issue("the annotation '+%S' is not one of those allowed", IA.Identifier);
                }
            }
        }
        if (applyPrivate == 1) SymbolAnnotation.SetB(S, SymbolAnnotation.PrivateIann, 1);
    }

    // ------------------------------------------------------------------------
    // Plumbing

    /// <summary>Makes a symbol and, unless there already is one of that name, a socket to it.</summary>
    public static InterSymbol MakeSocketedSymbol(InterBookmark IBM, TextStream? identifier)
    {
        var newSymbol = InterSymbolsTable.CreateWithUniqueName(InterBookmark.Scope(IBM), identifier);
        if (Wiring.FindSocket(InterBookmark.Tree(IBM)!, identifier) is null)
            Wiring.Socket(InterBookmark.Tree(IBM)!, identifier, newSymbol);
        return newSymbol;
    }

    /// <summary>
    /// A bookmark at the end of the submodule <paramref name="name"/> of the module
    /// being assimilated, creating it if need be.
    /// </summary>
    public static InterBookmark MakeSubmodule(InterTree I, PipelineStep step, TextStream? name, InterTreeNode P)
    {
        if (RunningPipelines.GetSymbol(step, RunningPipelines.SubmodulePtypeRpsym) is not null)
        {
            var modulePack = step.Pipeline.Ephemera.AssimilationModules[step.TreeArgument];
            if (modulePack is not null)
            {
                var submodulePackage = InterPackage.FromName(modulePack, name);
                if (submodulePackage is null)
                {
                    var IBM = InterBookmark.AfterThisNode(P);
                    submodulePackage = Produce.MakeSubpackage(IBM, name,
                        RunningPipelines.GetSymbol(step, RunningPipelines.SubmodulePtypeRpsym));
                    if (submodulePackage is null) InternalErrorException.Raise("could not create submodule", "inter/pipeline-module/Chapter 3/Compile Splats Stage.w", 1059);
                }
                return InterBookmark.AtEndOfThisPackage(submodulePackage);
            }
        }
        return InterBookmark.AfterThisNode(P);
    }

    // ------------------------------------------------------------------------
    // Inform 6 expressions in constant context

    private static InterPair Value(PipelineStep step, InterBookmark IBM, TextStream S, bool verbal, StrongMarker? marker)
    {
        var m = step.Pipeline.Module;
        var errors = m.Building.Schemas.Errors;
        var I = InterBookmark.Tree(IBM)!;
        int from = 0, to = Str.Len(S) - 1;
        if (Str.GetAt(S, from) == '\'' && Str.GetAt(S, to) == '\'')
        {
            if (to - from == 2)
            {
                // Parse this as a literal character
                var c = Str.GetAt(S, from + 1);
                return InterValuePairs.Number(c);
            }
            else if (Str.Eq(S, Str.Literal("'\\''")))
            {
                // Parse this as a literal single quotation mark
                return InterValuePairs.Number('\'');
            }
            else
            {
                // Parse this as a single-quoted command grammar word
                var plural = false;
                var beforeSlashes = true;
                var dw = Str.New();
                for (var pos = Str.Start(S); Str.InRange(pos); pos = Str.Forward(pos))
                {
                    if (pos.Index > from && pos.Index < to)
                    {
                        if (Str.Get(pos) == '/' && Str.Get(Str.Forward(pos)) == '/')
                            beforeSlashes = false;
                        if (beforeSlashes) Streams.PutC(Str.Get(pos), dw);
                        else if (Str.Get(pos) == 'p') plural = true;
                    }
                }
                return plural ? InterValuePairs.FromPluralDword(IBM, dw) : InterValuePairs.FromSingularDword(IBM, dw);
            }
        }
        if (Str.GetAt(S, from) == '"' && Str.GetAt(S, to) == '"')
        {
            // Parse this as a double-quoted string literal
            var dw = Str.New();
            for (var pos = Str.Start(S); Str.InRange(pos); pos = Str.Forward(pos))
                if (pos.Index > from && pos.Index < to)
                    Streams.PutC(Str.Get(pos), dw);
            return InterValuePairs.FromText(IBM, dw);
        }
        if ((Str.GetAt(S, from) == '$' && Str.GetAt(S, from + 1) == '+') ||
            (Str.GetAt(S, from) == '$' && Str.GetAt(S, from + 1) == '-'))
        {
            // Parse this as a real literal
            var rw = Str.New();
            for (var pos = Str.Start(S); Str.InRange(pos); pos = Str.Forward(pos))
                if (pos.Index > from + 1 && pos.Index <= to)
                    Streams.PutC(Str.Get(pos), rw);
            return InterValuePairs.RealFromI6Notation(IBM, rw);
        }

        // Attempt to parse this as a hex, binary or decimal literal
        {
            int sign = 1;
            var bad = false;
            uint numberBase = 10;
            if (Str.GetAt(S, from) == '(' && Str.GetAt(S, to) == ')') { from++; to--; }
            while (Characters.IsWhitespace(Str.GetAt(S, from))) from++;
            while (Characters.IsWhitespace(Str.GetAt(S, to))) to--;
            if (Str.GetAt(S, from) == '-') { sign = -1; from++; }
            else if (Str.GetAt(S, from) == '$')
            {
                from++; numberBase = 16;
                if (Str.GetAt(S, from) == '$')
                {
                    from++; numberBase = 2;
                }
            }
            long N = 0;
            for (var pos = Str.Start(S); Str.InRange(pos); pos = Str.Forward(pos))
            {
                if (pos.Index < from) continue;
                if (pos.Index > to) continue;
                uint c = Str.Get(pos), d;
                if (c >= 'a' && c <= 'z') d = c - 'a' + 10;
                else if (c >= 'A' && c <= 'Z') d = c - 'A' + 10;
                else if (c >= '0' && c <= '9') d = c - '0';
                else { bad = true; break; }
                if (d > numberBase) { bad = true; break; }
                N = unchecked(numberBase * N + d);
                if (pos.Index > 34) { bad = true; break; }
            }
            if (!bad)
            {
                N = unchecked(sign * N);
                return InterValuePairs.Number(unchecked((uint)N));
            }
        }

        // Attempt to parse this as a boolean literal
        if (Str.Eq(S, Str.Literal("true"))) return InterValuePairs.Number(1);
        if (Str.Eq(S, Str.Literal("false"))) return InterValuePairs.Number(0);

        if (verbal)
        {
            // Attempt to parse this as a command grammar token
            foreach (var (token, id, name) in GrammarTokens)
                if (Str.Eq(S, Str.Literal(token)))
                    return InterValuePairs.Symbolic(IBM, RunningPipelines.EnsureSymbol(step, id, Str.Literal(name)));
            var mr = new MatchResults();
            if (Regexp.Match(mr, S, "scope=([A-Za-z0-9_`]+)"))
            {
                var symb = Wiring.CableEnd(Wiring.FindSocket(I, mr.Exp[0]));
                if (symb is not null)
                {
                    if (marker is not null) marker.Value = 0;
                    return InterValuePairs.Symbolic(IBM, symb);
                }
                errors.Issue("can't find any scope routine called '%S'", mr.Exp[0]);
                return InterValuePairs.Number(1);
            }
            if (Regexp.Match(mr, S, "noun=([A-Za-z0-9_`]+)"))
            {
                var symb = Wiring.CableEnd(Wiring.FindSocket(I, mr.Exp[0]));
                if (symb is not null)
                {
                    if (marker is not null) marker.Value = 1;
                    return InterValuePairs.Symbolic(IBM, symb);
                }
                errors.Issue("can't find any noun routine called '%S'", mr.Exp[0]);
                return InterValuePairs.Number(1);
            }
        }

        // Attempt to parse this as an identifier name for something already defined by this kit
        {
            var symb = Wiring.FindSocket(I, S);
            if (symb is not null) return InterValuePairs.Symbolic(IBM, symb);
        }

        // Parse this as a possibly computed value
        {
            var sch = m.Building.Schemas.FromText(S, errors.GetCurrentLocation());
            var excessTokens = false;
            var resultS = ComputeR(step, IBM, sch.NodeTree, ref excessTokens);
            if (resultS is null)
            {
                errors.Issue("Inform 6 constant too complex", S);
                return InterValuePairs.Number(1);
            }
            return InterValuePairs.Symbolic(IBM, resultS);
        }
    }

    private static readonly (string Token, int Id, string Name)[] GrammarTokens =
    [
        ("*", RunningPipelines.VerbDirectiveDividerRpsym, "VERB_DIRECTIVE_DIVIDER"),
        ("->", RunningPipelines.VerbDirectiveResultRpsym, "VERB_DIRECTIVE_RESULT"),
        ("reverse", RunningPipelines.VerbDirectiveReverseRpsym, "VERB_DIRECTIVE_REVERSE"),
        ("/", RunningPipelines.VerbDirectiveSlashRpsym, "VERB_DIRECTIVE_SLASH"),
        ("special", RunningPipelines.VerbDirectiveSpecialRpsym, "VERB_DIRECTIVE_SPECIAL"),
        ("number", RunningPipelines.VerbDirectiveNumberRpsym, "VERB_DIRECTIVE_NUMBER"),
        ("noun", RunningPipelines.VerbDirectiveNounRpsym, "VERB_DIRECTIVE_NOUN"),
        ("multi", RunningPipelines.VerbDirectiveMultiRpsym, "VERB_DIRECTIVE_MULTI"),
        ("multiinside", RunningPipelines.VerbDirectiveMultiinsideRpsym, "VERB_DIRECTIVE_MULTIINSIDE"),
        ("multiheld", RunningPipelines.VerbDirectiveMultiheldRpsym, "VERB_DIRECTIVE_MULTIHELD"),
        ("held", RunningPipelines.VerbDirectiveHeldRpsym, "VERB_DIRECTIVE_HELD"),
        ("creature", RunningPipelines.VerbDirectiveCreatureRpsym, "VERB_DIRECTIVE_CREATURE"),
        ("topic", RunningPipelines.VerbDirectiveTopicRpsym, "VERB_DIRECTIVE_TOPIC"),
        ("multiexcept", RunningPipelines.VerbDirectiveMultiexceptRpsym, "VERB_DIRECTIVE_MULTIEXCEPT"),
    ];

    private static InterSymbol? ComputeR(PipelineStep step, InterBookmark IBM, InterSchemaNode? isn, ref bool excessTokens)
    {
        if (isn is null) return null;
        if (isn.IsnType == InterSchemas.SubexpressionIsnt)
            return ComputeR(step, IBM, isn.ChildNode, ref excessTokens);
        if (isn.IsnType == InterSchemas.OperationIsnt)
        {
            uint op;
            if (isn.IsnClarifier == Primitives.PlusBip) op = ConstantInstruction.ConstListFormatSum;
            else if (isn.IsnClarifier == Primitives.TimesBip) op = ConstantInstruction.ConstListFormatProduct;
            else if (isn.IsnClarifier == Primitives.MinusBip) op = ConstantInstruction.ConstListFormatDifference;
            else if (isn.IsnClarifier == Primitives.DivideBip) op = ConstantInstruction.ConstListFormatQuotient;
            else if (isn.IsnClarifier == Primitives.UnaryminusBip)
            {
                // Calculate unary minus
                var u2 = ComputeR(step, IBM, isn.ChildNode, ref excessTokens);
                if (u2 is null) return null;
                return ComputeBinaryOp(ConstantInstruction.ConstListFormatDifference, step, IBM, null, u2);
            }
            else return null;
            // Calculate binary operation
            var i1 = ComputeR(step, IBM, isn.ChildNode, ref excessTokens);
            var i2 = ComputeR(step, IBM, isn.ChildNode!.NextNode, ref excessTokens);
            if (i1 is null || i2 is null) return null;
            return ComputeBinaryOp(op, step, IBM, i1, i2);
        }
        if (isn.IsnType == InterSchemas.ExpressionIsnt)
        {
            var t = isn.ExpressionTokens;
            if (t is null || t.Next is not null) { excessTokens = true; return null; }
            return ComputeEval(step, IBM, t);
        }
        return null;
    }

    private static InterSymbol ComputeBinaryOp(uint op, PipelineStep step, InterBookmark IBM,
        InterSymbol? i1, InterSymbol? i2)
    {
        var m = step.Pipeline.Module;
        var pack = InterBookmark.Package(IBM);
        var resultS = NewCcvSymbol(m, pack);
        var MID = InterSymbolsTable.IdAtBookmark(IBM, resultS);
        var KID = InterTypes.ToTid(InterBookmark.Scope(IBM), InterTypes.Unchecked());
        var B = (uint)InterBookmark.Baseline(IBM) + 1;
        var pairList = Inode.NewWith3DataFields(IBM, InterInstruction.ConstantIst, MID, KID, op, null, B);
        var pos = pairList.W.Extent;
        Inode.ExtendInstructionBy(pairList, 4);
        InterValuePairs.Set(pairList, pos,
            i1 is not null ? InterValuePairs.Symbolic(IBM, i1) : InterValuePairs.Number(0));
        InterValuePairs.Set(pairList, pos + 2,
            i2 is not null ? InterValuePairs.Symbolic(IBM, i2) : InterValuePairs.Number(0));
        Produce.Guard(m.Bytecode, VerifyingInter.Instruction(InterBookmark.Package(IBM), pairList));
        NodePlacement.MoveToMovingBookmark(pairList, IBM);
        return resultS;
    }

    private static InterSymbol? ComputeEval(PipelineStep step, InterBookmark IBM, InterSchemaToken t)
    {
        var m = step.Pipeline.Module;
        var I = InterBookmark.Tree(IBM)!;
        switch (t.IstType)
        {
            case InterSchemas.NumberIstt:
            case InterSchemas.BinNumberIstt:
            case InterSchemas.HexNumberIstt:
                {
                    // This leaf is a literal number of some kind
                    var pack = InterBookmark.Package(IBM);
                    InterPair val;
                    if (t.ConstantNumber >= 0)
                    {
                        val = InterValuePairs.Number((uint)t.ConstantNumber);
                    }
                    else
                    {
                        val = InterValuePairs.NumberFromI6Notation(t.Material, out _);
                        if (InterValuePairs.IsUndef(val)) return null;
                    }
                    var resultS = NewCcvSymbol(m, pack);
                    var B = (uint)InterBookmark.Baseline(IBM) + 1;
                    Produce.Guard(m.Bytecode, ConstantInstruction.New(IBM, resultS, InterTypes.Unchecked(), val, B, null));
                    return resultS;
                }
            case InterSchemas.IdentifierIstt:
                {
                    // This leaf is a symbol name
                    var resultS = LargeScale.FindArchitecturalSymbol(I, t.Material);
                    if (resultS is not null) return resultS;
                    resultS = Wiring.FindSocket(I, t.Material);
                    if (resultS is not null) return resultS;
                    return Wiring.Plug(I, t.Material);
                }
        }
        return null;
    }

    /// <summary>Upstream's <c>CompileSplatsStage::new_ccv_symbol</c>, numbering with its global <c>ccs_count</c>.</summary>
    private static InterSymbol NewCcvSymbol(PipelineModule m, InterPackage? pack)
    {
        var NN = Str.New();
        m.Foundation.WriteTo(NN, "Computed_Constant_Value_%d", m.CcsCount++);
        var resultS = InterSymbolsTable.SymbolFromNameCreating(InterPackage.Scope(pack), NN);
        InterSymbol.SetFlag(resultS, InterSymbol.MakeNameUniqueIsymf);
        return resultS;
    }

    // ------------------------------------------------------------------------
    // Delegating the work of compiling function bodies

    private static bool FunctionBody(CompileSplatsState css, InterBookmark IBM, InterPackage? blockPackage, uint offset,
        TextStream body, InterBookmark bb, TextStream identifier, TextStream? nameSpace, TextProvenance provenance)
    {
        if (Str.IsWhitespace(body)) return false;
        var req = new FunctionBodyRequest
        {
            BlockBookmark = bb,
            Enclosure = Packaging.Enclosure(InterBookmark.Tree(IBM)!),
        };
        req.Position = Packaging.BubbleAt(IBM);
        req.BlockPackage = blockPackage;
        req.Pass2Offset = (int)offset - 2;
        req.Body = Str.Duplicate(body);
        req.Identifier = Str.Duplicate(identifier);
        req.Namespace = Str.Duplicate(nameSpace);
        req.Provenance = provenance;
        css.FunctionBodiesToCompile.Add(req);
        return true;
    }

    private static bool FunctionBodies(PipelineStep step, CompileSplatsState css, InterTree I)
    {
        var m = step.Pipeline.Module;
        var f = m.Foundation;
        var b = m.Building;
        var errorsOccurred = false;
        foreach (var req in css.FunctionBodiesToCompile)
        {
            f.LogIf(b.SchemaCompilationDA, "=======\n\nFunction (%S) len %d: '%S'\n\n",
                InterPackage.Name(req.BlockPackage), Str.Len(req.Body), req.Body);
            if (Provenance.IsSomewhere(req.Provenance))
                f.LogIf(b.SchemaCompilationDA, "Function provenance %f, line %d\n\n",
                    Provenance.GetFilename(req.Provenance), Provenance.GetLine(req.Provenance));
            var sch = b.Schemas.FromText(req.Body, req.Provenance);
            if ((sch.ParsingErrors?.Count ?? 0) > 0)
            {
                ReportKitErrors(m, sch, req);
            }
            else
            {
                if (f.DebuggingLog.AspectSwitchedOn(b.SchemaCompilationDA)) InterSchemas.Log(f, f.DebugLog, sch);
                // Compile this function body
                Produce.SetFunction(I, req.BlockPackage);
                Packaging.SetState(I, req.Position, req.Enclosure);
                Produce.PushNewCodePosition(I, req.Position);
                var VH = Holsters.New(Holsters.InterVoidVhmode);
                var scope1 = InterPackage.Scope(req.BlockPackage);
                var modulePack = step.Pipeline.Ephemera.AssimilationModules[step.TreeArgument];
                var scope2 = InterPackage.Scope(modulePack);
                var finder = IdentifierFinders.CommonNamesOnly();
                IdentifierFinders.NextPriority(ref finder, scope1);
                IdentifierFinders.NextPriority(ref finder, scope2);
                IdentifierFinders.SetNamespace(ref finder, req.Namespace);
                Produce.Provenance(I, req.Provenance);
                EmitInterSchemas.Emit(I, VH, sch, finder, null, null, null);
                Produce.Provenance(I, Provenance.Nowhere());
                ReportKitErrors(m, sch, req);
                Produce.PopCodePosition(I);
                Produce.SetFunction(I, null);
            }
            if ((sch.ParsingErrors?.Count ?? 0) > 0) errorsOccurred = true;
        }
        return errorsOccurred;
    }

    private static void ReportKitErrors(PipelineModule m, InterSchema sch, FunctionBodyRequest req)
    {
        if ((sch.ParsingErrors?.Count ?? 0) == 0) return;
        var errors = m.Building.Schemas.Errors;
        foreach (var err in sch.ParsingErrors!)
        {
            errors.SetCurrentLocation(err.Provenance);
            var msg = Str.New();
            m.Foundation.WriteTo(msg, "in function '%S': %S", req.Identifier, err.Message);
            errors.Issue("Inform 6 syntax error %S", msg);
        }
        errors.ClearCurrentLocation();
    }
}
