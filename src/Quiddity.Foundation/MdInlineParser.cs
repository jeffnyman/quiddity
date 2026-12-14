// Ported from inweb, foundation module: Chapter 5/Markdown Phase II.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>
/// Phase II of the Markdown parser: fragmenting inline material into emphasis,
/// links, backticked code and so forth (upstream's <c>MDInlineParser::</c>). Use the
/// API in <see cref="Markdown"/> rather than calling this directly.
/// </summary>
public sealed class MdInlineParser(Markdown md)
{
    public const int AsteriskEmphasisBit = 1;
    public const int UnderscoreEmphasisBit = 2;
    public const int TildeStrikethroughBit = 4;
    public const int DollarTexBit = 8;
    public const int SlashslashLinkBit = 16;

    private const int MaxMdEmphasisDelimiters = 10;

    /// <summary>Upstream's three-valued <c>NOT_APPLICABLE</c>, used alongside 1 (true) and 0 (false).</summary>
    private const int NotApplicable = 2;

    private FoundationModule F => md.F;

    /// <summary>
    /// Called with the destination of each link or image made by reference to a link
    /// definition. Upstream calls <c>DocumentationCompiler::notify_image_use</c> here when
    /// the supervisor module is present; the supervisor module will install this hook.
    /// </summary>
    public Action<TextStream>? NotifyImageUse { get; set; }

    // ------------------------------------------------------------------------
    // Inline code

    /// <summary>Walks the tree made in phase I, parsing the text of paragraphs, headings and table cells as inline matter.</summary>
    public void InlineRecursion(MarkdownVariation variation, MdLinksDictionary? linkReferences, MarkdownItem? at)
    {
        if (at is null) return;
        if (at.Type == Mit.Paragraph || at.Type == Mit.Heading || (at.Type == Mit.TableColumn && Str.Len(at.Stashed) > 0))
        {
            var matter = Inline(variation, linkReferences, at.Stashed);
            Markdown.AddTo(matter, at);
        }
        for (var c = at.Down; c is not null; c = c.Next) InlineRecursion(variation, linkReferences, c);
    }

