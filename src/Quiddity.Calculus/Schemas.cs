// Ported from Inform 7, calculus module: Chapter 3/Compilation Schemas.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;

namespace Quiddity.Calculus;

/// <summary>
/// A prototype piece of code for use in code generation, in a textual notation based on
/// Inform 6 (upstream's <c>i6_schema</c>): <c>*1 == *2</c>, for example. Upstream keeps the
/// first 128 characters in a fixed buffer, which the text continues beyond if need be;
/// here it is an ordinary stream.
/// </summary>
public sealed class I6Schema
{
    public TextStream Prototype = Str.New();

    public int NoQuotedInames;

    /// <summary>The building module's compiled form (upstream's <c>compiled</c>, core only).</summary>
    public object? Compiled;

    /// <summary>The Inter names quoted by <c>%n</c> (core only).</summary>
    public readonly object?[] QuotedInames = new object?[2];
}

/// <summary>
/// A schema together with the terms which will go into <c>*1</c> and <c>*2</c>, and a few
/// other details (upstream's <c>annotated_i6_schema</c>).
/// </summary>
public sealed class AnnotatedI6Schema
{
    public I6Schema? Schema;

    /// <summary>Whether the atom is to be tested with the opposite parity.</summary>
    public bool NegateSchema;

    public PcalcTerm Pt0;
    public PcalcTerm Pt1;
    public bool InvolvesActionVariables;
}

/// <summary>Upstream's <c>Calculus::Schemas::</c>.</summary>
public static class Schemas
{
    /// <summary>Upstream's <c>TYPICAL_I6_SCHEMA_LENGTH</c>.</summary>
    public const int TypicalI6SchemaLength = 128;

    public static AnnotatedI6Schema BlankAsch(CalculusModule m) => new()
    {
        Schema = New(m, " "),
        NegateSchema = false,
        Pt0 = Terms.NewVariable(m, 0),
        Pt1 = Terms.NewVariable(m, 0),
        InvolvesActionVariables = false,
    };

    /// <summary>
    /// Makes a schema with a <c>printf</c>-like format, whose escapes are expanded now:
    /// <c>%%</c>, <c>%d</c>, <c>%N</c> (a word number), <c>%s</c>, <c>%S</c>, and, with the core
    /// module, <c>%k</c> (a kind's weak ID), <c>%L</c> (a local variable) and <c>%n</c> (an Inter
    /// name, which is kept with the schema).
    /// </summary>
    public static I6Schema New(CalculusModule m, string fmt, params object?[] args)
    {
        var sch = new I6Schema();
        sch.Prototype = Str.New();
        sch.NoQuotedInames = 0;
        Process(m, sch, fmt, args);
        if (m.CoreModulePresent) sch.Compiled = m.CompileSchema?.Invoke(sch);
        return sch;
    }

    /// <summary>A variation for modifying an existing schema.</summary>
    public static void Modify(CalculusModule m, I6Schema sch, string fmt, params object?[] args)
    {
        sch.Prototype = Str.New();
        sch.NoQuotedInames = 0;
        Process(m, sch, fmt, args);
        if (m.CoreModulePresent) sch.Compiled = m.CompileSchema?.Invoke(sch);
    }

    /// <summary>And another, appending to the schema.</summary>
    public static void Append(CalculusModule m, I6Schema sch, string fmt, params object?[] args)
    {
        Process(m, sch, fmt, args);
        if (m.CoreModulePresent) sch.Compiled = m.CompileSchema?.Invoke(sch);
    }

    private static void Process(CalculusModule m, I6Schema sch, string fmt, object?[] args)
    {
        var f = m.Foundation;
        var output = sch.Prototype;
        var next = 0;
        for (var p = 0; p < fmt.Length; p++)
        {
            if (fmt[p] != '%')
            {
                Streams.PutC(fmt[p], output);
                continue;
            }
            p++;
            var esc = p < fmt.Length ? fmt[p] : '\0';
            switch (esc)
            {
                case 'd': f.WriteTo(output, "%d", args[next++]); break;
                case 'k':
                    // Upstream reads this argument only when the core module is present.
                    if (m.CoreModulePresent) m.WriteWeakKindIdentifier?.Invoke(output, (Kind?)args[next++]);
                    break;
                case 'L':
                    if (m.CoreModulePresent) m.WriteLocalVariable?.Invoke(output, args[next++]);
                    break;
                case 'n':
                    {
                        var n = sch.NoQuotedInames++;
                        if (n >= 2) f.Errors.InternalError("too many inter_name quotes", "services/calculus-module/Chapter 3/Compilation Schemas.w", 180);
                        if (m.CoreModulePresent) sch.QuotedInames[n] = args[next++];
                        f.WriteTo(output, "QUOTED_INAME_%d_%08x", n, m.UniqueQiCounter++);
                        break;
                    }
                case 'N': f.WriteTo(output, "%N", args[next++]); break;
                case 's': f.WriteTo(output, "%s", args[next++]); break;
                case 'S': f.WriteTo(output, "%S", args[next++]); break;
                case '%': Streams.PutC('%', output); break;
                default:
                    f.WriteTo(f.StdErr, "*** Bad schema format: <%s> ***\n", fmt);
                    f.Errors.InternalError("Unknown % string escape in schema format", "services/calculus-module/Chapter 3/Compilation Schemas.w", 193);
                    break;
            }
            if (esc == '\0') break;
        }
    }

    /// <summary>A schema is empty if its prototype is the empty text.</summary>
    public static bool Empty(I6Schema? sch) => sch is null || Str.Len(sch.Prototype) == 0;

    public static void Log(CalculusModule m, I6Schema? sch) => Write(m.Foundation, m.Foundation.DebugLog, sch);

    public static void Write(FoundationModule f, TextStream? output, I6Schema? sch)
    {
        if (sch is null) f.WriteTo(output, "<null schema>");
        else f.WriteTo(output, "<schema: %S>", sch.Prototype);
    }

    public static void LogApplied(CalculusModule m, I6Schema? sch, PcalcTermBox? pt1) =>
        WriteApplied(m, m.Foundation.DebugLog, sch, pt1);

    public static void WriteApplied(CalculusModule m, TextStream? output, I6Schema? sch, PcalcTermBox? pt1)
    {
        var f = m.Foundation;
        if (sch is null) { f.WriteTo(output, "<null schema>"); return; }
        f.WriteTo(output, "<%S : ", sch.Prototype);
        Terms.Write(m, output, pt1);
        f.WriteTo(output, ">");
    }
}

public sealed partial class CalculusModule
{
    /// <summary>Upstream's <c>unique_qi_counter</c>, the count of quoted Inter names.</summary>
    public int UniqueQiCounter { get; set; }

    /// <summary>The building module's <c>ParsingSchemas::from_i6s</c>, compiling a schema (core only).</summary>
    public Func<I6Schema, object?>? CompileSchema { get; set; }

    /// <summary>The runtime module's <c>RTKindIDs::write_weak_identifier</c>, for <c>%k</c> (core only).</summary>
    public Action<TextStream?, Kind?>? WriteWeakKindIdentifier { get; set; }

    /// <summary>Writes a local variable's identifier, upstream's <c>%~L</c>, for <c>%L</c> (core only).</summary>
    public Action<TextStream?, object?>? WriteLocalVariable { get; set; }
}
