// Ported from inweb, literate module: Chapter 4/The Tangler.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

/// <summary>
/// The settings for one tangle (upstream's <c>tangle_docket</c>): optional callbacks for
/// commands in braces, <c>(+ ... +)</c> material, source markers and errors, any of which
/// may be null to take no special action.
/// </summary>
public sealed class TangleDocket
{
    /// <summary>Called with the output, command, argument and docket for <c>{-command:argument}</c>.</summary>
    public Action<TextStream?, TextStream, TextStream, TangleDocket>? CommandCallback;

    /// <summary>Called with the material and docket for <c>(+ material +)</c>.</summary>
    public Action<TextStream, TangleDocket>? BplusCallback;

    /// <summary>Called with the output and docket in place of a line marker; <see cref="At"/> gives the position.</summary>
    public Action<TextStream?, TangleDocket>? SourceMarkerCallback;

    /// <summary>Called with a position, a format containing <c>%S</c>, and the message.</summary>
    public Action<TextFilePosition, string, TextStream>? ErrorCallback;

    public object? State;
    public TextFilePosition At = TextFiles.Nowhere();
    public TangleTarget? Target;
    public List<LsConventions> Conventions = [];
    public Pathname? ExternalPath;
    public List<TangleExternalFile> ExternalFiles = [];
}

/// <summary>A side file written during a tangle (upstream's <c>tangle_external_file</c>).</summary>
public sealed class TangleExternalFile
{
    public Filename? Fn;
    public TextStream? Stream;
}

/// <summary>Transforming literate source into regular code (upstream's <c>Tangler::</c>).</summary>
public sealed class Tangler(LiterateModule lit)
{
    public const int VeryEarlyTangleSegment = 1;
    public const int EarlyTangleSegment = 2;
    public const int MainTangleSegment = 3;
    public const int LateTangleSegment = 4;
    public const int VeryLateTangleSegment = 5;

    public const int MaxExtractFiles = 10;

    private FoundationModule F => lit.Foundation;

    public TangleDocket NewDocket(
        Action<TextStream?, TextStream, TextStream, TangleDocket>? b,
        Action<TextStream, TangleDocket>? c,
        Action<TextStream?, TangleDocket>? d,
        Action<TextFilePosition, string, TextStream>? e,
        object? initialState)
    {
        var docket = new TangleDocket
        {
            CommandCallback = b,
            BplusCallback = c,
            SourceMarkerCallback = d,
            ErrorCallback = e,
            State = initialState,
            At = TextFiles.Nowhere(),
            Target = null,
            Conventions = [lit.Conventions.Generic()],
            ExternalPath = null,
            ExternalFiles = [],
        };
        return docket;
    }

    public TextStream ObtainSideStream(TangleDocket docket, Filename f)
    {
        foreach (var existing in docket.ExternalFiles)
            if (Filenames.Eq(f, existing.Fn))
                return existing.Stream!;
        var tef = new TangleExternalFile { Fn = f };
        tef.Stream = Streams.OpenToFile(F, f, TextEncoding.Utf8);
        if (tef.Stream is null) F.Errors.FatalWithFile("unable to write tangle file", f);
        docket.ExternalFiles.Add(tef);
        return tef.Stream!;
    }

    public static void FinishWithDocket(TangleDocket docket)
    {
        foreach (var tef in docket.ExternalFiles)
            Streams.Close(tef.Stream);
    }

    /// <summary>Tangles a small excerpt of code held in memory, as a single unit of literate source.</summary>
    public void TangleCodeWithDocket(TextStream? output, TangleDocket docket, TextStream? text, TextFilePosition origin,
        ProgrammingLanguage? language)
    {
        docket.Target = TangleTargets.AdHocTarget(language);
        docket.At = origin;
        var lsu = lit.LiterateSource.CodeFragmentToUnit(lit.WebNotation.Default(false), language, text, docket.At);
        ReportErrors(docket, lsu);
        docket.ExternalFiles = [];
        TangleHolonsInSegment(output, lsu, docket, MainTangleSegment);
        FinishWithDocket(docket);
    }

