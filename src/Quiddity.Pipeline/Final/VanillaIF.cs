// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla IF.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>A dictionary word (upstream's <c>vanilla_dword</c>).</summary>
public sealed class VanillaDword
{
    public TextStream Text { get; set; } = null!;
    public TextStream Identifier { get; set; } = null!;
    public bool Pluralise { get; set; }
    public bool Meta { get; set; }
    public bool Preplike { get; set; }
    public bool Nounlike { get; set; }
    public bool Verblike { get; set; }
    public int VerbNumber { get; set; }
    public int GrammarTableOffset { get; set; }
}

/// <summary>
/// The dictionary, command verb and action tables, for generators to languages other
/// than Inform 6, which makes such things itself (upstream's <c>VanillaIF::</c>).
/// </summary>
public static class VanillaIF
{
    public const int MaxLinesInVanillaGrammar = 256;

    /// <summary>Alphabetical order, ignoring case.</summary>
    public static int CompareDwords(VanillaDword ent1, VanillaDword ent2) => Str.CmpInsensitive(ent1.Text, ent2.Text);

    /// <summary>The one dword for a given text, created if need be.</summary>
    public static VanillaDword FindDword(CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var K = Str.New();
        for (var i = 0; i < Str.Len(S); i++) Streams.PutC(Characters.ToLower(Str.GetAt(S, i)), K);
        while (Str.GetLastChar(K) == '/') Str.DeleteLastCharacter(K);
        VanillaDword dw;
        if (Dictionaries.Find(gen.DwordDictionary, K) is not null)
        {
            dw = (VanillaDword)Dictionaries.ReadValue(gen.DwordDictionary, K)!;
            if (pluralise) dw.Pluralise = true;
        }
        else
        {
            dw = new VanillaDword
            {
                Text = Str.Duplicate(K),
                Identifier = Str.New(),
                Pluralise = pluralise,
            };
            gen.Module.Foundation.WriteTo(dw.Identifier, "i7_dword_%d", gen.DwordCount++);
            gen.Words.Add(dw);
            Dictionaries.Create(gen.DwordDictionary, K);
            Dictionaries.WriteValue(gen.DwordDictionary, K, dw);
        }
        return dw;
    }

    public static VanillaDword TextToNounDword(CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var dw = FindDword(gen, S, pluralise);
        dw.Nounlike = true;
        return dw;
    }

    public static VanillaDword TextToPrepDword(CodeGeneration gen, TextStream? S, bool pluralise)
    {
        var dw = FindDword(gen, S, pluralise);
        dw.Preplike = true;
        return dw;
    }

    public static VanillaDword TextToVerbDword(CodeGeneration gen, TextStream? S, int verbnum)
    {
        var dw = FindDword(gen, S, false);
        dw.Verblike = true;
        dw.VerbNumber = verbnum;
        return dw;
    }

    /// <summary>
    /// Compiles the <c>#dictionary_table</c> array: a length word, then one mini-array for
    /// each dword, in alphabetical order (the Glulx format of the Inform 6 Technical Manual).
    /// </summary>
    public static void CompileDictionaryTable(CodeGeneration gen)
    {
        var dictlen = gen.DwordCount;
        // Compile the dictionary length, as a 4-byte byte array
        Generators.BeginArray(gen, Str.Literal("#dictionary_table"), null, null, Generators.ByteArrayFormat, -1, null);
        ByteEntry(gen, 0);
        ByteEntry(gen, (dictlen & 0x00FF0000) >> 16);
        ByteEntry(gen, (dictlen & 0x0000FF00) >> 8);
        ByteEntry(gen, dictlen & 0x000000FF);
        Generators.EndArray(gen, Generators.ByteArrayFormat, -1, null);
        if (dictlen <= 0) return;
        var sorted = gen.Words.ToArray();
        QSort.Sort(sorted, CompareDwords);
        for (var i = 0; i < dictlen; i++)
        {
            var dw = sorted[i];
            Generators.BeginArray(gen, sorted[i].Identifier, null, null, Generators.ByteArrayFormat, -1, null);
            ByteEntry(gen, 0x60);
            ByteEntry(gen, 0);
            ByteEntry(gen, 0);
            ByteEntry(gen, 0);
            for (var j = 0; j < gen.DictionaryResolution; j++)
            {
                var c = 0;
                if (j < Str.Len(dw.Text)) c = (int)Str.GetAt(dw.Text, j);
                ByteEntry(gen, (int)(((uint)c & 0xFF000000) >> 24));
                ByteEntry(gen, (c & 0x00FF0000) >> 16);
                ByteEntry(gen, (c & 0x0000FF00) >> 8);
                ByteEntry(gen, c & 0x000000FF);
            }
            var f = 0;
            if (dw.Verblike) f += 1;
            if (dw.Meta) f += 2;
            if (dw.Pluralise) f += 4;
            if (dw.Preplike) f += 8;
            if (dw.Nounlike) f += 128;
            ByteEntry(gen, f / 256);
            ByteEntry(gen, f % 256);
            ByteEntry(gen, (0xFFFF - dw.VerbNumber) / 256);
            ByteEntry(gen, (0xFFFF - dw.VerbNumber) % 256);
            ByteEntry(gen, 0);
            ByteEntry(gen, 0);
            ByteEntry(gen, 0);
            ByteEntry(gen, 0);
            Generators.EndArray(gen, Generators.ByteArrayFormat, -1, null);
        }
    }

