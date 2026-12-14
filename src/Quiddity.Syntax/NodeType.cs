// Ported from Inform 7, syntax module: Chapter 2/Node Types.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Syntax;

/// <summary>What is known about an enumerated node type (upstream's <c>node_type_metadata</c>).</summary>
public sealed class NodeTypeMetadata
{
    public uint Identity { get; internal set; }

    /// <summary>A name such as <c>"HEADING_NT"</c>.</summary>
    public TextStream NodeTypeName { get; internal set; } = null!;

    /// <summary>The minimum legal number of child nodes.</summary>
    public int MinChildren { get; internal set; }

    /// <summary>The maximum legal number of child nodes, or <see cref="NodeType.Infty"/>.</summary>
    public int MaxChildren { get; internal set; }

    /// <summary>One of the <c>*Ncat</c> categories.</summary>
    public int Category { get; internal set; }

    /// <summary>A bitmap of the <c>*Nflag</c> node flags.</summary>
    public int NodeFlags { get; internal set; }
}

/// <summary>
/// Node types (upstream's <c>NodeType::</c>). A node type is a <c>uint</c>
/// (upstream's <c>node_type_t</c>): either an "enumerated" type, a <c>*Nt</c> value
/// with the top bit set, or a meaning code (<c>*_MC</c>) from the words module, which
/// never has. The syntax module's own enumerated types are the constants here; higher
/// modules add more, numbered as upstream numbers them in each tool, by calling
/// <see cref="New"/> from the setup callbacks given to <see cref="SyntaxModule"/>.
/// </summary>
public static class NodeType
{
    /// <summary>Upstream's <c>ENUMERATED_NT_BASE</c>.</summary>
    public const uint EnumeratedNtBase = 0x80000000;

    /// <summary>A child count meaning "unlimited" (upstream's <c>INFTY</c>).</summary>
    public const int Infty = 2000000000;

    /// <summary>No node with this node type should ever exist.</summary>
    public const uint InvalidNt = EnumeratedNtBase + 0;

    /// <summary>Only one such node exists per syntax tree: its root.</summary>
    public const uint RootNt = EnumeratedNtBase + 1;

    /// <summary>Holds a block of source material.</summary>
    public const uint InclusionNt = EnumeratedNtBase + 2;

    /// <summary>"Chapter VIII: Never Turn Your Back On A Shreve".</summary>
    public const uint HeadingNt = EnumeratedNtBase + 3;

    /// <summary>"Include School Rules by Argus Filch".</summary>
    public const uint IncludeNt = EnumeratedNtBase + 4;

    /// <summary>"The Standard Rules begin here".</summary>
    public const uint BeginhereNt = EnumeratedNtBase + 5;

    /// <summary>"The Standard Rules end here".</summary>
    public const uint EndhereNt = EnumeratedNtBase + 6;

    /// <summary>"The Garden is a room".</summary>
    public const uint SentenceNt = EnumeratedNtBase + 7;

    /// <summary>Marks an ambiguous set of readings in the tree.</summary>
    public const uint AmbiguityNt = EnumeratedNtBase + 8;

    /// <summary>"arfle barfle gloop".</summary>
    public const uint UnknownNt = EnumeratedNtBase + 9;

    /// <summary>A dialogue cue under a dialogue Section heading.</summary>
    public const uint DialogueCueNt = EnumeratedNtBase + 10;

    /// <summary>A branch point in dialogue.</summary>
    public const uint DialogueChoiceNt = EnumeratedNtBase + 11;

    /// <summary>A line of dialogue under a dialogue Section heading.</summary>
    public const uint DialogueLineNt = EnumeratedNtBase + 12;

    /// <summary>"James" in "James: "Hello!"".</summary>
    public const uint DialogueSpeakerNt = EnumeratedNtBase + 13;

    /// <summary>""Hello!"" in "James: "Hello!"".</summary>
    public const uint DialogueSpeechNt = EnumeratedNtBase + 14;

    /// <summary>"instead of examining a door".</summary>
    public const uint DialogueSelectionNt = EnumeratedNtBase + 15;

    /// <summary>A bracketed term used in a cue or line.</summary>
    public const uint DialogueClauseNt = EnumeratedNtBase + 16;

    /// <summary>The number of enumerated node types the syntax module itself defines.</summary>
    public const int SyntaxNtValues = 17;

