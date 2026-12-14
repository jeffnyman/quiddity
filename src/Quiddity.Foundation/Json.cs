// Ported from inweb, foundation module: Chapter 4/JSON.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Globalization;

namespace Quiddity.Foundation;

/// <summary>The types of JSON value (upstream's <c>*_JSONTYPE</c>); <see cref="Error"/> marks invalid data.</summary>
public enum JsonType
{
    Number = 1,
    Double = 2,
    String = 3,
    Boolean = 4,
    Array = 5,
    Object = 6,
    Null = 7,
    Error = 8,
}

/// <summary>A JSON value (upstream's <c>JSON_value</c>); which fields are meaningful depends on its type.</summary>
public sealed class JsonValue
{
    public JsonType JsonType { get; internal set; } = JsonType.Null;

    public int IfInteger { get; internal set; }

    public double IfDouble { get; internal set; }

    public TextStream? IfString { get; internal set; }

    /// <summary>1 for true, 0 for false; 2 (upstream's <c>NOT_APPLICABLE</c>) for a value which is not a boolean.</summary>
    public int IfBoolean { get; internal set; } = 2;

    public List<JsonValue>? IfList { get; internal set; }

    /// <summary>For an object: its members, by key.</summary>
    public Dict? DictionaryIfObject { get; internal set; }

    /// <summary>For an object: its keys, in the order they were added.</summary>
    public List<TextStream>? ListIfObject { get; internal set; }

    public TextStream? IfError { get; internal set; }
}

/// <summary>A requirement which a JSON value must meet: any one of several alternatives (upstream's <c>JSON_requirement</c>).</summary>
public sealed class JsonRequirement
{
    public List<JsonSingleRequirement?> Alternatives { get; } = [];
}

/// <summary>One alternative: another requirement, an exact value, or a type (upstream's <c>JSON_single_requirement</c>).</summary>
public sealed class JsonSingleRequirement
{
    public JsonRequirement? ThisRequirement { get; internal set; }

    public JsonValue? ThisValue { get; internal set; }

    public JsonTypeRequirement? ThisType { get; internal set; }
}

/// <summary>A requirement on type, and for arrays and objects on contents (upstream's <c>JSON_type</c>).</summary>
public sealed class JsonTypeRequirement
{
    public JsonType JsonType { get; internal set; }

    /// <summary>For an array: the requirement on each entry in turn.</summary>
    public List<JsonRequirement>? IfList { get; internal set; }

    /// <summary>For an array: a requirement on every entry, if there is one.</summary>
    public JsonRequirement? AllIfList { get; internal set; }

    public Dict? DictionaryIfObject { get; internal set; }

    public List<TextStream>? ListIfObject { get; internal set; }

    public TextStream? IfError { get; internal set; }
}

/// <summary>A requirement on one member of an object (upstream's <c>JSON_pair_requirement</c>).</summary>
public sealed class JsonPairRequirement
{
    public required JsonRequirement Req { get; init; }

    public bool Optional { get; init; }
}

/// <summary>
/// Encoding, decoding and validating JSON (upstream's <c>JSON::</c>). This follows
/// ECMA-404 except that a key may not be repeated in an object, and text is limited
/// to the Basic Multilingual Plane.
/// </summary>
public static class Json
{
    private const int NotApplicable = 2;

    public static void WriteType(TextStream? output, JsonType t) => Writers.WriteLiteral(output, t switch
    {
        JsonType.Number => "number",
        JsonType.Double => "double",
        JsonType.String => "string",
        JsonType.Boolean => "boolean",
        JsonType.Array => "array",
        JsonType.Object => "object",
        JsonType.Null => "null",
        JsonType.Error => "<error>",
        _ => "<invalid " + ((int)t).ToString(CultureInfo.InvariantCulture) + ">",
    });

    // ------------------------------------------------------------------------
    // Constructors

    public static JsonValue NewNull() => new();

    public static JsonValue NewBoolean(bool b) => new() { JsonType = JsonType.Boolean, IfBoolean = b ? 1 : 0 };

    public static JsonValue NewNumber(int n) => new() { JsonType = JsonType.Number, IfInteger = n };

    public static JsonValue NewDouble(double d) => new() { JsonType = JsonType.Double, IfDouble = d };

    public static JsonValue NewString(TextStream? s) => new() { JsonType = JsonType.String, IfString = Str.Duplicate(s) };

    public static JsonValue NewArray() => new() { JsonType = JsonType.Array, IfList = [] };

    /// <summary>Adds an entry to an array; errors propagate, so the result is the array or the erroneous value.</summary>
    public static JsonValue AddToArray(JsonValue? array, JsonValue? newEntry)
    {
        if (array is null) InternalErrorException.Raise("no array", "inweb/foundation-module/Chapter 4/JSON.w", 134);
        if (array!.JsonType == JsonType.Error) return array;
        if (array.JsonType != JsonType.Array) InternalErrorException.Raise("not an array", "inweb/foundation-module/Chapter 4/JSON.w", 136);
        if (newEntry is null) InternalErrorException.Raise("no new entry", "inweb/foundation-module/Chapter 4/JSON.w", 137);
        if (newEntry!.JsonType == JsonType.Error) return newEntry;
        array.IfList!.Add(newEntry);
        return array;
    }

    public static JsonValue NewObject() =>
        new() { JsonType = JsonType.Object, DictionaryIfObject = Dictionaries.New(16, false), ListIfObject = [] };