    public static void ByteEntry(CodeGeneration gen, int N)
    {
        var T = Str.New();
        gen.Module.Foundation.WriteTo(T, "%d", N);
        Generators.ArrayEntry(gen, T, Generators.ByteArrayFormat);
    }

    /// <summary>
    /// Compiles the <c>#actions_table</c>, giving for each true action the function
    /// carrying it out (its name with the suffix <c>Sub</c>).
    /// </summary>
    public static void CompileActionsTable(CodeGeneration gen)
    {
        Generators.BeginArray(gen, Str.Literal("#actions_table"), null, null, Generators.TableArrayFormat, -1, null);
        foreach (var an in gen.Actions)
        {
            var O = Str.New();
            gen.Module.Foundation.WriteTo(O, "%SSub", an);
            var M = Str.New();
            Generators.Mangle(gen, M, O);
            Generators.ArrayEntry(gen, M, Generators.TableArrayFormat);
        }
        Generators.EndArray(gen, Generators.TableArrayFormat, -1, null);
    }

    // ------------------------------------------------------------------------
    // Command grammar

    /// <summary>
    /// Adds the grammar of one command verb, the list of values at <paramref name="P"/>,
    /// to the grammar table: its command words, then grammar lines, each beginning
    /// with <c>VERB_DIRECTIVE_DIVIDER</c>.
    /// </summary>
    public static void VerbGrammar(CodeGenerator gtr, CodeGeneration gen, InterSymbol? arrayS, InterTreeNode P)
    {
        var I = gen.From;
        var lineActions = new InterSymbol?[MaxLinesInVanillaGrammar];
        var lineReverse = new bool[MaxLinesInVanillaGrammar];

        // Find the resulting actions and reversal states for each grammar line
        int lines = 0, extent = ConstantInstruction.ListLen(P);
        for (var i = 0; i < extent; i++)
        {
            var S = GetSymbol(gen, P, ConstantInstruction.ListEntry(P, i));
            if (S is null) continue;
            if (Str.EqWideString(InterSymbol.Identifier(S), "VERB_DIRECTIVE_DIVIDER"))
            {
                if (lines >= MaxLinesInVanillaGrammar) InternalErrorException.Raise("too many lines in grammar", "inter/final-module/Chapter 2/Vanilla IF.w", 236);
                lineReverse[lines] = false;
                lineActions[lines] = null;
                lines++;
            }
            if (Str.EqWideString(InterSymbol.Identifier(S), "VERB_DIRECTIVE_RESULT"))
                lineActions[lines - 1] = GetSymbol(gen, P, ConstantInstruction.ListEntry(P, i + 1));
            if (Str.EqWideString(InterSymbol.Identifier(S), "VERB_DIRECTIVE_REVERSE"))
                lineReverse[lines - 1] = true;
        }
        var lineCount = lines;

        // Add a record for this grammar to the table
        var verbnum = gen.VerbCount++;
        var address = gen.VerbGrammar.Count;
        GrammarByte(gen, lineCount);

        bool readingCommandVerbs = true, lineStarted = false;
        int synonyms = 0, filter = 2; // NOT_APPLICABLE
        lines = 0;
        for (var i = 0; i < extent; i++)
        {
            var val = ConstantInstruction.ListEntry(P, i);
            if (readingCommandVerbs)
            {
                // Read this as a command verb
                if (InterValuePairs.IsDword(val))
                {
                    var globText = InterValuePairs.ToDictionaryWord(I, val);
                    var dw = TextToVerbDword(gen, globText, verbnum);
                    if (IsVerbMeta(P)) dw.Meta = true;
                    synonyms++;
                    if (synonyms == 1) gen.Verbs.Add(dw);
                    dw.GrammarTableOffset = address;
                }
                else
                {
                    var S = GetSymbol(gen, P, val);
                    if (S is not null && Str.EqWideString(InterSymbol.Identifier(S), "VERB_DIRECTIVE_DIVIDER"))
                    {
                        readingCommandVerbs = false;
                        i--;
                    }
                }
                continue;
            }

            // Read this as part of a grammar line
            var tokenMetadata = 0;
            // Was the previous token a slash? How about the next?
            if (i > 0)
            {
                var sBefore = GetSymbol(gen, P, ConstantInstruction.ListEntry(P, i - 1));
                if (sBefore is not null && Str.EqWideString(InterSymbol.Identifier(sBefore), "VERB_DIRECTIVE_SLASH"))
                    tokenMetadata += 0x10;
            }
            if (i + 1 < extent)
            {
                var sAfter = GetSymbol(gen, P, ConstantInstruction.ListEntry(P, i + 1));
                if (sAfter is not null && Str.EqWideString(InterSymbol.Identifier(sAfter), "VERB_DIRECTIVE_SLASH"))
                    tokenMetadata += 0x20;
            }

            var sym = GetSymbol(gen, P, val);
            if (sym is not null)
            {
                var id = InterSymbol.Identifier(sym);
                if (Str.EqWideString(id, "VERB_DIRECTIVE_SLASH")) continue;
                if (Str.EqWideString(id, "VERB_DIRECTIVE_REVERSE")) continue;
                if (Str.EqWideString(id, "VERB_DIRECTIVE_DIVIDER"))
                {
                    if (lineStarted) CloseGrammarLine(gen);
                    StartGrammarLine(gen, lineActions[lines], lineReverse[lines]);
                    lines++;
                    lineStarted = true;
                    continue;
                }
                if (Str.EqWideString(id, "VERB_DIRECTIVE_RESULT"))
                {
                    i++; // Skip the result action
                    continue;
                }
                // Handle the 10 built-in tokens
                var builtIn = BuiltInToken(id);
                if (builtIn >= 0)
                {
                    GrammarByte(gen, 1 + tokenMetadata);
                    GrammarWord(gen, builtIn);
                    continue;
                }
                // Handle a noun filter, a scope filter or similar
                if (Str.EqWideString(id, "VERB_DIRECTIVE_NOUN_FILTER"))
                {
                    filter = 1;
                    continue;
                }
                if (Str.EqWideString(id, "VERB_DIRECTIVE_SCOPE_FILTER"))
                {
                    filter = 0;
                    continue;
                }
                var bc = 0x86;
                if (filter == 0) bc = 0x85;
                if (filter == 1) bc = 0x83;
                GrammarByte(gen, bc + tokenMetadata);
                var MG = Str.New();
                Generators.Mangle(gen, MG, InterSymbol.Trans(sym));
                GrammarWordTextual(gen, MG);
                filter = 2;
            }
            else if (InterValuePairs.IsDword(val))
            {
                // Read this dictionary word as part of a grammar line
                var globText = InterValuePairs.ToDictionaryWord(I, val);
                var dw = TextToPrepDword(gen, globText, InterValuePairs.IsPluralDword(val));
                GrammarByte(gen, 0x42 + tokenMetadata);
                var MG = Str.New();
                Generators.Mangle(gen, MG, dw.Identifier);
                GrammarWordTextual(gen, MG);
            }
        }
        if (lineStarted) CloseGrammarLine(gen);
    }