    /// <summary>No node with this category should ever exist.</summary>
    public const int InvalidNcat = 0;

    public const int L1Ncat = 1;

    public const int L2Ncat = 2;

    public const int UnknownNcat = 3;

    /// <summary>The number of categories the syntax module itself defines.</summary>
    public const int SyntaxNcatValues = 4;

    /// <summary>Not visited in traverses.</summary>
    public const int DontVisitNflag = 0x00000001;

    /// <summary>Contains tab-delimited lists.</summary>
    public const int TabbedNflag = 0x00000002;

    /// <summary>Compiles to a function call.</summary>
    public const int PhrasalNflag = 0x00000004;

    /// <summary>Allowed on either side of an assertion.</summary>
    public const int AssertNflag = 0x00000008;

    /// <summary>Whether <paramref name="t"/> is an enumerated node type in this tool.</summary>
    public static bool IsEnumerated(SyntaxModule m, uint t) =>
        t >= EnumeratedNtBase && t < EnumeratedNtBase + (uint)m.NoDefinedNtValues;

    /// <summary>The enumerated node types, in numerical order (upstream's <c>LOOP_OVER_ENUMERATED_NTS</c>).</summary>
    public static IEnumerable<uint> Enumerated(SyntaxModule m)
    {
        for (var t = EnumeratedNtBase; t < EnumeratedNtBase + (uint)m.NoDefinedNtValues; t++)
            yield return t;
    }

    /// <summary>Called during the setup of the syntax module (upstream's <c>make_parentage_allowed_table</c>).</summary>
    internal static void MakeParentageAllowedTable(SyntaxModule m)
    {
        AllowParentageForCategories(m, L1Ncat, L1Ncat);
        m.Setup.ParentagePermissions?.Invoke(m);
        m.Setup.MoreParentagePermissions?.Invoke(m);
        m.Setup.EvenMoreParentagePermissions?.Invoke(m);
    }

    /// <summary>Allows a node of category <paramref name="b"/> to be a child of one of category <paramref name="a"/>.</summary>
    public static void AllowParentageForCategories(SyntaxModule m, int a, int b) => m.ParentageAllowed[a, b] = true;

    /// <summary>The metadata on an enumerated node type, or null if there is none.</summary>
    public static NodeTypeMetadata? GetMetadata(SyntaxModule m, uint t)
    {
        if (IsEnumerated(m, t))
        {
            var metadata = m.NodeTypeMetadatas[t - EnumeratedNtBase];
            if (metadata is null) return null;
            if (metadata.Identity != t)
            {
                m.Foundation.WriteTo(m.Foundation.StdErr, "unable to locate node type %08x\n", t);
                InternalErrorException.Raise("node type metadata lookup incorrect", "services/syntax-module/Chapter 2/Node Types.w", 115);
            }
            return metadata;
        }
        return null;
    }

    /// <summary>Writes the name of a node type (upstream's <c>$N</c>).</summary>
    public static void Log(SyntaxModule m, TextStream? output, uint t)
    {
        var metadata = GetMetadata(m, t);
        if (metadata is not null) m.Foundation.WriteTo(output, "%S", metadata.NodeTypeName);
        else if (m.LogUnenumeratedNodeTypes is not null) m.LogUnenumeratedNodeTypes(output, t);
        else m.Foundation.WriteTo(output, "?%08x_NT", t);
    }

    /// <summary>Creates an enumerated node type (upstream's <c>NodeType::new</c>).</summary>
    public static void New(SyntaxModule m, uint identity, TextStream nodeTypeName, int minChildren,
        int maxChildren, int category, int nodeFlags)
    {
        if (!IsEnumerated(m, identity)) InternalErrorException.Raise("set bad metadata", "services/syntax-module/Chapter 2/Node Types.w", 146);
        m.NodeTypeMetadatas[identity - EnumeratedNtBase] = new NodeTypeMetadata
        {
            Identity = identity,
            NodeTypeName = nodeTypeName,
            MinChildren = minChildren,
            MaxChildren = maxChildren,
            Category = category,
            NodeFlags = nodeFlags,
        };
    }

    public static int Category(SyntaxModule m, uint t) => GetMetadata(m, t)?.Category ?? InvalidNcat;

