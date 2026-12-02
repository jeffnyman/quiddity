// Ported from Inform 7, inter/building-module: Chapter 2/Inform 6 Syntax Errors.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>An error found when parsing or emitting a schema (upstream's <c>schema_parsing_error</c>).</summary>
public sealed class SchemaParsingError
{
    public TextStream? Message;
    public TextProvenance Provenance;
}

/// <summary>
/// Issuing errors in Inform 6-syntax code (upstream's <c>I6Errors::</c>), with
/// upstream's globals: the current location and the count of errors issued.
/// </summary>
public sealed class I6Errors(FoundationModule f)
{
    private TextProvenance syntaxErrorLocation;
    private bool syntaxErrorLocationSet;
    private int syntaxErrorCount;

    /// <summary>
    /// Hook for the core module, which reports such an error as a problem message
    /// (upstream's <c>SourceProblems::I6_level_error</c> under <c>#ifdef CORE_MODULE</c>):
    /// it is given the message, which is a format with one <c>%S</c>, the quoted text,
    /// and the location. When it is not set, the error is reported as upstream does
    /// without the core module.
    /// </summary>
    public Action<string, TextStream?, TextProvenance>? I6LevelError { get; set; }

    /// <summary>
    /// Hook for the core module, which reports a schema's errors as problem messages
    /// (upstream's <c>SourceProblems::inter_schema_errors</c> under <c>#ifdef CORE_MODULE</c>).
    /// When it is not set, the errors end the run as upstream does without the core module.
    /// </summary>
    public Action<InterSchema>? InterSchemaErrors { get; set; }

    public TextProvenance GetCurrentLocation()
    {
        if (!syntaxErrorLocationSet) ClearCurrentLocation();
        return syntaxErrorLocation;
    }

    public void ClearCurrentLocation() => SetCurrentLocation(Bytecode.Provenance.Nowhere());

    public void SetCurrentLocation(TextProvenance where)
    {
        syntaxErrorLocationSet = true;
        syntaxErrorLocation = where;
    }

    public void SetCurrentLocationNearSplat(InterTreeNode? P)
    {
        ClearCurrentLocation();
        if (P is not null && Inode.Is(P, InterInstruction.SplatIst))
            SetCurrentLocation(SplatInstruction.Provenance(P));
    }

    /// <summary>
    /// Issues an error: <paramref name="message"/> is a format with (at most) one
    /// <c>%S</c>, for <paramref name="quote"/>.
    /// </summary>
    public void Issue(string message, TextStream? quote)
    {
        var at = GetCurrentLocation();
        if (I6LevelError is not null) I6LevelError(message, quote, at);
        else if (Bytecode.Provenance.IsSomewhere(at))
        {
            var F = Bytecode.Provenance.GetFilename(at);
            var M = Str.New();
            f.WriteTo(M, message, quote);
            f.Errors.AtPositionS(M, F, Bytecode.Provenance.GetLine(at));
        }
        else
        {
            f.Errors.WithText(message, quote);
        }
        syntaxErrorCount++;
    }

    public void ResetCount()
    {
        ClearCurrentLocation();
        syntaxErrorCount = 0;
    }

    public bool ErrorsOccurred() => syntaxErrorCount != 0;

    // ------------------------------------------------------------------------

    public static void IssueAtNode(InterSchemaNode at, TextStream? message)
    {
        var sch = at.ParentSchema!;
        sch.ParsingErrors ??= [];
        var err = new SchemaParsingError { Message = Str.Duplicate(message) };
        if (Bytecode.Provenance.IsSomewhere(at.Provenance)) err.Provenance = at.Provenance;
        else err.Provenance = sch.Provenance;
        sch.ParsingErrors.Add(err);
        var f = sch.Owner.Foundation;
        f.Log("Schema error: %S\n", message);
        if (Bytecode.Provenance.IsSomewhere(sch.Provenance))
            f.Log("Schema provenance %f, line %d\n",
                Bytecode.Provenance.GetFilename(sch.Provenance),
                Bytecode.Provenance.GetLine(sch.Provenance));
        f.Log("$1\n", sch);
    }

    public static void IssueAtNode(InterSchemaNode at, string message) => IssueAtNode(at, Str.Literal(message));

    /// <summary>
    /// Plays back a schema's errors: through the core module's hook if there is one,
    /// or else by printing them and ending the run with exit code 1, as upstream's
    /// <c>exit(1)</c> does.
    /// </summary>
    public void InternalErrorOnSchemaErrors(InterSchema sch)
    {
        if (sch.ParsingErrors is { Count: > 0 })
        {
            if (InterSchemaErrors is not null)
            {
                InterSchemaErrors(sch);
                return;
            }
            f.WriteTo(f.StdErr, "Parsing error(s) in the internal schema '%S':\n", sch.ConvertedFrom);
            foreach (var err in sch.ParsingErrors)
                f.WriteTo(f.StdErr, "- %S\n", err.Message);
            throw new FatalErrorException(1);
        }
    }
}
