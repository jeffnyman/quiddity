// Ported from Inform 7, inbuild/supervisor-module: Chapter 6/Headings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// The heading tree of a syntax tree (upstream's <c>heading_tree</c>), rooted at a
/// pseudo-heading of level -1.
/// </summary>
public sealed class HeadingTree
{
    public ParseNodeTree OwningSyntaxTree { get; internal set; } = null!;

    public Heading HeadingRoot { get; } = new();

    public bool AssembledAtLeastOnce { get; internal set; }

    internal int[] LastIndentationAboveLevel { get; } = new int[Headings.NoHeadingLevels];

    /// <summary>Every heading but the root, in sequence order.</summary>
    public List<Heading> Subordinates { get; } = [];

    /// <summary>Whether the tree failed verification.</summary>
    public bool Damaged { get; internal set; }
}

/// <summary>
/// A heading in the source text (upstream's <c>heading</c>): created through the
/// object registry, since upstream loops over headings in creation order and writes
/// their allocation IDs.
/// </summary>
public sealed class Heading : Allocated
{
    public HeadingTree? OwningTree { get; internal set; }

    /// <summary>The HEADING node declaring this, if any: file starts are undeclared.</summary>
    public ParseNode? SentenceDeclaring { get; internal set; }

    /// <summary>Where the first word under this heading is.</summary>
    public SourceLocation StartLocation { get; internal set; }

    /// <summary>0 for an implied heading, 1 for Volume (highest) to 5 for Section (lowest).</summary>
    public int Level { get; internal set; }

    /// <summary>The depth in a hierarchical listing.</summary>
    public int Indentation { get; internal set; }

    /// <summary>Whether definitions made under this heading are indexed.</summary>
    public bool IndexDefinitionsMadeUnderThis { get; internal set; }

    /// <summary>Whether to include this material in a release (1), not to (0), or either (<see cref="Headings.NotApplicable"/>).</summary>
    public int ForRelease { get; internal set; }

    /// <summary>If set, the material is simply ignored.</summary>
    public bool OmitMaterial { get; internal set; }

    /// <summary>1 to use the material only with an extension, 0 only without it, or <see cref="Headings.NotApplicable"/>.</summary>
    public int UseWithOrWithout { get; internal set; }

    /// <summary>Whether the material holds dialogue, in its own format.</summary>
    public bool HoldsDialogue { get; internal set; }

    /// <summary>The extension in "for use with ... by ...", and so on.</summary>
    public InbuildWork? ForUseWith { get; internal set; }

    /// <summary>The heading text in "in place of ... in ... by ...".</summary>
    public Wording InPlaceOfText { get; internal set; }

    /// <summary>The text once provisos have been stripped away.</summary>
    public Wording HeadingText { get; internal set; }

    /// <summary>The file in "see ...".</summary>
    public Wording ExternalFile { get; internal set; }

    public SourceFile? ExternalFileRead { get; internal set; }

    public bool ExternalFileLoaded { get; internal set; }

    /// <summary>Tagged names defined under this (upstream's <c>noun *list_of_contents</c>), for the linguistics module.</summary>
    public object? ListOfContents { get; set; }

    public object? LastInListOfContents { get; set; }

    public Heading? ParentHeading { get; internal set; }

    public Heading? ChildHeading { get; internal set; }

    public Heading? NextHeading { get; internal set; }

    public bool OmitFromTree { get; internal set; }

    /// <summary>The core module's data for compiling the heading (upstream's <c>compilation_data</c>, under <c>#ifdef CORE_MODULE</c>).</summary>
    public object? CompilationData { get; set; }
}

public sealed partial class SupervisorModule
{
    /// <summary>The work of the extension named in the heading being parsed (upstream's <c>work_identified</c>).</summary>
    internal InbuildWork? WorkIdentified { get; set; }

    /// <summary>
    /// Hook for the core module: makes the data for compiling a heading (upstream's
    /// <c>CompletionModule::new_compilation_data</c>, under <c>#ifdef CORE_MODULE</c>).
    /// </summary>
    public Func<Heading, object?>? NewHeadingCompilationData { get; set; }

