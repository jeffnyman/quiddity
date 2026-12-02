// Ported from Inform 7, inter/index-module: Chapter 3/Tokens Element.w, Values Element.w
// and Verbs Element.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Html;
using Quiddity.Pipeline;

namespace Quiddity.Index;

/// <summary>The Tokens element (To) of the index (upstream's <c>TokensElement::</c>).</summary>
public static class TokensElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.To.Explanation1"));
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        loc.Roman(OUT, LD, Str.Literal("Index.Elements.To.Explanation2"));
        html.Close(OUT, "p");
        var I = Indexing.GetTree(session);

        Token(OUT, I, "anybody", null, "someone_token", "[any person]", null, LD, session);
        Token(OUT, I, "anyone", null, "someone_token", "[any person]", null, LD, session);
        Token(OUT, I, "anything", null, "things_token", "[any thing]", null, LD, session);
        Token(OUT, I, "other things", null, "things_token", null, null, LD, session);
        Token(OUT, I, "somebody", null, "someone_token", "[someone]", null, LD, session);
        Token(OUT, I, "someone", null, "someone_token", null, null, LD, session);
        Token(OUT, I, "something", null, "things_token", null, "Index.Elements.To.Something", LD, session);
        Token(OUT, I, "something preferably held", null, "things_token", null, null, LD, session);
        Token(OUT, I, "text", null, "text_token", null, null, LD, session);
        Token(OUT, I, "things", null, "things_token", null, null, LD, session);
        Token(OUT, I, "things inside", null, "things_token", null, null, LD, session);
        Token(OUT, I, "things preferably held", null, "things_token", null, null, LD, session);

        var pack = InterPackage.FromUrl(I, Str.Literal("/main/completion/grammar"));
        foreach (var cgPack in InterTree.Subpackages(pack, Str.Literal("_command_grammar")))
            if (Metadata.ReadOptionalNumeric(cgPack, Str.Literal("^is_token")) != 0)
                Token(OUT, I, null, cgPack, null, null, null, LD, session);
    }

    private static TextStream? Lit(string? s) => s is null ? null : Str.Literal(s);

    /// <summary>
    /// A token: one of the standard built-in ones (when <paramref name="special"/> is
    /// set), or one created by the source text.
    /// </summary>
    public static void Token(TextStream? OUT, InterTree I, string? special, InterPackage? cgPack,
        string? docRef, string? sameAs, string? additional, LocalisationDictionary LD, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        html.OpenIndentedP(OUT, 1, "tight");
        f.WriteTo(OUT, "\"[");
        if (special is not null) f.WriteTo(OUT, "%s", special);
        else if (cgPack is not null) f.WriteTo(OUT, "%S", Metadata.OptionalTextual(cgPack, Str.Literal("^name")));
        f.WriteTo(OUT, "]\"");
        if (cgPack is not null) IndexUtilities.LinkPackage(OUT, cgPack, session);
        if (Str.Len(Lit(docRef)) > 0) session.HtmlModule.DocReferences.Link(OUT, Lit(docRef));
        if (Str.Len(Lit(sameAs)) > 0)
        {
            f.WriteTo(OUT, " - ");
            loc.RomanT(OUT, LD, Str.Literal("Index.Elements.To.SameAs"), Lit(sameAs));
        }
        if (Str.Len(Lit(additional)) > 0)
        {
            f.WriteTo(OUT, " - ");
            loc.Roman(OUT, LD, Lit(additional));
        }
        html.Close(OUT, "p");
        if (cgPack is not null)
        {
            var k = 0;
            foreach (var linePack in InterTree.Subpackages(cgPack, Str.Literal("_cg_line")))
            {
                var trueverb = Metadata.OptionalTextual(linePack, Str.Literal("^true_verb"));
                html.OpenIndentedP(OUT, 2, "hanging");
                if (k++ == 0) f.WriteTo(OUT, "="); else f.WriteTo(OUT, "or");
                f.WriteTo(OUT, " &quot;");
                VerbDefinition(OUT, Metadata.OptionalTextual(linePack, Str.Literal("^text")), trueverb, session);
                f.WriteTo(OUT, "&quot;");
                IndexUtilities.LinkPackage(OUT, linePack, session);
                if (Metadata.ReadOptionalNumeric(linePack, Str.Literal("^reversed")) != 0)
                {
                    f.WriteTo(OUT, " ");
                    loc.Roman(OUT, LD, Str.Literal("Index.Elements.To.Reversed"));
                }
                html.Close(OUT, "p");
            }
        }
    }

    /// <summary>
    /// Writes the text of a grammar line, which is in double quotes, without the
    /// quotes and with the true verb in place of its first word. (Upstream also takes an
    /// unused wording.)
    /// </summary>
    public static void VerbDefinition(TextStream? OUT, TextStream? T, TextStream? trueverb, IndexSession session)
    {
        var i = 1;
        if (Str.Len(T) < 2) return;
        if (Str.Len(trueverb) > 0)
        {
            if (Str.EqWideString(trueverb, "0") == false)
            {
                session.F.WriteTo(OUT, "%S", trueverb);
                for (i = 1; Str.GetAt(T, i + 1) != 0; i++) if (Str.GetAt(T, i) == ' ') break;
                for (; Str.GetAt(T, i + 1) != 0; i++) if (Str.GetAt(T, i) != ' ') break;
                if (Str.GetAt(T, i + 1) != 0) session.F.WriteTo(OUT, " ");
            }
        }
        for (; Str.GetAt(T, i + 1) != 0; i++)
        {
            var c = Str.GetAt(T, i);
            switch (c)
            {
                case '"': session.F.WriteTo(OUT, "&quot;"); break;
                default: Streams.PutC(c, OUT); break;
            }
        }
    }
}

