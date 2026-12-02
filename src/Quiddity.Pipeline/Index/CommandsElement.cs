// Ported from Inform 7, inter/index-module: Chapter 3/Commands Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;

namespace Quiddity.Index;

/// <summary>An entry in the alphabetical list of commands (upstream's <c>command_index_entry</c>).</summary>
public sealed class CommandIndexEntry
{
    /// <summary>One of the <c>*Command</c> natures.</summary>
    public int Nature;
    /// <summary>The text of the command headword, such as "REMOVE".</summary>
    public TextStream? CommandHeadword;
    public InterPackage? CgIndexed;
    public CommandIndexEntry? NextAlphabetically;
}

/// <summary>The Commands element (Cm) of the index (upstream's <c>CommandsElement::</c>).</summary>
public static class CommandsElement
{
    public const int NormalCommand = 1;
    public const int AliasCommand = 2;
    public const int OutOfWorldCommand = 3;
    public const int TestingCommand = 4;
    public const int BareDirectionCommand = 5;

    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var I = Indexing.GetTree(session);

        var entries = new List<CommandIndexEntry>();

        // Create the entries for the command list
        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/grammar"));
        foreach (var entry in InterTree.Subpackages(pack, Str.Literal("_command_grammar")))
            if (Metadata.ReadOptionalNumeric(entry, Str.Literal("^is_command")) != 0 &&
                InterTree.NoSubpackages(entry, Str.Literal("_cg_line")) > 0)
            {
                var mainCommand = Metadata.OptionalTextual(entry, Str.Literal("^command"));
                if (Str.Len(mainCommand) == 0) mainCommand = Str.Literal("0");
                MakeEntry(mainCommand, entry, NormalCommand, entries);
                foreach (var alias in InterTree.Subpackages(entry, Str.Literal("_cg_alias")))
                {
                    var aliasCommand = Metadata.RequiredTextual(alias, Str.Literal("^alias"));
                    MakeEntry(aliasCommand, entry, AliasCommand, entries);
                }
            }
        MakeDirectionEntry(entries);

        var sorted = Sort(entries);

