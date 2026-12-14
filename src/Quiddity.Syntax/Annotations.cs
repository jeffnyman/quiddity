// Ported from Inform 7, syntax module: Chapter 2/Node Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Syntax;

/// <summary>Writes an annotation of a node to the debugging log, as part of <c>$P</c>.</summary>
public delegate void AnnotationWriter(TextStream? output, ParseNode p);

/// <summary>A declared annotation type (upstream's <c>parse_node_annotation_type</c>).</summary>
public sealed class ParseNodeAnnotationType
{
    public AnnotationWriter WriterFunction { get; internal set; } = null!;
}

/// <summary>
/// One annotation on a node (upstream's <c>parse_node_annotation</c>): an integer or an
/// object, labeled with the ID of its type. A node's annotations form a list through
/// <see cref="NextAnnotation"/>, in the order they were first written.
/// </summary>
public sealed class ParseNodeAnnotation
{
    /// <summary>One of the <c>*Annot</c> values.</summary>
    public int AnnotationId;

    /// <summary>The value, if this is an integer annotation...</summary>
    public int AnnotationInteger;

    /// <summary>...or the object, if it holds one (upstream's <c>general_pointer</c>).</summary>
    public object? AnnotationPointer;

    public ParseNodeAnnotation? NextAnnotation;

    /// <summary>A shallow copy, as upstream's structure assignment makes.</summary>
    public ParseNodeAnnotation ShallowCopy() => (ParseNodeAnnotation)MemberwiseClone();
}

/// <summary>
/// An annotation which holds an object of type <typeparamref name="T"/>, with typed
/// accessors: the equivalent of upstream's <c>MAKE_ANNOTATION_FUNCTIONS</c>, which
/// generates <c>Node::set_X</c> and <c>Node::get_X</c> for an annotation <c>X_ANNOT</c>.
/// A module declares one for each of its object annotations, with the ID upstream
/// gives it in the tool, for instance
/// <c>public readonly ObjectAnnotation&lt;Heading&gt; EmbodyingHeading = new(EmbodyingHeadingAnnot);</c>,
/// and then writes <c>EmbodyingHeading.Set(pn, h)</c> and <c>EmbodyingHeading.Get(pn)</c>.
/// </summary>
public sealed class ObjectAnnotation<T>(int id) where T : class
{
    /// <summary>The annotation's ID, one of the <c>*Annot</c> values.</summary>
    public int Id => id;

    /// <summary>Upstream's <c>Node::set_X</c>.</summary>
    public void Set(ParseNode pn, T? value) => Annotations.WriteObject(pn, id, value);

    /// <summary>
    /// Upstream's <c>Node::get_X</c>: the object, or null if the node has no such
    /// annotation. As upstream's <c>RETRIEVE_POINTER_X</c>, an object of the wrong type
    /// is an internal error.
    /// </summary>
    public T? Get(ParseNode? pn)
    {
        if (!Annotations.NodeHas(pn, id)) return null;
        var data = Annotations.ReadObject(pn, id);
        if (data is null) return null;
        if (data is T t) return t;
        return InternalErrorException.Raise<T>("attempt to retrieve wrong pointer type as " + typeof(T).Name);
    }
}

/// <summary>
/// Annotations on parse nodes (upstream's <c>Annotations::</c>). An annotation type
/// is an integer ID, declared with <see cref="DeclareType"/> before use; IDs are
/// numbered as upstream numbers its <c>*_ANNOT</c> enumeration in each tool, from 1,
/// with the syntax module's own first. Each node type may carry only the annotations
/// allowed for it with <see cref="Allow"/>.
/// </summary>
public static class Annotations
{
    /// <summary>For HEADING nodes, a hierarchical level, 0 (highest) to 9 (lowest).</summary>
    public const int HeadingLevelAnnot = 1;

    /// <summary>This node is not really a sentence, but a language definition Use.</summary>
    public const int LanguageElementAnnot = 2;

    /// <summary>Ignore extension dependencies on this heading node.</summary>
    public const int SuppressHeadingDependenciesAnnot = 3;

