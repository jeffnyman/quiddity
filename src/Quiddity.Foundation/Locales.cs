// Ported from inweb, foundation module: Chapter 2/Locales.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// The text encodings used for the shell (command-line arguments and filenames)
/// and the console (standard output and errors), set by the <c>-locale</c> switch.
/// </summary>
/// <remarks>
/// Upstream's "platform" encoding is UTF-8 on POSIX systems and ISO Latin-1 on
/// Windows; Quiddity uses UTF-8 on every platform. .NET passes arguments and
/// filenames to Quiddity as Unicode, so in practice only the console setting
/// has any effect.
/// </remarks>
public sealed class Locales
{
    public const int ShellLocale = 0;
    public const int ConsoleLocale = 1;
    private const int NoDefinedLocaleValues = 2;

    /// <summary>The encoding meaning "whatever the platform uses".</summary>
    public const int PlatformEncoding = -1;

    private readonly int[] settings = [PlatformEncoding, PlatformEncoding];

    public static string Name(int l) => l switch
    {
        ShellLocale => "shell",
        ConsoleLocale => "console",
        _ => "",
    };

    public static int ParseLocale(string name)
    {
        for (var i = 0; i < NoDefinedLocaleValues; i++)
            if (name == Name(i)) return i;
        return -1;
    }

    /// <summary>The encoding for a locale, as a <see cref="TextEncoding"/> value.</summary>
    public TextEncoding Get(int l)
    {
        if (l is < 0 or >= NoDefinedLocaleValues) InternalErrorException.Raise("locale out of range");
        return settings[l] >= 0 ? (TextEncoding)settings[l] : PlatformLocale;
    }

    public void Set(int l, int encoding)
    {
        if (l is < 0 or >= NoDefinedLocaleValues) InternalErrorException.Raise("locale out of range");
        settings[l] = encoding;
    }

    /// <summary>The encoding for a name: -1 for <c>platform</c>, 0 if unrecognized.</summary>
    public static int ParseEncoding(string name) => name switch
    {
        "platform" => PlatformEncoding,
        "iso-latin1" => (int)TextEncoding.IsoLatin1,
        "utf-8" => (int)TextEncoding.Utf8,
        _ => 0,
    };

    public static TextEncoding PlatformLocale => TextEncoding.Utf8;

    public void WriteLocales(FoundationModule f, TextStream? output)
    {
        f.WriteTo(output, "Locales are: ");
        for (var i = 0; i < NoDefinedLocaleValues; i++)
        {
            if (i > 0) f.WriteTo(output, ", ");
            f.WriteTo(output, "%s = ", Name(i));
            WriteLocale(f, output, settings[i]);
        }
        f.WriteTo(output, "\n");
    }

    public static void WriteLocale(FoundationModule f, TextStream? output, int encoding)
    {
        switch (encoding)
        {
            case PlatformEncoding:
                f.WriteTo(output, "platform (= ");
                WriteLocale(f, output, (int)PlatformLocale);
                f.WriteTo(output, ")");
                break;
            case (int)TextEncoding.IsoLatin1: f.WriteTo(output, "iso-latin1"); break;
            case (int)TextEncoding.Utf8: f.WriteTo(output, "utf-8"); break;
            default: f.WriteTo(output, "?"); break;
        }
    }

    /// <summary>
    /// Parses a comma-separated list of <c>LOCALE=ENCODING</c> assignments, such as
    /// <c>console=utf-8</c>; false if it is not valid.
    /// </summary>
    public bool SetLocales(string? text)
    {
        if (text is null) return false;
        for (var at = 0; at >= 0 && at < text.Length;)
        {
            var c = text.IndexOf('=', at);
            if (c == -1) return false;
            if (c - at >= 16) return false;
            var l1 = text[at..c].ToLowerInvariant();
            var nextAt = -1;
            var l2 = new System.Text.StringBuilder();
            for (var i = 0; c + 1 + i < text.Length && i < 16; i++)
            {
                if (text[c + 1 + i] == ',') { nextAt = c + 1 + i + 1; break; }
                l2.Append(char.ToLowerInvariant(text[c + 1 + i]));
            }
            int l = ParseLocale(l1), e = ParseEncoding(l2.ToString());
            if (l is < 0 or >= NoDefinedLocaleValues) return false;
            if (e == 0) return false;
            Set(l, e);
            at = nextAt;
        }
        return true;
    }
}
