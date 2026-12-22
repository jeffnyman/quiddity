// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Command;

/// <summary>
/// A verb's arguments: its positional ones, its options (<c>--name</c> or <c>--name VALUE</c>),
/// and everything after <c>--</c>, which is passed on to Inform 6 as it is.
/// </summary>
internal sealed class Arguments
{
    private readonly Dictionary<string, string?> options = new(StringComparer.Ordinal);

    public List<string> Positional { get; } = [];

    public List<string> PassedOn { get; } = [];

    /// <summary>Reads arguments, given the verb's options: those that are flags, and those that take a value.</summary>
    /// <exception cref="UsageException">An option the verb doesn't have, or one with no value.</exception>
    public static Arguments Parse(IReadOnlyList<string> args, IReadOnlyCollection<string> flags, IReadOnlyCollection<string> valued)
    {
        var parsed = new Arguments();
        for (var i = 0; i < args.Count; i++)
        {
            var arg = args[i];
            if (arg == "--")
            {
                parsed.PassedOn.AddRange(args.Skip(i + 1));
                break;
            }
            if (!arg.StartsWith("--", StringComparison.Ordinal) || arg.Length == 2)
            {
                if (arg.StartsWith('-') && arg.Length > 1)
                    throw new UsageException($"\"{arg}\" isn't an option of this verb (Inform 6's switches go after \"--\").");
                parsed.Positional.Add(arg);
                continue;
            }
            var name = arg[2..];
            string? value = null;
            var equals = name.IndexOf('=');
            if (equals >= 0) (name, value) = (name[..equals], name[(equals + 1)..]);
            if (flags.Contains(name))
            {
                if (value is not null) throw new UsageException($"--{name} takes no value.");
                parsed.options[name] = null;
            }
            else if (valued.Contains(name))
            {
                if (value is null)
                {
                    if (i + 1 >= args.Count) throw new UsageException($"--{name} needs a value.");
                    value = args[++i];
                }
                parsed.options[name] = value;
            }
            else
            {
                throw new UsageException($"\"--{name}\" isn't an option of this verb.");
            }
        }
        return parsed;
    }

    public bool Has(string name) => options.ContainsKey(name);

    public string? Value(string name) => options.TryGetValue(name, out var value) ? value : null;

    /// <summary>A whole number option, if given.</summary>
    public int? Number(string name, int least)
    {
        if (Value(name) is not { } text) return null;
        if (!int.TryParse(text, System.Globalization.NumberStyles.Integer, System.Globalization.CultureInfo.InvariantCulture, out var n) || n < least)
            throw new UsageException($"--{name} needs a whole number of at least {least}.");
        return n;
    }

    /// <summary>The <c>--format</c> option, if given.</summary>
    public StoryFormat? Format() => Value("format")?.ToLowerInvariant() switch
    {
        null => null,
        "glulx" => StoryFormat.Glulx,
        "zmachine" or "z-machine" or "z8" => StoryFormat.ZMachine,
        var other => throw new UsageException($"There's no format \"{other}\": it can be glulx or zmachine."),
    };

    /// <summary>The one target, if given: more than one positional argument is an error.</summary>
    public string? OneTarget()
    {
        if (Positional.Count > 1) throw new UsageException($"Only one target can be given, not \"{Positional[0]}\" and \"{Positional[1]}\".");
        return Positional.Count == 1 ? Positional[0] : null;
    }
}