    /// <summary>
    /// Hook for the core module: issues problem messages for the errors attached to a
    /// copy once its heading tree is assembled (upstream's
    /// <c>SourceProblems::issue_problems_arising</c>). Used if <see cref="CoreModulePresent"/>;
    /// otherwise the errors are listed on standard error, as in <c>inbuild</c>.
    /// </summary>
    public Action<InbuildCopy?>? IssueProblemsArising { get; set; }

    /// <summary>
    /// Hook for the core module: a fatal problem about a file which cannot be opened
    /// (upstream's <c>Problems::fatal_on_file</c>). Used if <see cref="CoreModulePresent"/>;
    /// otherwise a fatal error, as in <c>inbuild</c>.
    /// </summary>
    public Action<string, Filename>? FatalProblemOnFile { get; set; }
}

/// <summary>The hierarchy of headings and subheadings in source text (upstream's <c>Headings::</c>).</summary>
public static class Headings
{
    public const int NoHeadingLevels = 10;

    /// <summary>Upstream's <c>NOT_APPLICABLE</c>.</summary>
    public const int NotApplicable = 2;

    // Heading qualifiers
    public const int PlatformUnmetHq = 0;
    public const int PlatformMetHq = 1;
    public const int NotForReleaseHq = 2;
    public const int ForReleaseOnlyHq = 3;
    public const int UnindexedHq = 4;
    public const int UseWithHq = 5;
    public const int UseWithoutHq = 6;
    public const int InPlaceOfHq = 7;
    public const int DialogueHq = 8;
    public const int ExternalHq = 9;

    // ------------------------------------------------------------------------
    // Heading trees

    public static Heading RootOfTree(HeadingTree HT) => HT.HeadingRoot;

    /// <summary>
    /// Makes the heading tree of a new syntax tree (upstream's
    /// <c>Headings::initialise_heading_tree</c>, its <c>NEW_HEADING_TREE_SYNTAX_CALLBACK</c>).
    /// </summary>
    public static HeadingTree InitialiseHeadingTree(SupervisorModule s, ParseNodeTree T)
    {
        var HT = new HeadingTree { OwningSyntaxTree = T };
        HT.AssembledAtLeastOnce = false;
        HT.HeadingRoot.ParentHeading = null;
        HT.HeadingRoot.ChildHeading = null;
        HT.HeadingRoot.NextHeading = null;
        HT.HeadingRoot.Level = -1;
        HT.HeadingRoot.Indentation = -1;
        for (var i = 0; i < NoHeadingLevels; i++) HT.LastIndentationAboveLevel[i] = -1;
        HT.Damaged = false;
        return HT;
    }

    private static HeadingTree HeadingsOf(ParseNodeTree T) => (HeadingTree)T.Headings!;

    /// <summary>The indentation of the next heading, given its level.</summary>
    public static int IndentFrom(HeadingTree HT, int level)
    {
        var I = HT.LastIndentationAboveLevel[level] + 1;
        for (var i = level + 1; i < NoHeadingLevels; i++) HT.LastIndentationAboveLevel[i] = I;
        return I;
    }

    // ------------------------------------------------------------------------
    // Heading metadata

    /// <summary>Creates a heading; called once for each heading in sequence order.</summary>
    public static Heading New(SupervisorModule s, ParseNodeTree T, ParseNode? pn, int level, SourceLocation sl)
    {
        var h = s.Foundation.Memory.Create<Heading>();
        h.OwningTree = HeadingsOf(T);
        h.ParentHeading = null;
        h.ChildHeading = null;
        h.NextHeading = null;
        h.OmitFromTree = false;
        h.ListOfContents = null;
        h.LastInListOfContents = null;
        h.ForRelease = NotApplicable;
        h.OmitMaterial = false;
        h.IndexDefinitionsMadeUnderThis = true;
        h.UseWithOrWithout = NotApplicable;
        h.InPlaceOfText = Wordings.EmptyWording;
        h.ExternalFile = Wordings.EmptyWording;
        h.ExternalFileRead = null;
        h.ExternalFileLoaded = false;
        h.ForUseWith = null;
        h.SentenceDeclaring = pn;
        h.HoldsDialogue = false;
        h.StartLocation = sl;
        h.Level = level;
        h.HeadingText = Wordings.EmptyWording;
        h.Indentation = IndentFrom(HeadingsOf(T), level);
        HeadingsOf(T).Subordinates.Add(h);
        if (s.NewHeadingCompilationData is not null) h.CompilationData = s.NewHeadingCompilationData(h);
        return h;
    }