    /// <summary>Loads the web at a path, in the given language, and tangles it.</summary>
    public void TangleWebDirectoryWithDocket(TextStream? output, TangleDocket docket, Pathname? p, ProgrammingLanguage language)
    {
        var d = lit.Wcl.ReadWebOrHalt(p, null, null);
        var w = WebStructure.FromDeclaration(d)!;
        WebStructure.SetLanguage(w, language);
        lit.WebStructure.ReadWebSource(w, false, false);
        docket.Target = TangleTargets.PrimaryTarget(w);
        lit.Conventions.Establish(w, null);
        docket.Conventions = w.Conventions;
        TangleWebInner(output, docket, w, null);
    }

    /// <summary>Tangles a web already loaded.</summary>
    public void TangleWeb(TextStream? output, LsWeb w, Pathname? extractsPath, TangleTarget? target)
    {
        var docket = NewDocket(null, null, null, null, null);
        docket.Target = target;
        docket.Conventions = w.Conventions;
        docket.ExternalPath = extractsPath;
        TangleWebInner(output, docket, w, extractsPath);
    }

    public static int SegmentOfPar(LsParagraph par)
    {
        if (LiterateSource.ParContainsVeryEarlyCode(par)) return VeryEarlyTangleSegment;
        if (LiterateSource.ParContainsEarlyCode(par)) return EarlyTangleSegment;
        if (LiterateSource.ParContainsLateCode(par)) return LateTangleSegment;
        if (LiterateSource.ParContainsVeryLateCode(par)) return VeryLateTangleSegment;
        return MainTangleSegment;
    }

    public void ReportErrors(TangleDocket docket, LsUnit lsu)
    {
        if (docket.ErrorCallback is not null)
        {
            foreach (var error in lsu.Errors)
            {
                if (error.Warning)
                {
                    var msg = Str.New();
                    F.WriteTo(msg, "warning: %S", error.Message);
                    docket.ErrorCallback(error.Tfp, "tangle warning: '%S'", msg);
                }
                else
                {
                    docket.ErrorCallback(error.Tfp, "tangle error: '%S'", error.Message);
                }
            }
        }
    }

    public void TangleWebInner(TextStream? output, TangleDocket docket, LsWeb w, Pathname? extractsPath)
    {
        var target = docket.Target ?? throw new InternalErrorException("tangling web with no language");
        var language = target.TangleLanguage ?? throw new InternalErrorException("tangling web with no language");

        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            ReportErrors(docket, s.LiterateSource);

        LanguageMethods.Shebang(output, language, w, target);
        LanguageMethods.AdditionalEarlyMatter(output, language, w, target, docket);

        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            TangleHolonsInSegment(output, s.LiterateSource, docket, VeryEarlyTangleSegment);

        if (w.DefinitionsChunk is null) TangleConstants(output, docket, w);

        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            TangleHolonsInSegment(output, s.LiterateSource, docket, EarlyTangleSegment);
        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            TangleHolonsInSegment(output, s.LiterateSource, docket, MainTangleSegment);
        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            TangleHolonsInSegment(output, s.LiterateSource, docket, LateTangleSegment);
        foreach (var (_, s) in TangleTargets.TargetSections(w, target))
            TangleHolonsInSegment(output, s.LiterateSource, docket, VeryLateTangleSegment);

        LanguageMethods.Gnabehs(output, language, w);

        if (extractsPath is not null)
        {
            foreach (var f in w.HeaderFilenames)
                F.Shell.Copy(f, lit.WebStructure.TangledFolder(w), "");
            TangleExtractFiles(w, target, extractsPath);
        }
        LanguageMethods.AdditionalTangling(language, w, target);
        FinishWithDocket(docket);
    }