    private static int BuiltInToken(TextStream? id)
    {
        string[] tokens =
        [
            "VERB_DIRECTIVE_NOUN", "VERB_DIRECTIVE_HELD", "VERB_DIRECTIVE_MULTI", "VERB_DIRECTIVE_MULTIHELD",
            "VERB_DIRECTIVE_MULTIEXCEPT", "VERB_DIRECTIVE_MULTIINSIDE", "VERB_DIRECTIVE_CREATURE",
            "VERB_DIRECTIVE_SPECIAL", "VERB_DIRECTIVE_NUMBER", "VERB_DIRECTIVE_TOPIC",
        ];
        for (var n = 0; n < tokens.Length; n++)
            if (Str.EqWideString(id, tokens[n])) return n;
        return -1;
    }

    /// <summary>
    /// The 3-byte header of a grammar line: the resulting action as a short word, and
    /// a flag for reversal.
    /// </summary>
    private static void StartGrammarLine(CodeGeneration gen, InterSymbol? action, bool reverse)
    {
        var NT = Str.New();
        Generators.Mangle(gen, NT, InterSymbol.Identifier(action));
        var A = Str.New();
        var B = Str.New();
        Generators.WordToByte(gen, A, NT, 2);
        Generators.WordToByte(gen, B, NT, 3);
        GrammarByteTextual(gen, A); // action (big end)
        GrammarByteTextual(gen, B); // action (little end)
        GrammarByte(gen, reverse ? 1 : 0);
    }