    // ------------------------------------------------------------------------
    // Declarations

    /// <summary>
    /// Called for each new HEADING node in a project's tree, returning whether the
    /// material under it is to be included (upstream's <c>Headings::place</c>, its
    /// <c>NEW_HEADING_SYNTAX_CALLBACK</c>).
    /// </summary>
    public static bool Place(SupervisorModule s, ParseNodeTree T, ParseNode pn, InformProject? proj)
    {
        var h = Attach(s, T, pn, proj?.AsCopy);
        var areWeReleasing = Projects.CurrentlyReleasing(proj);
        if (h.ForRelease == 1 && !areWeReleasing) return false;
        if (h.ForRelease == 0 && areWeReleasing) return false;
        if (h.OmitMaterial) return false;
        return true;
    }

    /// <summary>Attaches an implied heading of level 0, which is never skipped.</summary>
    public static void PlaceImpliedLevel0(SupervisorModule s, ParseNodeTree T, ParseNode pn, InbuildCopy? forCopy)
    {
        Attach(s, T, pn, forCopy);
        Annotations.WriteInt(pn, Annotations.HeadingLevelAnnot, 0);
        Annotations.WriteInt(pn, Annotations.ImpliedHeadingAnnot, 1);
    }

    public static Heading? FromNode(SupervisorModule s, ParseNode? pn) =>
        pn is null ? null : s.EmbodyingHeading.Get(pn);

    /// <summary>
    /// Attaches a new heading to a HEADING node, parsing any caveats in its wording
    /// (upstream's <c>Headings::attach</c>).
    /// </summary>
    public static Heading Attach(SupervisorModule s, ParseNodeTree T, ParseNode? pn, InbuildCopy? forCopy)
    {
        var f = s.Foundation;
        if (pn is null || Wordings.Empty(Node.GetText(pn)))
            InternalErrorException.Raise("heading at textless node", "inbuild/supervisor-module/Chapter 6/Headings.w", 251);
        if (Node.GetType(pn) != NodeType.HeadingNt)
            InternalErrorException.Raise("declared a non-HEADING node as heading", "inbuild/supervisor-module/Chapter 6/Headings.w", 253);
        var level = Annotations.ReadInt(pn!, Annotations.HeadingLevelAnnot);
        if (level < 0 || level >= NoHeadingLevels) InternalErrorException.Raise("impossible level", "inbuild/supervisor-module/Chapter 6/Headings.w", 255);

        var h = New(s, T, pn, level, s.Words.Wordings.Location(Node.GetText(pn)));
        s.EmbodyingHeading.Set(pn!, h);
        if (h.Level > 0) ParseHeadingText(s, h, pn!, forCopy);

        for (var i = 0; i < h.Indentation; i++) f.LogIf(s.HeadingsDA, "  ");
        f.LogIf(s.HeadingsDA, "Attach heading %W level %d ind %d\n", Node.GetText(pn), h.Level, h.Indentation);

        if (HeadingsOf(T).AssembledAtLeastOnce)
            AssembleTree(s, T, forCopy); // to include new heading: unlikely but possible
        return h;
    }