    /// <summary>
    /// Parses inline text into a subtree under a <c>MATERIAL</c> item: first the chain of
    /// code spans, raw HTML and autolinks, then links and images, then emphasis.
    /// </summary>
    public MarkdownItem Inline(MarkdownVariation variation, MdLinksDictionary? linkReferences, TextStream? text)
    {
        var owner = md.NewItem(Mit.Material);
        MakeInlineChain(variation, owner, text);
        LinksAndImages(variation, linkReferences, owner, false);
        var mask = 0;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.AsteriskEmphasis)) mask += AsteriskEmphasisBit;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.UnderscoreEmphasis)) mask += UnderscoreEmphasisBit;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.Strikethrough)) mask += TildeStrikethroughBit;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.AltTex)) mask += DollarTexBit;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.AltInwebLinks)) mask += SlashslashLinkBit;
        if (mask != 0) Emphasis(variation, owner, mask);
        return owner;
    }

    public MarkdownItem MakeInlineChain(MarkdownVariation variation, MarkdownItem owner, TextStream? text)
    {
        var i = 0;
        while (Str.GetAt(text, i) == ' ') i++;
        var from = i;
        var escaped = false;
        for (; i < Str.Len(text); i++)
        {
            uint c = Str.GetAt(text, i), nextC = Str.GetAt(text, i + 1);
            if (!escaped && c == '\\' && Characters.IsAsciiPunctuation(nextC))
            {
                escaped = true;
            }
            else
            {
                var continueOuter = !escaped
                    && (BacktickBeginsHere(variation, owner, text, ref i, ref from)
                        || TexBeginsHere(variation, owner, text, ref i, ref from)
                        || InwebLinkBeginsHere(variation, owner, text, ref i, ref from)
                        || IndexMarkBeginsHere(variation, owner, text, ref i, ref from)
                        || AutolinkBeginsHere(variation, owner, text, ref i, ref from)
                        || RawHtmlBeginsHere(variation, owner, text, ref i, ref from));
                if (!continueOuter) LineBreakOccursHere(owner, text, ref i, ref from);
                escaped = false;
            }
        }
        if (from <= Str.Len(text) - 1)
        {
            var to = Str.Len(text) - 1;
            while (Str.GetAt(text, to) == ' ') to--;
            if (to >= from) Markdown.AddTo(md.NewSlice(Mit.Plain, text, from, to), owner);
        }
        return owner;
    }

    private void PlainBefore(MarkdownItem owner, TextStream? text, int from, int i)
    {
        if (i - 1 >= from) Markdown.AddTo(md.NewSlice(Mit.Plain, text, from, i - 1), owner);
    }

    /// <summary>
    /// The length of a backtick string beginning at <paramref name="at"/> (a run of
    /// <paramref name="btc"/> not preceded by another), or 0.
    /// </summary>
    public static int BacktickString(TextStream? text, int at, uint btc)
    {
        var count = 0;
        while (Str.GetAt(text, at + count) == btc) count++;
        if (count == 0) return 0;
        if (at > 0 && Str.GetAt(text, at - 1) == btc) return 0;
        return count;
    }

    private bool BacktickBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        uint btc = 0;
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.BacktickedCode)) btc = '`';
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.StrokedCode)) btc = '|';
        if (btc == 0) return false;
        var count = BacktickString(text, i, btc);
        if (count <= 0) return false;
        for (var j = i + count + 1; j < Str.Len(text); j++)
        {
            if (BacktickString(text, j, btc) != count) continue;
            PlainBefore(owner, text, from, i);

            // Line endings become spaces, and one space is removed from each end if
            // both ends have one and the span is not entirely spaces.
            int start = i + count, end = j - 1;
            var codespan = Str.New();
            var allSpaces = true;
            for (var k = start; k <= end; k++)
            {
                var ch = Str.GetAt(text, k);
                if (ch == '\n') ch = ' ';
                if (ch != ' ') allSpaces = false;
                Streams.PutC(ch, codespan);
            }
            MarkdownItem item;
            if (!allSpaces && Str.GetFirstChar(codespan) == ' ' && Str.GetLastChar(codespan) == ' ')
                item = md.NewSlice(Mit.Code, codespan, 1, Str.Len(codespan) - 2);
            else
                item = md.NewSlice(Mit.Code, codespan, 0, Str.Len(codespan) - 1);
            Markdown.SetBacktickCount(item, count);
            Markdown.AddTo(item, owner);

            i = j + count;
            from = j + count;
            return true;
        }
        return false;
    }

    private bool TexBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.Tex)) return false;
        if (Str.GetAt(text, i) != '$') return false;
        int j = i + 1, count = 1;
        if (Str.GetAt(text, j) == '$') { j++; count++; }
        for (; j < Str.Len(text); j++)
        {
            if (Str.GetAt(text, j) == '$' && (count == 1 || Str.GetAt(text, j + 1) == '$'))
            {
                PlainBefore(owner, text, from, i);
                int start = i + count, end = j - 1;
                var item = md.NewSlice(count == 1 ? Mit.Tex : Mit.DisplayedTex, Str.Duplicate(text), start, end);
                Markdown.AddTo(item, owner);
                i = j + count;
                from = j + count;
                return true;
            }
        }
        return false;
    }

    private bool InwebLinkBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.InwebLinks)) return false;
        uint pc = 0;
        if (i > 0) pc = Str.GetAt(text, i - 1);
        if (pc == '/' || pc == ':' || Str.GetAt(text, i) != '/' || Str.GetAt(text, i + 1) != '/') return false;
        for (var j = i + 2; j < Str.Len(text); j++)
        {
            if (Str.GetAt(text, j - 1) != ':' && Str.GetAt(text, j) == '/' && Str.GetAt(text, j + 1) == '/')
            {
                PlainBefore(owner, text, from, i);
                int start = i + 2, end = j - 1;
                var item = md.NewItem(Mit.InwebLink);
                var addressMd = md.NewSlice(Mit.Plain, Str.Duplicate(text), start, end);
                Markdown.AddTo(addressMd, item);
                Markdown.AddTo(item, owner);
                i = j + 2;
                from = j + 2;
                return true;
            }
        }
        return false;
    }

    /// <summary>Index marks in the traditional TeX manual-indexing notation, as also used by indoc: <c>^{lemma}</c>.</summary>
    private bool IndexMarkBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.IndexingMarks)) return false;
        if (Str.GetAt(text, i) != '^') return false;
        int j = i + 1, count = 1;
        if (Str.GetAt(text, j) == '^') { j++; count++; }
        if (Str.GetAt(text, j) == '^') { j++; count++; }
        if (Str.GetAt(text, j) != '{') return false;
        var lemma = Streams.NewInMemory();
        j++;
        bool escaped = false, endFound = false;
        while (Str.GetAt(text, j) != 0)
        {
            if (!escaped && Str.GetAt(text, j) == '\\')
            {
                escaped = true;
            }
            else
            {
                if (!escaped && Str.GetAt(text, j) == '}')
                {
                    endFound = true;
                    break;
                }
                Streams.PutC(Str.GetAt(text, j), lemma);
                escaped = false;
            }
            j++;
        }
        if (!endFound) return false;
        PlainBefore(owner, text, from, i);
        var item = md.NewItem(Mit.IndexMarker);
        item.Stashed = Str.Duplicate(lemma);
        item.Details = count;
        Markdown.AddTo(item, owner);
        if (count == 1) Markdown.AddTo(md.NewSlice(Mit.Plain, Str.Duplicate(lemma), 0, Str.Len(lemma) - 1), owner);
        i = j;
        from = j + 1;
        return true;
    }

    private bool AutolinkBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (Str.GetAt(text, i) == '<')
        {
            for (var j = i + 1; j < Str.Len(text); j++)
            {
                var c = Str.GetAt(text, j);
                if (c == '>')
                {
                    int linkFrom = i + 1, linkTo = j - 1, count = j - i + 1;
                    if (md.Tracing)
                    {
                        var output = F.StdOut;
                        F.WriteTo(output, "Investigating potential autolink: ");
                        for (var k = i; k <= j; k++) Streams.PutC(Str.GetAt(text, k), output);
                        F.WriteTo(output, "\n");
                    }
                    if (MarkdownVariations.Supports(variation, MarkdownFeatures.WebAutolinks)
                        && UriAutolink(owner, text, linkFrom, linkTo, ref i, ref from)) return true;
                    if (MarkdownVariations.Supports(variation, MarkdownFeatures.EmailAutolinks)
                        && EmailAutolink(owner, text, linkFrom, linkTo, j, count, ref i, ref from)) return true;
                    break;
                }
                if (c == '<' || Characters.IsUnicodeWhitespace(c) || Characters.IsControlCharacter(c)) break;
            }
        }
        if (MarkdownVariations.Supports(variation, MarkdownFeatures.ExtendedAutolinks))
        {
            if (ExtendedAutolinkDomainChar(Str.GetAt(text, i))
                && (i == 0
                    || Str.GetAt(text, i - 1) == '\n'
                    || Str.GetAt(text, i - 1) == '*'
                    || Str.GetAt(text, i - 1) == '_'
                    || Str.GetAt(text, i - 1) == '~'
                    || (Str.GetAt(text, i - 1) == '(' && Str.GetAt(text, i - 2) != ']')
                    || Characters.IsUnicodeWhitespace(Str.GetAt(text, i - 1))))
                if (ExtendedAutolink(owner, text, ref i, ref from)) return true;
        }
        return false;
    }

    /// <summary>
    /// "A URI autolink consists of... a scheme followed by a colon followed by zero or
    /// more characters other than ASCII control characters, space, &lt;, and &gt;".
    /// </summary>
    private bool UriAutolink(MarkdownItem owner, TextStream? text, int linkFrom, int linkTo, ref int i, ref int from)
    {
        var colonAt = -1;
        for (var k = linkFrom; k <= linkTo; k++)
            if (Str.GetAt(text, k) == ':') { colonAt = k; break; }
        if (colonAt < 0)
        {
            if (md.Tracing) F.Print("Not a URI: no colon\n");
            return false;
        }
        var schemeValid = true;
        var schemeLength = colonAt - linkFrom;
        if (schemeLength is < 2 or > 32) schemeValid = false;
        for (var k = linkFrom; k < colonAt; k++)
        {
            var c = Str.GetAt(text, k);
            if (!(Characters.IsAsciiLetter(c)
                || (k > linkFrom && (Characters.IsAsciiDigit(c) || c == '+' || c == '-' || c == '.'))))
                schemeValid = false;
        }
        var linkValid = true;
        for (var k = colonAt + 1; k <= linkTo; k++)
        {
            var c = Str.GetAt(text, k);
            if (c == '<' || c == '>' || c == ' ' || Characters.IsControlCharacter(c)) linkValid = false;
        }
        if (schemeValid && linkValid)
        {
            PlainBefore(owner, text, from, i);
            var item = md.NewSlice(Mit.UriAutolink, text, linkFrom, linkTo);
            Markdown.AddTo(item, owner);
            i = linkTo + 1;
            from = linkTo + 2;
            if (md.Tracing) F.Print("Found URI from = %c\n", Markdown.GetAt(item, from));
            return true;
        }
        if (md.Tracing)
        {
            if (!schemeValid) F.Print("Colon suggested URI but scheme invalid\n");
            if (!linkValid) F.Print("Colon suggested URI but link invalid\n");
        }
        return false;
    }

    /// <summary>
    /// An email autolink, following the HTML 5 regular expression as CommonMark does.
    /// As upstream, on success the scan resumes at <c>j + count</c>, not just after the
    /// closing angle bracket.
    /// </summary>
    private bool EmailAutolink(MarkdownItem owner, TextStream? text, int linkFrom, int linkTo, int j, int count,
        ref int i, ref int from)
    {
        var atsignAt = -1;
        for (var k = linkFrom; k <= linkTo; k++)
            if (Str.GetAt(text, k) == '@') { atsignAt = k; break; }
        if (atsignAt < 0)
        {
            if (md.Tracing) F.Print("Not an email: no at-sign\n");
            return false;
        }
        var usernameValid = true;
        var usernameLength = atsignAt - linkFrom;
        if (usernameLength < 1) usernameValid = false;
        for (var k = linkFrom; k < atsignAt; k++)
        {
            var c = Str.GetAt(text, k);
            if (!(Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c)
                || c is '.' or '!' or '#' or '$' or '%' or '&' or '\'' or '*' or '+' or '/' or '=' or '?'
                    or '^' or '_' or '`' or '{' or '|' or '}' or '~' or '-'))
                usernameValid = false;
        }
        var domainValid = true;
        var segmentLength = 0;
        for (var k = atsignAt + 1; k <= linkTo; k++)
        {
            var c = Str.GetAt(text, k);
            if (segmentLength == 0)
            {
                if (!(Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c))) domainValid = false;
            }
            else
            {
                if (c == '.') { segmentLength = 0; continue; }
                if (c == '-')
                {
                    if (Str.GetAt(text, k + 1) == 0 || Str.GetAt(text, k + 1) == '.') domainValid = false;
                }
                else if (!(Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c)))
                {
                    domainValid = false;
                }
            }
            segmentLength++;
            if (segmentLength >= 64) domainValid = false;
        }
        if (segmentLength >= 64) domainValid = false;
        if (usernameValid && domainValid)
        {
            PlainBefore(owner, text, from, i);
            var item = md.NewSlice(Mit.EmailAutolink, text, linkFrom, linkTo);
            Markdown.SetAddProtocolState(item, true);
            Markdown.AddTo(item, owner);
            i = j + count;
            from = j + count;
            if (md.Tracing) F.Print("Found email\n");
            return true;
        }
        if (md.Tracing)
        {
            if (!usernameValid) F.Print("At suggested email but username invalid\n");
            if (!domainValid) F.Print("At suggested email but domain invalid\n");
        }
        return false;
    }

    /// <summary>
    /// GitHub's extended autolinks: (some) websites and email addresses made into links
    /// without angle brackets, following GitHub's specification as written.
    /// </summary>
    private bool ExtendedAutolink(MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        int domainFrom = i, to = i;
        bool addProtocol = false, emailAddress = false, emailRequired = false, xmpp = false;

        // Look for a domain prefix.
        if (Str.GetAt(text, domainFrom) == 'w' && Str.GetAt(text, domainFrom + 1) == 'w' && Str.GetAt(text, domainFrom + 2) == 'w'
            && Str.GetAt(text, domainFrom + 3) == '.' && ExtendedAutolinkDomainChar(Str.GetAt(text, domainFrom + 4)))
        {
            addProtocol = true;
            to = domainFrom + 4;
        }
        else if (Str.GetAt(text, domainFrom) == 'm' && Str.GetAt(text, domainFrom + 1) == 'a' && Str.GetAt(text, domainFrom + 2) == 'i'
            && Str.GetAt(text, domainFrom + 3) == 'l' && Str.GetAt(text, domainFrom + 4) == 't' && Str.GetAt(text, domainFrom + 5) == 'o'
            && Str.GetAt(text, domainFrom + 6) == ':' && ExtendedAutolinkDomainChar(Str.GetAt(text, domainFrom + 7)))
        {
            to = domainFrom + 7;
            emailRequired = true;
        }
        else if (Str.GetAt(text, domainFrom) == 'x' && Str.GetAt(text, domainFrom + 1) == 'm' && Str.GetAt(text, domainFrom + 2) == 'p'
            && Str.GetAt(text, domainFrom + 3) == 'p' && Str.GetAt(text, domainFrom + 4) == ':'
            && ExtendedAutolinkDomainChar(Str.GetAt(text, domainFrom + 5)))
        {
            to = domainFrom + 5;
            emailRequired = true;
            xmpp = true;
        }
        else if (Str.GetAt(text, domainFrom) == 'h' && Str.GetAt(text, domainFrom + 1) == 't' && Str.GetAt(text, domainFrom + 2) == 't'
            && Str.GetAt(text, domainFrom + 3) == 'p' && Str.GetAt(text, domainFrom + 4) == ':' && Str.GetAt(text, domainFrom + 5) == '/'
            && Str.GetAt(text, domainFrom + 6) == '/' && ExtendedAutolinkDomainChar(Str.GetAt(text, domainFrom + 7)))
        {
            to = domainFrom + 7;
        }
        else if (Str.GetAt(text, domainFrom) == 'h' && Str.GetAt(text, domainFrom + 1) == 't' && Str.GetAt(text, domainFrom + 2) == 't'
            && Str.GetAt(text, domainFrom + 3) == 'p' && Str.GetAt(text, domainFrom + 4) == 's' && Str.GetAt(text, domainFrom + 5) == ':'
            && Str.GetAt(text, domainFrom + 6) == '/' && Str.GetAt(text, domainFrom + 7) == '/'
            && ExtendedAutolinkDomainChar(Str.GetAt(text, domainFrom + 8)))
        {
            to = domainFrom + 8;
        }

        // Look for an email address opening.
        if (emailRequired || to == domainFrom)
        {
            var j = to;
            while (ExtendedAutolinkEmailChar(Str.GetAt(text, j)) || Str.GetAt(text, j) == '+' || Str.GetAt(text, j) == '.') j++;
            if (j > to && Str.GetAt(text, j) == '@')
            {
                to = j + 1;
                emailAddress = true;
                if (!emailRequired) addProtocol = true;
            }
        }

        if ((emailRequired && !emailAddress) || to <= domainFrom) return false;

        if (md.Tracing)
        {
            F.Print("Found valid extended autolink prefix: ");
            for (var j = domainFrom; j <= to; j++) Streams.PutC(Str.GetAt(text, j), F.StdOut);
            F.Print("\n");
        }

        // Look for the rest of the domain.
        if (emailAddress)
        {
            while (true)
            {
                if (ExtendedAutolinkEmailChar(Str.GetAt(text, to + 1))) to++;
                else if (Str.GetAt(text, to + 1) == '.' && Str.GetAt(text, to) != '.') to++;
                else break;
            }
        }
        else
        {
            while (true)
            {
                if (ExtendedAutolinkDomainChar(Str.GetAt(text, to + 1))) to++;
                else if (Str.GetAt(text, to + 1) == '.' && Str.GetAt(text, to) != '.') to++;
                else break;
            }
        }
        if (Str.GetAt(text, to) == '.') to--;

        // Test the domain name for validity.
        var domainNameInvalid = false;
        var dotCount = 0;
        for (var j = domainFrom; j <= to; j++)
            if (Str.GetAt(text, j) == '.') dotCount++;
        if (dotCount == 0) domainNameInvalid = true;
        if (emailAddress)
        {
            if (Str.GetAt(text, to) == '_' || Str.GetAt(text, to) == '-') domainNameInvalid = true;
        }
        else
        {
            for (int j = domainFrom, dotsPassed = 0; j <= to; j++)
            {
                var c = Str.GetAt(text, j);
                if (c == '.') dotsPassed++;
                if (c == '_' && dotsPassed >= dotCount - 2) domainNameInvalid = true;
            }
        }
        if (domainNameInvalid) return false;

        // Push the link forwards through URL or resource.
        var domainTo = to;
        if (!emailAddress)
        {
            while (Str.GetAt(text, to + 1) != 0 && Str.GetAt(text, to + 1) != '<'
                && !Characters.IsUnicodeWhitespace(Str.GetAt(text, to + 1))) to++;
            while (ExtendedAutolinkTrailingPunctuationChar(Str.GetAt(text, to))) to--;
        }
        else if (xmpp)
        {
            if (Str.GetAt(text, to + 1) == '/')
            {
                to++;
                while (ExtendedAutolinkXmppResourceChar(Str.GetAt(text, to + 1))) to++;
            }
        }
        while (true)
        {
            var initialTo = to;
            if (Str.GetAt(text, to) == ')')
            {
                var bl = 0;
                for (var j = domainTo + 1; j <= to; j++)
                {
                    if (Str.GetAt(text, j) == '(') bl++;
                    if (Str.GetAt(text, j) == ')') bl--;
                    if (bl < 0) { to = j - 1; break; }
                }
            }
            else if (Str.GetAt(text, to) == ';')
            {
                var b = to - 1;
                while (Characters.IsAlnum(Str.GetAt(text, b))) b--;
                if (Str.GetAt(text, b) == '#') b--;
                if (Str.GetAt(text, b) == '&') to = b - 1;
            }
            if (to == initialTo) break;
        }

        // Insert as an extended autolink.
        PlainBefore(owner, text, from, i);
        int linkFrom = domainFrom, linkTo = to;
        i = linkTo;
        from = linkTo + 1;
        var type = Mit.UriAutolink;
        if (emailAddress) type = Mit.EmailAutolink;
        if (xmpp) type = Mit.XmppAutolink;
        var item = md.NewSlice(type, text, linkFrom, linkTo);
        Markdown.SetAddProtocolState(item, addProtocol);
        Markdown.AddTo(item, owner);
        if (md.Tracing)
        {
            F.Print("Found extended autolink ");
            for (var j = domainFrom; j <= to; j++) Streams.PutC(Str.GetAt(text, j), F.StdOut);
            F.Print("\n");
        }
        return true;
    }

    /// <summary>"Alphanumeric characters, underscores and hyphens", taking alphanumeric to mean ASCII.</summary>
    public static bool ExtendedAutolinkDomainChar(uint c) => Characters.IsAlnum(c) || c == '_' || c == '-';

    /// <summary>"One ore [sic] more characters which are alphanumeric, or ., -, _, or +" (the last two handled by callers).</summary>
    public static bool ExtendedAutolinkEmailChar(uint c) => Characters.IsAlnum(c) || c == '_' || c == '-';

    /// <summary>"The resource can contain all alphanumeric characters, as well as @ and .."</summary>
    public static bool ExtendedAutolinkXmppResourceChar(uint c) => Characters.IsAlnum(c) || c == '@' || c == '.';

    /// <summary>"Trailing punctuation (specifically, ?, !, ., ,, :, *, _, and ~) will not be considered part of the autolink."</summary>
    public static bool ExtendedAutolinkTrailingPunctuationChar(uint c) =>
        c is '?' or '!' or ',' or '.' or ':' or '*' or '_' or '~';

    // ------------------------------------------------------------------------
    // Raw HTML

    private bool RawHtmlBeginsHere(MarkdownVariation variation, MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.InlineHtml)) return false;
        var filter = NotApplicable;
        if (Str.GetAt(text, i) != '<') return false;
        switch (Str.GetAt(text, i + 1))
        {
            case '?':
                // A processing instruction, whose content must be non-empty.
                for (var j = i + 3; j < Str.Len(text); j++)
                    if (Str.GetAt(text, j) == '?' && Str.GetAt(text, j + 1) == '>')
                        return AllowRawHtml(owner, text, i, j + 1, filter, ref i, ref from);
                break;
            case '!':
                if (Str.GetAt(text, i + 2) == '-' && Str.GetAt(text, i + 3) == '-')
                {
                    // A comment, which can be empty but cannot end in a dash or contain a double-dash.
                    var badStart = false;
                    if (Str.GetAt(text, i + 4) == '>') badStart = true;
                    if (Str.GetAt(text, i + 4) == '-' && Str.GetAt(text, i + 5) == '>') badStart = true;
                    if (!badStart)
                        for (var j = i + 4; j < Str.Len(text); j++)
                            if (Str.GetAt(text, j) == '-' && Str.GetAt(text, j + 1) == '-')
                            {
                                if (Str.GetAt(text, j + 2) == '>') return AllowRawHtml(owner, text, i, j + 2, filter, ref i, ref from);
                                break;
                            }
                }
                if (Str.GetAt(text, i + 2) == '[' && Str.GetAt(text, i + 3) == 'C' && Str.GetAt(text, i + 4) == 'D'
                    && Str.GetAt(text, i + 5) == 'A' && Str.GetAt(text, i + 6) == 'T' && Str.GetAt(text, i + 7) == 'A'
                    && Str.GetAt(text, i + 8) == '[')
                {
                    // A CDATA section, whose content must be non-empty.
                    for (var j = i + 10; j < Str.Len(text); j++)
                        if (Str.GetAt(text, j) == ']' && Str.GetAt(text, j + 1) == ']' && Str.GetAt(text, j + 2) == '>')
                            return AllowRawHtml(owner, text, i, j + 2, filter, ref i, ref from);
                }
                if (Characters.IsAsciiLetter(Str.GetAt(text, i + 2)))
                {
                    // A declaration, whose content can be empty.
                    for (var j = i + 2; j < Str.Len(text); j++)
                        if (Str.GetAt(text, j) == '>') return AllowRawHtml(owner, text, i, j, filter, ref i, ref from);
                }
                break;
            case '/':
                {
                    // A close tag.
                    var at = i + 2;
                    if (!AdvancePastTagName(variation, text, ref at, ref filter)) break;
                    AdvancePastOptionalTagWhitespace(text, ref at);
                    if (Str.GetAt(text, at) == '>') return AllowRawHtml(owner, text, i, at, filter, ref i, ref from);
                    break;
                }
            default:
                {
                    // An open tag.
                    var at = i + 1;
                    filter = 0;
                    if (!AdvancePastTagName(variation, text, ref at, ref filter)) break;
                    AdvancePastAttributes(text, ref at);
                    AdvancePastOptionalTagWhitespace(text, ref at);
                    if (Str.GetAt(text, at) == '/') at++;
                    if (Str.GetAt(text, at) == '>') return AllowRawHtml(owner, text, i, at, filter, ref i, ref from);
                    break;
                }
        }
        return false;
    }

    /// <summary>Advances past a tag name; false if there is none (upstream's <c>goto NotATag</c>).</summary>
    private static bool AdvancePastTagName(MarkdownVariation variation, TextStream? text, ref int at, ref int filter)
    {
        var c = Str.GetAt(text, at);
        if (!Characters.IsAsciiLetter(c)) return false;
        var tag = Streams.NewInMemory();
        while (c == '-' || Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c))
        {
            Streams.PutC(c, tag);
            c = Str.GetAt(text, ++at);
        }
        if (filter == 0 && MarkdownVariations.Supports(variation, MarkdownFeatures.DisallowedRawHtml)
            && Markdown.TagShouldBeFiltered(tag)) filter = 1;
        return true;
    }

    private static void AdvancePastAttributes(TextStream? text, ref int at)
    {
        while (true)
        {
            var startAt = at;
            AdvancePastOptionalTagWhitespace(text, ref at);
            if (at == startAt) break;
            var c = Str.GetAt(text, at);
            if (c == '_' || c == ':' || Characters.IsAsciiLetter(c))
            {
                while (c == '_' || c == ':' || c == '.' || c == '-' || Characters.IsAsciiLetter(c) || Characters.IsAsciiDigit(c))
                    c = Str.GetAt(text, ++at);
                var startValueAt = at;
                AdvancePastOptionalTagWhitespace(text, ref at);
                if (Str.GetAt(text, at) != '=')
                {
                    at = startValueAt;
                    continue;
                }
                at++;
                AdvancePastOptionalTagWhitespace(text, ref at);
                at = AttributeValueEnd(text, at, startValueAt);
            }
            else
            {
                at = startAt;
                break;
            }
        }
    }

    /// <summary>Where an attribute value starting at <paramref name="at"/> ends, or <paramref name="startValueAt"/> if there is no valid value.</summary>
    private static int AttributeValueEnd(TextStream? text, int at, int startValueAt)
    {
        if (Str.GetAt(text, at) == '\'')
        {
            var k = at + 1;
            while (Str.GetAt(text, k) != '\'' && Str.GetAt(text, k) != 0) k++;
            return Str.GetAt(text, k) == '\'' ? k + 1 : startValueAt;
        }
        if (Str.GetAt(text, at) == '"')
        {
            var k = at + 1;
            while (Str.GetAt(text, k) != '"' && Str.GetAt(text, k) != 0) k++;
            return Str.GetAt(text, k) == '"' ? k + 1 : startValueAt;
        }
        var u = at;
        while (true)
        {
            var c = Str.GetAt(text, u);
            if (c is ' ' or '\t' or '\n' or '"' or '\'' or '=' or '<' or '>' or '`' or 0) break;
            u++;
        }
        return u == at ? startValueAt : u;
    }

    /// <summary>Spaces, tabs, and at most one line ending.</summary>
    private static void AdvancePastOptionalTagWhitespace(TextStream? text, ref int at)
    {
        var lineEndingCount = 0;
        while (true)
        {
            var c = Str.GetAt(text, at++);
            if (c == '\n')
            {
                lineEndingCount++;
                if (lineEndingCount == 2) break;
            }
            if (c != ' ' && c != '\t' && c != '\n') break;
        }
        at--;
    }

    private bool AllowRawHtml(MarkdownItem owner, TextStream? text, int tagFrom, int tagTo, int filter, ref int i, ref int from)
    {
        PlainBefore(owner, text, from, i);
        var item = md.NewSlice(Mit.InlineHtml, text, tagFrom, tagTo);
        if (filter == 1) Markdown.SetFilteredState(item, true);
        Markdown.AddTo(item, owner);
        i = tagTo;
        from = tagTo + 1;
        if (md.Tracing) F.Print("Found raw HTML\n");
        return true;
    }

    // ------------------------------------------------------------------------
    // Line breaks

    private bool LineBreakOccursHere(MarkdownItem owner, TextStream? text, ref int i, ref int from)
    {
        if (Str.GetAt(text, i) != '\n') return false;
        var soak = 0;
        if (Str.GetAt(text, i - 1) == '\\') soak = 2;
        var precedingSpaces = 0;
        while (Str.GetAt(text, i - 1 - precedingSpaces) == ' ') precedingSpaces++;
        if (precedingSpaces >= 2) soak = precedingSpaces + 1;
        if (soak > 0)
        {
            if (i - soak >= from) Markdown.AddTo(md.NewSlice(Mit.Plain, text, from, i - soak), owner);
            Markdown.AddTo(md.NewSlice(Mit.LineBreak, Str.Literal("\n\n"), 0, 1), owner);
        }
        else
        {
            if (i - precedingSpaces - 1 >= from)
                Markdown.AddTo(md.NewSlice(Mit.Plain, text, from, i - precedingSpaces - 1), owner);
            Markdown.AddTo(md.NewSlice(Mit.SoftBreak, Str.Literal("\n"), 0, 0), owner);
        }
        i++;
        while (Str.GetAt(text, i) == ' ') i++;
        from = i;
        i--;
        if (md.Tracing) F.Print("Found line break\n");
        return true;
    }

    // ------------------------------------------------------------------------
    // Links and images

    /// <summary>
    /// What <see cref="FirstValidLink"/> found (upstream's <c>md_link_parse</c>). The
    /// three-valued fields are 1 (true), 0 (false) or 2 (not applicable), as upstream.
    /// </summary>
    private struct MdLinkParse
    {
        /// <summary>1 for a link, 0 for an image, 2 for no match.</summary>
        public int IsLink;
        public MdCharpos First;
        public MdCharpos LinkTextFrom;
        public MdCharpos LinkTextTo;
        public int LinkTextEmpty;
        public MdCharpos LinkDestinationFrom;
        public MdCharpos LinkDestinationTo;
        public int LinkDestinationEmpty;
        public MdCharpos LinkTitleFrom;
        public MdCharpos LinkTitleTo;
        public int LinkTitleEmpty;
        public MdLinkDictionaryEntry? LinkReference;
        public int FootnoteLink;
        public MdCharpos Last;
    }

    /// <summary>
    /// Finds links and images, which have equal precedence, from left to right. A link may
    /// not contain another link, but images may contain links and images.
    /// </summary>
    public void LinksAndImages(MarkdownVariation variation, MdLinksDictionary? linkReferences, MarkdownItem? owner, bool imagesOnly)
    {
        if (owner is null) return;
        if (!MarkdownVariations.Supports(variation, MarkdownFeatures.Links)
            && !MarkdownVariations.Supports(variation, MarkdownFeatures.Images)
            && !MarkdownVariations.Supports(variation, MarkdownFeatures.Footnotes))
            return;
        if (md.Tracing)
        {
            F.Print("Beginning link/image pass:\n");
            md.DebugSubtree(F.StdOut, owner);
        }
        var leftmostPos = Markdown.LeftEdgeOf(owner.Down);
        while (true)
        {
            if (md.Tracing)
            {
                if (Markdown.Somewhere(leftmostPos))
                {
                    F.Print("Link/image notation scan from %c\n", Markdown.Get(leftmostPos));
                    md.DebugSubtree(F.StdOut, leftmostPos.Md);
                }
                else
                {
                    F.Print("Link/image notation scan from start\n");
                }
            }
            var found = FirstValidLink(variation, linkReferences, leftmostPos, Markdown.Nowhere(), imagesOnly, false);
            if (found.IsLink == NotApplicable) break;
            var reference = found.LinkReference;
            if (md.Tracing)
            {
                F.Print("Link matter: ");
                if (found.LinkTextEmpty != 0) F.Print("EMPTY\n");
                else md.DebugInterval(F.StdOut, found.LinkTextFrom, found.LinkTextTo);
                if (reference is not null)
                {
                    F.Print("Link destination (reference): %S\n", reference.Destination);
                    F.Print("Link title (reference): %S\n", reference.Title);
                }
                if (found.FootnoteLink != 0)
                {
                    F.Print("Link is footnote cue %d\n", found.FootnoteLink);
                }
                else
                {
                    F.Print("Link destination: ");
                    if (found.LinkDestinationEmpty != 0) F.Print("EMPTY\n");
                    else md.DebugInterval(F.StdOut, found.LinkDestinationFrom, found.LinkDestinationTo);
                    F.Print("Link title: ");
                    if (found.LinkTitleEmpty != 0) F.Print("EMPTY\n");
                    else md.DebugInterval(F.StdOut, found.LinkTitleFrom, found.LinkTitleTo);
                }
            }

            // Deal with a valid link or image.
            var chain = owner.Down;
            md.CutInterval(chain, found.First, found.Last, out chain, out var foundText, out var remainder);
            MarkdownItem? linkText = null, linkDestination = null, linkTitle = null;
            if (found.LinkTextEmpty == 0)
                md.CutInterval(foundText, found.LinkTextFrom, found.LinkTextTo, out _, out linkText, out foundText);
            if (Markdown.Somewhere(found.LinkDestinationFrom) && found.LinkDestinationEmpty == 0)
                md.CutInterval(foundText, found.LinkDestinationFrom, found.LinkDestinationTo, out _, out linkDestination, out foundText);
            if (Markdown.Somewhere(found.LinkTitleFrom) && found.LinkTitleEmpty == 0)
                md.CutInterval(foundText, found.LinkTitleFrom, found.LinkTitleTo, out _, out linkTitle, out foundText);
            var linkItem = md.NewItem(found.IsLink == 1 ? Mit.Link : Mit.Image);
            var matter = md.NewItem(Mit.Material);
            if (found.LinkTextEmpty == 0) matter.Down = linkText;
            Markdown.AddTo(matter, linkItem);
            LinksAndImages(variation, linkReferences, matter, found.IsLink == 1);
            if (reference is not null)
            {
                if (Str.Len(reference.Destination) > 0)
                {
                    var destItem = md.NewItem(Mit.LinkDest);
                    destItem.Down = md.NewSlice(Mit.Plain, reference.Destination, 0, Str.Len(reference.Destination) - 1);
                    Markdown.AddTo(destItem, linkItem);
                }
                if (Str.Len(reference.Title) > 0)
                {
                    var titleItem = md.NewItem(Mit.LinkTitle);
                    titleItem.Down = md.NewSlice(Mit.Plain, reference.Title, 0, Str.Len(reference.Title) - 1);
                    Markdown.AddTo(titleItem, linkItem);
                }
            }
            else if (found.FootnoteLink > 0)
            {
                linkItem.Details = found.FootnoteLink;
            }
            else
            {
                if (linkDestination is not null)
                {
                    var destItem = md.NewItem(Mit.LinkDest);
                    if (found.LinkDestinationEmpty == 0) destItem.Down = linkDestination;
                    Markdown.AddTo(destItem, linkItem);
                }
                if (linkTitle is not null)
                {
                    var titleItem = md.NewItem(Mit.LinkTitle);
                    if (found.LinkTitleEmpty == 0) titleItem.Down = linkTitle;
                    Markdown.AddTo(titleItem, linkItem);
                }
            }
            if (chain is not null)
            {
                owner.Down = chain;
                while (chain.Next is not null) chain = chain.Next;
                chain.Next = linkItem;
            }
            else
            {
                owner.Down = linkItem;
            }
            linkItem.Next = remainder;
            if (md.Tracing)
            {
                F.Print("After link surgery:\n");
                md.DebugSubtree(F.StdOut, owner);
            }
            leftmostPos = Markdown.LeftEdgeOf(remainder);
        }
    }

    private enum Attempt
    {
        /// <summary>No link here: carry on scanning (upstream's <c>goto AbandonHope</c>, or falling through).</summary>
        Continue,
        /// <summary>A link or image was confirmed.</summary>
        Confirmed,
        /// <summary>A link was found nested inside the link text, and that is the answer.</summary>
        Nested,
    }

    /// <summary>
    /// The leftmost valid link (beginning with an unescaped <c>[</c>) or image (<c>![</c>)
    /// between two positions. As upstream, one result structure is updated by every
    /// attempt, so fields set by an abandoned attempt can survive into a later success.
    /// </summary>
    private MdLinkParse FirstValidLink(MarkdownVariation variation, MdLinksDictionary? linkReferences,
        MdCharpos from, MdCharpos to, bool imagesOnly, bool linksOnly)
    {
        var result = new MdLinkParse
        {
            IsLink = NotApplicable,
            First = Markdown.Nowhere(),
            LinkTextFrom = Markdown.Nowhere(),
            LinkTextTo = Markdown.Nowhere(),
            LinkTextEmpty = NotApplicable,
            LinkDestinationFrom = Markdown.Nowhere(),
            LinkDestinationTo = Markdown.Nowhere(),
            LinkDestinationEmpty = NotApplicable,
            LinkTitleFrom = Markdown.Nowhere(),
            LinkTitleTo = Markdown.Nowhere(),
            LinkTitleEmpty = NotApplicable,
            LinkReference = null,
            FootnoteLink = 0,
            Last = Markdown.Nowhere(),
        };
        uint prevC = 0;
        var prevPos = Markdown.Nowhere();
        var escaped = false;
        while (Markdown.Somewhere(from) && !md.Plainish(from.Md)) from = md.AdvanceUpTo(from, to);
        for (var pos = from; Markdown.Somewhere(pos); pos = md.AdvanceUpTo(pos, to))
        {
            var c = Markdown.Get(pos);
            if (c == '\\' && !escaped)
            {
                escaped = true;
                continue;
            }
            if (c == '[' && !escaped)
            {
                var passPos = pos;
                for (var pass = 1; pass <= 2; pass++)
                {
                    if (md.Tracing)
                    {
                        F.Print("Pass %d: at ", pass);
                        md.DebugPos(F.StdOut, pos);
                        F.Print("\n");
                    }
                    if (pass == 2) pos = passPos;
                    var outcome = SeeIfALinkBeginsHere(variation, linkReferences, to, imagesOnly, linksOnly, pass,
                        prevC, ref prevPos, ref pos, ref result, out var nested);
                    if (outcome == Attempt.Confirmed) return result;
                    if (outcome == Attempt.Nested) return nested;
                }
            }
            if (!escaped)
            {
                prevC = c;
                prevPos = pos;
            }
            escaped = false;
        }
        return result;
    }

    private Attempt Abandon(string reason, ref MdCharpos pos, MdCharpos abandonAt)
    {
        if (md.Tracing) F.Print("Link abandoned: %s\n", reason);
        pos = abandonAt;
        return Attempt.Continue;
    }

    /// <summary>
    /// One attempt to parse a link or image at <paramref name="pos"/>. Note that, as
    /// upstream, a destination in angle brackets records its positions in the caller's
    /// <paramref name="prevPos"/>, not a variable of its own.
    /// </summary>
    private Attempt SeeIfALinkBeginsHere(MarkdownVariation variation, MdLinksDictionary? linkReferences, MdCharpos to,
        bool imagesOnly, bool linksOnly, int pass, uint prevC, ref MdCharpos prevPos, ref MdCharpos pos,
        ref MdLinkParse result, out MdLinkParse nested)
    {
        nested = default;
        if (!((!linksOnly || prevC != '!') && (!imagesOnly || prevC == '!'))) return Attempt.Continue;
        var linkRatherThanImage = true;
        var uses = MarkdownFeatures.Links;
        result.First = pos;
        if (prevC == '!' && !linksOnly)
        {
            linkRatherThanImage = false;
            uses = MarkdownFeatures.Images;
            result.First = prevPos;
        }
        if (!(MarkdownVariations.Supports(variation, uses)
            || (uses == MarkdownFeatures.Links && MarkdownVariations.Supports(variation, MarkdownFeatures.Footnotes))))
            return Attempt.Continue;
        if (md.Tracing) F.Print(linkRatherThanImage ? "Potential link found\n" : "Potential image found\n");
        var abandonAt = pos;

        // Work out the link text.
        {
            var c = Markdown.Get(pos);
            var textPrevPos = pos;
            result.LinkTextFrom = md.AdvanceUpTo(pos, to);
            int bl = 0, count = 0;
            var escaped = false;
            while (c != 0)
            {
                if (c == '\\' && !escaped)
                {
                    escaped = true;
                }
                else
                {
                    count++;
                    if (c == '[' && !escaped) bl++;
                    if (c == ']' && !escaped)
                    {
                        bl--;
                        if (bl == 0) break;
                    }
                    escaped = false;
                }
                textPrevPos = pos;
                pos = md.AdvanceUpTo(pos, to);
                c = Markdown.Get(pos);
            }
            if (c == 0)
            {
                pos = abandonAt;
                return Abandon("no end to linked matter", ref pos, abandonAt);
            }
            result.LinkTextEmpty = count <= 2 ? 1 : 0;
            result.LinkTextTo = textPrevPos;
            if (linkRatherThanImage)
            {
                nested = FirstValidLink(variation, linkReferences, result.LinkTextFrom, result.LinkTextTo, false, true);
                if (nested.IsLink != NotApplicable) return Attempt.Nested;
            }
            pos = md.AdvanceUpToPlainishOnly(pos, to);
        }

        if (Markdown.Get(pos) == '[')
        {
            // Work out the reference.
            pos = md.AdvanceUpToPlainishOnly(pos, to);
            result.LinkDestinationFrom = pos;
            var bl = 1;
            var escaping = false;
            var label = Streams.NewInMemory();
            var c = Markdown.Get(pos);
            while (c != 0)
            {
                if (c == '\\' && !escaping)
                {
                    escaping = true;
                }
                else
                {
                    if (escaping)
                    {
                        if (c != '[' && c != ']' && c != '\\') Streams.PutC('\\', label);
                    }
                    else
                    {
                        if (c == '[') bl++;
                        if (c == ']')
                        {
                            bl--;
                            if (bl == 0) break;
                        }
                    }
                    Streams.PutC(c, label);
                    escaping = false;
                }
                pos = md.AdvanceUpToPlainishOnly(pos, to);
                c = Markdown.Get(pos);
            }
            if (c == 0)
            {
                pos = abandonAt;
                return Abandon("no end to reference", ref pos, abandonAt);
            }
            if (Str.Len(label) == 0) CopyLinkText(label, result);
            var reference = md.LookUp(linkReferences, label);
            if (reference is null) return Abandon("unknown reference", ref pos, abandonAt);
            result.LinkReference = reference;
            NotifyImageUse?.Invoke(reference.Destination);
        }
        else if (Markdown.Get(pos) != '(' || pass == 2)
        {
            var label = Streams.NewInMemory();
            CopyLinkText(label, result);
            DealWithEscapeCharactersInTheLabel(label);
            var valid = true;
            if (MarkdownVariations.Supports(variation, MarkdownFeatures.Footnotes))
            {
                if (Str.GetAt(label, 0) == '0') valid = false;
                if (Str.Len(label) is < 1 or > 9) valid = false;
                for (var i = 0; i < Str.Len(label); i++)
                    if (!Characters.IsDigit(Str.GetAt(label, i))) valid = false;
                if (valid) result.FootnoteLink = Str.Atoi(label, 0);
            }
            if (result.FootnoteLink == 0)
            {
                if (!MarkdownVariations.Supports(variation, uses)) return Abandon("not a valid footnote number", ref pos, abandonAt);
                var reference = md.LookUp(linkReferences, label);
                if (reference is null) return Abandon("no '(' and not a valid reference", ref pos, abandonAt);
                NotifyImageUse?.Invoke(reference.Destination);
                result.LinkReference = reference;
            }
            pos = result.LinkTextTo;
            pos = md.AdvanceUpTo(pos, to);
        }
        else
        {
            pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
            AdvanceBySmallWhiteSpace(ref pos, to);
            if (Markdown.Get(pos) != ')')
            {
                // Work out the link destination.
                if (Markdown.Get(pos) == '<')
                {
                    pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
                    result.LinkDestinationFrom = pos;
                    var empty = 1;
                    uint destPrevC = 0;
                    while (Markdown.Get(pos) != '>' || destPrevC == '\\')
                    {
                        if (Markdown.Get(pos) == 0) return Abandon("no end to destination in angles", ref pos, abandonAt);
                        if (Markdown.Get(pos) == '<') return Abandon("'<' in destination in angles", ref pos, abandonAt);
                        if (Markdown.Get(pos) == '\n') return Abandon("reference includes line end", ref pos, abandonAt);
                        prevPos = pos;
                        destPrevC = Markdown.Get(pos);
                        pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
                        empty = 0;
                    }
                    result.LinkDestinationEmpty = empty;
                    result.LinkDestinationTo = prevPos;
                    pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
                    if (Markdown.Get(pos) is '"' or '\'' or '(')
                        return Abandon("no gap between destination and title", ref pos, abandonAt);
                }
                else
                {
                    result.LinkDestinationFrom = pos;
                    var bl = 1;
                    uint destPrevC = 0;
                    var destPrevPos = pos;
                    var empty = 1;
                    while (Markdown.Get(pos) != ' ' && Markdown.Get(pos) != '\n' && Markdown.Get(pos) != '\t')
                    {
                        var c = Markdown.Get(pos);
                        if (c == '(' && destPrevC != '\\') bl++;
                        if (c == ')' && destPrevC != '\\')
                        {
                            bl--;
                            if (bl == 0) break;
                        }
                        if (c == 0) return Abandon("no end to destination", ref pos, abandonAt);
                        if (Characters.IsControlCharacter(c)) return Abandon("control character in destination", ref pos, abandonAt);
                        destPrevPos = pos;
                        destPrevC = c;
                        pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
                        empty = 0;
                    }
                    result.LinkDestinationEmpty = empty;
                    result.LinkDestinationTo = destPrevPos;
                    if (Markdown.Get(pos) is '"' or '\'' or '(')
                        return Abandon("no gap between destination and title", ref pos, abandonAt);
                }
            }
            AdvanceBySmallWhiteSpace(ref pos, to);
            if (Markdown.Get(pos) != ')')
            {
                // Work out the link title.
                var opener = Markdown.Get(pos);
                if (opener is '"' or '\'' or '(')
                {
                    pos = opener == '(' ? md.AdvanceUpTo(pos, to) : md.AdvanceUpToPlainishOnly(pos, to);
                    result.LinkTitleFrom = pos;
                    uint titlePrevC = 0;
                    var titlePrevPos = pos;
                    var empty = 1;
                    // As upstream, the loop tests the character at the title's start, which
                    // is never updated: the loop ends only by finding the closing delimiter.
                    var c = Markdown.Get(pos);
                    while (c != 0)
                    {
                        if (!Markdown.Somewhere(pos))
                            InternalErrorException.Raise("unterminated Markdown link title (upstream does not terminate here)");
                        var d = Markdown.Get(pos);
                        if (opener == '(')
                        {
                            if (d == '(' && titlePrevC != '\\') return Abandon("unescaped '(' in title", ref pos, abandonAt);
                            if (d == ')' && titlePrevC != '\\') break;
                        }
                        else if (d == opener && titlePrevC != '\\')
                        {
                            break;
                        }
                        titlePrevPos = pos;
                        titlePrevC = d;
                        pos = opener == '(' ? md.AdvanceUpTo(pos, to) : md.AdvanceUpToPlainishOnly(pos, to);
                        empty = 0;
                    }
                    if (c == 0) return Abandon("no end to title", ref pos, abandonAt);
                    result.LinkTitleEmpty = empty;
                    result.LinkTitleTo = titlePrevPos;
                    pos = md.AdvanceUpToPlainishOnly(pos, to);
                }
            }
            AdvanceBySmallWhiteSpace(ref pos, to);
            if (Markdown.Get(pos) != ')') return Abandon("no ')'", ref pos, abandonAt);
        }
        result.Last = pos;
        result.IsLink = linkRatherThanImage ? 1 : 0;
        if (md.Tracing) F.Print("Confirmed\n");
        return Attempt.Confirmed;
    }

    /// <summary>Copies the text between the square brackets into a label.</summary>
    private void CopyLinkText(TextStream label, MdLinkParse result)
    {
        for (var p = result.LinkTextFrom; Markdown.Somewhere(p); p = md.Advance(p))
        {
            Streams.PutC(Markdown.Get(p), label);
            if (Markdown.PosEq(p, result.LinkTextTo)) break;
        }
    }

    /// <summary>Only square brackets and backslashes can be escaped in a link or image reference label.</summary>
    private static void DealWithEscapeCharactersInTheLabel(TextStream label)
    {
        var to = Streams.NewInMemory();
        for (var i = 0; i < Str.Len(label); i++)
        {
            if (Str.GetAt(label, i) == '\\'
                && (Str.GetAt(label, i + 1) == '[' || Str.GetAt(label, i + 1) == '\\' || Str.GetAt(label, i + 1) == ']'))
                i++;
            Streams.PutC(Str.GetAt(label, i), to);
        }
        Str.Clear(label);
        Streams.Copy(label, to);
    }

    /// <summary>Spaces, tabs, and at most one line ending.</summary>
    private void AdvanceBySmallWhiteSpace(ref MdCharpos pos, MdCharpos to)
    {
        var lineEndings = 0;
        var c = Markdown.Get(pos);
        while (c is ' ' or '\t' or '\n')
        {
            if (c == '\n')
            {
                lineEndings++;
                if (lineEndings >= 2) break;
            }
            pos = md.AdvanceUpToQuasiPlainishOnly(pos, to);
            c = Markdown.Get(pos);
        }
    }

    // ------------------------------------------------------------------------
    // Emphasis

    /// <summary>A possible emphasis delimiter (upstream's <c>md_emphasis_delimiter</c>).</summary>
    private struct MdEmphasisDelimiter
    {
        /// <summary>The first character in the run.</summary>
        public MdCharpos Pos;

        /// <summary>For example, 7 for a run of seven asterisks.</summary>
        public int Width;

        /// <summary>1 for asterisks, -1 for underscores, 0 for tildes, 2 and 3 for dollars, 4 for slashes.</summary>
        public int Type;

        public bool CanOpen;
        public bool CanClose;
    }

    /// <summary>
    /// Pairs emphasis delimiters, trying every possible pairing and keeping the one with
    /// the least penalty.
    /// </summary>
    public void Emphasis(MarkdownVariation variation, MarkdownItem? owner, int mask)
    {
        for (var item = owner!.Down; item is not null; item = item.Next)
            if (item.Type is Mit.Link or Mit.Image) Emphasis(variation, item.Down, mask);
        var output = F.StdOut;
        if (md.Tracing)
        {
            F.WriteTo(output, "Seeking emphasis (%d) in:\n", mask);
            Streams.Indent(output);
            md.DebugSubtree(F.StdOut, owner);
        }
        SeekEmphasis(variation, owner, mask, output);
        if (md.Tracing)
        {
            Streams.Outdent(output);
            F.WriteTo(output, "Emphasis search complete\n");
        }
    }

    /// <summary>
    /// 0 unless a delimiter run begins here; otherwise its length if asterisks, minus its
    /// length if underscores, and 10000000 plus its length for tildes (and similarly
    /// 20000000 and 30000000 for dollars, 40000000 for slashes).
    /// </summary>
    public int DelimiterRun(MdCharpos pos, int mask)
    {
        int count;
        if ((mask & AsteriskEmphasisBit) != 0)
        {
            count = md.UnescapedRun(pos, '*');
            if (count > 0 && md.GetUnescaped(pos, -1) != '*') return count;
        }
        if ((mask & UnderscoreEmphasisBit) != 0)
        {
            count = md.UnescapedRun(pos, '_');
            if (count > 0 && md.GetUnescaped(pos, -1) != '_') return -count;
        }
        if ((mask & TildeStrikethroughBit) != 0)
        {
            count = md.UnescapedRun(pos, '~');
            if (count is >= 1 and <= 2 && md.GetUnescaped(pos, -1) != '~') return 10000000 + count;
        }
        if ((mask & DollarTexBit) != 0)
        {
            count = md.UnescapedRun(pos, '$');
            if (count == 1 && md.GetUnescaped(pos, -1) != '$') return 20000000 + count;
            if (count == 2 && md.GetUnescaped(pos, -1) != '$') return 30000000 + count;
        }
        if ((mask & SlashslashLinkBit) != 0)
        {
            count = md.UnescapedRun(pos, '/');
            if (count == 2 && md.GetUnescaped(pos, -1) != '/') return 40000000 + count;
        }
        return 0;
    }

    public bool LeftFlanking(MdCharpos pos, int count)
    {
        if (count == 0) return false;
        if (count < 0) count = -count;
        var followedBy = md.GetUnescaped(pos, count);
        if (followedBy == 0 || Characters.IsUnicodeWhitespace(followedBy)) return false;
        if (!Characters.IsUnicodePunctuation(followedBy)) return true;
        var precededBy = md.GetUnescaped(pos, -1);
        return precededBy == 0 || Characters.IsUnicodeWhitespace(precededBy) || Characters.IsUnicodePunctuation(precededBy);
    }

    public bool RightFlanking(MdCharpos pos, int count)
    {
        if (count == 0) return false;
        if (count < 0) count = -count;
        var precededBy = md.GetUnescaped(pos, -1);
        if (precededBy == 0 || Characters.IsUnicodeWhitespace(precededBy)) return false;
        if (!Characters.IsUnicodePunctuation(precededBy)) return true;
        var followedBy = md.GetUnescaped(pos, count);
        return followedBy == 0 || Characters.IsUnicodeWhitespace(followedBy) || Characters.IsUnicodePunctuation(followedBy);
    }

    /// <summary>Rules (1) to (8) of CommonMark section 6.2.</summary>
    public bool CanOpenEmphasis(MdCharpos pos, int count)
    {
        if (!LeftFlanking(pos, count)) return false;
        if (count > 0) return true;
        if (!RightFlanking(pos, count)) return true;
        var precededBy = md.GetUnescaped(pos, -1);
        return Characters.IsUnicodePunctuation(precededBy);
    }

    public bool CanCloseEmphasis(MdCharpos pos, int count)
    {
        if (!RightFlanking(pos, count)) return false;
        if (count > 0) return true;
        if (!LeftFlanking(pos, count)) return true;
        var followedBy = md.GetUnescaped(pos, -count); // count < 0 here
        return Characters.IsUnicodePunctuation(followedBy);
    }

    private void SeekEmphasis(MarkdownVariation variation, MarkdownItem owner, int mask, TextStream output)
    {
        var delimiters = new MdEmphasisDelimiter[MaxMdEmphasisDelimiters];
        var noDelimiters = FindPossibleEmphasisDelimiters(owner, mask, output, delimiters);
        var options = new List<MarkdownItem>();
        for (var openI = 0; openI < noDelimiters; openI++)
        {
            var od = delimiters[openI];
            if (!od.CanOpen) continue;
            for (var closeI = openI + 1; closeI < noDelimiters; closeI++)
            {
                var cd = delimiters[closeI];
                if (!cd.CanClose) continue;

                // Reject this as a possible closer if it cannot match the opener.
                if (cd.Type != od.Type) continue;
                if (cd.CanOpen || od.CanClose)
                {
                    var sum = od.Width + cd.Width;
                    if (sum % 3 == 0)
                    {
                        if (od.Width % 3 != 0) continue;
                        if (cd.Width % 3 != 0) continue;
                    }
                }
                if (md.Tracing) F.WriteTo(output, "Option %d is to pair D%d with D%d\n", options.Count, openI, closeI);
                CreateOption(variation, owner, mask, output, od, cd, options);
            }
        }
        if (options.Count > 0)
        {
            // Select the option with the lowest penalty. (As upstream, if no option scores
            // under the starting threshold, option 1 is chosen.)
            int bestIs = 1, bestScore = 100000000;
            for (var pairI = 0; pairI < options.Count; pairI++)
            {
                var score = Penalty(options[pairI]);
                if (score < bestScore)
                {
                    bestScore = score;
                    bestIs = pairI;
                }
            }
            if (md.Tracing) F.WriteTo(output, "Selected option %d with penalty %d\n", bestIs, bestScore);
            owner.Down = options[bestIs].Down;
        }
    }

    /// <summary>
    /// Records at most <see cref="MaxMdEmphasisDelimiters"/> possible delimiters, skipping
    /// those which can neither open nor close, closers before any opener, and anything
    /// after a point where the pairing is clearly complete.
    /// </summary>
    private int FindPossibleEmphasisDelimiters(MarkdownItem owner, int mask, TextStream output, MdEmphasisDelimiter[] delimiters)
    {
        var noDelimiters = 0;
        int[] openCount = [0, 0, 0], closeCount = [0, 0, 0], bothCount = [0, 0, 0];
        var from = Markdown.LeftEdgeOf(owner.Down);
        while (Markdown.Somewhere(from) && !md.Plainish(from.Md)) from = md.Advance(from);
        for (var pos = from; Markdown.Somewhere(pos); pos = md.Advance(pos))
        {
            var run = DelimiterRun(pos, mask);
            if (run == 0) continue;
            if (noDelimiters >= MaxMdEmphasisDelimiters) break;
            var runCombined = run;
            if (run > 10000000) runCombined = run % 10000000;
            var canOpen = CanOpenEmphasis(pos, runCombined);
            var canClose = CanCloseEmphasis(pos, runCombined);
            if (noDelimiters == 0 && !canOpen) continue;
            if (!canOpen && !canClose) continue;
            ref var p = ref delimiters[noDelimiters++];
            p.Pos = pos;
            p.Width = runCombined > 0 ? runCombined : -runCombined;
            p.Type = runCombined > 0 ? 1 : -1;
            switch (run / 10000000)
            {
                case 1: p.Type = 0; break;
                case 2: p.Type = 2; break;
                case 3: p.Type = 3; break;
                case 4: p.Type = 4; break;
            }
            p.CanOpen = canOpen;
            p.CanClose = canClose;
            if (md.Tracing)
            {
                F.WriteTo(output, "DR%d at ", noDelimiters);
                md.DebugPos(output, pos);
                F.WriteTo(output, " width %d type %d", p.Width, p.Type);
                if (LeftFlanking(pos, runCombined)) F.WriteTo(output, ", left-flanking");
                if (RightFlanking(pos, runCombined)) F.WriteTo(output, ", right-flanking");
                if (p.CanOpen) F.WriteTo(output, ", can-open");
                if (p.CanClose) F.WriteTo(output, ", can-close");
                F.WriteTo(output, ", preceded by ");
                md.DebugChar(output, md.GetUnescaped(p.Pos, -1));
                F.WriteTo(output, ", followed by ");
                md.DebugChar(output, md.GetUnescaped(p.Pos, p.Width));
                F.WriteTo(output, "\n");
            }
            var x = p.Type > 0 ? 0 : 1;
            if (p.Type == 0) x = 2;
            if (canOpen && !canClose) openCount[x] += p.Width;
            if (!canOpen && canClose) closeCount[x] += p.Width;
            if (canOpen && canClose) bothCount[x] += p.Width;
            if (bothCount[0] == 0 && openCount[0] == closeCount[0]
                && bothCount[1] == 0 && openCount[1] == closeCount[1]
                && bothCount[2] == 0 && openCount[2] == closeCount[2]) break;
        }
        return noDelimiters;
    }

    /// <summary>Makes a copy of the material with the two delimiters paired, then continues pairing within it.</summary>
    private void CreateOption(MarkdownVariation variation, MarkdownItem owner, int mask, TextStream output,
        MdEmphasisDelimiter od, MdEmphasisDelimiter cd, List<MarkdownItem> options)
    {
        var option = md.DeepCopy(owner);
        options.Add(option);
        MarkdownItem? oi = null, ci = null;
        for (var item = option.Down; item is not null; item = item.Next)
        {
            if (item.CopiedFrom == od.Pos.Md) oi = item;
            if (item.CopiedFrom == cd.Pos.Md) ci = item;
        }
        if (oi is null || ci is null) InternalErrorException.Raise("copy accident", "inweb/foundation-module/Chapter 5/Markdown Phase II.w", 1649);

        // Draw the dotted lines where we will cut: trim the delimiters to fit their
        // items, then mark width characters at the inside edge of each.
        int oStart = od.Pos.At, oWidth = od.Width;
        if (oStart < oi!.From)
        {
            oWidth -= oi.From - oStart;
            oStart = oi.From;
        }
        int cStart = cd.Pos.At, cWidth = cd.Width;
        if (cStart + cWidth - 1 > ci!.To) cWidth = ci.To - cStart + 1;
        var width = oWidth;
        if (width > cWidth) width = cWidth;
        var firstTrimmedCharLeft = Markdown.Pos(oi, oStart + oWidth - width);
        var lastTrimmedCharLeft = Markdown.Pos(oi, oStart + oWidth - 1);
        var firstTrimmedCharRight = Markdown.Pos(ci, cStart);
        var lastTrimmedCharRight = Markdown.Pos(ci, cStart + width - 1);
        if (md.Tracing)
        {
            F.WriteTo(output, " first left = ");
            md.DebugPos(output, firstTrimmedCharLeft);
            F.WriteTo(output, "\n  last left = ");
            md.DebugPos(output, lastTrimmedCharLeft);
            F.WriteTo(output, "\nfirst right = ");
            md.DebugPos(output, firstTrimmedCharRight);
            F.WriteTo(output, "\n last right = ");
            md.DebugPos(output, lastTrimmedCharRight);
            F.WriteTo(output, "\n");
        }

        // Deactivate the active characters being acted on.
        for (var w = 0; w < width; w++)
        {
            Markdown.PutOffset(firstTrimmedCharLeft, w, ':');
            Markdown.PutOffset(firstTrimmedCharRight, w, ':');
        }

        // Make the chain of emphasis items from top to bottom: the fewest nestings,
        // with any single emphasis outermost (CommonMark rules 13 and 14).
        MarkdownItem emTop, emBottom;
        if (od.Type == 0)
        {
            emTop = md.NewItem(Mit.Strikethrough);
            emBottom = emTop;
        }
        else if (od.Type == 2)
        {
            emTop = md.NewItem(Mit.Tex);
            emBottom = emTop;
        }
        else if (od.Type == 3)
        {
            emTop = md.NewItem(Mit.DisplayedTex);
            emBottom = emTop;
        }
        else if (od.Type == 4)
        {
            emTop = md.NewItem(Mit.InwebLink);
            emBottom = emTop;
        }
        else
        {
            emTop = md.NewItem(width % 2 == 1 ? Mit.Emphasis : Mit.Strong);
            if (width % 2 == 1) width -= 1;
            else width -= 2;
            emBottom = emTop;
            while (width > 0)
            {
                var g = md.NewItem(Mit.Strong);
                width -= 2;
                emBottom.Down = g;
                emBottom = g;
            }
        }

        // Perform the tree surgery to insert the emphasis item.
        var chain = option.Down;
        if (md.Tracing) md.DebugChainLabel(output, chain, Str.Literal("Before surgery"));
        md.CutToJustBefore(chain, firstTrimmedCharLeft, out var beforeEmphasis, out var emphasis);
        md.CutToJustAt(emphasis, lastTrimmedCharLeft, out _, out emphasis);
        md.CutToJustBefore(emphasis, firstTrimmedCharRight, out emphasis, out var afterEmphasis);
        md.CutToJustAt(afterEmphasis, lastTrimmedCharRight, out _, out afterEmphasis);
        if (md.Tracing)
        {
            md.DebugChainLabel(output, beforeEmphasis, Str.Literal("Before emphasis"));
            md.DebugChainLabel(output, emphasis, Str.Literal("Emphasis"));
            md.DebugChainLabel(output, afterEmphasis, Str.Literal("After emphasis"));
        }
        option.Down = beforeEmphasis;
        if (option.Down is not null)
        {
            chain = option.Down;
            while (chain?.Next is not null) chain = chain.Next;
            chain!.Next = emTop;
        }
        else
        {
            option.Down = emTop;
        }
        emTop.Next = afterEmphasis;
        emBottom.Down = emphasis;

        Emphasis(variation, emBottom, mask);
        Emphasis(variation, option, mask);
        if (md.Tracing)
        {
            F.WriteTo(output, "Option %d is to fragment thus:\n", options.Count);
            md.DebugSubtree(F.StdOut, option);
            F.WriteTo(output, "Resulting in: ");
            md.RenderExtended(F.StdOut, option, variation);
            F.WriteTo(output, "\nWhich scores %d penalty points\n", Penalty(option));
        }
    }

    /// <summary>
    /// How unfortunate a reading is: a large penalty for each unpaired asterisk or
    /// underscore, and a small one for the width of each emphasis (CommonMark rule 16).
    /// </summary>
    public int Penalty(MarkdownItem? item)
    {
        if (item is null) return 0;
        var penalty = 0;
        if (item.Type == Mit.Plain)
        {
            for (var i = item.From; i <= item.To; i++)
            {
                var c = md.GetUnescaped(Markdown.Pos(item, i), 0);
                if (c is '*' or '_') penalty += 100000;
            }
        }
        if (item.Type is Mit.Emphasis or Mit.Strong) penalty += Markdown.Width(item.Down);
        for (var c = item.Down; c is not null; c = c.Next) penalty += Penalty(c);
        return penalty;
    }
}
