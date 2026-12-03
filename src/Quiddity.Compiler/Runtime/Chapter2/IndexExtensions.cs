// Ported from Inform 7, runtime module: Chapter 2/Index Extensions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// Documenting, for the extensions index, the kinds, objects, values, actions, verbs,
/// adjectives, properties and use options which an extension creates
/// (upstream's <c>IndexExtensions::</c>).
/// </summary>
public static partial class IndexExtensions
{
    public static void DocumentInDetail(CompilerModule cm, TextStream? OUT, InformExtension? E)
    {
        var f = cm.Foundation;
        var lexer = cm.Words.Lexer;
        var file = E!.ReadIntoFile;
        int kc;

        kc = 0;
        foreach (var K in Quiddity.Kinds.Kinds.LoopOverBaseKinds(cm.Kinds))
        {
            var S = KindsBehaviour.GetCreatingSentence(K);
            if (S is not null)
            {
                if (lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(S))) == file)
                {
                    var W = KindsBehaviour.GetName(cm.Kinds, K, false);
                    kc = DocumentHeadword(cm, OUT, kc, E, "Kinds", Str.Literal("kind"), W);
                    var super = Latticework.Super(cm.Kinds, K);
                    if (super is not null)
                    {
                        W = KindsBehaviour.GetName(cm.Kinds, super, false);
                        if (Wordings.Nonempty(W)) f.WriteTo(OUT, " (a kind of %+W)", W);
                    }
                }
            }
        }
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
        {
            if (Instances.OfKind(cm, I, cm.Kinds.KObject) == 0) continue;
            var OW = Instances.GetName(cm, I, 0);
            if (Instances.GetCreatingSentence(cm, I) is not null && Wordings.Nonempty(OW))
            {
                if (lexer.FileOfOrigin(
                        Wordings.FirstWn(Node.GetText(Instances.GetCreatingSentence(cm, I)))) == file)
                {
                    var nameOfItsKind = Str.New();
                    var k = Instances.ToKind(cm, I);
                    var W = KindsBehaviour.GetName(cm.Kinds, k, false);
                    f.WriteTo(nameOfItsKind, "%+W", W);
                    kc = DocumentHeadword(cm, OUT, kc, E, "Physical creations", nameOfItsKind, OW);
                    f.WriteTo(OUT, " (a %S)", nameOfItsKind);
                }
            }
        }
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var q in cm.Foundation.Memory.LoopOver<NonlocalVariable>())
            if (Wordings.FirstWn(q.Name) >= 0 &&
                NonlocalVariables.IsGlobal(cm, q) != 0 &&
                lexer.FileOfOrigin(Wordings.FirstWn(q.Name)) == file &&
                Headings.Indexed(Headings.OfWording(cm.Supervisor, q.Name)))
            {
                if (cm.Words.Preform.ParseNtAgainstWordRange(
                        cm.Runtime.Nonterminals.ValueUnderstoodVariableName, q.Name) == 0)
                    kc = DocumentHeadword(cm, OUT, kc, E, "Values that vary", Str.Literal("value"), q.Name);
            }
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var q in cm.Foundation.Memory.LoopOver<Instance>())
        {
            if (KindsBehaviour.IsAnEnumeration(cm.Kinds, Instances.ToKind(cm, q)))
            {
                var NW = Instances.GetName(cm, q, 0);
                if (Wordings.Nonempty(NW) && lexer.FileOfOrigin(Wordings.FirstWn(NW)) == file)
                    kc = DocumentHeadword(cm, OUT, kc, E, "Values", Str.Literal("value"), NW);
            }
        }
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var nap in cm.Foundation.Memory.LoopOver<NamedActionPattern>())
            if (lexer.FileOfOrigin(Wordings.FirstWn(nap.TextOfDeclaration)) == file)
                kc = DocumentHeadword(cm, OUT, kc, E, "Kinds of action", Str.Literal("kind of action"),
                    nap.TextOfDeclaration);
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var an in cm.Foundation.Memory.LoopOver<ActionName>())
            if (lexer.FileOfOrigin(Wordings.FirstWn(ActionNameNames.Tensed(cm, an, Lcon.IsTense))) == file)
                kc = DocumentHeadword(cm, OUT, kc, E, "Actions", Str.Literal("action"),
                    ActionNameNames.Tensed(cm, an, Lcon.IsTense));
        if (kc != 0) f.Html.Close(OUT, "p");

        var verbCount = 0;
        foreach (var vc in cm.Foundation.Memory.LoopOver<VerbConjugation>())
        {
            var data = (VerbConjugationCompilationData?)vc.CompilationData;
            var wn = Wordings.FirstWn(Node.GetText(data?.WhereVcCreated));
            if (wn >= 0 && lexer.FileOfOrigin(wn) == file)
            {
                var entryText = Str.New();
                f.WriteTo(entryText, "%A", vc.Infinitive);
                if (verbCount++ == 0) { f.Html.Open(OUT, "p"); f.WriteTo(OUT, "Verbs: "); }
                else f.WriteTo(OUT, ", ");
                f.WriteTo(OUT, "to <b>%S</b>", entryText);
            }
        }
        if (verbCount > 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var adj in cm.Foundation.Memory.LoopOver<Adjective>())
        {
            var W = Adjectives.GetNominativeSingular(cm.Linguistics, adj);
            if (Wordings.Nonempty(W) && lexer.FileOfOrigin(Wordings.FirstWn(W)) == file)
                kc = DocumentHeadword(cm, OUT, kc, E, "Adjectives", Str.Literal("adjective"), W);
        }
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (Wordings.Nonempty(prn.Name) &&
                RTProperties.IsShownInIndex(cm, prn) != 0 &&
                lexer.FileOfOrigin(Wordings.FirstWn(prn.Name)) == file)
                kc = DocumentHeadword(cm, OUT, kc, E, "Properties", Str.Literal("property"), prn.Name);
        if (kc != 0) f.Html.Close(OUT, "p");

        kc = 0;
        foreach (var uo in cm.Foundation.Memory.LoopOver<UseOption>())
            if (Wordings.FirstWn(uo.Name) >= 0 &&
                lexer.FileOfOrigin(Wordings.FirstWn(uo.Name)) == file)
                kc = DocumentHeadword(cm, OUT, kc, E, "Use options", Str.Literal("use option"), uo.Name);
        if (kc != 0) f.Html.Close(OUT, "p");
    }

    public static int DocumentHeadword(CompilerModule cm, TextStream? OUT, int kc, InformExtension? E, string? parHeading,
        TextStream? category, Wording W)
    {
        var f = cm.Foundation;
        if (kc++ == 0) { f.Html.Open(OUT, "p"); f.WriteTo(OUT, "%s: ", parHeading); }
        else f.WriteTo(OUT, ", ");
        f.WriteTo(OUT, "<b>%+W</b>", W);
        return kc;
    }
}