    /// <summary>Parse heading text for release or other stipulations.</summary>
    private static void ParseHeadingText(SupervisorModule s, Heading h, ParseNode pn, InbuildCopy? forCopy)
    {
        var nts = s.Nonterminals;
        var preform = s.Words.Preform;
        s.Syntax.CurrentSentence = pn;

        var W = Node.GetText(pn);
        while (preform.ParseNtAgainstWordRange(nts.HeadingQualifier, W) != 0)
        {
            switch (s.Words.Nonterminals.MostRecentResult)
            {
                case PlatformUnmetHq: h.OmitMaterial = true; break;
                case NotForReleaseHq: h.ForRelease = 0; break;
                case ForReleaseOnlyHq: h.ForRelease = 1; break;
                case UnindexedHq: h.IndexDefinitionsMadeUnderThis = false; break;
                case UseWithHq: h.UseWithOrWithout = 1; break;
                case UseWithoutHq: h.UseWithOrWithout = 0; break;
                case DialogueHq:
                    if (h.Level != 5)
                    {
                        var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.DialogueOnSectionsOnlySynerror);
                        CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
                        Copies.AttachError(s, (InbuildCopy?)s.Syntax.Sfsm.Ref, CE);
                    }
                    h.HoldsDialogue = true;
                    break;
                case InPlaceOfHq:
                    h.UseWithOrWithout = 1;
                    h.InPlaceOfText = nts.ExtensionQualifier.GetRW(1);
                    break;
                case ExternalHq:
                    h.ExternalFile = nts.BracketedHeadingQualifier.GetRW(1);
                    s.Words.Word.Dequote(Wordings.FirstWn(h.ExternalFile));
                    var proj = ProjectBundleManager.FromCopy(forCopy);
                    if (proj is not null)
                    {
                        var leaf = Str.New();
                        s.Foundation.WriteTo(leaf, "%W", h.ExternalFile);
                        Projects.AddHeadingSource(proj, leaf);
                    }
                    break;
            }
            W = nts.HeadingQualifier.GetRW(1);
        }
        h.HeadingText = W;
        h.ForUseWith = s.WorkIdentified;
    }

    // ------------------------------------------------------------------------
    // The heading tree

    /// <summary>Forms the headings into a tree (upstream's <c>Headings::assemble_tree</c>).</summary>
    public static void AssembleTree(SupervisorModule s, ParseNodeTree T, InbuildCopy? forCopy)
    {
        var HT = HeadingsOf(T);
        // Disassemble the whole heading tree to a pile of twigs
        HT.HeadingRoot.ChildHeading = null;
        HT.HeadingRoot.ParentHeading = null;
        HT.HeadingRoot.NextHeading = null;
        foreach (var h in HT.Subordinates)
        {
            h.ParentHeading = null;
            h.ChildHeading = null;
            h.NextHeading = null;
            h.OmitFromTree = false;
        }
        foreach (var h in HT.Subordinates)
        {
            if (!h.OmitFromTree)
            {
                // If h is outside the tree, make it a child of the pseudo-heading
                if (h.ParentHeading is null && !h.OmitFromTree) MoveBelow(h, HT.HeadingRoot);
                // If h is held in an external file, move those headings to it
                if (h.ExternalFileRead is not null)
                {
                    foreach (var h2 in HT.Subordinates)
                        if (h2.StartLocation.FileOfOrigin == h.ExternalFileRead)
                        {
                            if (h2.Level == 0)
                            {
                                h2.OmitFromTree = true;
                            }
                            else if (h2.Level <= h.Level)
                            {
                                var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.HeadingTooGreatSynerror);
                                CopyErrors.SupplyNode(CE, h2.SentenceDeclaring);
                                Copies.AttachError(s, forCopy, CE);
                                h2.OmitFromTree = true;
                            }
                            else
                            {
                                MoveBelow(h2, h);
                                // Upstream adds 1, right only when h is at indentation 1; see
                                // CHANGES-FROM-UPSTREAM.md
                                h2.Indentation += h.Indentation;
                            }
                        }
                }
                // Run through subsequent equal or subordinate headings to move them downward
                for (var subseq = Memory.Next(h); subseq is not null && subseq.Level >= h.Level;
                    subseq = Memory.Next(subseq))
                {
                    if (subseq.Level == h.Level)
                    {
                        MoveBelow(subseq, h.ParentHeading);
                        break;
                    }
                    MoveBelow(subseq, h);
                }
            }
        }
        HT.AssembledAtLeastOnce = true;
        VerifyHeadingTree(s, T);
        if (!s.CoreModulePresent) Copies.ListAttachedErrors(s.Foundation.StdErr, forCopy);
        else s.IssueProblemsArising?.Invoke(forCopy);
    }

    /// <summary>Attaches a heading to the tree as the last child of a given parent.</summary>
    public static void MoveBelow(Heading ch, Heading? pa)
    {
        var formerPa = ch.ParentHeading;
        if (formerPa == pa) return;
        // Detach ch from the heading tree if it is already there
        if (formerPa is not null)
        {
            if (formerPa.ChildHeading == ch)
                formerPa.ChildHeading = ch.NextHeading;
            else
                for (var sib = formerPa.ChildHeading; sib is not null; sib = sib.NextHeading)
                    if (sib.NextHeading == ch)
                    {
                        sib.NextHeading = ch.NextHeading;
                        break;
                    }
        }
        ch.NextHeading = null;
        ch.ParentHeading = pa;
        // Add ch to the end of the list of children of pa (upstream dereferences pa,
        // which is never null here)
        if (pa!.ChildHeading is null)
            pa.ChildHeading = ch;
        else
            for (var sib = pa.ChildHeading; sib is not null; sib = sib.NextHeading)
                if (sib.NextHeading is null)
                {
                    sib.NextHeading = ch;
                    break;
                }
    }

    // ------------------------------------------------------------------------
    // Verifying the heading tree

    public static void VerifyHeadingTree(SupervisorModule s, ParseNodeTree T)
    {
        var HT = HeadingsOf(T);
        VerifyHeadingTreeR(s, T, HT.HeadingRoot, HT.HeadingRoot, -1);
        if (HT.Damaged) InternalErrorException.Raise("heading tree failed to verify", "inbuild/supervisor-module/Chapter 6/Headings.w", 589);
    }

    public static void VerifyHeadingTreeR(SupervisorModule s, ParseNodeTree T, Heading root, Heading? h, int depth)
    {
        if (h is null) return;
        if (h != root && depth != h.Indentation)
        {
            HeadingsOf(T).Damaged = true;
            s.Foundation.Log("$H\n*** indentation should be %d ***\n", h, depth);
        }
        VerifyHeadingTreeR(s, T, root, h.ChildHeading, depth + 1);
        VerifyHeadingTreeR(s, T, root, h.NextHeading, depth);
    }

    // ------------------------------------------------------------------------
    // Falling under headings

    /// <summary>The heading which a source location falls under.</summary>
    public static Heading? OfLocation(SupervisorModule s, SourceLocation sl)
    {
        if (sl.FileOfOrigin is null) return null;
        foreach (var h in s.Foundation.Memory.LoopBackwardsOver<Heading>())
            if (sl.FileOfOrigin == h.StartLocation.FileOfOrigin && sl.LineNumber >= h.StartLocation.LineNumber)
                return h;
        InternalErrorException.Raise("unable to determine the heading level of source material", "inbuild/supervisor-module/Chapter 6/Headings.w", 624);
        return null;
    }

    public static Heading? OfWording(SupervisorModule s, Wording W) => OfLocation(s, s.Words.Wordings.Location(W));

    // ------------------------------------------------------------------------
    // Miscellaneous other services

    public static bool Indexed(Heading? h)
    {
        if (h is null) return true; // definitions made nowhere are normally indexed
        return h.IndexDefinitionsMadeUnderThis;
    }

    public static InformExtension? GetExtensionContaining(Heading? h)
    {
        if (h is null || h.StartLocation.FileOfOrigin is null) return null;
        return Extensions.CorrespondingTo(h.StartLocation.FileOfOrigin);
    }

    /// <summary>The text of a heading typed by the user: empty for implied headings.</summary>
    public static Wording GetText(Heading? h)
    {
        if (h is null || h.Level == 0) return Wordings.EmptyWording;
        return h.HeadingText;
    }

    /// <summary>Upstream's <c>Headings::wording_for_heading_node</c>, its <c>WORDING_FOR_HEADING_NODE_PROBLEMS_CALLBACK</c>.</summary>
    public static Wording WordingForHeadingNode(SupervisorModule s, ParseNode? p) => GetText(FromNode(s, p));

    // ------------------------------------------------------------------------
    // Headings with extension dependencies

    /// <summary>
    /// Includes or excises the material under headings which depend on whether an
    /// extension is used, once the extensions included are known.
    /// </summary>
    public static void SatisfyDependencies(SupervisorModule s, InformProject proj, ParseNodeTree T, InbuildCopy? C)
    {
        foreach (var h in HeadingsOf(T).Subordinates)
            if (h.UseWithOrWithout != NotApplicable)
                SatisfyIndividualHeadingDependency(s, proj, T, C, h);
    }

    public static void SatisfyIndividualHeadingDependency(SupervisorModule s, InformProject proj, ParseNodeTree T,
        InbuildCopy? C, Heading h)
    {
        var f = s.Foundation;
        var wordings = s.Words.Wordings;
        if (h.Level < 1) return;
        var work = h.ForUseWith;
        var loaded = 0;
        if (work is not null)
        {
            foreach (var E in proj.ExtensionsIncluded)
                if (Works.Match(E.AsCopy.Edition.Work, work))
                    loaded = 1;
        }
        if (f.DebuggingLog.AspectSwitchedOn(s.HeadingsDA))
            f.Log("SIHD on $H: loaded %d: annotation %d: %W: %d\n", h, loaded,
                Annotations.ReadInt(h.SentenceDeclaring!, Annotations.SuppressHeadingDependenciesAnnot),
                h.InPlaceOfText, h.UseWithOrWithout);
        if (Wordings.Nonempty(h.InPlaceOfText))
        {
            var S = h.InPlaceOfText;
            if (Annotations.ReadInt(h.SentenceDeclaring!, Annotations.SuppressHeadingDependenciesAnnot) == 0)
            {
                if (s.Words.Preform.ParseNtAgainstWordRange(s.Words.BasicNonterminals.QuotedText, h.InPlaceOfText) != 0)
                {
                    s.Words.Word.Dequote(Wordings.FirstWn(S));
                    var text = s.Words.Lexer.WordText(Wordings.FirstWn(S));
                    S = s.Words.Feeds.FeedWideStringFull(text, false, null, false);
                }
                if (loaded == 0)
                {
                    // Can't replace heading in an unincluded extension
                    var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.HeadingInPlaceOfUnincludedSynerror);
                    CopyErrors.SupplyNode(CE, h.SentenceDeclaring);
                    CopyErrors.SupplyWork(CE, h.ForUseWith);
                    Copies.AttachError(s, C, CE);
                }
                else
                {
                    var found = false;
                    foreach (var h2 in HeadingsOf(T).Subordinates)
                    {
                        var ext = GetExtensionContaining(h2);
                        // Upstream dereferences ext here, which is null for a heading
                        // outside any extension: that can only happen if the match on
                        // the text succeeds first.
                        if (Wordings.Nonempty(h2.HeadingText) &&
                            wordings.MatchPerhapsQuoted(S, h2.HeadingText) &&
                            Works.Match(ext!.AsCopy.Edition.Work, work))
                        {
                            found = true;
                            if (h.Level != h2.Level)
                            {
                                // Can't replace heading unless level matches
                                var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.UnequalHeadingInPlaceOfSynerror);
                                CopyErrors.SupplyNode(CE, h.SentenceDeclaring);
                                Copies.AttachError(s, C, CE);
                            }
                            ExciseMaterialUnder(s, T, C, h2, null);
                            ExciseMaterialUnder(s, T, C, h, h2.SentenceDeclaring);
                            break;
                        }
                    }
                    if (!found)
                    {
                        // Can't find heading in the given extension
                        var vt = Str.New();
                        f.WriteTo(vt, "unspecified, that is, the extension didn't have a version number");
                        foreach (var E in f.Memory.LoopOver<InformExtension>())
                            if (Works.Match(h.ForUseWith, E.AsCopy.Edition.Work))
                            {
                                Str.Clear(vt);
                                VersionNumbers.ToText(vt, E.AsCopy.Edition.Version);
                            }
                        var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.HeadingInPlaceOfUnknownSynerror, vt);
                        CopyErrors.SupplyNode(CE, h.SentenceDeclaring);
                        CopyErrors.SupplyWork(CE, h.ForUseWith);
                        CopyErrors.SupplyWording(CE, h.InPlaceOfText);
                        Copies.AttachError(s, C, CE);
                    }
                }
            }
        }
        else if (h.UseWithOrWithout != loaded)
        {
            ExciseMaterialUnder(s, T, C, h, null);
        }
    }

    /// <summary>
    /// Prunes the material under a heading from the tree, optionally grafting it to
    /// another node rather than discarding it.
    /// </summary>
    public static void ExciseMaterialUnder(SupervisorModule s, ParseNodeTree T, InbuildCopy? C, Heading h,
        ParseNode? transferTo)
    {
        s.Foundation.LogIf(s.HeadingsDA, "Excision under $H\n", h);
        var hpn = h.SentenceDeclaring;
        if (h.SentenceDeclaring is null)
            InternalErrorException.Raise("stipulations on a non-sentence heading", "inbuild/supervisor-module/Chapter 6/Headings.w", 760);

        if (Wordings.Nonempty(h.InPlaceOfText))
        {
            var h2 = FindDependentHeading(s, hpn!.Down);
            if (h2 is not null)
            {
                // Can't replace heading subordinate to another replaced heading
                var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.HeadingInPlaceOfSubordinateSynerror);
                CopyErrors.SupplyWorks(CE, h2.ForUseWith, h.ForUseWith);
                CopyErrors.SupplyNodes(CE, h2.SentenceDeclaring, h.SentenceDeclaring);
                Copies.AttachError(s, C, CE);
            }
        }

        SuppressDependencies(hpn!);
        if (transferTo is not null && hpn!.Down is not null) SyntaxTree.Graft(T, hpn.Down, transferTo);
        hpn!.Down = null;
    }

    public static Heading? FindDependentHeading(SupervisorModule s, ParseNode? pn)
    {
        if (pn is null) return null;
        if (Node.GetType(pn) == NodeType.HeadingNt)
        {
            var h = FromNode(s, pn);
            if (h is not null && Wordings.Nonempty(h.InPlaceOfText)) return h;
        }
        for (var p = pn.Down; p is not null; p = p.Next)
        {
            var h = FromNode(s, p);
            if (h is not null) return h;
        }
        return null;
    }

    public static void SuppressDependencies(ParseNode pn)
    {
        if (Node.GetType(pn) == NodeType.HeadingNt)
            Annotations.WriteInt(pn, Annotations.SuppressHeadingDependenciesAnnot, 1);
        for (var p = pn.Down; p is not null; p = p.Next)
            SuppressDependencies(p);
    }

    // ------------------------------------------------------------------------
    // The XML file

    /// <summary>Writes the headings as an XML property list, for the user interface.</summary>
    public static void WriteAsXml(SupervisorModule s, ParseNodeTree T, Filename F)
    {
        var f = s.Foundation;
        var OUT = Streams.OpenToFile(s.Foundation, F, TextEncoding.Utf8);
        if (OUT is null)
        {
            if (s.CoreModulePresent) s.FatalProblemOnFile?.Invoke("Can't open headings file", F);
            else f.Errors.FatalWithFile("can't open headings file", F);
            return;
        }
        // Write DTD indication for XML headings file
        f.WriteTo(OUT, "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
            "<!DOCTYPE plist PUBLIC \"-//Apple Computer//DTD PLIST 1.0//EN\" " +
            "\"http://www.apple.com/DTDs/PropertyList-1.0.dtd\">\n");
        f.WriteTo(OUT, "<plist version=\"1.0\"><dict>\n");
        Streams.Indent(OUT);
        f.WriteTo(OUT, "<key>Application Version</key><string>%B (build %B)</string>\n", false, true);
        foreach (var h in HeadingsOf(T).Subordinates)
        {
            f.WriteTo(OUT, "<key>%d</key><dict>\n", h.AllocationId);
            Streams.Indent(OUT);
            // Write the dictionary of properties for a single heading
            if (h.StartLocation.FileOfOrigin is not null)
                f.WriteTo(OUT, "<key>Filename</key><string>%f</string>\n",
                    TextFromFiles.GetFilename(h.StartLocation.FileOfOrigin));
            f.WriteTo(OUT, "<key>Line</key><integer>%d</integer>\n", h.StartLocation.LineNumber);
            if (Wordings.Nonempty(h.HeadingText))
                f.WriteTo(OUT, "<key>Title</key><string>%+W</string>\n", h.HeadingText);
            else
                f.WriteTo(OUT, "<key>Title</key><string>--</string>\n");
            f.WriteTo(OUT, "<key>Level</key><integer>%d</integer>\n", h.Level);
            f.WriteTo(OUT, "<key>Indentation</key><integer>%d</integer>\n", h.Indentation);
            Streams.Outdent(OUT);
            f.WriteTo(OUT, "</dict>\n");
        }
        Streams.Outdent(OUT);
        f.WriteTo(OUT, "</dict></plist>\n");
        Streams.Close(OUT);
    }
}