    /// <summary>Set only for the heading of implied inclusions.</summary>
    public const int ImpliedHeadingAnnot = 4;

    /// <summary>For DIALOGUE_CUE and DIALOGUE_LINE nodes, indentation level.</summary>
    public const int DialogueLevelAnnot = 5;

    /// <summary>First word of during scene wording.</summary>
    public const int DialogueDuringTextW1Annot = 6;

    /// <summary>Last word of during scene wording.</summary>
    public const int DialogueDuringTextW2Annot = 7;

    /// <summary>The number of annotation types the syntax module itself defines.</summary>
    public const int SyntaxAnnotValues = 7;

    /// <summary>Called during the setup of the syntax module (upstream's <c>Annotations::begin</c>).</summary>
    internal static void Begin(SyntaxModule m)
    {
        DeclareType(m, HeadingLevelAnnot, (o, p) => WriteHeadingLevelAnnot(m, o, p));
        DeclareType(m, LanguageElementAnnot, (o, p) => WriteLanguageElementAnnot(m, o, p));
        DeclareType(m, SuppressHeadingDependenciesAnnot, (o, p) => WriteSuppressHeadingDependenciesAnnot(m, o, p));
        DeclareType(m, ImpliedHeadingAnnot, (o, p) => WriteImpliedHeadingAnnot(m, o, p));
        DeclareType(m, DialogueLevelAnnot, (o, p) => WriteDialogueLevelAnnot(m, o, p));
        DeclareType(m, DialogueDuringTextW1Annot, (o, p) => WriteDialogueDuringTextAnnot(m, o, p));
        DeclareType(m, DialogueDuringTextW2Annot, static (o, p) => { });
    }

