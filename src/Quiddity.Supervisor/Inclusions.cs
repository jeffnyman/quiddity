// Ported from Inform 7, inbuild/supervisor-module: Chapter 6/Inclusions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Supervisor;

/// <summary>
/// A semantic version number held in an object, so that a nonterminal can return it
/// (upstream's <c>semantic_version_number_holder</c>).
/// </summary>
public sealed class SemanticVersionNumberHolder
{
    public SemanticVersionNumber Version;
}

public sealed partial class SupervisorModule
{
    /// <summary>The copy to which errors in inclusions are attached (upstream's <c>inclusions_errors_to</c>).</summary>
    internal InbuildCopy? InclusionsErrorsTo { get; set; }

    /// <summary>Upstream's <c>inclusions_for_project</c>.</summary>
    internal InformProject? InclusionsForProject { get; set; }

    /// <summary>Upstream's <c>last_PM_ExtVersionMalformed_at</c>.</summary>
    internal int LastPMExtVersionMalformedAt { get; set; } = -1;
}

/// <summary>
/// Fulfilling requests to include extensions, adding their material to the syntax
/// tree and removing INCLUDE nodes (upstream's <c>Inclusions::</c>).
/// </summary>
public static class Inclusions
{
    /// <summary>
    /// Replaces INCLUDE nodes in the tree with the extensions they ask for, repeatedly,
    /// until none are left.
    /// </summary>
    public static void Traverse(SupervisorModule s, InbuildCopy C, ParseNodeTree T)
    {
        s.InclusionsErrorsTo = C;
        var noCopyErrors = C.ErrorsReadingSourceText.Count;
        var project = Projects.FromCopy(C);
        s.InclusionsForProject = project;
        int includesCleared;
        do
        {
            includesCleared = 1;
            if (C.ErrorsReadingSourceText.Count > noCopyErrors) break;
            SyntaxTree.TraverseHeadingwise(T,
                (ParseNodeTree t, ParseNode pn, ParseNode? lastH0, ref int n) => Visit(s, t, pn, lastH0, ref n),
                ref includesCleared);
        } while (includesCleared == 0);
        s.InclusionsErrorsTo = null;
    }

    public static BuildVertex SpawnedFromVertex(SupervisorModule s, ParseNode? H0)
    {
        if (H0 is not null)
        {
            var ext = s.InclusionOfExtension.Get(H0);
            if (ext is not null) return ext.AsCopy.Vertex;
        }
        if (s.InclusionsErrorsTo is null) InternalErrorException.Raise("no H0 ext or inclusion", "inbuild/supervisor-module/Chapter 6/Inclusions.w", 38);
        return s.InclusionsErrorsTo!.Vertex;
    }

    public static void Visit(SupervisorModule s, ParseNodeTree T, ParseNode pn, ParseNode? lastH0, ref int includesCleared)
    {
        if (Node.GetType(pn) == NodeType.IncludeNt)
        {
            ReplaceIncludeNode(s, T, pn, lastH0);
            includesCleared = 0;
        }
        if (Node.GetType(pn) == NodeType.HeadingNt)
        {
            var h = s.EmbodyingHeading.Get(pn);
            if (h is not null && Wordings.Nonempty(h.ExternalFile) && !h.ExternalFileLoaded)
            {
                var proj = ProjectBundleManager.FromCopy(s.InclusionsErrorsTo);
                if (proj is not null && proj.AsCopy.LocationIfPath is not null)
                    IncludeExternalFile(s, T, pn, h, proj, ref includesCleared);
            }
        }
    }