    private void TangleExtractFiles(LsWeb w, TangleTarget target, Pathname extractsPath)
    {
        var extractNames = new TextStream[MaxExtractFiles];
        var extractFiles = new TextStream?[MaxExtractFiles];
        var noExtractFiles = 0;
        foreach (var (_, _, chunk) in TangleTargets.TargetChunks(w, target))
            if (Str.Len(chunk.ExtractTo) > 0)
                for (var lst = chunk.FirstLine; lst is not null; lst = lst.NextLine)
                {
                    var j = noExtractFiles;
                    for (var i = 0; i < noExtractFiles; i++)
                        if (Str.Eq(chunk.ExtractTo, extractNames[i]))
                            j = i;
                    if (j == noExtractFiles)
                    {
                        if (j == MaxExtractFiles) F.Errors.Fatal("too many extract files in tangle");
                        extractNames[j] = Str.Duplicate(chunk.ExtractTo);
                        var f = Filenames.In(extractsPath, chunk.ExtractTo);
                        extractFiles[j] = Streams.OpenToFile(F, f, TextEncoding.Utf8);
                        if (extractFiles[j] is null) F.Errors.FatalWithFile("unable to write extract file", f);
                        noExtractFiles++;
                    }
                    F.WriteTo(extractFiles[j], "%S\n", lst.Text);
                }
        for (var i = 0; i < noExtractFiles; i++) Streams.Close(extractFiles[i]);
    }

    public void TangleConstants(TextStream? output, TangleDocket docket, LsWeb w)
    {
        var target = docket.Target!;
        var language = target.TangleLanguage!;
        foreach (var (s, par, chunk) in TangleTargets.TargetChunks(w, target))
            if (chunk.ChunkType == LiterateSource.DefinitionChunk)
                if ((chunk.Metadata.Minor == LineClassification.DefineCommandMinor) ||
                    (chunk.Metadata.Minor == LineClassification.EnumerateCommandMinor))
                    DefineConstant(output, docket, language, s, par, chunk);
        foreach (var (s, par, chunk) in TangleTargets.TargetChunks(w, target))
            if (chunk.ChunkType == LiterateSource.DefinitionChunk)
                if (chunk.Metadata.Minor == LineClassification.DefaultCommandMinor)
                {
                    LanguageMethods.OpenIfdef(output, language, chunk.SymbolDefined, false);
                    DefineConstant(output, docket, language, s, par, chunk);
                    LanguageMethods.CloseIfdef(output, language, chunk.SymbolDefined, false);
                }
        lit.Enumerations.DefineExtents(output, target, language, docket);
        lit.CLike.DefineClassdefConstants(output, target, language, docket, w);
        LanguageMethods.AdditionalPredeclarations(output, language, docket, w);
    }

    private void DefineConstant(TextStream? output, TangleDocket docket, ProgrammingLanguage language, LsSection s,
        LsParagraph par, LsChunk chunk)
    {
        IfdefTags.OpenIfdefs(output, par);
        lit.LanguageMethods.StartDefinition(output, language, chunk.SymbolDefined, chunk.CodeExcerpt, s, chunk.FirstLine, docket);
        IfdefTags.CloseIfdefs(output, par);
    }

    /// <summary>Tangles every top-level holon of a unit which belongs to the given segment.</summary>
    public void TangleHolonsInSegment(TextStream? output, LsUnit? lsu, TangleDocket docket, int segment)
    {
        if (lsu is null) throw new InternalErrorException("no holon");
        for (var par = lsu.FirstPar; par is not null; par = par.NextPar)
        {
            if ((lsu.Context is not null) && (lsu.Context.DefinitionsChunk is not null) &&
                (lsu.Context.DefinitionsChunk.Owner == par) && (segment == MainTangleSegment))
                TangleConstants(output, docket, lsu.Context);
            if ((lsu.Context is not null) && (lsu.Context.ClassesChunk is not null) &&
                (lsu.Context.ClassesChunk.Owner == par) && (segment == MainTangleSegment))
                lit.CLike.DefineClassdefMacros(output, docket, lsu.Context);
            if ((par.Holon is not null) && par.Holon.TopLevel && (par.Holon.AddendumTo is null))
            {
                var to = output;
                var n = Holons.ExternalFilename(par.Holon);
                if (Str.Len(n) > 0)
                {
                    var f = Filenames.FromTextRelative(docket.ExternalPath, n);
                    to = ObtainSideStream(docket, f);
                }
                if (segment == SegmentOfPar(par))
                {
                    IfdefTags.OpenIfdefs(to, par);
                    TangleHolon(to, par.Holon, docket, null);
                    IfdefTags.CloseIfdefs(to, par);
                }
            }
        }
    }

