// Ported from Inform 7, runtime module: Chapter 6/Inferences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public static partial class RTInferences
{
    public static void Index(CompilerModule cm, PackageRequest? pack, int hl, InferenceSubject? infs, int brief)
    {
        var OUT = Str.New();
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>()) RTProperties.SetIndexedAlreadyFlag(cm, prn, 0);
        for (var c = Certainty.CertainCe; c >= Certainty.ImpossibleCe; c--)
        {
            var cert = "Text only put here to stop gcc -O2 wrongly reporting an error";
            if (c == Certainty.UnknownCe) continue;
            switch (c)
            {
                case Certainty.CertainCe: cert = "Always"; break;
                case Certainty.LikelyCe: cert = "Usually"; break;
                case Certainty.UnlikelyCe: cert = "Usually not"; break;
                case Certainty.ImpossibleCe: cert = "Never"; break;
                case Certainty.InitiallyCe: cert = "Initially"; break;
            }
            IndexProvided(cm, OUT, infs, 1, c, cert, brief);
        }
        IndexProvided(cm, OUT, infs, 0, Certainty.LikelyCe, "Can have", brief);
        Hierarchy.ApplyMetadata(cm, pack, hl, OUT);
    }

    public static void IndexProvided(CompilerModule cm, TextStream? OUT, InferenceSubject? infs, int boolean, int c,
        string? cert, int brief)
    {
        var f = cm.Foundation;
        var first = true;
        foreach (var prn in f.Memory.LoopOver<Property>())
        {
            if (RTProperties.IsShownInIndex(cm, prn) == 0) continue;
            if (RTProperties.GetIndexedAlreadyFlag(cm, prn) != 0) continue;
            if (Properties.IsEitherOr(cm, prn) != boolean) continue;
            var state = PropertyInferences.HasOrCanHave(cm, infs, prn);
            if (state != c) continue;
            var inheritedState = PropertyInferences.HasOrCanHave(cm,
                InferenceSubjects.NarrowestBroaderSubject(cm, infs), prn);
            if (state == inheritedState && brief != 0) continue;
            if (first) { f.WriteTo(OUT, "<i>%s</i> ", cert); first = false; }
            else f.WriteTo(OUT, ", ");
            f.WriteTo(OUT, "%+W", prn.Name);
            RTProperties.SetIndexedAlreadyFlag(cm, prn, 1);
            if (Properties.IsEitherOr(cm, prn) != 0)
            {
                var prnbar = EitherOrProperties.GetNegation(cm, prn);
                if (prnbar is not null)
                {
                    f.WriteTo(OUT, " <i>not</i> %+W", prnbar.Name);
                    RTProperties.SetIndexedAlreadyFlag(cm, prnbar, 1);
                }
            }
            else
            {
                var K = ValueProperties.Kind(cm, prn);
                if (K is not null)
                {
                    f.WriteTo(OUT, " (<i>"); KindsTextual.Write(cm.Kinds, OUT, K); f.WriteTo(OUT, "</i>)");
                }
            }
        }
        if (!first)
        {
            f.WriteTo(OUT, ".");
            f.Html.Tag(OUT, "br");
        }
    }

    public static void IndexSpecific(CompilerModule cm, PackageRequest? pack, int hl, InferenceSubject? infs)
    {
        var f = cm.Foundation;
        var OUT = Str.New();
        var k = 0;
        foreach (var prn in f.Memory.LoopOver<Property>())
            if (RTProperties.IsShownInIndex(cm, prn) != 0)
                if (Properties.IsEitherOr(cm, prn) != 0)
                {
                    if (PropertyPermissions.Find(cm, infs, prn, 1) is not null)
                    {
                        ParseNode? P = null;
                        var S = PropertyInferences.EitherOrStateWithoutInheritance(cm, infs, prn, ref P);
                        var prnbar = EitherOrProperties.GetNegation(cm, prn);
                        if (prnbar is not null && S < 0) continue;
                        if (S != Certainty.UnknownCe)
                        {
                            k++;
                            if (k == 1) f.Html.OpenIndentedP(OUT, 1, "hanging");
                            else f.WriteTo(OUT, "; ");
                            if (S < 0) f.WriteTo(OUT, "not ");
                            f.WriteTo(OUT, "%+W", prn.Name);
                            if (P is not null) RTAdjectives.IndexLink(cm, OUT, Wordings.FirstWn(Node.GetText(P)));
                        }
                    }
                }
        if (k > 0) f.Html.Close(OUT, "p");
        foreach (var prn in f.Memory.LoopOver<Property>())
            if (RTProperties.IsShownInIndex(cm, prn) != 0)
                if (Properties.IsEitherOr(cm, prn) == 0)
                    if (PropertyPermissions.Find(cm, infs, prn, 1) is not null)
                    {
                        ParseNode? P = null;
                        var S = PropertyInferences.ValueAndWhereWithoutInheritance(cm, infs, prn, ref P);
                        if (S is not null && Wordings.Nonempty(Node.GetText(S)))
                        {
                            f.Html.OpenIndentedP(OUT, 1, "hanging");
                            f.WriteTo(OUT, "%+W: ", prn.Name);
                            f.Html.BeginSpan(OUT, Str.Literal("indexdullblue"));
                            f.WriteTo(OUT, "%+W", Node.GetText(S));
                            f.Html.EndSpan(OUT);
                            if (P is not null) RTAdjectives.IndexLink(cm, OUT, Wordings.FirstWn(Node.GetText(P)));
                            f.Html.Close(OUT, "p");
                        }
                    }
        Hierarchy.ApplyMetadata(cm, pack, hl, OUT);
    }

    public static void IndexEitherOr(CompilerModule cm, TextStream? OUT, Property? prn)
    {
        var f = cm.Foundation;
        var neg = EitherOrProperties.GetNegation(cm, prn);
        f.WriteTo(OUT, "either/or property");
        if (Properties.GetPermissions(cm, prn) is not null)
        {
            f.WriteTo(OUT, " of "); IndexPermissions(cm, OUT, prn);
        }
        else if (neg is not null && Properties.GetPermissions(cm, neg) is not null)
        {
            f.WriteTo(OUT, " of "); IndexPermissions(cm, OUT, neg);
        }
        if (neg is not null) f.WriteTo(OUT, ", opposite of </i>%+W<i>", neg.Name);
    }

    public static void IndexPermissions(CompilerModule cm, TextStream? OUT, Property? prn)
    {
        var f = cm.Foundation;
        for (int ac = 0, s = 1; s <= 2; s++)
        {
            var perms = Properties.GetPermissions(cm, prn);
            if (perms is null) continue;
            foreach (var pp in perms)
            {
                var W = InferenceSubjects.GetNameText(cm,
                    PropertyPermissions.GetSubject(cm, pp));
                if (Wordings.Nonempty(W))
                {
                    if (s == 1) ac++;
                    else
                    {
                        f.WriteTo(OUT, "</i>%+W<i>", W);
                        ac--;
                        if (ac == 1) f.WriteTo(OUT, " or ");
                        if (ac > 1) f.WriteTo(OUT, ", ");
                    }
                }
            }
        }
    }
}