    private static void WriteHeadingLevelAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        if (ReadInt(p, HeadingLevelAnnot) >= 0)
            m.Foundation.WriteTo(o, " {heading %d}", ReadInt(p, HeadingLevelAnnot));
    }

    private static void WriteLanguageElementAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        if (ReadInt(p, LanguageElementAnnot) != 0) m.Foundation.WriteTo(o, " {language element}");
    }

    private static void WriteSuppressHeadingDependenciesAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        if (ReadInt(p, SuppressHeadingDependenciesAnnot) != 0) m.Foundation.WriteTo(o, " {suppress dependencies}");
    }

    private static void WriteImpliedHeadingAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        if (ReadInt(p, ImpliedHeadingAnnot) != 0) m.Foundation.WriteTo(o, " {implied}");
    }

    private static void WriteDialogueLevelAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        if (ReadInt(p, DialogueLevelAnnot) >= 0)
            m.Foundation.WriteTo(o, " {level %d}", ReadInt(p, DialogueLevelAnnot));
    }

    private static void WriteDialogueDuringTextAnnot(SyntaxModule m, TextStream? o, ParseNode p)
    {
        var w1 = ReadInt(p, DialogueDuringTextW1Annot);
        var w2 = ReadInt(p, DialogueDuringTextW2Annot);
        var wd = Wordings.New(w1, w2);
        if (w1 > 0 && Wordings.Nonempty(wd))
            m.Foundation.WriteTo(o, " {dialogue during text: %W}", wd);
    }

    /// <summary>Declares an annotation type, with the function which logs it (upstream's <c>Annotations::declare_type</c>).</summary>
    public static void DeclareType(SyntaxModule m, int id, AnnotationWriter f)
    {
        if (id < 0 || id >= m.MaxAnnotNumber) InternalErrorException.Raise("annot out of range", "services/syntax-module/Chapter 2/Node Annotations.w", 89);
        if (f is null) InternalErrorException.Raise("no logging function", "services/syntax-module/Chapter 2/Node Annotations.w", 90);
        if (m.KnownAnnotationTypes[id] is not null) InternalErrorException.Raise("annot declared twice", "services/syntax-module/Chapter 2/Node Annotations.w", 95);
        m.KnownAnnotationTypes[id] = new ParseNodeAnnotationType { WriterFunction = f! };
    }

    /// <summary>Logs a node's annotations, in the order they were made.</summary>
    public static void WriteAnnotations(TextStream? output, ParseNode? pn)
    {
        if (pn is null) return;
        var m = pn.Module;
        for (var pna = pn.Annotations; pna is not null; pna = pna.NextAnnotation)
        {
            var id = pna.AnnotationId;
            if (id < 0 || id >= m.MaxAnnotNumber) InternalErrorException.Raise("annot out of range", "services/syntax-module/Chapter 2/Node Annotations.w", 105);
            var type = m.KnownAnnotationTypes[id];
            if (type is null) InternalErrorException.Raise("undeclared annot", "services/syntax-module/Chapter 2/Node Annotations.w", 106);
            type!.WriterFunction(output, pn);
        }
    }

    /// <summary>A new, unattached annotation of the given type (upstream's <c>Annotations::new</c>).</summary>
    public static ParseNodeAnnotation New(SyntaxModule m, int id)
    {
        if (id < 0 || id >= m.MaxAnnotNumber) InternalErrorException.Raise("annot out of range", "services/syntax-module/Chapter 2/Node Annotations.w", 127);
        if (m.KnownAnnotationTypes[id] is null) InternalErrorException.Raise("undeclared annot", "services/syntax-module/Chapter 2/Node Annotations.w", 128);
        return new ParseNodeAnnotation { AnnotationId = id };
    }

    public static void Clear(ParseNode pn) => pn.Annotations = null;

    public static bool NodeHas(ParseNode? pn, int id)
    {
        if (pn is not null)
            for (var pna = pn.Annotations; pna is not null; pna = pna.NextAnnotation)
                if (pna.AnnotationId == id)
                    return true;
        return false;
    }

    public static int ReadInt(ParseNode? pn, int id)
    {
        if (pn is not null)
            for (var pna = pn.Annotations; pna is not null; pna = pna.NextAnnotation)
                if (pna.AnnotationId == id)
                    return pna.AnnotationInteger;
        return 0;
    }

    public static object? ReadObject(ParseNode? pn, int id)
    {
        if (pn is not null)
            for (var pna = pn.Annotations; pna is not null; pna = pna.NextAnnotation)
                if (pna.AnnotationId == id)
                    return pna.AnnotationPointer;
        return null;
    }

    /// <summary>Sets an integer annotation, overwriting any existing annotation with the same ID.</summary>
    public static void WriteInt(ParseNode? pn, int id, int v)
    {
        if (pn is null) InternalErrorException.Raise("annotated null PN", "services/syntax-module/Chapter 2/Node Annotations.w", 194);
        ParseNodeAnnotation? final = null;
        for (var pna = pn!.Annotations; pna is not null; pna = pna.NextAnnotation)
        {
            if (pna.AnnotationId == id)
            {
                pna.AnnotationInteger = v;
                return;
            }
            if (pna.NextAnnotation is null) final = pna;
        }
        var newpna = New(pn.Module, id);
        newpna.AnnotationInteger = v;
        if (final is not null) final.NextAnnotation = newpna;
        else pn.Annotations = newpna;
    }

    /// <summary>Sets an object annotation, overwriting any existing annotation with the same ID.</summary>
    public static void WriteObject(ParseNode? pn, int id, object? data)
    {
        if (pn is null) InternalErrorException.Raise("annotated null PN", "services/syntax-module/Chapter 2/Node Annotations.w", 212);
        ParseNodeAnnotation? final = null;
        for (var pna = pn!.Annotations; pna is not null; pna = pna.NextAnnotation)
        {
            if (pna.AnnotationId == id)
            {
                pna.AnnotationPointer = data;
                return;
            }
            if (pna.NextAnnotation is null) final = pna;
        }
        var newpna = New(pn.Module, id);
        newpna.AnnotationPointer = data;
        if (final is not null) final.NextAnnotation = newpna;
        else pn.Annotations = newpna;
    }

    /// <summary>
    /// Copies the annotations of <paramref name="from"/> to <paramref name="to"/>, each
    /// shallowly unless the client's copy hook (upstream's
    /// <c>ANNOTATION_COPY_SYNTAX_CALLBACK</c>) does more.
    /// </summary>
    public static void Copy(ParseNode to, ParseNode from)
    {
        to.Annotations = null;
        ParseNodeAnnotation? latest = null;
        for (var pna = from.Annotations; pna is not null; pna = pna.NextAnnotation)
        {
            var pnaCopy = pna.ShallowCopy();
            from.Module.AnnotationCopy?.Invoke(pnaCopy, pna);
            pnaCopy.NextAnnotation = null;
            if (to.Annotations is null) to.Annotations = pnaCopy;
            else latest!.NextAnnotation = pnaCopy;
            latest = pnaCopy;
        }
    }

    /// <summary>Called during the setup of the syntax module (upstream's <c>make_annotation_allowed_table</c>).</summary>
    internal static void MakeAnnotationAllowedTable(SyntaxModule m)
    {
        Allow(m, NodeType.HeadingNt, HeadingLevelAnnot);
        Allow(m, NodeType.HeadingNt, SuppressHeadingDependenciesAnnot);
        Allow(m, NodeType.HeadingNt, ImpliedHeadingAnnot);
        Allow(m, NodeType.SentenceNt, LanguageElementAnnot);
        Allow(m, NodeType.DialogueCueNt, DialogueLevelAnnot);
        Allow(m, NodeType.DialogueCueNt, DialogueDuringTextW1Annot);
        Allow(m, NodeType.DialogueCueNt, DialogueDuringTextW2Annot);
        Allow(m, NodeType.DialogueChoiceNt, DialogueLevelAnnot);
        Allow(m, NodeType.DialogueLineNt, DialogueLevelAnnot);
        m.Setup.AnnotationPermissions?.Invoke(m);
        m.Setup.MoreAnnotationPermissions?.Invoke(m);
        m.Setup.EvenMoreAnnotationPermissions?.Invoke(m);
        m.Setup.StillMoreAnnotationPermissions?.Invoke(m);
    }

    /// <summary>Allows nodes of type <paramref name="t"/> to carry annotation <paramref name="annot"/>.</summary>
    public static void Allow(SyntaxModule m, uint t, int annot) =>
        m.AnnotationAllowed[t - NodeType.EnumeratedNtBase, annot] = true;

    /// <summary>Allows every node type in category <paramref name="cat"/> to carry annotation <paramref name="annot"/>.</summary>
    public static void AllowForCategory(SyntaxModule m, int cat, int annot)
    {
        foreach (var t in NodeType.Enumerated(m))
            if (NodeType.Category(m, t) == cat)
                Allow(m, t, annot);
    }

    /// <summary>Whether nodes of type <paramref name="t"/> may carry annotation <paramref name="annot"/>.</summary>
    public static bool IsAllowed(SyntaxModule m, uint t, int annot)
    {
        if (annot <= 0 || annot > m.MaxAnnotNumber) InternalErrorException.Raise("annotation number out of range", "services/syntax-module/Chapter 2/Node Annotations.w", 328);
        if (NodeType.IsEnumerated(m, t)) return m.AnnotationAllowed[t - NodeType.EnumeratedNtBase, annot];
        return false;
    }

    /// <summary>Removes any annotation not valid for the node's (new) type.</summary>
    public static void ClearInvalid(ParseNode pn)
    {
        var m = pn.Module;
        var nt = Node.GetType(pn);
        while (pn.Annotations is not null && !IsAllowed(m, nt, pn.Annotations.AnnotationId))
            pn.Annotations = pn.Annotations.NextAnnotation;
        for (var pna = pn.Annotations; pna is not null; pna = pna.NextAnnotation)
            if (pna.NextAnnotation is not null && !IsAllowed(m, nt, pna.NextAnnotation.AnnotationId))
                pna.NextAnnotation = pna.NextAnnotation.NextAnnotation;
    }
}