/// <summary>The Values element (Vl) of the index: variables and equations (upstream's <c>ValuesElement::</c>).</summary>
public static class ValuesElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        var inv = Indexing.GetInventory(session);
        InterNodeList.ArraySort(inv.VariableNodes, MakeSynopticModuleStage.ModuleOrder);

        // Index the variables
        InterSymbol? definitionArea, currentArea = null;
        html.Open(OUT, "p");
        IndexUtilities.Anchor(OUT, Str.Literal("NAMES"), session);
        var understoodNoteGiven = false;
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.VariableNodes))
            if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^indexable")) != 0)
            {
                if (Metadata.ReadOptionalNumeric(pack, Str.Literal("^understood")) != 0)
                {
                    // Index a K understood variable
                    if (understoodNoteGiven == false)
                    {
                        understoodNoteGiven = true;
                        loc.Roman(OUT, LD, Str.Literal("Index.Elements.Vl.UnderstoodVariables"));
                        html.Tag(OUT, "br");
                    }
                }
                else
                {
                    // Index a regular variable
                    definitionArea = Metadata.OptionalSymbol(pack, Str.Literal("^heading"));
                    if (definitionArea is null) continue;
                    if (definitionArea != currentArea)
                    {
                        var headingPack = InterPackage.Container(definitionArea.DefinitionNode);
                        html.Close(OUT, "p");
                        html.Open(OUT, "p");
                        IndexUtilities.ShowDefinitionArea(OUT, headingPack, false, session);
                    }
                    currentArea = definitionArea;

                    var name = Metadata.OptionalTextual(pack, Str.Literal("^name"));
                    f.WriteTo(OUT, "%S", name);
                    IndexUtilities.LinkPackage(OUT, pack, session);
                    IndexUtilities.LinkToDocumentation(OUT, pack, session);
                    var contents = Metadata.OptionalTextual(pack, Str.Literal("^contents"));
                    f.WriteTo(OUT, " - <i>%S</i>", contents);
                    html.Tag(OUT, "br");
                }
            }
        html.Close(OUT, "p");

        InterNodeList.ArraySort(inv.EquationNodes, MakeSynopticModuleStage.ModuleOrder);

        // Index the equations
        html.Open(OUT, "p");
        loc.Bold(OUT, LD, Str.Literal("Index.Elements.Vl.EquationsHeading"));
        f.WriteTo(OUT, " (");
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Vl.AboutEquations"));
        f.WriteTo(OUT, ")");
        html.Close(OUT, "p");
        html.Open(OUT, "p");
        var N = 0;
        foreach (var (pack, _) in IndexUtilities.InventoryPackages(inv.EquationNodes))
        {
            var at = unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^at")));
            if (at > 0)
            {
                f.WriteTo(OUT, "%S", Metadata.OptionalTextual(pack, Str.Literal("^name")));
                IndexUtilities.Link(OUT, at, session);
                f.WriteTo(OUT, " (%S)", Metadata.OptionalTextual(pack, Str.Literal("^text")));
                html.Tag(OUT, "br");
                N++;
            }
        }
        if (N == 0) loc.Italic(OUT, LD, Str.Literal("Index.Elements.Vl.NoEquations"));
        html.Close(OUT, "p");
    }
}

