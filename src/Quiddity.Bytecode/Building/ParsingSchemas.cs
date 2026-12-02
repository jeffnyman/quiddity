// Ported from Inform 7, inter/building-module: Chapter 2/Parsing Inter Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Building;

/// <summary>
/// Turning Inform 6-syntax code into inter schemas (upstream's <c>ParsingSchemas::</c>),
/// with the state that parsing needs: upstream's cache of schemas in abbreviated I6S
/// notation, the <see cref="I6Errors"/> state, and the hooks through which the core
/// module takes part. It belongs to a run of the <see cref="BuildingModule"/>, whose
/// debugging-log aspects it uses.
/// Every schema made here refers back to this object (<see cref="InterSchema.Owner"/>).
/// </summary>
public sealed class ParsingSchemas
{
    // The core module's MEASURE_T_* values, used for the extremal property sign of a token.
    public const int MeasureTOrLess = -1;
    public const int MeasureTExactly = 0;
    public const int MeasureTOrMore = 1;

    private Dict? i6sInterSchemaCache;

    /// <summary>
    /// Creates the schema-parsing state for a run of the building module, and registers
    /// the debugging-log writer <c>$1</c> for schemas, which upstream's
    /// <c>BuildingModule::start</c> registers.
    /// </summary>
    internal ParsingSchemas(BuildingModule building)
    {
        Building = building;
        Foundation = building.Foundation;
        Errors = new I6Errors(Foundation);
        var f = Foundation;
        f.Writers.RegisterLogger('1', (stream, data) => InterSchemas.Log(f, stream, (InterSchema?)data));
    }

    public BuildingModule Building { get; }

    public FoundationModule Foundation { get; }

    public int SchemaCompilationDA => Building.SchemaCompilationDA;

    public int SchemaCompilationDetailsDA => Building.SchemaCompilationDetailsDA;

    /// <summary>The state of <c>I6Errors::</c>.</summary>
    public I6Errors Errors { get; }

    /// <summary>
    /// True when the core module is present: then the quoted inames given to
    /// <see cref="FromI6s"/> are attached to the tokens which name them, as upstream
    /// does under <c>#ifdef CORE_MODULE</c>.
    /// </summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>
    /// Hook for the core module: parses the property name in an extremal bracing such
    /// as <c>{-primitive-definition:extremal&lt;height}</c> with <c>&lt;property-name&gt;</c>,
    /// returning the property or null. Upstream recognises the <c>&lt;</c> and
    /// <c>&gt;</c> signs only under <c>#ifdef CORE_MODULE</c>, so they are recognised
    /// only when this is set.
    /// </summary>
    public Func<TextStream?, object?>? ExtremalPropertyParser { get; set; }

    /// <summary>
    /// Hook for the core module: the symbol for a local variable with the given
    /// identifier, declaring it if need be, or null if there is no such local
    /// (upstream's <c>LocalVariables::by_identifier</c> and <c>LocalVariables::declare</c>
    /// under <c>#ifdef CORE_MODULE</c>).
    /// </summary>
    public Func<TextStream?, InterSymbol?>? LocalVariableSymbol { get; set; }

    // ------------------------------------------------------------------------

    public InterSchema FromText(TextStream? from, TextProvenance provenance) =>
        BackEnd(from, false, 0, null, provenance);

    public InterSchema FromI6s(TextStream? from, int noQuotedInames, object?[]? quotedInames)
    {
        i6sInterSchemaCache ??= Dictionaries.New(512, false);
        var de = Dictionaries.Find(i6sInterSchemaCache, from);
        if (de is not null) return (InterSchema)Dictionaries.ValueForEntry(de)!;

        var result = BackEnd(from, true, noQuotedInames, quotedInames, Bytecode.Provenance.Nowhere());

        Dictionaries.Create(i6sInterSchemaCache, from);
        Dictionaries.WriteValue(i6sInterSchemaCache, from, result);

        Errors.InternalErrorOnSchemaErrors(result);
        return result;
    }

    /// <summary>
    /// Makes the head and, if the definition contains <c>{-block}</c>, the tail schema
    /// for an inline phrase definition, given as the text between <c>(-</c> and <c>-)</c>.
    /// </summary>
    public void FromInlinePhraseDefinition(WideText from, out InterSchema? head, out InterSchema? tail,
        TextProvenance provenance)
    {
        head = null;
        tail = null;

        var headDefn = Str.New();
        var tailDefn = Str.New();

        while (Characters.IsWhitespace(from[0])) from += 1;
        Foundation.WriteTo(headDefn, "%w", from);
        var effectiveEnd = 0;
        for (int i = 0, L = Str.Len(headDefn); i < L; i++)
            if (!Characters.IsWhitespace(Str.GetAt(headDefn, i)))
                effectiveEnd = i + 1;
        Str.Truncate(headDefn, effectiveEnd);

        for (int i = 0, L = Str.Len(headDefn); i < L; i++)
            if (Str.IncludesWideStringAt(headDefn, "{-block}", i))
            {
                int after = i + 8, before = i;
                while (Characters.IsWhitespace(Str.GetAt(headDefn, after))) after++;
                while (Characters.IsWhitespace(Str.GetAt(headDefn, before - 1))) before--;
                Str.CopyTail(tailDefn, headDefn, after);
                Str.Truncate(headDefn, before);
                break;
            }

        head = FromText(headDefn, provenance);
        if (Str.Len(tailDefn) > 0)
            tail = FromText(tailDefn, provenance);
    }

    public InterSchema BackEnd(TextStream? from, bool abbreviated, int noQuotedInames, object?[]? quotedInames,
        TextProvenance provenance)
    {
        var f = Foundation;
        var sch = InterSchemas.New(this, from, provenance);
        var logging = f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDA) ||
            f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDetailsDA);
        if (logging)
            f.Log("\n\n------------\nCompiling inter schema from: <%S>\n", from);

        var pos = 0;
        if (abbreviated && Str.BeginsWithWideString(from, "*=-"))
        {
            sch.DereferenceMode = true;
            pos = 3;
        }
        Tokenisation.Go(sch, from, pos, abbreviated, noQuotedInames, quotedInames);
        if (f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDA) ||
            f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDetailsDA))
            f.Log("Tokenised inter schema:\n$1", sch);

        Ramification.Go(sch);
        InterSchemas.Lint(sch);

        if (f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDA) ||
            f.DebuggingLog.AspectSwitchedOn(SchemaCompilationDetailsDA))
            f.Log("Completed inter schema:\n$1", sch);
        return sch;
    }
}