    /// <summary>Tangles a holon and its addenda, recursively including any holons they name.</summary>
    public void TangleHolon(TextStream? output, LsHolon? mainHolon, TangleDocket docket, TextStream? indentation)
    {
        if (mainHolon is null) throw new InternalErrorException("no holon");
        if (docket.Target is null) throw new InternalErrorException("tangling holon with no target");
        TangleCodeExcerpt(output, null, mainHolon.CorrespondingChunk.CodeExcerpt, null, null, docket, indentation);
        foreach (var holon in mainHolon.Addenda)
        {
            var par = holon.CorrespondingChunk.Owner;
            IfdefTags.OpenIfdefs(output, par);
            TangleCodeExcerpt(output, null, holon.CorrespondingChunk.CodeExcerpt, null, null, docket, indentation);
            IfdefTags.CloseIfdefs(output, par);
        }
        F.WriteTo(output, "\n%S", indentation);
    }

    public void TangleCodeExcerpt(TextStream? output, TextStream? prefix, LsCodeExcerpt? ex, TextStream? suffix,
        TextStream? lineSuffix, TangleDocket docket, TextStream? indentation)
    {
        LsLine? lastLine = null;
        var target = docket.Target ?? throw new InternalErrorException("tangling holon with no target");
        var nextLineDoesNotFollow = true;
        var buffer = Str.New();
        foreach (var hs in ex!.SpliceList)
        {
            var lst = hs.Line!;
            if (lst != lastLine)
            {
                if (lastLine is not null) F.WriteTo(output, "%S\n%S", lineSuffix, indentation);
                lastLine = lst;
                var didInsert = false;
                LanguageMethods.InsertInTangle(output, ref didInsert, target.TangleLanguage!, lst, docket);
                if (didInsert) nextLineDoesNotFollow = true;
            }
            if (lst.SuppressTangling)
            {
                nextLineDoesNotFollow = true;
                continue;
            }
            if (nextLineDoesNotFollow)
            {
                TangleLineMarker(output, lst, docket);
                F.WriteTo(output, "%S", indentation);
                nextLineDoesNotFollow = false;
            }
            if (prefix is not null)
            {
                F.WriteTo(output, "%S", prefix);
                prefix = null;
            }
            TangleSplice(output, hs, buffer, docket);
        }
        F.WriteTo(output, "%S", suffix);
        if (lastLine is not null) F.WriteTo(output, "\n%S", indentation);
    }

    /// <summary>Marks where the following line came from, for the benefit of a compiler reporting errors.</summary>
    public void TangleLineMarker(TextStream? output, LsLine lst, TangleDocket docket)
    {
        docket.At = lst.Origin;
        if (docket.SourceMarkerCallback is not null) docket.SourceMarkerCallback(output, docket);
        else LanguageMethods.InsertLineMarker(output, docket.Target!.TangleLanguage!, lst);
    }

    /// <summary>Tangles a single line in isolation, always with a line marker.</summary>
    public void TangleLine(TextStream? output, LsLine lst, TangleDocket docket)
    {
        if (lst.OwningChunk is null) throw new InternalErrorException("loose line");
        var holon = lst.OwningChunk.Holon ?? throw new InternalErrorException("no holon");
        TangleLineMarker(output, lst, docket);
        var buffer = Str.New();
        foreach (var hs in holon.CorrespondingChunk.CodeExcerpt!.SpliceList)
            if (lst == hs.Line)
                TangleSplice(output, hs, buffer, docket);
        F.WriteTo(output, "\n");
    }