    /// <summary>Adds a member to an object; errors propagate, so the result is the object or the erroneous value.</summary>
    public static JsonValue AddToObject(JsonValue? obj, TextStream? key, JsonValue? value)
    {
        if (obj is null) InternalErrorException.Raise("no object", "inweb/foundation-module/Chapter 4/JSON.w", 156);
        if (obj!.JsonType == JsonType.Error) return obj;
        if (obj.JsonType != JsonType.Object) InternalErrorException.Raise("not an object", "inweb/foundation-module/Chapter 4/JSON.w", 158);
        if (value is null) InternalErrorException.Raise("no new entry", "inweb/foundation-module/Chapter 4/JSON.w", 159);
        if (value!.JsonType == JsonType.Error) return value;
        var k = Str.Duplicate(key);
        obj.ListIfObject!.Add(k);
        Dictionaries.Create(obj.DictionaryIfObject, k).Value = value;
        return obj;
    }

    /// <summary>The member with this key, or null if there is none.</summary>
    public static JsonValue? LookUpObject(JsonValue? obj, TextStream? key)
    {
        if (obj is null) InternalErrorException.Raise("no object", "inweb/foundation-module/Chapter 4/JSON.w", 173);
        if (obj!.JsonType == JsonType.Error) return null;
        if (obj.JsonType != JsonType.Object) InternalErrorException.Raise("not an object", "inweb/foundation-module/Chapter 4/JSON.w", 175);
        return (JsonValue?)Dictionaries.Find(obj.DictionaryIfObject, key)?.Value;
    }

    /// <summary>Changes the member with this key, adding it if need be.</summary>
    public static void ChangeObject(JsonValue? obj, TextStream? key, JsonValue? val)
    {
        if (obj is null) InternalErrorException.Raise("no object", "inweb/foundation-module/Chapter 4/JSON.w", 185);
        if (obj!.JsonType == JsonType.Error) InternalErrorException.Raise("erroneous object", "inweb/foundation-module/Chapter 4/JSON.w", 186);
        if (obj.JsonType != JsonType.Object) InternalErrorException.Raise("not an object", "inweb/foundation-module/Chapter 4/JSON.w", 187);
        var de = Dictionaries.Find(obj.DictionaryIfObject, key);
        if (de is null) AddToObject(obj, key, val);
        else de.Value = val;
    }

    public static JsonValue Error(TextStream? message) => new() { JsonType = JsonType.Error, IfError = Str.Duplicate(message) };

    /// <summary>Equality of simple values; arrays, objects and doubles never compare equal.</summary>
    public static bool Eq(JsonValue? val1, JsonValue? val2)
    {
        if (val1 is null && val2 is not null) return false;
        if (val1 is not null && val2 is null) return false;
        if (val1 is null) return true;
        if (val1.JsonType != val2!.JsonType) return false;
        return val1.JsonType switch
        {
            JsonType.Number => val1.IfInteger == val2.IfInteger,
            JsonType.String => Str.Eq(val1.IfString, val2.IfString),
            JsonType.Boolean => val1.IfBoolean == val2.IfBoolean,
            JsonType.Null => true,
            _ => false,
        };
    }

    // ------------------------------------------------------------------------
    // Decoding

    /// <summary>Decodes JSON text; if it is malformed anywhere, the result has type <see cref="JsonType.Error"/>.</summary>
    public static JsonValue Decode(TextStream? t, TextFilePosition? tfp) => DecodeRange(t, 0, Str.Len(t), tfp);

    private static JsonValue DecodeError(string err, TextFilePosition? tfp) => DecodeError(Str.Literal(err), tfp);

    public static JsonValue DecodeError(TextStream? err, TextFilePosition? tfp)
    {
        var msg = Streams.NewInMemory();
        if (tfp is not null)
        {
            Filenames.WriteTo(msg, tfp.TextFileFilename);
            Writers.WriteLiteral(msg, ": ");
        }
        Streams.Copy(msg, err);
        return Error(msg);
    }

    /// <summary>An error which quotes up to 40 characters of the offending text.</summary>
    public static JsonValue DecodeErrorQ(TextStream? err, TextFilePosition? tfp, TextStream? t, int from, int to)
    {
        var msg = Streams.NewInMemory();
        Streams.Copy(msg, err);
        if (t is not null && from < to)
        {
            Writers.WriteLiteral(msg, ": '");
            for (var i = from; i < to && i - from < 40; i++)
            {
                var c = Str.GetAt(t, i);
                if (c == '\n') Streams.PutC(' ', msg);
                else Streams.PutC(c, msg);
            }
            Writers.WriteLiteral(msg, "'");
        }
        return DecodeError(msg, tfp);
    }

    private static JsonValue DecodeErrorQ(string err, TextFilePosition? tfp, TextStream? t, int from, int to) =>
        DecodeErrorQ(Str.Literal(err), tfp, t, from, to);

    /// <summary>Decodes the text in positions <paramref name="from"/> to <paramref name="to"/> (exclusive).</summary>
    public static JsonValue DecodeRange(TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        int firstNws = -1, lastNws = -1;
        for (var i = from; i < to; i++)
            if (!Characters.IsWhitespace(Str.GetAt(t, i))) { firstNws = i; break; }
        for (var i = to - 1; i >= from; i--)
            if (!Characters.IsWhitespace(Str.GetAt(t, i))) { lastNws = i; break; }
        if (firstNws < 0) return DecodeError("whitespace where JSON value expected", tfp);
        var firstC = Str.GetAt(t, firstNws);
        var lastC = Str.GetAt(t, lastNws);
        switch (firstC)
        {
            case '[':
                if (lastC != ']') return DecodeError("mismatched '[' ... ']'", tfp);
                return DecodeArray(NewArray(), t, firstNws + 1, lastNws, tfp);
            case '{':
                if (lastC != '}') return DecodeError("mismatched '{' ... '}'", tfp);
                return DecodeObject(NewObject(), t, firstNws + 1, lastNws, tfp);
            case '"':
                if (lastC != '"') return DecodeError("mismatched quotation marks", tfp);
                return DecodeString(t, firstNws + 1, lastNws, tfp);
        }
        if (Characters.IsDigit(firstC) || firstC == '-') return DecodeNumber(t, firstNws, lastNws + 1, tfp);
        if (Str.IncludesAt(t, firstNws, Str.Literal("true")) && lastNws - firstNws == 3) return NewBoolean(true);
        if (Str.IncludesAt(t, firstNws, Str.Literal("false")) && lastNws - firstNws == 4) return NewBoolean(false);
        if (Str.IncludesAt(t, firstNws, Str.Literal("null")) && lastNws - firstNws == 3) return NewNull();
        return DecodeError("unknown JSON value", tfp);
    }

