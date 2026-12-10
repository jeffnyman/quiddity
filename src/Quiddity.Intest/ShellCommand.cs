// Quiddity's own: not ported from upstream. See CHANGES-FROM-UPSTREAM.md.

using System.Text;

namespace Quiddity.Intest;

/// <summary>
/// A command of the kind intest's recipes build for the shell, taken apart so that a
/// host can run the program it names itself: the words, unquoted, and the files its
/// standard input, output and errors are redirected to. Words are separated by spaces,
/// except within quotation marks, in which a backslash makes a quotation mark literal; a
/// word beginning with an unquoted <c>&lt;</c>, <c>&gt;</c> or <c>2&gt;</c> is a redirection,
/// and <c>2&gt;&amp;1</c> sends errors to the same place as output.
/// </summary>
public sealed class ShellCommand
{
    /// <summary>The program and its arguments.</summary>
    public List<string> Words { get; } = [];

    /// <summary>The file standard input is read from, or null.</summary>
    public string? Input { get; private set; }

    /// <summary>The file standard output is written to, or null.</summary>
    public string? Output { get; private set; }

    /// <summary>The file standard error is written to, or null.</summary>
    public string? Error { get; private set; }

    /// <summary>Whether standard error goes wherever standard output does (<c>2&gt;&amp;1</c>).</summary>
    public bool ErrorToOutput { get; private set; }

    /// <summary>The program: the first word, or the empty text if there is none.</summary>
    public string Program => Words.Count > 0 ? Words[0] : "";

    /// <summary>The arguments: the words after the first.</summary>
    public IReadOnlyList<string> Arguments => Words.Count > 0 ? Words.GetRange(1, Words.Count - 1) : [];

    /// <summary>Takes a command apart, with <paramref name="quote"/> as its quotation mark.</summary>
    public static ShellCommand Parse(string command, char quote = '\'')
    {
        var parsed = new ShellCommand();
        var i = 0;
        while (true)
        {
            while (i < command.Length && command[i] == ' ') i++;
            if (i >= command.Length) break;

            // An unquoted redirection at the start of the word
            var target = 0; // 0 a word, 1 input, 2 output, 3 errors
            if (command[i] == '<') { target = 1; i++; }
            else if (command[i] == '>') { target = 2; i++; }
            else if (char.IsAsciiDigit(command[i]) && i + 1 < command.Length && command[i + 1] == '>')
            {
                target = command[i] == '2' ? 3 : 2;
                i += 2;
            }

            var word = new StringBuilder();
            var quoted = false;
            for (; i < command.Length; i++)
            {
                var c = command[i];
                if (quoted)
                {
                    if (c == '\\' && i + 1 < command.Length && command[i + 1] == quote) word.Append(command[++i]);
                    else if (c == quote) quoted = false;
                    else word.Append(c);
                }
                else if (c == quote) quoted = true;
                else if (c == ' ') break;
                else word.Append(c);
            }
            var text = word.ToString();
            switch (target)
            {
                case 0: parsed.Words.Add(text); break;
                case 1: parsed.Input = text; break;
                case 2: parsed.Output = text; break;
                case 3:
                    if (text == "&1") parsed.ErrorToOutput = true;
                    else parsed.Error = text;
                    break;
            }
        }
        return parsed;
    }
}
