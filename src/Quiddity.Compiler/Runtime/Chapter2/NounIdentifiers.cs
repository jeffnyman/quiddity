// Ported from Inform 7, runtime module: Chapter 2/Noun Identifiers.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>name_compilation_data</c>.</summary>
public sealed class NameCompilationData
{
    public TextStream? NtIdentifier;
    public InterName? NtIname;
}

/// <summary>The identifiers and inames of nouns (upstream's <c>NounIdentifiers::</c>).</summary>
public static partial class NounIdentifiers
{
    private static NameCompilationData Data(Noun t) => (NameCompilationData)t.CompilationData!;

    public static void InitialiseNounCompilation(CompilerModule cm, Noun? t)
    {
        if (t is null) { InternalErrorException.Raise("no noun", "inform7/runtime-module/Chapter 2/Noun Identifiers.w", 18); return; }
        t.CompilationData = new NameCompilationData { NtIdentifier = Str.New(), NtIname = null };
    }

    public static TextStream? Identifier(CompilerModule cm, Noun? t)
    {
        if (t is null) return Str.Literal("nothing");
        return Data(t).NtIdentifier;
    }

    public static int InameSet(CompilerModule cm, Noun? t)
    {
        if (t is null) return 0;
        if (Data(t).NtIname is null) return 0;
        return 1;
    }

    public static void SetIname(CompilerModule cm, Noun? t, InterName? iname)
    {
        var d = Data(t!);
        if (d.NtIname is null) d.NtIname = iname;
    }

    public static InterName? Iname(CompilerModule cm, Noun? t)
    {
        if (t is null) return null;
        if (Data(t).NtIname is null) InternalErrorException.Raise("no iname for noun", "inform7/runtime-module/Chapter 2/Noun Identifiers.w", 46);
        return Data(t).NtIname;
    }

    public static void NounSetTranslation(CompilerModule cm, Noun? t, TextStream? @new)
    {
        var d = Data(t!);
        if (d.NtIname is null) InternalErrorException.Raise("no instance iname yet", "inform7/runtime-module/Chapter 2/Noun Identifiers.w", 59);
        var ident = d.NtIdentifier;
        Str.Clear(ident);
        Str.Copy(ident, @new);
        if (Str.GetFirstChar(ident) == '"') Str.DeleteFirstCharacter(ident);
        if (Str.GetLastChar(ident) == '"') Str.DeleteLastCharacter(ident);
        var iname = d.NtIname;
        if (iname is not null)
        {
            InterNames.SetTranslation(iname, ident);
            InterNames.ClearFlag(iname, InterSymbol.MakeNameUniqueIsymf);
            Hierarchy.MakeAvailable(cm, iname);
        }
    }
}