    private static bool HasContent(TextStream? t, int from, int to)
    {
        for (var i = from; i < to; i++)
            if (!Characters.IsWhitespace(Str.GetAt(t, i))) return true;
        return false;
    }

    /// <summary>
    /// The first comma at bracket level 0 and outside quotation marks, or -1. Upstream
    /// counts round brackets as well only when reading requirements.
    /// </summary>
    private static int FirstDivider(TextStream? t, int from, int to, uint divider, bool roundBrackets, bool dividerNeedsUnquoted)
    {
        int first = -1, bl = 0;
        var quoted = false;
        for (var i = from; i < to; i++)
        {
            var c = Str.GetAt(t, i);
            if (c == '"') quoted = !quoted;
            else if (c == '\\') { if (quoted) i++; }
            else if (c == divider) { if ((!dividerNeedsUnquoted || !quoted) && first < 0 && bl == 0) first = i; }
            else if (c is '[' or '{' || (roundBrackets && c == '(')) { if (!quoted) bl++; }
            else if (c is ']' or '}' || (roundBrackets && c == ')')) { if (!quoted) bl--; }
        }
        return first;
    }

    private static JsonValue DecodeArray(JsonValue array, TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        if (!HasContent(t, from, to)) return array;
        while (true)
        {
            var firstComma = FirstDivider(t, from, to, ',', false, true);
            if (firstComma < 0) return AddToArray(array, DecodeRange(t, from, to, tfp));
            array = AddToArray(array, DecodeRange(t, from, firstComma, tfp));
            from = firstComma + 1;
        }
    }

    private static JsonValue DecodeObject(JsonValue obj, TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        if (!HasContent(t, from, to)) return obj;
        while (true)
        {
            var firstComma = FirstDivider(t, from, to, ',', false, true);
            if (firstComma < 0) return DecodeObjectEntry(obj, t, from, to, tfp);
            obj = DecodeObjectEntry(obj, t, from, firstComma, tfp);
            from = firstComma + 1;
        }
    }

    private static JsonValue DecodeObjectEntry(JsonValue obj, TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        int savedFrom = from, savedTo = to;
        if (from >= to) return DecodeError("object body ends with comma", tfp);
        if (Str.GetAt(t, from) != '"') return DecodeErrorQ("key does not begin with quotation mark", tfp, t, savedFrom, savedTo);
        from++;
        var ended = false;
        var key = Streams.NewInMemory();
        while (from < to)
        {
            var c = Str.GetAt(t, from++);
            if (c == '"') { ended = true; break; }
            Streams.PutC(c, key);
            if (c == '\\' && from + 1 < to)
            {
                c = Str.GetAt(t, from++);
                Streams.PutC(c, key);
            }
        }
        if (!ended) return DecodeErrorQ("key does not end with quotation mark", tfp, t, savedFrom, savedTo);
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        if (from >= to || Str.GetAt(t, from) != ':')
            return DecodeErrorQ("key is not followed by ':'", tfp, t, savedFrom, savedTo);
        from++;
        if (LookUpObject(obj, key) is not null) return DecodeErrorQ("duplicate key", tfp, t, savedFrom, savedTo);
        var value = DecodeRange(t, from, to, tfp);
        return AddToObject(obj, key, value);
    }

    private static JsonValue DecodeNumber(TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        while (to > from && Characters.IsWhitespace(Str.GetAt(t, to - 1))) to--;
        if (to <= from) return DecodeError("whitespace where number expected", tfp);
        var integer = Streams.NewInMemory();
        var at = from;
        if (Str.GetAt(t, at) == '-' && to > at + 1) { Streams.PutC('-', integer); at++; }
        var doubleMe = false;
        for (var i = at; i < to; i++)
        {
            var c = Str.GetAt(t, i);
            if (Characters.IsDigit(c)) Streams.PutC(c, integer);
            else if (c is 'E' or 'e' or '.' or '+') doubleMe = true;
            else return DecodeError("number is not a decimal integer", tfp);
        }
        if (doubleMe)
        {
            Span<byte> buffer = stackalloc byte[31];
            var n = 0;
            for (var i = from; i < to && i - from < 31; i++) buffer[n++] = unchecked((byte)Str.GetAt(t, i));
            var d = CLibrary.Atof(buffer[..n]);
            if (double.IsNaN(d)) return DecodeError("number is not allowed to be NaN", tfp);
            return NewDouble(d);
        }
        return NewNumber(Str.Atoi(integer, 0));
    }

