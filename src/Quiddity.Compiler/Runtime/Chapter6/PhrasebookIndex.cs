// Ported from Inform 7, runtime module: Chapter 6/Phrasebook Index.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeNonterminals
{
    private int HeadingWithParenthesisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int HeadingNameHyphenatedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 3; break;
            case 1: x = 2; break;
            case 2: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class RTPhrasebook
{
    public static void CompileEntries(CompilerModule cm)
    {
        var f = cm.Foundation;
        var s = cm.Supervisor;
        var nts = cm.Runtime.Nonterminals;
        var preform = cm.Words.Preform;
        PackageRequest? lastSuperHeadingPackage = null;
        InformExtension? lastExtensionNamed = null;
        for (int division = 0, N = f.Memory.NumberCreated<InformExtension>(); division <= N; division++)
        {
            Heading? lastHeadingNamed = null;
            PackageRequest? lastHeadingPackage = null;
            var noSubdivisionYet = true;
            var CLW = Wordings.EmptyWording;
            IdBody? runBegin = null;
            foreach (var id in f.Memory.LoopOver<ImperativeDefn>())
            {
                if (ImperativeDefinitionFamilies.IncludeInPhrasebookIndex(cm, id) != 0)
                {
                    var idb = id.BodyOfDefn!;
                    var thisHeading =
                        Headings.OfWording(s, Node.GetText(ImperativeDefinitions.BodyAt(cm, idb)));
                    if (!Headings.Indexed(thisHeading)) continue;
                    var thisExtension = Headings.GetExtensionContaining(thisHeading);
                    if (division == N)
                    {
                        // skip phrase unless it's in the source text
                        if (thisExtension is not null) continue;
                    }
                    else
                    {
                        // skip phrase unless it's defined in the extension
                        if (thisExtension is null || thisExtension.AllocationId != division) continue;
                    }
                    if (lastExtensionNamed != thisExtension)
                    {
                        // Mark a new super-heading in the Phrasebook
                        if (thisExtension is null)
                        {
                            lastSuperHeadingPackage =
                                Hierarchy.CompletionPackage(cm, RuntimeModule.PhrasebookSuperHeadingHap);
                            Hierarchy.ApplyMetadata(cm, lastSuperHeadingPackage,
                                RuntimeModule.PhrasebookSuperHeadingTextMdHl, Str.Literal("Defined in the source"));
                        }
                        else if (Quiddity.Supervisor.Extensions.IsStandard(thisExtension))
                        {
                            var credit = Str.New();
                            f.WriteTo(credit, "From the extension ");
                            Quiddity.Supervisor.Extensions.WriteNameToFile(thisExtension, credit);
                            lastSuperHeadingPackage =
                                Hierarchy.CompletionPackage(cm, RuntimeModule.PhrasebookSuperHeadingHap);
                            Hierarchy.ApplyMetadata(cm, lastSuperHeadingPackage,
                                RuntimeModule.PhrasebookSuperHeadingTextMdHl, credit);
                        }
                        else
                        {
                            var credit = Str.New();
                            f.WriteTo(credit, "From the extension ");
                            Quiddity.Supervisor.Extensions.WriteNameToFile(thisExtension, credit);
                            f.WriteTo(credit, " by ");
                            Quiddity.Supervisor.Extensions.WriteAuthorToFile(thisExtension, credit);
                            lastSuperHeadingPackage =
                                Hierarchy.CompletionPackage(cm, RuntimeModule.PhrasebookSuperHeadingHap);
                            Hierarchy.ApplyMetadata(cm, lastSuperHeadingPackage,
                                RuntimeModule.PhrasebookSuperHeadingTextMdHl, credit);
                        }
                        noSubdivisionYet = true;
                        lastHeadingPackage = null;
                        lastHeadingNamed = null;
                    }
                    if (lastHeadingPackage is null || thisHeading != lastHeadingNamed)
                    {
                        // Mark a new heading in the Phrasebook
                        var HW = Headings.GetText(thisHeading);
                        if (Wordings.Nonempty(HW))
                        {
                            // Set HW to just the name part of the heading
                            if (preform.ParseNtAgainstWordRange(nts.HeadingWithParenthesis, HW) != 0)
                                HW = nts.HeadingWithParenthesis.GetRW(1);
                            if (Quiddity.Supervisor.Extensions.IsStandard(thisExtension))
                            {
                                // Mark a subdivision in the Phrasebook
                                preform.ParseNtAgainstWordRange(nts.HeadingNameHyphenated, HW);
                                var mrr = cm.Words.Nonterminals.MostRecentResult;
                                if (mrr == 3)
                                {
                                    var C = nts.HeadingNameHyphenated.GetRW(2);
                                    if (Wordings.Empty(CLW) || !cm.Words.Wordings.Match(C, CLW))
                                    {
                                        CLW = C;
                                        lastHeadingPackage =
                                            Hierarchy.PackageWithin(cm, RuntimeModule.PhrasebookHeadingHap, lastSuperHeadingPackage);
                                        Hierarchy.ApplyMetadataFromRawWording(cm, lastHeadingPackage,
                                            RuntimeModule.PhrasebookHeadingTextMdHl, C);
                                        noSubdivisionYet = true;
                                    }
                                    HW = nts.HeadingNameHyphenated.GetRW(3);
                                }
                                else if (mrr == 2)
                                {
                                    HW = nts.HeadingNameHyphenated.GetRW(2);
                                }
                                else if (mrr == 1)
                                {
                                    HW = nts.HeadingNameHyphenated.GetRW(1);
                                }
                            }
                        }
                        var SUBH = Str.New();
                        if (Wordings.Nonempty(HW)) f.WriteTo(SUBH, "%+W", HW);
                        else f.WriteTo(SUBH, "Miscellaneous");
                        lastHeadingPackage =
                            Hierarchy.PackageWithin(cm, RuntimeModule.PhrasebookHeadingHap, lastSuperHeadingPackage);
                        Hierarchy.ApplyMetadata(cm, lastHeadingPackage,
                            RuntimeModule.PhrasebookHeadingTextMdHl, SUBH);
                        noSubdivisionYet = false;
                    }
                    lastHeadingNamed = thisHeading;
                    lastExtensionNamed = thisExtension;
                    {
                        // Index a Phrasebook entry
                        var OUT = Str.New();
                        IdBody? idb2 = idb, runEnd = idb;
                        if (PhSameDoc(cm, idb, runBegin) == 0) runBegin = idb;
                        while (idb2 is not null && PhSameDoc(cm, idb, idb2) != 0)
                        {
                            runEnd = idb2; idb2 = Memory.Next(idb2);
                        }
                        f.Html.OpenWith(OUT, "p", "class=\"tightin2\"");
                        if (runBegin == idb) ExtraLink(f, OUT, runEnd.AllocationId);
                        else NoextraLink(f, OUT);
                        IndexTypeData(cm, OUT, idb.TypeData, idb);
                        if (IDTypeData.Deprecated(cm, idb.TypeData) != 0)
                            DeprecationIcon(f, OUT, runBegin!.AllocationId);
                        RTAdjectives.IndexLink(cm, OUT, Wordings.FirstWn(Node.GetText(ImperativeDefinitions.BodyAt(cm, idb))));
                        f.Html.Close(OUT, "p");
                        if (runEnd == idb)
                        {
                            ExtraDivOpen(f, OUT, idb.AllocationId, 3, Str.Literal("indexmorebox"));
                            WriteRevealBox(cm, OUT, runBegin!.TypeData, runBegin);
                            ExtraDivClose(f, OUT, Str.Literal("indexmorebox"));
                        }
                        var entry =
                            Hierarchy.PackageWithin(cm, RuntimeModule.PhrasebookEntryHap, lastHeadingPackage);
                        Hierarchy.ApplyMetadata(cm, entry, RuntimeModule.PhrasebookEntryTextMdHl, OUT);
                    }
                }
            }
            _ = noSubdivisionYet;
        }
    }

    // Upstream's IndexUtilities::extra_link and the like, as the index module writes them.
    private static void ExtraLink(FoundationModule f, TextStream? OUT, int id)
    {
        f.Html.OpenWith(OUT, "a",
            "href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
        f.Html.TagWith(OUT, "img", "border=0 id=\"plus%d\" src=inform:/doc_images/extra.png", id);
        f.Html.Close(OUT, "a");
        f.WriteTo(OUT, "&nbsp;");
    }

    private static void NoextraLink(FoundationModule f, TextStream? OUT)
    {
        f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/noextra.png");
        f.WriteTo(OUT, "&nbsp;");
    }

    private static void ExtraDivOpen(FoundationModule f, TextStream? OUT, int id, int indent, TextStream? colour)
    {
        f.Html.OpenWith(OUT, "div", "id=\"extra%d\" style=\"display: none;\"", id);
        f.Html.OpenIndentedP(OUT, indent, "");
        f.Html.OpenColouredBox(OUT, colour, Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
    }

    private static void ExtraDivClose(FoundationModule f, TextStream? OUT, TextStream? colour)
    {
        f.Html.CloseColouredBox(OUT, colour, Quiddity.Foundation.Html.RoundBoxTop + Quiddity.Foundation.Html.RoundBoxBottom);
        f.Html.Close(OUT, "p");
        f.Html.Close(OUT, "div");
    }

    private static void DeprecationIcon(FoundationModule f, TextStream? OUT, int id)
    {
        f.Html.OpenWith(OUT, "a",
            "href=\"#\" onclick=\"showExtra('extra%d', 'plus%d'); return false;\"", id, id);
        f.Html.TagWith(OUT, "img", "border=0 src=inform:/doc_images/deprecated.png");
        f.Html.Close(OUT, "a");
        f.WriteTo(OUT, "&nbsp;");
    }

    public static int PhSameDoc(CompilerModule cm, IdBody? p1, IdBody? p2)
    {
        if (p1 is null || p2 is null ||
            Wordings.Empty(ToPhraseFamily.DocRef(cm, p1.HeadOfDefn)) ||
            Wordings.Empty(ToPhraseFamily.DocRef(cm, p2.HeadOfDefn)))
            return 0;
        if (cm.Words.Wordings.Match(ToPhraseFamily.DocRef(cm, p1.HeadOfDefn), ToPhraseFamily.DocRef(cm, p2.HeadOfDefn)))
            return 1;
        return 0;
    }

    public static void IndexDefinitionArea(CompilerModule cm, TextStream? OUT, Wording W, int showIfUnhyphenated)
    {
        var f = cm.Foundation;
        var nt = cm.Runtime.Nonterminals.HeadingNameHyphenated;
        cm.Words.Preform.ParseNtAgainstWordRange(nt, W);
        var mrr = cm.Words.Nonterminals.MostRecentResult;
        if (mrr == 1 && showIfUnhyphenated == 0) return;
        switch (mrr)
        {
            case 1:
                {
                    var C = nt.GetRW(1);
                    f.WriteTo(OUT, "%+W", C); break;
                }
            case 2:
                {
                    var C = nt.GetRW(2);
                    f.WriteTo(OUT, "%+W", C); break;
                }
            case 3:
                {
                    var C = nt.GetRW(2);
                    var D = nt.GetRW(3);
                    f.WriteTo(OUT, "%+W - %+W", C, D);
                    break;
                }
        }
    }

    public static void IndexTypeData(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, IdBody? idb)
    {
        var f = cm.Foundation;
        if (idtd!.MannerOfReturn == AssertionsModule.DecidesConditionMor)
            f.WriteTo(OUT, "<i>if</i> ");
        ImperativeDefinitions.WriteHTMLRepresentation(cm, OUT, idb, AssertionsModule.IndexPhraseFormat);
        if (idtd.ReturnKind is null)
        {
            if (idtd.MannerOfReturn == AssertionsModule.DecidesConditionMor) f.WriteTo(OUT, "<i>:</i>");
        }
        else
        {
            f.WriteTo(OUT, " ... <i>");
            if (!KindsBehaviour.Definite(cm.Kinds, idtd.ReturnKind)) f.WriteTo(OUT, "value");
            else KindsTextual.Write(cm.Kinds, OUT, idtd.ReturnKind);
            f.WriteTo(OUT, "</i>");
            var W = ToPhraseFamily.GetEquationForm(cm, idb!.HeadOfDefn);
            if (Wordings.Nonempty(W))
            {
                f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<i>y</i>&nbsp;=&nbsp;<b>%+W</b>(<i>x</i>)", W);
            }
        }
    }

    public static void WriteRevealBox(CompilerModule cm, TextStream? OUT, IdTypeData? idtd, IdBody? idb)
    {
        var f = cm.Foundation;
        var html = cm.Html;
        f.Html.Open(OUT, "p");
        {
            // Present a paste button containing the text of the phrase
            var TEMP = Str.New();
            ImperativeDefinitions.WriteHTMLRepresentation(cm, TEMP, idb, AssertionsModule.PastePhraseFormat);
            html.PasteButtons.PasteText(OUT, TEMP);
            f.WriteTo(OUT, "&nbsp;");
        }
        IndexTypeData(cm, OUT, idtd, idb);
        IndexPhraseOptions(cm, OUT, idb!.TypeData.OptionsData);
        if (Wordings.Nonempty(ToPhraseFamily.DocRef(cm, idb.HeadOfDefn)))
        {
            // Quote from and reference to the documentation, where possible
            f.Html.Close(OUT, "p");
            var pds = Str.New();
            f.WriteTo(pds, "%+W", Wordings.OneWord(Wordings.FirstWn(ToPhraseFamily.DocRef(cm, idb.HeadOfDefn))));
            html.DocReferences.DocFragment(OUT, pds);
            f.Html.Open(OUT, "p"); f.WriteTo(OUT, "<b>See</b> ");
            html.DocReferences.FullyLink(OUT, pds);
        }
        {
            // Present an equation usage of the phrase, if any
            var W = ToPhraseFamily.GetEquationForm(cm, idb.HeadOfDefn);
            if (Wordings.Nonempty(W))
            {
                f.Html.Close(OUT, "p");
                f.Html.Open(OUT, "p");
                f.WriteTo(OUT, "<b>In equations:</b> write as ");
                html.PasteButtons.PasteW(OUT, W);
                f.WriteTo(OUT, "&nbsp;%+W()", W);
            }
        }
        {
            // Present the name of the phrase regarded as a value, if any
            var CW = ToPhraseFamily.ConstantName(cm, idb.HeadOfDefn);
            if (Wordings.Nonempty(CW))
            {
                f.Html.Close(OUT, "p");
                f.Html.Open(OUT, "p");
                f.WriteTo(OUT, "<b>Name:</b> ");
                html.PasteButtons.PasteW(OUT, CW);
                f.WriteTo(OUT, "&nbsp;%+W", CW);
            }
        }
        if (IDTypeData.IsASayPhrase(cm, idb) == 0)
        {
            // Present the kind of the phrase
            f.Html.Close(OUT, "p");
            f.Html.Open(OUT, "p");
            f.WriteTo(OUT, "<b>Kind:</b> ");
            KindsTextual.Write(cm.Kinds, OUT, IDTypeData.Kind(cm, idtd));
        }
        f.Html.Close(OUT, "p");
        if (IDTypeData.Deprecated(cm, idb.TypeData) != 0)
        {
            // Present a warning about deprecation, where applicable
            f.Html.Open(OUT, "p");
            f.WriteTo(OUT, "<b>Warning:</b> ");
            f.WriteTo(OUT, "This phrase is now deprecated! It will probably be withdrawn in " +
                "future builds of Inform, and even the present build will reject it " +
                "if the 'Use no deprecated features' option is set. If you're using " +
                "it now, try following the documentation link above for advice on " +
                "what to write instead.");
            f.Html.Close(OUT, "p");
        }
    }

    public static void IndexPhraseOptions(CompilerModule cm, TextStream? OUT, IdOptionsData? phod)
    {
        var f = cm.Foundation;
        for (var i = 0; i < phod!.NoOptionsPermitted; i++)
        {
            var po = phod.OptionsPermitted[i];
            f.WriteTo(OUT, "&nbsp;&nbsp;&nbsp;&nbsp;");
            if (i == 0)
            {
                f.Html.Tag(OUT, "br");
                f.WriteTo(OUT, "<i>optionally</i> ");
            }
            else if (i == phod.NoOptionsPermitted - 1)
            {
                if (phod.MultipleOptionsPermitted != 0) f.WriteTo(OUT, "<i>and/or</i> ");
                else f.WriteTo(OUT, "<i>or</i> ");
            }
            cm.Html.PasteButtons.PasteW(OUT, po!.Name);
            f.WriteTo(OUT, "&nbsp;%+W", po.Name);
            if (i < phod.NoOptionsPermitted - 1)
            {
                f.WriteTo(OUT, ",");
                f.Html.Tag(OUT, "br");
            }
            f.WriteTo(OUT, "\n");
        }
    }
}
