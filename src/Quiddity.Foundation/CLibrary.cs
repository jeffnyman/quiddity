// Quiddity: emulation of the C standard library functions whose exact behavior
// the foundation module relies on (glibc, in the "C" locale, as in the
// reference build). Part of the port of inweb's foundation module.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Globalization;
using System.Text;

namespace Quiddity.Foundation;

/// <summary>
/// Exact emulations of the C library calls whose results reach output:
/// <c>atoi</c>, and <c>printf</c>-style formatting of integers and doubles.
/// </summary>
internal static class CLibrary
{
    /// <summary>
    /// C's <c>atoi</c> as glibc implements it: <c>(int) strtol(s, NULL, 10)</c>, so
    /// out-of-range values saturate at the 64-bit limits and are then truncated.
    /// </summary>
    public static int Atoi(ReadOnlySpan<byte> s)
    {
        var i = 0;
        while (i < s.Length && s[i] is (byte)' ' or (byte)'\t' or (byte)'\n' or 0x0B or 0x0C or (byte)'\r') i++;
        var negative = false;
        if (i < s.Length && s[i] is (byte)'+' or (byte)'-')
        {
            negative = s[i] == '-';
            i++;
        }
        ulong magnitude = 0;
        var overflow = false;
        for (; i < s.Length && s[i] is >= (byte)'0' and <= (byte)'9'; i++)
        {
            var digit = (ulong)(s[i] - '0');
            if (magnitude > (ulong.MaxValue - digit) / 10) overflow = true;
            else magnitude = magnitude * 10 + digit;
        }
        long value;
        if (negative)
            value = overflow || magnitude > (ulong)long.MaxValue + 1 ? long.MinValue : (long)(0 - magnitude);
        else
            value = overflow || magnitude > long.MaxValue ? long.MaxValue : (long)magnitude;
        return unchecked((int)value);
    }