    private static JsonValue DecodeString(TextStream? t, int from, int to, TextFilePosition? tfp)
    {
        var s = Streams.NewInMemory();
        for (var i = from; i < to; i++)
        {
            var c = Str.GetAt(t, i);
            if (c == '\\')
            {
                i++;
                c = Str.GetAt(t, i);
                if (Characters.IsCntrl(c)) return DecodeError("unescaped control character", tfp);
                switch (c)
                {
                    case 'b': c = 8; break;
                    case 't': c = 9; break;
                    case 'n': c = 10; break;
                    case 'f': c = 12; break;
                    case 'r': c = 13; break;
                    case '\\': case '/': case '"': break;
                    case 'u':
                        if (i + 4 >= to) return DecodeError("incomplete '\\u' escape", tfp);
                        var hex = 0;
                        for (var j = 0; j < 4; j++)
                        {
                            var digit = Str.GetAt(t, i + 1 + j);
                            int v;
                            if (digit is >= '0' and <= '9') v = (int)(digit - '0');
                            else if (digit is >= 'a' and <= 'f') v = 10 + (int)(digit - 'a');
                            else if (digit is >= 'A' and <= 'F') v = 10 + (int)(digit - 'A');
                            else return DecodeError("garbled '\\u' escape", tfp);
                            hex = hex * 16 + v;
                        }
                        c = (uint)hex;
                        i += 4;
                        break;
                    default:
                        return DecodeError("bad '\\' escape in string", tfp);
                }
            }
            Streams.PutC(c, s);
        }
        return NewString(s);
    }

    // ------------------------------------------------------------------------
    // Encoding

    /// <summary>Writes a value as JSON: objects one member per line, indented, arrays on one line.</summary>
    public static void Encode(TextStream? output, JsonValue? j)
    {
        if (j is null) InternalErrorException.Raise("no JSON value supplied", "inweb/foundation-module/Chapter 4/JSON.w", 522);
        switch (j!.JsonType)
        {
            case JsonType.Error:
                InternalErrorException.Raise("tried to encode erroneous JSON", "inweb/foundation-module/Chapter 4/JSON.w", 525);
                break;
            case JsonType.Number:
                Writers.WriteLiteral(output, CLibrary.FormatInt("%d", j.IfInteger));
                break;
            case JsonType.Double:
                Writers.WriteLiteral(output, CLibrary.FormatG("%g", j.IfDouble));
                break;
            case JsonType.String:
                Writers.WriteLiteral(output, "\"");
                EncodeString(output, j.IfString);
                Writers.WriteLiteral(output, "\"");
                break;
            case JsonType.Boolean:
                if (j.IfBoolean == 1) Writers.WriteLiteral(output, "true");
                else if (j.IfBoolean == 0) Writers.WriteLiteral(output, "false");
                else InternalErrorException.Raise("improper boolean JSON value", "inweb/foundation-module/Chapter 4/JSON.w", 538);
                break;
            case JsonType.Array:
                {
                    Writers.WriteLiteral(output, "[");
                    var count = 0;
                    foreach (var e in j.IfList!)
                    {
                        if (count++ > 0) Writers.WriteLiteral(output, ",");
                        Writers.WriteLiteral(output, " ");
                        Encode(output, e);
                    }
                    if (count > 0) Writers.WriteLiteral(output, " ");
                    Writers.WriteLiteral(output, "]");
                    break;
                }
            case JsonType.Object:
                {
                    Writers.WriteLiteral(output, "{\n");
                    Streams.Indent(output);
                    var count = 0;
                    foreach (var key in j.ListIfObject!)
                    {
                        if (count++ > 0) Writers.WriteLiteral(output, ",\n");
                        var e = (JsonValue?)Dictionaries.ReadValue(j.DictionaryIfObject, key);
                        if (e is null) InternalErrorException.Raise("broken JSON object dictionary", "inweb/foundation-module/Chapter 4/JSON.w", 560);
                        Writers.WriteLiteral(output, "\"");
                        EncodeString(output, key);
                        Writers.WriteLiteral(output, "\": ");
                        Encode(output, e);
                    }
                    if (count > 0) Writers.WriteLiteral(output, "\n");
                    Streams.Outdent(output);
                    Writers.WriteLiteral(output, "}");
                    break;
                }
            case JsonType.Null:
                Writers.WriteLiteral(output, "null");
                break;
            default:
                InternalErrorException.Raise("unsupported JSON value type", "inweb/foundation-module/Chapter 4/JSON.w", 573);
                break;
        }
    }

    public static void EncodeString(TextStream? output, TextStream? t)
    {
        for (var i = 0; i < Str.Len(t); i++)
        {
            var c = Str.GetAt(t, i);
            switch (c)
            {
                case '\\': Writers.WriteLiteral(output, "\\\\"); break;
                case 8: Writers.WriteLiteral(output, "\\b"); break;
                case 9: Writers.WriteLiteral(output, "\\t"); break;
                case 10: Writers.WriteLiteral(output, "\\n"); break;
                case 12: Writers.WriteLiteral(output, "\\f"); break;
                case 13: Writers.WriteLiteral(output, "\\r"); break;
                default:
                    if (Characters.IsCntrl(c)) Writers.WriteLiteral(output, "\\u" + CLibrary.FormatInt("%04x", (int)c));
                    else Streams.PutC(c, output);
                    break;
            }
        }
    }

    // ------------------------------------------------------------------------
    // Requirements

    public static JsonRequirement SingleChoice(JsonSingleRequirement? sing)
    {
        var req = new JsonRequirement();
        req.Alternatives.Add(sing);
        return req;
    }

    public static JsonRequirement AddAlternative(JsonRequirement? soFar, JsonSingleRequirement? sing)
    {
        if (soFar is null) return SingleChoice(sing);
        soFar.Alternatives.Add(sing);
        return soFar;
    }

    public static JsonSingleRequirement RequireRequirement(JsonRequirement req) => new() { ThisRequirement = req };

    public static JsonSingleRequirement RequireValue(JsonValue value) => new() { ThisValue = value };