    /// <summary>The INCLUDE node becomes an INCLUSION, which in turn contains the extension's code.</summary>
    private static void ReplaceIncludeNode(SupervisorModule s, ParseNodeTree T, ParseNode pn, ParseNode? lastH0)
    {
        var structural = s.Nonterminals.StructuralSentence;
        if (s.Words.Preform.ParseNtAgainstWordRange(structural, Node.GetText(pn)) == 0)
            InternalErrorException.Raise("malformed INCLUDE", "inbuild/supervisor-module/Chapter 6/Inclusions.w", 69);
        var title = structural.GetRW(1);
        var author = structural.GetRW(2);
        Node.SetType(pn, NodeType.InclusionNt);
        pn.Down = null;
        var l = SyntaxTree.PushBud(T, pn);
        var E = FulfillRequestToIncludeExtension(s, lastH0, title, author, s.InclusionsForProject);
        SyntaxTree.PopBud(T, l);
        if (E is not null)
        {
            for (var c = pn.Down; c is not null; c = c.Next)
                if (Node.GetType(c) == NodeType.HeadingNt)
                    s.InclusionOfExtension.Set(c, E);
            if (lastH0 is not null && Annotations.ReadInt(lastH0, Annotations.ImpliedHeadingAnnot) != 1)
            {
                var V = SpawnedFromVertex(s, lastH0);
                var EV = E.AsCopy.Vertex;
                if (V.AsCopy!.Edition.Work.Genre == s.ExtensionGenre)
                    Graphs.NeedThisToUse(V, EV);
                else
                    Graphs.NeedThisToBuild(V, EV);
            }
        }
    }