/// <summary>The Verbs element (Vb) of the index (upstream's <c>VerbsElement::</c>).</summary>
public static class VerbsElement
{
    public static void Render(TextStream? OUT, IndexSession session)
    {
        var f = session.F;
        var html = session.Html;
        var loc = session.HtmlModule.Localisation;
        var LD = Indexing.GetLocalisation(session);
        html.Open(OUT, "p");
        loc.Italic(OUT, LD, Str.Literal("Index.Elements.Vb.About"));
        html.Close(OUT, "p");

        var verbCount = 0;
        var lexicon = Indexing.GetLexicon(session);
        for (var lex = lexicon.First; lex is not null; lex = lex.SortedNext)
            if (lex.PartOfSpeech == IndexLexicon.VerbTlexe ||
                lex.PartOfSpeech == IndexLexicon.MverbTlexe ||
                lex.PartOfSpeech == IndexLexicon.PrepTlexe)
            {
                var entryText = lex.Lemma;
                html.OpenWith(OUT, "p", "class=\"hang\"");
                IndexUtilities.AnchorNumbered(OUT, 10000 + verbCount++, session); // anchors from 10000: see above
                TextStream key;
                if (lex.PartOfSpeech == IndexLexicon.VerbTlexe) key = Str.Literal("Index.Elements.Vb.To");
                else if (lex.PartOfSpeech == IndexLexicon.MverbTlexe) key = Str.Literal("Index.Elements.Vb.To");
                else if (lex.PartOfSpeech == IndexLexicon.PrepTlexe) key = Str.Literal("Index.Elements.Vb.ToBe");
                else key = Str.Literal("Index.Elements.Vb.ToBeAbleTo");
                loc.RomanT(OUT, LD, key, entryText);
                IndexUtilities.LinkPackage(OUT, lex.LexPackage, session);
                f.WriteTo(OUT, " ... ");
                if (lex.PartOfSpeech == IndexLexicon.MverbTlexe)
                    loc.Italic(OUT, LD, Str.Literal("Index.Elements.Vb.ForSayingOnly"));
                else f.WriteTo(OUT, "%S", Metadata.OptionalTextual(lex.LexPackage, Str.Literal("^meaning")));
                html.Close(OUT, "p");
                Tabulate(OUT, lex, "^present", "Index.Elements.Vb.Present", LD, session);
                Tabulate(OUT, lex, "^past", "Index.Elements.Vb.Past", LD, session);
                Tabulate(OUT, lex, "^present_perfect", "Index.Elements.Vb.Perfect", LD, session);
                Tabulate(OUT, lex, "^past_perfect", "Index.Elements.Vb.PastPerfect", LD, session);
            }
    }

    public static void Tabulate(TextStream? OUT, IndexLexiconEntry lex, string key, string tense,
        LocalisationDictionary LD, IndexSession session)
    {
        var val = Metadata.OptionalTextual(lex.LexPackage, Str.Literal(key));
        if (key.Length > 0)
        {
            session.Html.OpenIndentedP(OUT, 2, "tight");
            session.F.WriteTo(OUT, "<i>");
            session.HtmlModule.Localisation.Italic(OUT, LD, Str.Literal(tense));
            session.F.WriteTo(OUT, "</i>&nbsp;%S", val);
            session.Html.Close(OUT, "p");
        }
    }
}