    public static bool IsTopLevel(SyntaxModule m, uint t) => Category(m, t) == L1Ncat;

    public static bool HasFlag(SyntaxModule m, uint t, int f)
    {
        var metadata = GetMetadata(m, t);
        return metadata is not null && (metadata.NodeFlags & f) != 0;
    }

    public static TextStream GetName(SyntaxModule m, uint t) => GetMetadata(m, t)?.NodeTypeName ?? Str.Literal("?");

    /// <summary>Whether nodes of this type are sentences, as the client decides (upstream's <c>IS_SENTENCE_NODE_SYNTAX_CALLBACK</c>).</summary>
    public static bool IsSentence(SyntaxModule m, uint t) => m.IsSentenceNode is not null && m.IsSentenceNode(t);

    /// <summary>Called during the setup of the syntax module (upstream's <c>metadata_setup</c>).</summary>
    internal static void MetadataSetup(SyntaxModule m)
    {
        New(m, InvalidNt, Str.Literal("(INVALID_NT)"), 0, Infty, InvalidNcat, 0);

        New(m, RootNt, Str.Literal("ROOT_NT"), 0, Infty, L1Ncat, DontVisitNflag);
        New(m, InclusionNt, Str.Literal("INCLUSION_NT"), 0, Infty, L1Ncat, DontVisitNflag);
        New(m, HeadingNt, Str.Literal("HEADING_NT"), 0, Infty, L1Ncat, 0);
        New(m, IncludeNt, Str.Literal("INCLUDE_NT"), 0, 0, L2Ncat, 0);
        New(m, BeginhereNt, Str.Literal("BEGINHERE_NT"), 0, 0, L2Ncat, 0);
        New(m, EndhereNt, Str.Literal("ENDHERE_NT"), 0, 0, L2Ncat, 0);
        New(m, SentenceNt, Str.Literal("SENTENCE_NT"), 0, Infty, L2Ncat, 0);
        New(m, AmbiguityNt, Str.Literal("AMBIGUITY_NT"), 0, Infty, L1Ncat, 0);
        New(m, UnknownNt, Str.Literal("UNKNOWN_NT"), 0, Infty, UnknownNcat, 0);

        New(m, DialogueCueNt, Str.Literal("DIALOGUE_CUE_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueChoiceNt, Str.Literal("DIALOGUE_CHOICE_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueLineNt, Str.Literal("DIALOGUE_LINE_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueSpeakerNt, Str.Literal("DIALOGUE_SPEAKER_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueSpeechNt, Str.Literal("DIALOGUE_SPEECH_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueSelectionNt, Str.Literal("DIALOGUE_SELECTION_NT"), 0, Infty, L2Ncat, 0);
        New(m, DialogueClauseNt, Str.Literal("DIALOGUE_CLAUSE_NT"), 0, Infty, L2Ncat, 0);

        m.Setup.NodeMetadataSetup?.Invoke(m);
        m.Setup.MoreNodeMetadataSetup?.Invoke(m);
        m.Setup.EvenMoreNodeMetadataSetup?.Invoke(m);
    }

    /// <summary>Whether a node of type <paramref name="tChild"/> may be a child of one of type <paramref name="tParent"/>.</summary>
    public static bool ParentageAllowed(SyntaxModule m, uint tParent, uint tChild)
    {
        var metadataParent = GetMetadata(m, tParent);
        if (metadataParent is null) return false;
        var metadataChild = GetMetadata(m, tChild);
        if (metadataChild is null) return false;

        var catChild = metadataChild.Category;
        var catParent = metadataParent.Category;

        if (m.ParentageAllowed[catParent, catChild]) return true;
        if (tParent == HeadingNt && catChild == L2Ncat) return true;
        if (tParent == DialogueLineNt &&
            (tChild == DialogueSpeakerNt || tChild == DialogueSpeechNt || tChild == DialogueClauseNt))
            return true;
        if (tParent == DialogueCueNt && tChild == DialogueClauseNt) return true;
        if (tParent == DialogueChoiceNt && (tChild == DialogueClauseNt || tChild == DialogueSelectionNt))
            return true;
        if (m.ParentageExceptions is not null && m.ParentageExceptions(tParent, catParent, tChild, catChild))
            return true;
        if (tParent == AmbiguityNt || tChild == AmbiguityNt) return true;
        return false;
    }
}