    /// <summary>
    /// At a HEADING node annotated <c>(see "source-file")</c>, reads that file in as
    /// the contents of the heading.
    /// </summary>
    private static void IncludeExternalFile(SupervisorModule s, ParseNodeTree T, ParseNode pn, Heading h,
        InformProject proj, ref int includesCleared)
    {
        var f = s.Foundation;
        var P = Pathnames.Down(Projects.MaterialsPath(proj), Str.Literal("Source"));
        var leaf = Str.New();
        f.WriteTo(leaf, "%W", h.ExternalFile);
        h.ExternalFileLoaded = true;
        if (pn.Down is not null)
        {
            var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.HeadingWithFileNonemptySynerror, leaf);
            CopyErrors.SupplyNode(CE, pn);
            Copies.AttachError(s, s.InclusionsErrorsTo, CE);
        }
        else
        {
            var F = Filenames.In(P, leaf);
            if (!TextFiles.Exists(s.Foundation, F))
            {
                var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.MissingSourceFileSynerror, leaf);
                CopyErrors.SupplyNode(CE, pn);
                Copies.AttachError(s, s.InclusionsErrorsTo, CE);
            }
            else
            {
                var l = SyntaxTree.PushBud(T, pn);
                var S = SourceText.ReadFile(s, s.InclusionsErrorsTo, null, F, leaf, false);
                if (S is not null)
                {
                    // Sentence-break the contents of S under the heading node
                    h.ExternalFileRead = S;
                    var SW = S.TextRead;
                    var N = Wordings.Length(h.HeadingText);
                    var TOPW = Wordings.UpTo(SW, Wordings.FirstWn(SW) + N - 1);
                    var RESTW = Wordings.From(SW, Wordings.FirstWn(SW) + N);
                    if (!s.Words.Wordings.Match(h.HeadingText, TOPW) ||
                        s.Words.Lexer.CompareWord(Wordings.FirstWn(RESTW), s.Words.Vocabulary.OpenBracketV))
                    {
                        var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.MisheadedSourceFileSynerror, leaf);
                        CopyErrors.SupplyNode(CE, pn);
                        Copies.AttachError(s, s.InclusionsErrorsTo, CE);
                    }
                    else if (Wordings.Nonempty(RESTW))
                    {
                        Sentences.BreakIntoProjectCopy(T, RESTW, s.InclusionsErrorsTo, proj);
                    }
                }
                SyntaxTree.PopBud(T, l);
                includesCleared = 0;
            }
        }
    }

    /// <summary>
    /// Includes the extension named in an Include sentence, given its title (which may
    /// begin with a version) and its author.
    /// </summary>
    public static InformExtension? FulfillRequestToIncludeExtension(SupervisorModule s, ParseNode? lastH0, Wording TW,
        Wording AW, InformProject? forProject)
    {
        var f = s.Foundation;
        var nts = s.Nonterminals;
        InformExtension? E = null;
        nts.T1 = -1;
        nts.T2 = -1;
        s.Words.Preform.ParseNtAgainstWordRange(nts.ExtensionTitleAndVersion, TW);
        var W = Wordings.New(nts.T1, nts.T2);
        var versionWord = s.Words.Nonterminals.MostRecentResult;

        if (Wordings.Nonempty(W))
        {
            // Fulfill request to include a single extension
            var exft = Str.New();
            var exfa = Str.New();
            f.WriteTo(exft, "%+W", W);
            f.WriteTo(exfa, "%+W", AW);
            var work = Works.New(s.ExtensionGenre, exft, exfa);
            var V = VersionNumbers.Null();
            if (versionWord >= 0) V = ParseVersion(s, versionWord);
            var R = VersionNumberRanges.CompatibilityRange(V);
            var req = Requirements.New(work, R);

            E = Load(s, lastH0, s.Syntax.CurrentSentence, req, forProject);
        }
        return E;
    }

    // ------------------------------------------------------------------------
    // Extension loading

    /// <summary>
    /// Loads an extension for a requirement, unless one meeting it has been loaded
    /// already, in which case the requirement is tightened.
    /// </summary>
    public static InformExtension? Load(SupervisorModule s, ParseNode? lastH0, ParseNode? at, InbuildRequirement req,
        InformProject? forProject)
    {
        InformExtension? E;
        if (forProject is not null)
            foreach (var E0 in forProject.ExtensionsIncluded)
                if (Requirements.Meets(E0.AsCopy.Edition, req) && Copies.SourceTextHasBeenRead(E0.AsCopy))
                {
                    Extensions.MustSatisfy(E0, req);
                    return E0;
                }
        E = ReadExtension(s, lastH0, at, req, forProject);
        if (forProject is not null && E is not null) forProject.ExtensionsIncluded.Add(E);
        return E;
    }

    /// <summary>Read the extension file into the lexer, and break it into body and documentation.</summary>
    private static InformExtension? ReadExtension(SupervisorModule s, ParseNode? lastH0, ParseNode? at,
        InbuildRequirement req, InformProject? forProject)
    {
        InformExtension? E = null;
        var searchResult = Nests.SearchForBest(s, req, Projects.NestList(s, forProject));
        if (searchResult is not null)
        {
            E = Extensions.FromCopy(searchResult.Copy)!;
            Extensions.SetInclusionSentence(E, at);
            Extensions.SetAssociatedProject(E, forProject);
            if (Nests.GetTag(searchResult.Nest) == Nests.InternalNestTag)
                E.LoadedFromBuiltInArea = true;
            var C = E.AsCopy.Edition.Compatibility;
            if (!Quiddity.Arch.Compatibility.Test(C, Supervisor.CurrentVM(s)!))
            {
                // Issue a problem message saying that the VM does not meet requirements
                var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.ExtInadequateVMSynerror, C.ParsedFrom);
                CopyErrors.SupplyNode(CE, Extensions.GetInclusionSentence(E));
                Copies.AttachError(s, s.InclusionsErrorsTo, CE);
            }

            if (searchResult.Copy.ErrorsReadingSourceText.Count == 0)
                Copies.GetSourceText(searchResult.Copy, Str.Literal("loading extension"));
            if (!s.CoreModulePresent)
                Copies.ListAttachedErrors(s.Foundation.StdErr, searchResult.Copy);
        }
        else
        {
            if (s.CoreModulePresent) IssueCannotFindProblem(s, at, req, forProject);
            var RV = Graphs.ReqVertex(s, req);
            var V = SpawnedFromVertex(s, lastH0);
            Graphs.NeedThisToBuild(V, RV);
        }
        return E;
    }

    private static void IssueCannotFindProblem(SupervisorModule s, ParseNode? at, InbuildRequirement req,
        InformProject? forProject)
    {
        var f = s.Foundation;
        var req2 = Requirements.AnyVersionOf(req.Work);
        var L = new List<InbuildSearchResult>();
        Nests.SearchFor(s, req2, Projects.NestList(s, forProject), L);
        if (L.Count == 0)
        {
            var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.BogusExtensionSynerror);
            CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
            Copies.AttachError(s, s.InclusionsErrorsTo, CE);
        }
        else
        {
            var versions = Str.New();
            foreach (var searchResult in L)
            {
                if (Str.Len(versions) > 0) f.WriteTo(versions, " or ");
                var V = searchResult.Copy.Edition.Version;
                if (VersionNumbers.IsNull(V)) f.WriteTo(versions, "an unnumbered version");
                else f.WriteTo(versions, "version %v", V);
            }
            var CE = CopyErrors.NewT(CopyErrors.SyntaxCe, CopyErrors.ExtVersionTooLowSynerror, versions);
            CopyErrors.SupplyNode(CE, at);
            Copies.AttachError(s, s.InclusionsErrorsTo, CE);
        }
    }

    /// <summary>Parses the version number in the given word, reporting a malformed one only once.</summary>
    public static SemanticVersionNumber ParseVersion(SupervisorModule s, int vwn)
    {
        var V = VersionNumbers.Null();
        var W = Wordings.OneWord(vwn);
        if (s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.VersionNumber, W) != 0)
        {
            var H = (SemanticVersionNumberHolder)s.Words.Nonterminals.MostRecentResultP!;
            V = H.Version;
        }
        else if (s.LastPMExtVersionMalformedAt != vwn)
        {
            // Issue a problem message for a malformed version number
            s.LastPMExtVersionMalformedAt = vwn;
            s.Foundation.Log("Offending word number %d <%N>\n", vwn, vwn);
            var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.ExtVersionMalformedSynerror);
            CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
            Copies.AttachError(s, s.InclusionsErrorsTo, CE);
        }
        return V;
    }

    // ------------------------------------------------------------------------
    // Checking the begins here and ends here sentences

    public static void CheckBeginsHere(SupervisorModule s, ParseNode PN, InformExtension E)
    {
        var S = s.InclusionsErrorsTo;
        s.InclusionsErrorsTo = E.AsCopy;
        s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.BeginsHereSentenceSubject, Node.GetText(PN));
        s.InclusionsErrorsTo = S;
    }

    public static void CheckEndsHere(SupervisorModule s, ParseNode PN, InformExtension E)
    {
        var S = s.InclusionsErrorsTo;
        s.InclusionsErrorsTo = E.AsCopy;
        var W = Node.GetText(PN);
        if (s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.ThePrefixForExtensions, W) != 0)
            W = s.Nonterminals.ThePrefixForExtensions.GetRW(1);
        var T = s.Words.Feeds.FeedText(E.AsCopy.Edition.Work.Title);
        if (!s.Words.Wordings.Match(T, W))
        {
            var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.ExtMisidentifiedEndsSynerror);
            CopyErrors.SupplyNode(CE, PN);
            CopyErrors.SupplyWording(CE, Node.GetText(PN));
            Copies.AttachError(s, s.InclusionsErrorsTo, CE);
        }
        s.InclusionsErrorsTo = S;
    }
}

