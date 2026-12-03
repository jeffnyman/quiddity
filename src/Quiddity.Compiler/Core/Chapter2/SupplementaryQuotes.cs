// Ported from Inform 7, core module: Chapter 2/Supplementary Quotes.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Core;

/// <summary>
/// Upstream's <c>Problems::quote_*</c> functions for the compiler's own structures,
/// which the core module adds to those of the problems module.
/// </summary>
public static partial class CoreProblems
{
    private static void Quote(CompilerModule cm, int t, object? p, Action<CompilerModule, TextStream?, object?> expand) =>
        Pb.ProblemQuote(cm.Problems, t, p, (OUT, v) => expand(cm, OUT, v));

    public static void QuoteSpec(CompilerModule cm, int t, ParseNode? p) => Quote(cm, t, p, ExpandSpec);

    public static void ExpandSpec(CompilerModule cm, TextStream? OUT, object? p) =>
        Specifications.WriteOutInEnglish(cm, OUT, (ParseNode?)p);

    public static void QuoteRelation(CompilerModule cm, int t, BinaryPredicate? p) => Quote(cm, t, p, ExpandRelation);

    public static void ExpandRelation(CompilerModule cm, TextStream? OUT, object? p) =>
        BinaryPredicateFamilies.DescribeForProblems(cm.Calculus, OUT, (BinaryPredicate)p!);

    public static void QuotePhrase(CompilerModule cm, int t, IdBody? p) => Quote(cm, t, p, ExpandPhrase);

    public static void ExpandPhrase(CompilerModule cm, TextStream? OUT, object? p) =>
        ImperativeDefinitions.WriteHTMLRepresentation(cm, OUT, (IdBody?)p, AssertionsModule.IndexPhraseFormat);

    public static void QuoteExtension(CompilerModule cm, int t, InformExtension? p) => Quote(cm, t, p, ExpandExtension);

    public static void ExpandExtension(CompilerModule cm, TextStream? OUT, object? p) =>
        Extensions.Write(cm.Foundation, OUT, (InformExtension?)p);

    public static void QuoteCopy(CompilerModule cm, int t, InbuildCopy? p) => Quote(cm, t, p, ExpandCopy);

    public static void ExpandCopy(CompilerModule cm, TextStream? OUT, object? p) => Copies.WriteCopy(OUT, (InbuildCopy)p!);

    public static void QuoteWork(CompilerModule cm, int t, InbuildWork? p) => Quote(cm, t, p, ExpandWork);

    public static void ExpandWork(CompilerModule cm, TextStream? OUT, object? p) => Works.Write(OUT, (InbuildWork)p!);

    public static void QuoteObject(CompilerModule cm, int t, Instance? p) => Quote(cm, t, p, ExpandObject);

    public static void ExpandObject(CompilerModule cm, TextStream? OUT, object? p)
    {
        var I = (Instance?)p;
        if (I is null) return;
        var W = Instances.GetName(cm, I, 0);
        if (Wordings.Nonempty(W))
        {
            Pb.ExpandTextWithinReason(cm.Problems, OUT, W);
        }
        else
        {
            cm.Foundation.WriteTo(OUT, "nameless ");
            var k = Instances.ToKind(cm, I);
            var KW = KindsBehaviour.GetName(cm.Kinds, k, false);
            if (Wordings.Nonempty(KW)) Pb.ExpandTextWithinReason(cm.Problems, OUT, KW);
            else cm.Foundation.WriteTo(OUT, "thing");
            var from = Instances.GetCreatingSentence(cm, I);
            if (from is not null)
            {
                cm.Foundation.WriteTo(OUT, " created in the sentence ");
                Pb.AppendSource(cm.Problems, Node.GetText(from));
            }
        }
    }

    public static void QuoteSubject(CompilerModule cm, int t, InferenceSubject? infs)
    {
        if (infs is null)
        {
            Pb.QuoteText(cm.Problems, t, "something");
            return;
        }
        var W = InferenceSubjects.GetNameText(cm, infs);
        if (Wordings.Nonempty(W))
        {
            Pb.QuoteWording(cm.Problems, t, W);
            return;
        }
        var I = InstanceSubjects.ToObjectInstance(cm, infs);
        if (I is not null)
        {
            QuoteObject(cm, t, I);
            return;
        }
        Pb.QuoteText(cm.Problems, t, "something nameless");
    }

    public static void QuoteInvocation(CompilerModule cm, int t, ParseNode? p) => Quote(cm, t, p, ExpandInvocation);

    public static void ExpandInvocation(CompilerModule cm, TextStream? OUT, object? p) =>
        IDTypeData.InvWriteHTMLRepresentation(cm, OUT, (ParseNode?)p);

    public static void QuoteExtensionId(CompilerModule cm, int t, InbuildWork? p) => Quote(cm, t, p, ExpandExtensionId);

    public static void ExpandExtensionId(CompilerModule cm, TextStream? OUT, object? p) =>
        Works.WriteToHtmlFile(cm.Foundation, OUT, (InbuildWork)p!, false);

    public static void QuoteProperty(CompilerModule cm, int t, Property? p) => Pb.QuoteWording(cm.Problems, t, p!.Name);

    public static void QuoteTable(CompilerModule cm, int t, Table? tab) =>
        Pb.QuoteSource(cm.Problems, t, Tables.GetHeadline(cm, tab));

    public static void QuoteKind(CompilerModule cm, int t, Kind? K)
    {
        var km = cm.Kinds;
        if (K is null || Quiddity.Kinds.Kinds.Eq(K, km.KNil)) Pb.QuoteText(cm.Problems, t, "nothing");
        else if (Quiddity.Kinds.Kinds.Eq(K, km.KVoid)) Pb.QuoteText(cm.Problems, t, "nothing");
        else Quote(cm, t, K, ExpandKind);
    }

    public static void ExpandKind(CompilerModule cm, TextStream? OUT, object? p) =>
        KindsTextual.WriteArticled(cm.Kinds, OUT, (Kind?)p);

    public static void QuoteKindOf(CompilerModule cm, int t, ParseNode? spec)
    {
        if (Rvalues.IsObject(cm, spec) != 0)
        {
            if (Annotations.ReadInt(spec, CoreModule.SelfObjectAnnot) != 0)
            {
                Pb.QuoteText(cm.Problems, t, "implicit object");
                return;
            }
            else if (Annotations.ReadInt(spec, CoreModule.NothingObjectAnnot) != 0)
            {
                Pb.QuoteText(cm.Problems, t, "the 'nothing' non-object");
                return;
            }
            else
            {
                var I = Rvalues.ToInstance(cm, spec);
                QuoteKind(cm, t, Instances.ToKind(cm, I));
                return;
            }
        }
        var K = Specifications.ToKind(cm, spec);
        if (K is not null) QuoteKind(cm, t, K);
        else QuoteSpec(cm, t, spec);
    }
}