    private void TangleSplice(TextStream? output, HolonSplice hs, TextStream buffer, TangleDocket docket)
    {
        switch (hs.Type)
        {
            case CodeExcerpts.CodeSplice:
                Str.Clear(buffer);
                Str.Copy(buffer, hs.Texts[0]);
                TangleIlliterateCodeFragment(output, buffer, docket);
                break;
            case CodeExcerpts.ExpansionSplice:
                {
                    if (docket.Target is not null)
                        LanguageMethods.BeforeHolonExpansion(output, docket.Target.TangleLanguage!, docket,
                            hs.Expansion!.CorrespondingChunk.Owner);
                    TextStream? indentation = null;
                    if (docket.Target!.TangleLanguage!.IndentHolonExpansion && (Str.Len(buffer) > 0) && Str.IsWhitespace(buffer))
                        indentation = buffer;
                    TangleHolon(output, hs.Expansion, docket, indentation);
                    if (docket.Target is not null)
                        LanguageMethods.AfterHolonExpansion(output, docket.Target.TangleLanguage!, docket,
                            hs.Expansion!.CorrespondingChunk.Owner);
                    TangleLineMarker(output, hs.Line!, docket);
                    break;
                }
            case CodeExcerpts.CommandSplice:
                {
                    var chunk = hs.Line!.OwningChunk!;
                    var handled = LanguageMethods.SpecialTangleCommand(output, docket.Target!.TangleLanguage!, hs.Texts[0]);
                    var ntn = chunk.Owner.OwningUnit.UnitNotation;
                    if (handled == false)
                    {
                        var sect = LiterateSource.SectionOfPar(chunk.Owner);
                        if (sect is not null)
                        {
                            var w = sect.OwningChapter.OwningWeb;
                            if ((w is not null) && (Bibliographic.LookUpDatum(w, hs.Texts[0]) is not null))
                            {
                                F.WriteTo(output, "%S", Bibliographic.GetDatum(w, hs.Texts[0]));
                                handled = true;
                            }
                        }
                    }
                    if (handled == false)
                        F.WriteTo(output, "%S%S%S", WebNotation.Left(ntn, WebNotation.MetadataInStringsMarker),
                            hs.Texts[0], WebNotation.Right(ntn, WebNotation.MetadataInStringsMarker));
                    break;
                }
            case CodeExcerpts.VerbatimSplice:
                Str.Clear(buffer);
                Str.Copy(buffer, hs.Texts[0]);
                TangleIlliterateCodeFragment(output, buffer, docket);
                break;
            case CodeExcerpts.CommentSplice:
                break;
            default:
                throw new InternalErrorException("unimplemented holon splice type");
        }
    }

    /// <summary>Tangles a small text which may still contain markup for named holons.</summary>
    public void TangleLiterateCodeFragment(TextStream? output, TextStream? code, TangleDocket docket, LsLine? lst)
    {
        var lsu = LiterateSource.UnitOfLine(lst)!;
        var machine = lit.CodeExcerpts.HolonSyntaxGet(lsu.UnitNotation, docket.Target!.TangleLanguage);
        FSM.ResetMachine(machine);
        var name = Str.New();
        var expanded = Str.New();
        for (var i = 0; i < Str.Len(code); i++)
        {
            var c = Str.GetAt(code, i);
            var len = 0;
            var ev = FSM.CycleMachine(machine, c, ref len);
            Streams.PutC(c, name);
            Streams.PutC(c, expanded);
            switch (ev)
            {
                case CodeExcerpts.NameStartEvent:
                case CodeExcerpts.FileNameStartEvent:
                    Str.Clear(name);
                    break;
                case CodeExcerpts.NameEndEvent:
                    ExpandNamedHolon(expanded, name, lsu, docket, WebNotation.NamedHolonsMarker);
                    break;
                case CodeExcerpts.FileNameEndEvent:
                    ExpandNamedHolon(expanded, name, lsu, docket, WebNotation.FileNamedHolonsMarker);
                    break;
            }
        }
        TangleIlliterateCodeFragment(output, expanded, docket);
    }