    private static void CloseGrammarLine(CodeGeneration gen)
    {
        var T = Str.New();
        Generators.Mangle(gen, T, Str.Literal("ENDIT_TOKEN"));
        GrammarByteTextual(gen, T);
    }

    public static InterSymbol? GetSymbol(CodeGeneration gen, InterTreeNode P, InterPair val)
    {
        if (!InterValuePairs.IsSymbolic(val)) return null;
        var S = InterValuePairs.ToSymbolAt(val, P);
        if (S is null) InternalErrorException.Raise("bad symbol in grammar token data", "inter/final-module/Chapter 2/Vanilla IF.w", 444);
        return S;
    }

    /// <summary>True if the verb grammar begins with the keyword <c>meta</c>.</summary>
    public static bool IsVerbMeta(InterTreeNode P)
    {
        var val = ConstantInstruction.ListEntry(P, 0);
        if (!InterValuePairs.IsSymbolic(val)) return false;
        var A = InterValuePairs.ToSymbolAt(val, P);
        return A is not null && Str.EqWideString(InterSymbol.Identifier(A), "VERB_DIRECTIVE_META");
    }

    // The grammar table is a byte array, so words are broken into 4 bytes.

    public static void GrammarByte(CodeGeneration gen, int N)
    {
        var NT = Str.New();
        gen.Module.Foundation.WriteTo(NT, "%d", N);
        GrammarByteTextual(gen, NT);
    }

    public static void GrammarWord(CodeGeneration gen, int N)
    {
        var NT = Str.New();
        gen.Module.Foundation.WriteTo(NT, "%d", N);
        GrammarWordTextual(gen, NT);
    }

    public static void GrammarWordTextual(CodeGeneration gen, TextStream? NT)
    {
        for (var b = 0; b < 4; b++)
        {
            var BT = Str.New();
            Generators.WordToByte(gen, BT, NT, b);
            GrammarByteTextual(gen, BT);
        }
    }

    public static void GrammarByteTextual(CodeGeneration gen, TextStream? NT) => gen.VerbGrammar.Add(Str.Duplicate(NT));

    /// <summary>
    /// Writes the <c>#grammar_table</c> of addresses of each command verb's grammar, then
    /// <c>#grammar_table_cont</c>, the grammars themselves, as Inform 6 does.
    /// </summary>
    public static void CompileVerbTable(CodeGeneration gen)
    {
        var f = gen.Module.Foundation;
        Generators.BeginArray(gen, Str.Literal("#grammar_table"), null, null, Generators.TableArrayFormat, -1, null);
        foreach (var dw in gen.Verbs)
        {
            var N = Str.New();
            f.WriteTo(N, "(");
            Generators.Mangle(gen, N, Str.Literal("#grammar_table_cont"));
            f.WriteTo(N, "+%d)", dw.GrammarTableOffset);
            Generators.ArrayEntry(gen, N, Generators.TableArrayFormat);
        }
        Generators.EndArray(gen, Generators.TableArrayFormat, -1, null);

        Generators.BeginArray(gen, Str.Literal("#grammar_table_cont"), null, null, Generators.ByteArrayFormat, -1, null);
        foreach (var entry in gen.VerbGrammar) Generators.ArrayEntry(gen, entry, Generators.ByteArrayFormat);
        Generators.EndArray(gen, Generators.ByteArrayFormat, -1, null);
    }
}