    public static JsonSingleRequirement RequireType(JsonType t) => new() { ThisType = NewTypeRequirement(t) };

    public static JsonTypeRequirement NewTypeRequirement(JsonType t) => new()
    {
        JsonType = t,
        IfList = t == JsonType.Array ? [] : null,
        DictionaryIfObject = t == JsonType.Object ? Dictionaries.New(16, false) : null,
        ListIfObject = t == JsonType.Object ? [] : null,
    };

    public static JsonSingleRequirement RequireArrayOf(JsonRequirement eReq)
    {
        var req = RequireType(JsonType.Array);
        req.ThisType!.AllIfList = eReq;
        return req;
    }

    public static void RequireEntry(JsonSingleRequirement? arraySr, JsonRequirement? entrySr)
    {
        if (arraySr is null) InternalErrorException.Raise("no array", "inweb/foundation-module/Chapter 4/JSON.w", 726);
        if (arraySr!.ThisType is null || arraySr.ThisType.JsonType != JsonType.Array) InternalErrorException.Raise("not an array", "inweb/foundation-module/Chapter 4/JSON.w", 728);
        if (entrySr is null) InternalErrorException.Raise("no new entry", "inweb/foundation-module/Chapter 4/JSON.w", 729);
        arraySr.ThisType!.IfList!.Add(entrySr!);
    }

    public static void RequirePair(JsonSingleRequirement? objSr, TextStream? key, JsonRequirement? req) =>
        RequirePairInner(objSr, key, req, false);

    public static void AllowPair(JsonSingleRequirement? objSr, TextStream? key, JsonRequirement? req) =>
        RequirePairInner(objSr, key, req, true);

    private static void RequirePairInner(JsonSingleRequirement? objSr, TextStream? key, JsonRequirement? req, bool optional)
    {
        if (objSr is null) InternalErrorException.Raise("no object", "inweb/foundation-module/Chapter 4/JSON.w", 747);
        if (objSr!.ThisType is null || objSr.ThisType.JsonType != JsonType.Object) InternalErrorException.Raise("not an object", "inweb/foundation-module/Chapter 4/JSON.w", 749);
        if (req is null) InternalErrorException.Raise("no val req", "inweb/foundation-module/Chapter 4/JSON.w", 750);
        var k = Str.Duplicate(key);
        objSr.ThisType!.ListIfObject!.Add(k);
        Dictionaries.Create(objSr.ThisType.DictionaryIfObject, k).Value = new JsonPairRequirement { Req = req!, Optional = optional };
    }

    public static JsonPairRequirement? LookUpPair(JsonSingleRequirement? objSr, TextStream? key)
    {
        if (objSr is null) InternalErrorException.Raise("no object", "inweb/foundation-module/Chapter 4/JSON.w", 765);
        if (objSr!.ThisType is null || objSr.ThisType.JsonType != JsonType.Object) InternalErrorException.Raise("not an object", "inweb/foundation-module/Chapter 4/JSON.w", 767);
        return (JsonPairRequirement?)Dictionaries.Find(objSr.ThisType!.DictionaryIfObject, key)?.Value;
    }

    public static JsonSingleRequirement ErrorSr(TextStream? msg)
    {
        var req = RequireType(JsonType.Error);
        req.ThisType!.IfError = Str.Duplicate(msg);
        return req;
    }

    private static JsonSingleRequirement ErrorSr(string msg) => ErrorSr(Str.Literal(msg));

    // ------------------------------------------------------------------------
    // Validation

    /// <summary>
    /// Whether a value meets a requirement; if not, and <paramref name="errs"/> is given,
    /// error messages saying where and why are added to it.
    /// </summary>
    public static bool Validate(JsonValue? val, JsonRequirement? req, List<TextStream>? errs)
    {
        var location = new Stack<TextStream>();
        if (val is { JsonType: JsonType.Array }) location.Push(Str.Literal("array"));
        if (val is { JsonType: JsonType.Object }) location.Push(Str.Literal("object"));
        return ValidateR(val, req, errs, location);
    }

    private static void ValidationError(List<TextStream>? errs, TextStream? err, Stack<TextStream> location)
    {
        if (errs is null) return;
        var msg = Str.New();
        foreach (var seg in location.Reverse()) Streams.Copy(msg, seg);
        if (Str.Len(msg) > 0) Writers.WriteLiteral(msg, ": ");
        Streams.Copy(msg, err);
        errs.Add(msg);
    }

    private static bool ValidateR(JsonValue? val, JsonRequirement? req, List<TextStream>? errs, Stack<TextStream> location)
    {
        if (val is null) InternalErrorException.Raise("no value", "inweb/foundation-module/Chapter 4/JSON.w", 830);
        if (req is null) InternalErrorException.Raise("no req", "inweb/foundation-module/Chapter 4/JSON.w", 831);
        foreach (var sing in req!.Alternatives)
            if (ValidateSingleR(val!, sing!, null, location)) return true;
        if (req.Alternatives.Count > 0) ValidateSingleR(val!, req.Alternatives[0]!, errs, location);
        return false;
    }

    private static bool ValidateSingleR(JsonValue val, JsonSingleRequirement req, List<TextStream>? errs, Stack<TextStream> location)
    {
        if (val.JsonType == JsonType.Error)
        {
            ValidationError(errs, Str.Literal("erroneous JSON value from parsing bad text"), location);
            return false;
        }
        if (req.ThisRequirement is not null) return ValidateR(val, req.ThisRequirement, errs, location);
        if (req.ThisValue is not null)
        {
            if (!Eq(val, req.ThisValue))
            {
                var msg = Streams.NewInMemory();
                Writers.WriteLiteral(msg, "value ");
                Encode(msg, val);
                Writers.WriteLiteral(msg, " not one of those allowed");
                ValidationError(errs, msg, location);
                return false;
            }
            return true;
        }
        if (req.ThisType is not null) return ValidateAgainstType(val, req.ThisType, req, errs, location);
        return InternalErrorException.Raise<bool>("bad single requirement", "inweb/foundation-module/Chapter 4/JSON.w", 857);
    }