public sealed partial class SupervisorNonterminals
{
    private int HeadingQualifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = Headings.NotForReleaseHq; break;
            case 2: x = Headings.ForReleaseOnlyHq; break;
            case 3: x = Headings.UnindexedHq; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int BracketedHeadingQualifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Headings.NotForReleaseHq; break;
            case 1: x = Headings.ForReleaseOnlyHq; break;
            case 2: x = Headings.UnindexedHq; break;
            case 3: x = Headings.DialogueHq; break;
            case 4: x = Headings.DialogueHq; break;
            case 5: x = Headings.DialogueHq; break;
            case 6: x = Headings.DialogueHq; break;
            case 7: x = Headings.ExternalHq; break;
            case 8: x = r[1]; xp = rp[1]; break;
            case 9: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PlatformQualifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1] != 0 ? Headings.PlatformMetHq : Headings.PlatformUnmetHq; break;
            case 1: x = r[1] != 0 ? Headings.PlatformUnmetHq : Headings.PlatformMetHq; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int PlatformIdentifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1:
                // Upstream leaves the result unset here and below, so that it is
                // whatever the parser's stack holds; in the reference build that is
                // nonzero, which a platform qualifier reads as "is this platform": so,
                // for instance, Basic Inform's section "(not for interactive fiction
                // language element)" is left out. Quiddity uses 1.
                x = 1;
                // Issue PM_UnknownLanguageElement problem
                if (s.CoreModulePresent)
                {
                    var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.UnknownLanguageElementSynerror);
                    CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
                    Copies.AttachError(s, (InbuildCopy?)Sfsm.Ref, CE);
                }
                break;
            case 2: x = r[1]; xp = rp[1]; break;
            case 3:
                {
                    x = 1; // as above
                           // Issue PM_UnknownVirtualMachine problem
                    var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.UnknownVirtualMachineSynerror);
                    CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
                    Copies.AttachError(s, (InbuildCopy?)Sfsm.Ref, CE);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtensionQualifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = Headings.UseWithHq; break;
            case 1: x = Headings.UseWithoutHq; break;
            case 2: x = Headings.UseWithoutHq; break;
            case 3: x = Headings.InPlaceOfHq; break;
            case 4: x = Headings.InPlaceOfHq; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtensionIdentifierC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0:
                {
                    // Set for-use-with extension identifier
                    var exft = Str.New();
                    var exfa = Str.New();
                    var TW = ExtensionIdentifier.GetRW(1);
                    var AW = ExtensionIdentifier.GetRW(2);
                    s.Foundation.WriteTo(exft, "%+W", TW);
                    s.Foundation.WriteTo(exfa, "%+W", AW);
                    s.WorkIdentified = Works.New(s.ExtensionGenre, exft, exfa);
                    x = r[0] + 4;
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>
    /// Matches any description of a virtual machine, with the result 1 if the VM being
    /// built for fits it, 0 otherwise.
    /// </summary>
    private int CurrentVirtualMachineM(Wording w, ref int x, ref object? xp)
    {
        var s = Supervisor!;
        var nts = s.Words.Nonterminals;
        if (s.Words.Preform.ParseNtAgainstWordRange(VirtualMachine, w) != 0)
        {
            var vms = (Quiddity.Arch.CompatibilitySpecification?)nts.MostRecentResultP;
            x = Quiddity.Arch.Compatibility.Test(vms, Quiddity.Supervisor.Supervisor.CurrentVM(s)!) ? 1 : 0;
            return 1;
        }
        return 0;
    }
}