public sealed partial class SupervisorNonterminals
{
    /// <summary>Upstream's Preform variable <c>&lt;&lt;t1&gt;&gt;</c>, used only by the supervisor.</summary>
    public int T1 { get; set; }

    /// <summary>Upstream's Preform variable <c>&lt;&lt;t2&gt;&gt;</c>.</summary>
    public int T2 { get; set; }

    private int ExtensionTitleAndVersionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            case 2: x = -1; break;
            case 3: x = -1; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtensionUnversionedC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; break;
            case 1: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ExtensionUnversionedInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0:
                {
                    // Issue PM_IncludeExtQuoted problem
                    T1 = -1;
                    T2 = -1;
                    var CE = CopyErrors.New(CopyErrors.SyntaxCe, CopyErrors.IncludeExtQuotedSynerror);
                    CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
                    Copies.AttachError(s, s.InclusionsErrorsTo, CE);
                    break;
                }
            case 1:
                x = 0;
                T1 = Wordings.FirstWn(w);
                T2 = Wordings.LastWn(w);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    /// <summary>Accepts any word as a version number: it is parsed later.</summary>
    private int ExtensionVersionM(Wording w, ref int x, ref object? xp)
    {
        x = Wordings.FirstWn(w);
        return 1;
    }

    private int BeginsHereSentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 1:
                {
                    var CE = CopyErrors.New(CopyErrors.SyntaxCe, Quiddity.Syntax.Sentences.ExtNoBeginsHereSynerror);
                    CopyErrors.SupplyNode(CE, s.Syntax.CurrentSentence);
                    Copies.AttachError(s, s.InclusionsErrorsTo, CE);
                    break;
                }
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ThePrefixForExtensionsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}