    private static bool ValidateAgainstType(JsonValue val, JsonTypeRequirement type, JsonSingleRequirement req,
        List<TextStream>? errs, Stack<TextStream> location)
    {
        if (val.JsonType != type.JsonType)
        {
            if (errs is not null)
            {
                var msg = Streams.NewInMemory();
                Writers.WriteLiteral(msg, "expected ");
                WriteType(msg, type.JsonType);
                Writers.WriteLiteral(msg, " but found ");
                WriteType(msg, val.JsonType);
                ValidationError(errs, msg, location);
            }
            return false;
        }
        var outcome = true;
        if (val.JsonType == JsonType.Array)
        {
            var count = 0;
            foreach (var e in val.IfList!)
            {
                var eReq = type.AllIfList;
                if (eReq is null && type.IfList is not null && count < type.IfList.Count) eReq = type.IfList[count];
                var at = Streams.NewInMemory();
                Writers.WriteLiteral(at, "[" + count.ToString(CultureInfo.InvariantCulture) + "]");
                location.Push(at);
                if (eReq is null)
                {
                    ValidationError(errs, Str.Literal("unexpected array entry"), location);
                    outcome = false;
                }
                else if (!ValidateR(e, eReq, errs, location))
                {
                    outcome = false;
                }
                location.Pop();
                count++;
            }
        }
        if (val.JsonType == JsonType.Object)
        {
            foreach (var key in val.ListIfObject!)
            {
                var e = (JsonValue?)Dictionaries.ReadValue(val.DictionaryIfObject, key);
                if (e is null) InternalErrorException.Raise("broken JSON object dictionary", "inweb/foundation-module/Chapter 4/JSON.w", 938);
                var pr = LookUpPair(req, key);
                var at = Streams.NewInMemory();
                Streams.PutC('.', at);
                Streams.Copy(at, key);
                location.Push(at);
                if (pr is null)
                {
                    var msg = Streams.NewInMemory();
                    Writers.WriteLiteral(msg, "unexpected member '");
                    Streams.Copy(msg, key);
                    Writers.WriteLiteral(msg, "'");
                    ValidationError(errs, msg, location);
                    outcome = false;
                }
                else if (!ValidateR(e, pr.Req, errs, location))
                {
                    outcome = false;
                }
                location.Pop();
            }
            foreach (var key in type.ListIfObject!)
            {
                var pr = (JsonPairRequirement?)Dictionaries.ReadValue(type.DictionaryIfObject, key);
                if (pr is null) InternalErrorException.Raise("broken JSON object requirement", "inweb/foundation-module/Chapter 4/JSON.w", 931);
                if (!pr!.Optional && LookUpObject(val, key) is null)
                {
                    var msg = Streams.NewInMemory();
                    Writers.WriteLiteral(msg, "member '");
                    Streams.Copy(msg, key);
                    Writers.WriteLiteral(msg, "' missing");
                    ValidationError(errs, msg, location);
                    outcome = false;
                }
            }
        }
        return outcome;
    }

    // ------------------------------------------------------------------------
    // Decoding requirements

    /// <summary>Decodes the JSON requirement notation, where <c>&lt;name&gt;</c> refers to a requirement in <paramref name="knownNames"/>.</summary>
    public static JsonRequirement DecodeReq(TextStream? t, Dict? knownNames) => DecodeReqRange(t, 0, Str.Len(t), knownNames);

    private static (int First, int Last) NonWhitespace(TextStream? t, int from, int to)
    {
        int first = -1, last = -1;
        for (var i = from; i < to; i++)
            if (!Characters.IsWhitespace(Str.GetAt(t, i))) { first = i; break; }
        for (var i = to - 1; i >= from; i--)
            if (!Characters.IsWhitespace(Str.GetAt(t, i))) { last = i; break; }
        return (first, last);
    }

    public static JsonRequirement DecodeReqRange(TextStream? t, int from, int to, Dict? knownNames)
    {
        var (firstNws, lastNws) = NonWhitespace(t, from, to);
        var firstC = Str.GetAt(t, firstNws);
        var lastC = Str.GetAt(t, lastNws);
        if (firstC != '(') return SingleChoice(DecodeSreqRange(t, from, to, knownNames));
        if (lastC != ')') return SingleChoice(ErrorSr("mismatched '(' ... ')'"));
        from = firstNws + 1;
        to = lastNws;
        JsonRequirement? req = null;
        while (true)
        {
            // As upstream, a | inside quotation marks still divides alternatives.
            var firstPipe = FirstDivider(t, from, to, '|', true, false);
            if (firstPipe < 0) return AddAlternative(req, DecodeSreqRange(t, from, to, knownNames));
            req = AddAlternative(req, DecodeSreqRange(t, from, firstPipe, knownNames));
            from = firstPipe + 1;
        }
    }

