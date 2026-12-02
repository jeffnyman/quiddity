// Ported from Inform 7, inter/pipeline-module: Chapter 3/Parsing Stages.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Literate;

namespace Quiddity.Pipeline;

/// <summary>
/// The stages <c>load-kit-source</c> and <c>parse-insertions</c>, which turn raw
/// I6T source into <c>SPLAT_IST</c> nodes, one for each directive (upstream's
/// <c>ParsingStages::</c>).
/// </summary>
public static class ParsingStages
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "load-kit-source", RunLoadKitSource, ParsingPipelines.KitStageArg, true);
        ParsingPipelines.NewStage(m, "parse-insertions", RunParseInsertions, ParsingPipelines.NoStageArg, false);
    }

    /// <summary>Upstream's <c>rpi_docket_state</c>: the state carried in the tangler's docket.</summary>
    private sealed class RpiDocketState
    {
        public InterBookmark AssimilationPoint = null!;
        public TextStream Namespace = null!;
        public TextProvenance Provenance;
        public PipelineModule Module = null!;
    }

    public static bool RunLoadKitSource(PipelineStep step)
    {
        var m = step.Pipeline.Module;
        var I = step.Ephemera.Tree!;
        var mainPackage = LargeScale.MainPackage(I);

        // Create a module to hold the Inter read in from this kit
        var IBM = InterBookmark.AtEndOfThisPackage(mainPackage);
        var moduleName = LargeScale.PackageType(I, Str.Literal("_module"));
        Produce.Guard(m.Bytecode, PackageInstruction.New(IBM, step.StepArgument,
            InterTypes.Unchecked(), false, moduleName, 1, null, out var modulePack));
        step.Pipeline.Ephemera.AssimilationModules[step.TreeArgument] = modulePack;

        var namespacename = Str.New();
        var docket = MakeDocket(step, I, namespacename);
        var tangled = Str.New();
        var lit = m.Literate ?? throw new InvalidOperationException("load-kit-source needs the literate module");
        lit.Tangler.TangleWebDirectoryWithDocket(tangled, docket, step.Ephemera.TheKit,
            lit.Languages.FindWithoutContext(Str.Literal("Inform 6"))!);
        ReceiveRaw(tangled, docket);
        return true;
    }

    /// <summary>Upstream's <c>rpi_state</c>.</summary>
    private sealed class RpiState
    {
        public TangleDocket Docket = null!;
        public PipelineStep Step = null!;
    }

    public static bool RunParseInsertions(PipelineStep step)
    {
        var I = step.Ephemera.Tree!;
        var namespacename = Str.New();
        var docket = MakeDocket(step, I, namespacename);
        var rpis = new RpiState { Docket = docket, Step = step };
        InterTree.Traverse(I, VisitInsertions, rpis, null, (int)InterInstruction.InsertIst);
        return true;
    }

    private static void VisitInsertions(InterTree I, InterTreeNode P, object? state)
    {
        var insertion = InsertInstruction.Insertion(P);
        var rpis = (RpiState)state!;
        var docket = rpis.Docket;
        var docketState = (RpiDocketState)docket.State!;
        var m = docketState.Module;
        docketState.AssimilationPoint = InterBookmark.AfterThisNode(P);
        docketState.Provenance = InsertInstruction.Provenance(P);
        var tangled = Str.New();
        m.Literate!.Tangler.TangleCodeWithDocket(tangled, docket, insertion,
            TextFiles.At(null, docketState.Provenance.LineNumber),
            m.Literate.Languages.FindWithoutContext(Str.Literal("Inform 6")));
        ReceiveRaw(tangled, docket);
        var replacing = InsertInstruction.Replacing(P);
        if (Str.Len(replacing) > 0)
            rpis.Step.Pipeline.Ephemera.ReplacementsList[rpis.Step.TreeArgument].Add(replacing!);
    }

    /// <summary>Upstream's paragraph "Make a suitable simple tangler docket".</summary>
    private static TangleDocket MakeDocket(PipelineStep step, InterTree I, TextStream namespacename)
    {
        var m = step.Pipeline.Module;
        var assimilationPackage = step.Pipeline.Ephemera.AssimilationModules[step.TreeArgument]
            ?? LargeScale.MainPackage(I);
        var state = new RpiDocketState
        {
            AssimilationPoint = InterBookmark.AtEndOfThisPackage(assimilationPackage),
            Namespace = namespacename,
            Provenance = Provenance.Nowhere(),
            Module = m,
        };
        var errors = m.Building.Schemas.Errors;
        var f = m.Foundation;
        return m.Literate!.Tangler.NewDocket(
            (output, command, argument, docket) => ReceiveCommand(f, errors, command, argument),
            (material, docket) => IssueTanglingError(f, errors, null,
                "use of (+ ... +) in kit source has been withdrawn: '%S'", material),
            (material, docket) => LineMarker(f, material, docket),
            (at, message, quote) => IssueTanglingError(f, errors, at, message, quote),
            state);
    }

    /// <summary>
    /// Errors from the tangler, and from the I6T reader, come here: upstream's
    /// <c>ParsingStages::issue_tangling_error</c>.
    /// </summary>
    private static void IssueTanglingError(FoundationModule f, I6Errors errors, TextFilePosition? at,
        string message, TextStream? quote)
    {
        if (at is not null)
        {
            var name = Str.New();
            f.WriteTo(name, "%f", at.TextFileFilename);
            errors.SetCurrentLocation(Provenance.AtFileAndLine(name, at.LineCount));
        }
        errors.Issue(message, quote);
    }

    private static readonly string[] WithdrawnCommands =
    [
        "plugin", "type", "open-file", "close-file", "lines", "endlines", "open-index",
        "close-index", "index-page", "index-element", "index", "log", "log-phase",
        "progress-stage", "counter", "value", "read-assertions", "callv", "call", "array",
        "marker", "testing-routine", "testing-command",
    ];

    private static void ReceiveCommand(FoundationModule f, I6Errors errors, TextStream command, TextStream argument)
    {
        var withdrawn = false;
        foreach (var c in WithdrawnCommands)
            if (Str.EqWideString(command, c)) { withdrawn = true; break; }
        f.Log("command: <%S> argument: <%S>\n", command, argument);
        if (withdrawn)
            IssueTanglingError(f, errors, null,
                "the template command '{-%S}' has been withdrawn in this version of Inform", command);
        else
            IssueTanglingError(f, errors, null, "no such {-command} as '%S'", command);
    }

    private static void LineMarker(FoundationModule f, TextStream? material, TangleDocket docket)
    {
        var tfp = docket.At;
        f.WriteTo(material, "! LINEMARKER %d %f\n", TextFiles.GetLineCount(tfp), TextFiles.GetFilename(tfp));
    }

    private const int IgnoreWsI6tbit = 1;
    private const int DquotedI6tbit = 2;
    private const int SquotedI6tbit = 4;
    private const int CommentedI6tbit = 8;
    private const int RoutinedI6tbit = 16;
    private const int ContentOnLineI6tbit = 32;
    private const int NoteLinesI6tbit = 64;
    private const int SubordinateI6tbits = CommentedI6tbit + SquotedI6tbit + DquotedI6tbit + RoutinedI6tbit;

    private static readonly TextStream LinemarkerText = Str.Literal("! LINEMARKER ");

    /// <summary>
    /// Divides raw I6 code into directives at <c>;</c> boundaries outside quotes,
    /// comments and routines, splatting each in turn.
    /// </summary>
    private static void ReceiveRaw(TextStream S, TangleDocket docket)
    {
        var R = Str.New();
        var mode = IgnoreWsI6tbit + NoteLinesI6tbit;
        var state = (RpiDocketState)docket.State!;
        var lc = Provenance.GetLine(state.Provenance);
        for (var pos = 0; pos < Str.Len(S); pos++)
        {
            var c = Str.GetAt(S, pos);
            if (c == 10 || c == 13) { c = '\n'; lc++; }
            if (c == '!' && Str.IncludesAt(S, pos, LinemarkerText))
            {
                var fileText = Str.New();
                var numberText = Str.New();
                var inNumber = true;
                for (pos += 13; pos < Str.Len(S); pos++)
                {
                    var c2 = Str.GetAt(S, pos);
                    if (c2 == 10 || c2 == 13) break;
                    if (c2 == ' ' && inNumber) { inNumber = false; continue; }
                    if (inNumber) Streams.PutC(c2, numberText);
                    else Streams.PutC(c2, fileText);
                }
                lc = Str.Atoi(numberText, 0);
                state.Provenance = Provenance.AtFileAndLine(fileText, lc);
                continue;
            }
            if ((mode & IgnoreWsI6tbit) != 0)
            {
                if (c == '\n' || Characters.IsWhitespace(c)) continue;
                mode -= IgnoreWsI6tbit;
                if ((mode & NoteLinesI6tbit) != 0)
                {
                    mode -= NoteLinesI6tbit;
                    Provenance.SetLine(ref state.Provenance, lc);
                }
            }
            if (c == '!' && (mode & (DquotedI6tbit + SquotedI6tbit)) == 0)
                mode |= CommentedI6tbit;
            if ((mode & CommentedI6tbit) != 0)
            {
                if (c == '\n') mode -= CommentedI6tbit;
                else continue;
            }
            if (c == '[' && (mode & SubordinateI6tbits) == 0)
                mode |= RoutinedI6tbit;
            if ((mode & RoutinedI6tbit) != 0)
            {
                if (c == ']' && (mode & (DquotedI6tbit + SquotedI6tbit + CommentedI6tbit)) == 0)
                    mode -= RoutinedI6tbit;
            }
            if (c == '\'' && (mode & (DquotedI6tbit + CommentedI6tbit)) == 0)
            {
                if ((mode & SquotedI6tbit) != 0) mode -= SquotedI6tbit;
                else mode |= SquotedI6tbit;
            }
            if (c == '"' && (mode & (SquotedI6tbit + CommentedI6tbit)) == 0)
            {
                if ((mode & DquotedI6tbit) != 0) mode -= DquotedI6tbit;
                else mode |= DquotedI6tbit;
            }
            if (c != '\n')
            {
                if (!Characters.IsWhitespace(c)) mode |= ContentOnLineI6tbit;
            }
            else
            {
                if ((mode & ContentOnLineI6tbit) != 0) mode -= ContentOnLineI6tbit;
                else if ((mode & SubordinateI6tbits) == 0) continue;
            }
            Streams.PutC(c, R);
            if (c == ';' && (mode & SubordinateI6tbits) == 0)
            {
                Splat(R, docket);
                Provenance.SetLine(ref state.Provenance, lc);
                mode = IgnoreWsI6tbit + NoteLinesI6tbit;
            }
        }
        Splat(R, docket);
        Provenance.SetLine(ref state.Provenance, lc);
        Str.Clear(S);
    }

    /// <summary>Makes a <c>SPLAT_IST</c> node from the splat buffer, which it then empties.</summary>
    private static void Splat(TextStream R, TangleDocket docket)
    {
        if (Str.Len(R) == 0) return;
        var state = (RpiDocketState)docket.State!;
        var m = state.Module;
        var errors = m.Building.Schemas.Errors;
        errors.SetCurrentLocation(state.Provenance);

        var A = Str.New();
        // Find annotation, if any
        var verdict = I6Annotations.Check(R);
        if (verdict == -1)
        {
            errors.Issue("this +annotation is malformed: '%S'", R);
        }
        else
        {
            for (var i = 0; i < verdict; i++) Streams.PutC(Str.GetAt(R, i), A);
            Str.TrimWhiteSpace(A);
            Str.DeleteNCharacters(R, verdict);
        }

        var I6Dir = FindDirective(errors, R);
        if (I6Dir != SplatInstruction.WhitespacePlm)
        {
            // Splat the directive
            var IBM = state.AssimilationPoint;
            Streams.PutC('\n', R);
            Filename? F = null;
            uint lc = 0;
            if (Provenance.IsSomewhere(state.Provenance))
            {
                F = Provenance.GetFilename(state.Provenance);
                lc = (uint)Provenance.GetLine(state.Provenance);
            }
            Produce.Guard(m.Bytecode, SplatInstruction.New(IBM, R, I6Dir, A, state.Namespace,
                F, lc, (uint)(InterBookmark.Baseline(IBM) + 1), null));
        }
        else
        {
            var IA = I6Annotations.Parse(A);
            if (IA is not null && Str.EqInsensitive(IA.Identifier, Str.Literal("namespace")))
                RespondToNamespaceChange(errors, state, IA);
            else
                errors.Issue("the annotation '%S' seems not to apply to any directive: " +
                    "only '+namespace' can do that", A);
            errors.ClearCurrentLocation();
        }
        Str.Clear(R);
    }

    private static readonly (string Name, uint Plm)[] Directives =
    [
        ("Ifdef", SplatInstruction.IfdefPlm), ("Ifndef", SplatInstruction.IfndefPlm),
        ("Iftrue", SplatInstruction.IftruePlm), ("Ifnot", SplatInstruction.IfnotPlm),
        ("Endif", SplatInstruction.EndifPlm), ("OrigSource", SplatInstruction.OrigsourcePlm),
        ("Stub", SplatInstruction.StubPlm), ("Constant", SplatInstruction.ConstantPlm),
        ("Global", SplatInstruction.GlobalPlm), ("Array", SplatInstruction.ArrayPlm),
        ("Attribute", SplatInstruction.AttributePlm), ("Property", SplatInstruction.PropertyPlm),
        ("Verb", SplatInstruction.VerbPlm), ("Fake_action", SplatInstruction.FakeactionPlm),
        ("Object", SplatInstruction.ObjectPlm), ("Default", SplatInstruction.DefaultPlm),
    ];

    private static readonly string[] UnsupportedDirectives =
    [
        "Ifv3", "Ifv5", "Iffalse", "Abbreviate", "Dictionary", "Import", "Link", "Lowstring",
        "Message", "Replace", "Switches", "Trace", "Undef", "Version",
    ];

    /// <summary>Upstream's paragraph "Find directive".</summary>
    private static uint FindDirective(I6Errors errors, TextStream R)
    {
        uint I6Dir;
        var mr = new MatchResults();
        if (Regexp.Match(mr, R, " *(%[) *(%c*);%c*"))
        {
            I6Dir = SplatInstruction.RoutinePlm;
        }
        else if (Regexp.Match(mr, R, " *#*(%C+) *(%c*);%c*"))
        {
            I6Dir = SplatInstruction.MysteryPlm;
            foreach (var (name, plm) in Directives)
                if (Str.EqInsensitive(mr.Exp[0], Str.Literal(name))) { I6Dir = plm; break; }
        }
        else
        {
            I6Dir = SplatInstruction.WhitespacePlm;
            for (var i = 0; i < Str.Len(R); i++)
                if (!Characters.IsWhitespace(Str.GetAt(R, i)) && Str.GetAt(R, i) != ';')
                    I6Dir = SplatInstruction.MysteryPlm;
        }
        if (I6Dir == SplatInstruction.MysteryPlm)
        {
            var known = false;
            foreach (var name in UnsupportedDirectives)
                if (Str.EqInsensitive(mr.Exp[0], Str.Literal(name))) { known = true; break; }
            if (known)
                errors.Issue(
                    "this Inform 6 directive is not supported in kits or '(-' inclusions: '%S' " +
                    "(only #Ifdef, #Ifndef, #Iftrue, #Ifnot, #Endif, #OrigSource, #Stub, Constant, Global, " +
                    "Array, Attribute, Property, Verb, Fake_action, Object, Default are " +
                    "supported)", R);
            else
                errors.Issue("this is not an Inform 6 directive", R);
        }
        return I6Dir;
    }

    /// <summary>Upstream's paragraph "Respond to a change of namespace".</summary>
    private static void RespondToNamespaceChange(I6Errors errors, RpiDocketState state, I6Annotation IA)
    {
        var ns = state.Namespace;
        Str.Clear(ns);
        int isPrivate = -1; // NOT_APPLICABLE
        foreach (var term in IA.Terms ?? [])
        {
            if (Str.EqInsensitive(term.Key, Str.Literal("_")))
            {
                Str.Concatenate(ns, term.Value);
            }
            else if (Str.EqInsensitive(term.Key, Str.Literal("access")))
            {
                if (Str.EqInsensitive(term.Value, Str.Literal("private"))) isPrivate = 1;
                else if (Str.EqInsensitive(term.Value, Str.Literal("public"))) isPrivate = 0;
                else errors.Issue(
                    "in a +namespace annotation, the 'access' must be 'private' or " +
                    "'public', not '%S'", term.Value);
            }
            else
            {
                errors.Issue("the +namespace annotation does not take the term '%S'", term.Key);
            }
        }

        // Vet the new namespace name
        var badName = false;
        for (var i = 0; i < Str.Len(ns); i++)
        {
            var c = Str.GetAt(ns, i);
            if (i == 0)
            {
                if (!Characters.IsAlpha(c)) badName = true;
            }
            else
            {
                if (!Characters.IsAlnum(c) && c != '_') badName = true;
            }
        }
        if (badName)
            errors.Issue(
                "the namespace '%S' is not allowed: namespace names should begin " +
                "with a letter and contain only alphanumeric characters or '_'", ns);
        if (Str.Len(ns) == 0)
            errors.Issue(
                "'+namespace()' is not allowed: use '+namespace(main);' to return " +
                "to the global namespace", null);
        if (Str.Eq(ns, Str.Literal("main"))) Str.Clear(ns);
        else if (Str.EqInsensitive(ns, Str.Literal("main")))
            errors.Issue(
                "'+namespace(...)' names are case-sensitive: use 'main', not '%S', " +
                "to return to the global namespace", ns);
        if (Str.Eq(ns, Str.Literal("replaced")))
        {
            errors.Issue("the namespace 'replaced' is reserved, and cannot be used directly", null);
            Str.Clear(ns);
        }

        if (isPrivate == 1) Streams.PutC('-', ns);
        if (isPrivate == 0) Streams.PutC('+', ns);
    }
}
