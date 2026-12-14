// Ported from inweb, foundation module: Chapter 2/Writers and Loggers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Foundation;

/// <summary>
/// Writes a value for a <c>%</c> escape. <paramref name="formatString"/> is the
/// escape without its <c>%</c>: for example <c>+W</c> for <c>%+W</c>.
/// </summary>
public delegate void WriterFunction(TextStream stream, string formatString, object? data);

/// <summary>Writes a value for a <c>$</c> escape, which only debugging-log streams accept.</summary>
public delegate void LoggerFunction(TextStream stream, object? data);

/// <summary>
/// Formatted output to streams: upstream's <c>WRITE</c>, <c>PRINT</c>, <c>WRITE_TO</c>
/// and <c>LOG</c>, all of which call <see cref="Printf"/>, together with the table of
/// registered escapes that it consults.
/// </summary>
/// <remarks>
/// <para>As upstream, everything in a format is literal except for escapes:
/// <c>%c</c>, <c>%d</c>, <c>%i</c>, <c>%x</c>, <c>%g</c>, <c>%s</c>, <c>%w</c> and
/// <c>%%</c> are built in, and other letters must be registered by the modules that
/// use them. <c>$</c> escapes are recognized only on streams with debugging enabled.</para>
/// <para>Upstream's format strings are narrow C strings, so any non-ASCII character in
/// a format is written as the individual bytes of its UTF-8 encoding, each read as an
/// ISO Latin-1 character; the same applies to <c>%s</c> arguments. This is reproduced
/// exactly. Use <c>%w</c> or <c>%S</c> to write text faithfully.</para>
/// </remarks>
public sealed class Writers
{
    private enum Category { Vacant, Registered, Direct }

    private readonly Category[,] categories = new Category[2, 128];
    private readonly Delegate?[,] escapes = new Delegate?[2, 128];

    /// <summary>Where the details of a bad escape are written before the internal error (upstream's <c>STDERR</c>).</summary>
    public TextStream? ErrorStream { get; set; }

    public Writers()
    {
        foreach (var c in "cdgiswx%$") categories[0, c] = Category.Direct;
        categories[1, '%'] = Category.Direct;
        categories[1, '$'] = Category.Direct;
    }

    /// <summary>Registers a <c>%</c> escape.</summary>
    public void RegisterWriter(char esc, WriterFunction f) => Register(0, esc, f);

    /// <summary>Registers a <c>$</c> escape for the debugging log.</summary>
    public void RegisterLogger(char esc, LoggerFunction f) => Register(1, esc, f);

    private void Register(int set, char esc, Delegate f)
    {
        if (esc >= 128 || !(Characters.IsAlpha(esc) || Characters.IsDigit(esc)))
            InternalErrorException.Raise("nonalphabetic escape", "inweb/foundation-module/Chapter 2/Writers and Loggers.w", 92);
        if (categories[set, esc] != Category.Vacant)
        {
            WriteLiteral(ErrorStream, $"Clashing escape is {(set == 0 ? '%' : '$')}{esc}\n");
            InternalErrorException.Raise("clash of escapes", "inweb/foundation-module/Chapter 2/Writers and Loggers.w", 95);
        }
        categories[set, esc] = Category.Registered;
        escapes[set, esc] = f;
    }

    /// <summary>Formatted printing to a stream (upstream's <c>Writers::printf</c>).</summary>
    public void Printf(TextStream? stream, string format, params ReadOnlySpan<object?> args)
    {
        if (stream is null) return;
        var next = 0;
        for (var p = 0; p < format.Length; p++)
        {
            var ch = format[p];
            switch (ch)
            {
                case '%':
                    Escape(stream, format, ref p, 0, args, ref next);
                    break;
                case '$':
                    if ((stream.flags & TextStream.UsesLogEscapes) != 0) Escape(stream, format, ref p, 1, args, ref next);
                    else Streams.PutC('$', stream);
                    break;
                case '"':
                    if ((stream.flags & TextStream.UsesI6Escapes) != 0) Streams.PutC('~', stream);
                    else Streams.PutCI(ch, stream);
                    break;
                default:
                    if (ch < 0x80) Streams.PutCI(ch, stream);
                    else p = PutNonAscii(stream, format, p);
                    break;
            }
        }
    }

    /// <summary>
    /// Writes text exactly as <see cref="Printf"/> would write it as a format containing
    /// no escapes (so <c>"</c> becomes <c>~</c> on a stream with Inform 6 escapes).
    /// Ported code uses this for upstream's <c>WRITE("...")</c> calls on literal text
    /// where no <see cref="Writers"/> is at hand. The text must contain no <c>%</c>, and
    /// no <c>$</c> if the stream might be a debugging stream.
    /// </summary>
    public static void WriteLiteral(TextStream? stream, string text)
    {
        if (stream is null) return;
        for (var p = 0; p < text.Length; p++)
        {
            var ch = text[p];
            if (ch == '"' && (stream.flags & TextStream.UsesI6Escapes) != 0) Streams.PutC('~', stream);
            else if (ch < 0x80) Streams.PutCI(ch, stream);
            else p = PutNonAscii(stream, text, p);
        }
    }