    private static JsonSingleRequirement? DecodeSreqRange(TextStream? t, int from, int to, Dict? knownNames)
    {
        var (firstNws, lastNws) = NonWhitespace(t, from, to);
        var firstC = Str.GetAt(t, firstNws);
        var lastC = Str.GetAt(t, lastNws);
        if (firstNws < 0) return ErrorSr("whitespace where requirement expected");
        switch (firstC)
        {
            case '[':
                if (lastC != ']') return ErrorSr("mismatched '[' ... ']'");
                return DecodeReqArray(RequireType(JsonType.Array), t, firstNws + 1, lastNws, knownNames);
            case '{':
                if (lastC != '}') return ErrorSr("mismatched '{' ... '}'");
                return DecodeReqObject(RequireType(JsonType.Object), t, firstNws + 1, lastNws, knownNames);
            case '<':
                if (lastC != '>') return ErrorSr("mismatched '<' ... '>'");
                var name = Streams.NewInMemory();
                for (var i = firstNws + 1; i < lastNws; i++) Streams.PutC(Str.GetAt(t, i), name);
                if (knownNames is null) return ErrorSr("'<' ... '>' not allowed");
                var de = Dictionaries.Find(knownNames, name);
                if (de is null) return ErrorSr("unknown '<name>'");
                return de.Value is JsonRequirement known ? RequireRequirement(known) : null;
        }

        var requireValue = firstC == '"' || firstC == '-' || Characters.IsDigit(firstC)
            || (Str.IncludesAt(t, firstNws, Str.Literal("true")) && lastNws - firstNws == 3)
            || (Str.IncludesAt(t, firstNws, Str.Literal("false")) && lastNws - firstNws == 4)
            || (Str.IncludesAt(t, firstNws, Str.Literal("null")) && lastNws - firstNws == 3);
        if (requireValue)
        {
            var value = DecodeRange(t, from, to, null);
            if (value.JsonType == JsonType.Error)
            {
                var err = Streams.NewInMemory();
                Writers.WriteLiteral(err, "JSON value error: ");
                Streams.Copy(err, value.IfError);
                return ErrorSr(err);
            }
            return RequireValue(value);
        }

        if (Str.IncludesAt(t, firstNws, Str.Literal("number")) && lastNws - firstNws == 5) return RequireType(JsonType.Number);
        if (Str.IncludesAt(t, firstNws, Str.Literal("double")) && lastNws - firstNws == 5) return RequireType(JsonType.Double);
        if (Str.IncludesAt(t, firstNws, Str.Literal("string")) && lastNws - firstNws == 5) return RequireType(JsonType.String);
        if (Str.IncludesAt(t, firstNws, Str.Literal("boolean")) && lastNws - firstNws == 6) return RequireType(JsonType.Boolean);

        var msg = Str.New();
        Writers.WriteLiteral(msg, "unknown JSON type '");
        for (var i = firstNws; i < lastNws; i++) Streams.PutC(Str.GetAt(t, i), msg);
        Writers.WriteLiteral(msg, "'");
        return ErrorSr(msg);
    }

    private static JsonSingleRequirement DecodeReqArray(JsonSingleRequirement arraySr, TextStream? t, int from, int to, Dict? knownNames)
    {
        if (!HasContent(t, from, to)) return arraySr;
        while (to > from && Characters.IsWhitespace(Str.GetAt(t, to - 1))) to--;
        if (Str.GetAt(t, to - 1) == '*')
        {
            to--;
            return RequireArrayOf(DecodeReqRange(t, from, to, knownNames));
        }
        while (true)
        {
            var firstComma = FirstDivider(t, from, to, ',', true, true);
            if (firstComma < 0)
            {
                RequireEntry(arraySr, DecodeReqRange(t, from, to, knownNames));
                return arraySr;
            }
            RequireEntry(arraySr, DecodeReqRange(t, from, firstComma, knownNames));
            from = firstComma + 1;
        }
    }

    private static JsonSingleRequirement DecodeReqObject(JsonSingleRequirement obj, TextStream? t, int from, int to, Dict? knownNames)
    {
        if (!HasContent(t, from, to)) return obj;
        while (true)
        {
            var firstComma = FirstDivider(t, from, to, ',', true, true);
            if (firstComma < 0) return DecodeReqObjectEntry(obj, t, from, to, knownNames);
            obj = DecodeReqObjectEntry(obj, t, from, firstComma, knownNames);
            from = firstComma + 1;
        }
    }

    private static JsonSingleRequirement DecodeReqObjectEntry(JsonSingleRequirement obj, TextStream? t, int from, int to, Dict? knownNames)
    {
        var optional = false;
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        if (Str.GetAt(t, from) == '?') { optional = true; from++; }
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        if (Str.GetAt(t, from) != '"') return ErrorSr("key does not begin with quotation mark");
        from++;
        var ended = false;
        var key = Streams.NewInMemory();
        while (from < to)
        {
            var c = Str.GetAt(t, from++);
            if (c == '"') { ended = true; break; }
            Streams.PutC(c, key);
            if (c == '\\' && from + 1 < to)
            {
                c = Str.GetAt(t, from++);
                Streams.PutC(c, key);
            }
        }
        if (!ended) return ErrorSr("key does not end with quotation mark");
        while (Characters.IsWhitespace(Str.GetAt(t, from))) from++;
        if (from >= to || Str.GetAt(t, from) != ':') return ErrorSr("key is not followed by ':'");
        from++;
        if (LookUpPair(obj, key) is not null) return ErrorSr("duplicate key");
        var req = DecodeReqRange(t, from, to, knownNames);
        if (optional) AllowPair(obj, key, req);
        else RequirePair(obj, key, req);
        return obj;
    }

    // ------------------------------------------------------------------------
    // Encoding requirements

    public static void EncodeReq(TextStream? output, JsonRequirement req) => EncodeReqR(output, req);