    private void ExpandNamedHolon(TextStream expanded, TextStream name, LsUnit lsu, TangleDocket docket, int marker)
    {
        var hoLen = Str.Len(WebNotation.Left(lsu.UnitNotation, marker));
        var hcLen = Str.Len(WebNotation.Right(lsu.UnitNotation, marker));
        Str.Truncate(name, Str.Len(name) - hcLen);
        var holon = lit.Holons.FindHolon(name, lsu.LocalHolonNamespace, false, null);
        if (holon is not null)
        {
            var excess = hoLen + Str.Len(name) + hcLen;
            Str.Truncate(expanded, Str.Len(expanded) - excess);
            LanguageMethods.BeforeHolonExpansion(expanded, docket.Target!.TangleLanguage!, docket, holon.CorrespondingChunk.Owner);
            TangleHolon(expanded, holon, docket, null);
            LanguageMethods.AfterHolonExpansion(expanded, docket.Target!.TangleLanguage!, docket, holon.CorrespondingChunk.Owner);
        }
    }

    /// <summary>
    /// Tangles code with all literate markup removed, except for the <c>{-command:argument}</c>
    /// and <c>(+ ... +)</c> notations used inside the Inform compiler, which go to the
    /// docket's callbacks if it has them.
    /// </summary>
    public void TangleIlliterateCodeFragment(TextStream? output, TextStream text, TangleDocket docket)
    {
        if ((docket.CommandCallback is not null) || (docket.BplusCallback is not null))
        {
            var command = Str.New();
            var argument = Str.New();
            var sfp = 0;
            uint cr;
            do
            {
                Str.Clear(command);
                Str.Clear(argument);
                cr = Str.GetAt(text, sfp++);
            NewCharacter:
                if (cr == 0) break;
                if (cr == '{')
                {
                    cr = Str.GetAt(text, sfp++);
                    if ((cr == '-') && (docket.CommandCallback is not null))
                    {
                        Str.Clear(command);
                        Str.Clear(argument);
                        var comMode = true;
                        while (true)
                        {
                            cr = Str.GetAt(text, sfp++);
                            if ((cr == '}') || (cr == 0)) break;
                            if ((cr == ':') && comMode)
                            {
                                comMode = false;
                                continue;
                            }
                            if (comMode) Streams.PutC(cr, command);
                            else Streams.PutC(cr, argument);
                        }
                        if (Str.GetFirstChar(command) == '!') continue;
                        docket.CommandCallback(output, command, argument, docket);
                        continue;
                    }
                    else
                    {
                        Streams.PutC('{', output);
                        goto NewCharacter;
                    }
                }
                if ((cr == '(') && (docket.BplusCallback is not null))
                {
                    cr = Str.GetAt(text, sfp++);
                    if (cr == '+')
                    {
                        var material = Str.New();
                        while (true)
                        {
                            cr = Str.GetAt(text, sfp++);
                            if (cr == 0) break;
                            if ((cr == ')') && (Str.GetLastChar(material) == '+'))
                            {
                                Str.DeleteLastCharacter(material);
                                break;
                            }
                            Streams.PutC(cr, material);
                        }
                        docket.BplusCallback(material, docket);
                        continue;
                    }
                    else
                    {
                        Streams.PutC('(', output);
                        goto NewCharacter;
                    }
                }
                Streams.PutC(cr, output);
            } while (cr != 0);
        }
        else if (docket.Target is not null)
        {
            lit.LanguageMethods.TangleLine(output, docket.Target.TangleLanguage!, text);
        }
        else
        {
            F.WriteTo(output, "%S", text);
        }
    }
}
