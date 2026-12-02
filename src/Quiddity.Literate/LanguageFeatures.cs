// Ported from inweb, literate module: Chapter 3/Programming Languages.w (adding a language's features)
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Literate;

public sealed partial class Languages
{
    /// <summary>
    /// Gives a newly declared language its methods: C-like features if it is C-like, InC
    /// features if it is InC, and then ACME fallbacks for anything still missing.
    /// </summary>
    partial void AddLanguageFeatures(ProgrammingLanguage pl)
    {
        if (pl.CLike) lit.CLike.MakeCLike(pl);
        if (Str.Eq(pl.LanguageName, Str.Literal("InC"))) lit.InCSupport.AddFeatures(pl);
        lit.Acme.AddFallbacks(pl);
    }
}