    private static void EncodeReqR(TextStream? output, JsonRequirement? req)
    {
        if (req is null) InternalErrorException.Raise("no JSON value supplied", "inweb/foundation-module/Chapter 4/JSON.w", 1265);
        var l = req!.Alternatives.Count;
        if (l > 1) Writers.WriteLiteral(output, "( ");
        var c = 0;
        foreach (var sing in req.Alternatives)
        {
            if (c++ > 0) Writers.WriteLiteral(output, " | ");
            EncodeSreqR(output, sing!);
        }
        if (l > 1) Writers.WriteLiteral(output, " )");
    }

    private static void EncodeSreqR(TextStream? output, JsonSingleRequirement sing)
    {
        if (sing.ThisRequirement is not null) EncodeReqR(output, sing.ThisRequirement);
        if (sing.ThisValue is not null) Encode(output, sing.ThisValue);
        if (sing.ThisType is not null) EncodeType(output, sing.ThisType);
    }

    public static void EncodeType(TextStream? output, JsonTypeRequirement type)
    {
        switch (type.JsonType)
        {
            case JsonType.Array:
                Writers.WriteLiteral(output, "[");
                if (type.AllIfList is not null)
                {
                    Writers.WriteLiteral(output, " ");
                    EncodeReqR(output, type.AllIfList);
                    Writers.WriteLiteral(output, "* ");
                }
                else
                {
                    var count = 0;
                    foreach (var eReq in type.IfList!)
                    {
                        if (count++ > 0) Writers.WriteLiteral(output, ",");
                        Writers.WriteLiteral(output, " ");
                        EncodeReqR(output, eReq);
                    }
                    if (count > 0) Writers.WriteLiteral(output, " ");
                }
                Writers.WriteLiteral(output, "]");
                break;
            case JsonType.Object:
                {
                    Writers.WriteLiteral(output, "{\n");
                    Streams.Indent(output);
                    var count = 0;
                    foreach (var key in type.ListIfObject!)
                    {
                        if (count++ > 0) Writers.WriteLiteral(output, ",\n");
                        var pr = (JsonPairRequirement?)Dictionaries.ReadValue(type.DictionaryIfObject, key);
                        if (pr is null) InternalErrorException.Raise("broken JSON req dictionary", "inweb/foundation-module/Chapter 4/JSON.w", 1312);
                        if (pr!.Optional) Writers.WriteLiteral(output, "?");
                        Writers.WriteLiteral(output, "\"");
                        EncodeString(output, key);
                        Writers.WriteLiteral(output, "\": ");
                        EncodeReqR(output, pr.Req);
                    }
                    if (count > 0) Writers.WriteLiteral(output, "\n");
                    Streams.Outdent(output);
                    Writers.WriteLiteral(output, "}");
                    break;
                }
            default:
                WriteType(output, type.JsonType);
                break;
        }
    }

    // ------------------------------------------------------------------------
    // Files of requirements

    private sealed class RequirementsFileState
    {
        public TextStream Name { get; } = Str.New();
        public TextStream Defn { get; } = Str.New();
        public required Dict Dict { get; init; }
        public TextFilePosition At { get; set; } = TextFiles.Nowhere();
    }

    /// <summary>
    /// Reads a file of definitions such as <c>&lt;name&gt; ::= requirement</c>, which may run
    /// over several lines; lines beginning with <c>!</c> are comments.
    /// </summary>
    public static Dict ReadRequirementsFile(FoundationModule f, Dict? known, Filename file)
    {
        known ??= Dictionaries.New(32, false);
        var state = new RequirementsFileState { Dict = known };
        TextFiles.Read(f, file, false, "unable to read file of JSON requirements", true,
            (text, tfp, s) => ReadRequirementsFileHelper(f, text, tfp, s), null, state);
        ProcessReqDefn(f, state);
        return known;
    }

    private static void ReadRequirementsFileHelper(FoundationModule f, TextStream text, TextFilePosition tfp, RequirementsFileState state)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, " *<(%C+)> *::= *(%c*)"))
        {
            ProcessReqDefn(f, state);
            Streams.Copy(state.Name, mr.Exp[0]);
            Streams.Copy(state.Defn, mr.Exp[1]);
            state.At = tfp.Clone();
        }
        else if (Regexp.Match(mr, text, " *!%c*") || Regexp.Match(mr, text, " *"))
        {
            // a comment, or a blank line
        }
        else if (Str.Len(state.Name) > 0)
        {
            Streams.Copy(state.Defn, text);
            Streams.PutC('\n', state.Defn);
        }
        else
        {
            f.Errors.InTextFileS(Str.Literal("spurious text before first requirement"), tfp);
        }
    }

    private static void ProcessReqDefn(FoundationModule f, RequirementsFileState state)
    {
        if (Str.Len(state.Name) > 0)
        {
            var req = DecodePrintingErrors(f, state.Defn, state.Dict, state.At);
            if (req is not null) Dictionaries.Create(state.Dict, state.Name).Value = req;
        }
        Str.Clear(state.Name);
        Str.Clear(state.Defn);
    }

    /// <summary>Decodes a requirement, reporting any errors in it; null if there were errors.</summary>
    public static JsonRequirement? DecodePrintingErrors(FoundationModule f, TextStream? defn, Dict? dict, TextFilePosition? tfp)
    {
        var req = DecodeReq(defn, dict);
        var errorsFound = false;
        foreach (var sing in req.Alternatives)
        {
            if (sing?.ThisType is { JsonType: JsonType.Error } type)
            {
                var err = Streams.NewInMemory();
                Writers.WriteLiteral(err, "JSON requirement error: ");
                Streams.Copy(err, type.IfError);
                f.Errors.InTextFileS(err, tfp);
                errorsFound = true;
            }
        }
        return errorsFound ? null : req;
    }

    public static JsonRequirement? LookUpRequirements(Dict? known, TextStream? name) =>
        (JsonRequirement?)Dictionaries.Find(known, name)?.Value;
}