        uint headLetter = 0;
        foreach (var cie in sorted)
        {
            if (Str.GetFirstChar(cie.CommandHeadword) != headLetter)
            {
                if (headLetter != 0) html.Tag(OUT, "br");
                headLetter = Str.GetFirstChar(cie.CommandHeadword);
            }

            // Render an index entry from the sorted list
            var cgPack = cie.CgIndexed;
            switch (cie.Nature)
            {
                case NormalCommand:
                    IndexNormal(OUT, I, cgPack!, cie.CommandHeadword, LD, session);
                    break;
                case AliasCommand:
                    IndexAlias(OUT, I, cgPack!, cie.CommandHeadword, LD, session);
                    break;
                case OutOfWorldCommand:
                    html.BeginSpan(OUT, Str.Literal("indexdullred"));
                    f.WriteTo(OUT, "&quot;%S&quot;, ", cie.CommandHeadword);
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Cm.Command"));
                    html.EndSpan(OUT);
                    html.Tag(OUT, "br");
                    break;
                case TestingCommand:
                    html.BeginSpan(OUT, Str.Literal("indexdullred"));
                    f.WriteTo(OUT, "&quot;%S&quot;, ", cie.CommandHeadword);
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Cm.TestingCommand"));
                    html.EndSpan(OUT);
                    html.Tag(OUT, "br");
                    break;
                case BareDirectionCommand:
                    f.WriteTo(OUT, "&quot;[direction]&quot; - ");
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Cm.DirectionCommand"));
                    html.Tag(OUT, "br");
                    break;
            }
        }
    }

    public static void MakeTestEntry(TextStream? t, List<CommandIndexEntry> entries) =>
        entries.Add(new CommandIndexEntry { CommandHeadword = Str.Duplicate(t), Nature = TestingCommand });

    public static void MakeEntry(TextStream? headword, InterPackage cgPack, int nature, List<CommandIndexEntry> entries) =>
        entries.Add(new CommandIndexEntry { CommandHeadword = Str.Duplicate(headword), Nature = nature, CgIndexed = cgPack });

    public static void MakeDirectionEntry(List<CommandIndexEntry> entries) =>
        entries.Add(new CommandIndexEntry { CommandHeadword = Str.Literal("0"), Nature = BareDirectionCommand });

    /// <summary>Sorts the entries by insertion into a linked list, as upstream does.</summary>
    public static List<CommandIndexEntry> Sort(List<CommandIndexEntry> entries)
    {
        CommandIndexEntry? listStart = null;
        foreach (var cie in entries)
        {
            if (listStart is null) { listStart = cie; continue; }
            CommandIndexEntry? cie2 = listStart, lastCie2 = null;
            while (cie2 is not null && Str.Cmp(cie.CommandHeadword, cie2.CommandHeadword) > 0)
            {
                lastCie2 = cie2;
                cie2 = cie2.NextAlphabetically;
            }
            if (lastCie2 is null)
            {
                cie.NextAlphabetically = listStart; listStart = cie;
            }
            else
            {
                lastCie2.NextAlphabetically = cie; cie.NextAlphabetically = cie2;
            }
        }
        var sorted = new List<CommandIndexEntry>();
        for (var cie = listStart; cie is not null; cie = cie.NextAlphabetically)
            sorted.Add(cie);
        return sorted;
    }

    // ------------------------------------------------------------------------
    // Indexing grammar lines

    public static void IndexNormal(TextStream? OUT, InterTree I, InterPackage cgPack,
        TextStream? headword, LocalisationDictionary LD, IndexSession session)
    {
        foreach (var entry in InterTree.Subpackages(cgPack, Str.Literal("_cg_line")))
            IndexGrammarLine(OUT, entry, headword, LD, session);
    }

    public static void IndexAlias(TextStream? OUT, InterTree I, InterPackage cgPack,
        TextStream? headword, LocalisationDictionary LD, IndexSession session)
    {
        session.F.WriteTo(OUT, "&quot;%S&quot;, ", headword);
        session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal("Index.Elements.Cm.Alias"));
        session.F.WriteTo(OUT, " &quot;%S&quot;", Metadata.RequiredTextual(cgPack, Str.Literal("^command")));
        IndexUtilities.LinkPackage(OUT, cgPack, session);
        session.Html.Tag(OUT, "br");
    }

    public static void IndexGrammarLine(TextStream? OUT, InterPackage cgl, TextStream? headword,
        LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var anS = Metadata.OptionalSymbol(cgl, Str.Literal("^action"));
        if (anS is null) return;
        var an = InterPackage.Container(anS.DefinitionNode);
        var oow = Metadata.ReadOptionalNumeric(an, Str.Literal("^out_of_world")) != 0;
        if (Str.Len(headword) > 0) IndexUtilities.Anchor(OUT, headword, session);
        if (oow) html.BeginSpan(OUT, Str.Literal("indexdullred"));
        f.WriteTo(OUT, "&quot;");
        TokensElement.VerbDefinition(OUT, Metadata.OptionalTextual(cgl, Str.Literal("^text")), headword, session);
        f.WriteTo(OUT, "&quot;");
        IndexUtilities.LinkPackage(OUT, cgl, session);

        f.WriteTo(OUT, " - <i>%S</i>", Metadata.RequiredTextual(an, Str.Literal("^name")));
        IndexUtilities.DetailLink(OUT, "A",
            unchecked((int)Metadata.ReadNumeric(an, Str.Literal("action_id"))), true, session);
        if (Metadata.ReadOptionalNumeric(cgl, Str.Literal("^reversed")) != 0)
        {
            f.WriteTo(OUT, " ");
            session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal("Index.Elements.Cm.Reversed"));
        }
        if (oow) html.EndSpan(OUT);
        html.Tag(OUT, "br");
    }
}