    /// <summary>
    /// C's <c>atof</c> (that is, <c>strtod</c>) for decimal text: the longest prefix
    /// which is a decimal floating-point number is converted, correctly rounded, and
    /// anything after it ignored; 0 if there is no such prefix.
    /// </summary>
    public static double Atof(ReadOnlySpan<byte> s)
    {
        var i = 0;
        while (i < s.Length && s[i] is (byte)' ' or (byte)'\t' or (byte)'\n' or 0x0B or 0x0C or (byte)'\r') i++;
        var start = i;
        if (i < s.Length && s[i] is (byte)'+' or (byte)'-') i++;
        var digits = 0;
        while (i < s.Length && s[i] is >= (byte)'0' and <= (byte)'9') { i++; digits++; }
        if (i < s.Length && s[i] == '.')
        {
            i++;
            while (i < s.Length && s[i] is >= (byte)'0' and <= (byte)'9') { i++; digits++; }
        }
        if (digits == 0) return 0;
        var end = i;
        if (i < s.Length && s[i] is (byte)'e' or (byte)'E')
        {
            var j = i + 1;
            if (j < s.Length && s[j] is (byte)'+' or (byte)'-') j++;
            if (j < s.Length && s[j] is >= (byte)'0' and <= (byte)'9')
            {
                while (j < s.Length && s[j] is >= (byte)'0' and <= (byte)'9') j++;
                end = j;
            }
        }
        var text = Encoding.ASCII.GetString(s[start..end]);
        if (text.EndsWith('.')) text += "0";
        if (text.StartsWith('.') || text.StartsWith("-.", StringComparison.Ordinal) || text.StartsWith("+.", StringComparison.Ordinal))
            text = text.Replace(".", "0.", StringComparison.Ordinal);
        return double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    /// <summary>A parsed <c>printf</c> conversion specification such as <c>%-04d</c>.</summary>
    private readonly record struct Spec(bool Left, bool Plus, bool Space, bool Alternate, bool Zero,
        int Width, int Precision, string Length, char Conversion);

    private static Spec Parse(string spec)
    {
        bool left = false, plus = false, space = false, alternate = false, zero = false;
        var i = 1; // skip '%'
        for (; i < spec.Length; i++)
        {
            switch (spec[i])
            {
                case '-': left = true; continue;
                case '+': plus = true; continue;
                case ' ': space = true; continue;
                case '#': alternate = true; continue;
                case '0': zero = true; continue;
            }
            break;
        }
        var width = 0;
        for (; i < spec.Length && char.IsAsciiDigit(spec[i]); i++) width = width * 10 + (spec[i] - '0');
        var precision = -1;
        if (i < spec.Length && spec[i] == '.')
        {
            precision = 0;
            for (i++; i < spec.Length && char.IsAsciiDigit(spec[i]); i++) precision = precision * 10 + (spec[i] - '0');
        }
        var lengthStart = i;
        while (i < spec.Length && spec[i] is 'h' or 'l') i++;
        var length = spec[lengthStart..i];
        var conversion = i < spec.Length ? spec[i] : '?';
        return new Spec(left, plus, space, alternate, zero, width, precision, length, conversion);
    }

    /// <summary>
    /// Formats an <c>int</c> under a <c>%d</c>, <c>%i</c> or <c>%x</c> specification.
    /// Upstream always passes an <c>int</c>: a <c>h</c> or <c>hh</c> modifier narrows it,
    /// as C specifies, and an <c>l</c> or <c>ll</c> modifier reads it as the reference
    /// build (x86-64) does, zero-extended.
    /// </summary>
    public static string FormatInt(string spec, int value)
    {
        var s = Parse(spec);
        long v = s.Length switch
        {
            "hh" => s.Conversion == 'x' ? unchecked((byte)value) : unchecked((sbyte)value),
            "h" => s.Conversion == 'x' ? unchecked((ushort)value) : unchecked((short)value),
            "l" or "ll" => unchecked((uint)value),
            _ => s.Conversion == 'x' ? unchecked((uint)value) : value,
        };
        string digits, sign = "", prefix = "";
        if (s.Conversion == 'x')
        {
            digits = v.ToString("x", CultureInfo.InvariantCulture);
            if (s.Alternate && v != 0) prefix = "0x";
        }
        else
        {
            var magnitude = v < 0 ? (ulong)(-v) : (ulong)v;
            digits = magnitude.ToString(CultureInfo.InvariantCulture);
            if (v < 0) sign = "-";
            else if (s.Plus) sign = "+";
            else if (s.Space) sign = " ";
        }
        if (s.Precision >= 0)
        {
            if (s.Precision == 0 && v == 0) digits = "";
            else if (digits.Length < s.Precision) digits = new string('0', s.Precision - digits.Length) + digits;
        }
        return Pad(s, sign + prefix, digits, zeroPaddingAllowed: s.Precision < 0);
    }

    /// <summary>Formats a <c>double</c> under a <c>%g</c> specification.</summary>
    public static string FormatG(string spec, double value)
    {
        var s = Parse(spec);
        var sign = double.IsNegative(value) ? "-" : s.Plus ? "+" : s.Space ? " " : "";
        var magnitude = Math.Abs(value);
        if (double.IsNaN(value)) return Pad(s, sign, "nan", zeroPaddingAllowed: false);
        if (double.IsInfinity(value)) return Pad(s, sign, "inf", zeroPaddingAllowed: false);

        var p = s.Precision < 0 ? 6 : s.Precision == 0 ? 1 : s.Precision;
        // The exponent X that %e would show with precision P - 1, after rounding.
        var e = magnitude.ToString("E" + (p - 1).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        var x = int.Parse(e.AsSpan(e.IndexOf('E') + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
        string body;
        if (p > x && x >= -4)
        {
            body = magnitude.ToString("F" + (p - 1 - x).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
        }
        else
        {
            var mantissa = e[..e.IndexOf('E')];
            var exponent = Math.Abs(x).ToString("00", CultureInfo.InvariantCulture);
            body = mantissa + "e" + (x < 0 ? "-" : "+") + exponent;
        }
        if (!s.Alternate) body = TrimFraction(body);
        else if (!body.Contains('.')) body = InsertPoint(body);
        return Pad(s, sign, body, zeroPaddingAllowed: true);
    }

    private static string TrimFraction(string body)
    {
        var ePos = body.IndexOf('e');
        var mantissa = ePos >= 0 ? body[..ePos] : body;
        var tail = ePos >= 0 ? body[ePos..] : "";
        if (mantissa.Contains('.')) mantissa = mantissa.TrimEnd('0').TrimEnd('.');
        return mantissa + tail;
    }

    private static string InsertPoint(string body)
    {
        var ePos = body.IndexOf('e');
        return ePos >= 0 ? body[..ePos] + "." + body[ePos..] : body + ".";
    }

    private static string Pad(Spec s, string lead, string digits, bool zeroPaddingAllowed)
    {
        var length = lead.Length + digits.Length;
        if (length >= s.Width) return lead + digits;
        var fill = s.Width - length;
        var sb = new StringBuilder(s.Width);
        if (s.Left)
        {
            sb.Append(lead).Append(digits).Append(' ', fill);
        }
        else if (s.Zero && zeroPaddingAllowed)
        {
            sb.Append(lead).Append('0', fill).Append(digits);
        }
        else
        {
            sb.Append(' ', fill).Append(lead).Append(digits);
        }
        return sb.ToString();
    }
}