    /// <summary>Writes the UTF-8 bytes of the character at <paramref name="p"/>, returning the index of its last UTF-16 unit.</summary>
    private static int PutNonAscii(TextStream stream, string format, int p)
    {
        var length = char.IsHighSurrogate(format[p]) && p + 1 < format.Length && char.IsLowSurrogate(format[p + 1]) ? 2 : 1;
        Span<byte> bytes = stackalloc byte[4];
        var n = Encoding.UTF8.GetBytes(format.AsSpan(p, length), bytes);
        for (var i = 0; i < n; i++) Streams.PutC(bytes[i], stream);
        return p + length - 1;
    }

    private void Escape(TextStream stream, string format, ref int p, int set, ReadOnlySpan<object?> args, ref int next)
    {
        // Gather the escape: the introducing character, then everything up to and
        // including the first letter (or digit, for $ escapes), at most six characters.
        var start = p;
        var esc = ' ';
        var length = 1;
        p++;
        while (p < format.Length)
        {
            var c = format[p];
            length++;
            if (char.IsAsciiLetter(c) || (set == 1 && char.IsAsciiDigit(c)) || c == '%') esc = c;
            p++;
            if (esc != ' ' || length == 6) break;
        }
        p--;
        var formatString = format.Substring(start, length);

        switch (categories[set, esc])
        {
            case Category.Registered:
                var data = NextArgument(args, ref next);
                if (set == 0) ((WriterFunction)escapes[0, esc]!)(stream, formatString[1..], data);
                else ((LoggerFunction)escapes[1, esc]!)(stream, data);
                break;
            case Category.Direct:
                Direct(stream, esc, formatString, args, ref next);
                break;
            default:
                WriteLiteral(ErrorStream, $"*** Bad WRITE escape: <{formatString}> ***\n");
                InternalErrorException.Raise("Unknown string escape", "inweb/foundation-module/Chapter 2/Writers and Loggers.w", 218);
                break;
        }
    }

    private static void Direct(TextStream stream, char esc, string formatString, ReadOnlySpan<object?> args, ref int next)
    {
        switch (esc)
        {
            case 'c':
                Streams.PutCI(ToInt(NextArgument(args, ref next)), stream);
                break;
            case 'd':
            case 'i':
            case 'x':
                var number = CLibrary.FormatInt(formatString, ToInt(NextArgument(args, ref next)));
                if (number.Length >= 255) number = "?";
                foreach (var c in number) Streams.PutCI(c, stream);
                break;
            case 'g':
                var real = CLibrary.FormatG(formatString, Convert.ToDouble(NextArgument(args, ref next), System.Globalization.CultureInfo.InvariantCulture));
                if (real.Length >= 255) real = "?";
                foreach (var c in real) Streams.PutCI(c, stream);
                break;
            case 's':
                switch (NextArgument(args, ref next))
                {
                    case string text: foreach (var b in Encoding.UTF8.GetBytes(text)) Streams.PutC(b, stream); break;
                    case byte[] bytes: foreach (var b in bytes) Streams.PutC(b, stream); break;
                    default: InternalErrorException.Raise("%s needs a string"); break;
                }
                break;
            case 'w':
                switch (NextArgument(args, ref next))
                {
                    case string text: Streams.WriteWideString(stream, text); break;
                    case uint[] codes: foreach (var c in codes) { if (c == 0) break; Streams.PutC(c, stream); } break;
                    case WideText p: for (var i = 0; p[i] != 0; i++) Streams.PutC(p[i], stream); break;
                    default: InternalErrorException.Raise("%w needs a string"); break;
                }
                break;
            case '%':
                Streams.PutC('%', stream);
                break;
            case '$':
                Streams.PutC('$', stream);
                break;
        }
    }

    private static object? NextArgument(ReadOnlySpan<object?> args, ref int next)
    {
        if (next >= args.Length) InternalErrorException.Raise("too few arguments for format");
        return args[next++];
    }

    /// <summary>Reads an argument as a C <c>int</c>, which is what upstream's variadic calls pass.</summary>
    private static int ToInt(object? value) => value switch
    {
        int i => i,
        uint u => unchecked((int)u),
        char c => c,
        bool b => b ? 1 : 0,
        long l => unchecked((int)l),
        short s => s,
        ushort s => s,
        byte b => b,
        sbyte b => b,
        Enum e => Convert.ToInt32(e, System.Globalization.CultureInfo.InvariantCulture),
        _ => InternalErrorException.Raise<int>($"expected an integer argument, found {value?.GetType().Name ?? "null"}"),
    };
}
