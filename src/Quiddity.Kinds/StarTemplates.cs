// Ported from Inform 7, kinds module: Chapter 4/Star Templates.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>A recorded invention, a.k.a. star template (upstream's <c>kind_template_definition</c>).</summary>
public sealed class KindTemplateDefinition : Allocated
{
    /// <summary>Including the asterisk, for example <c>*PRINTING-ROUTINE</c>.</summary>
    public TextStream? TemplateName;

    public TextStream? TemplateText;
}

/// <summary>An intention to transcribe a template for a constructor (upstream's <c>star_invention</c>).</summary>
public sealed class StarInvention : Allocated
{
    public KindTemplateDefinition? Template;
    public KindConstructor? Apropos;
    public TextFilePosition? Origin;
}

/// <summary>Allowing Neptune files to generate additional source text (upstream's <c>StarTemplates::</c>).</summary>
public static class StarTemplates
{
    public static KindTemplateDefinition New(KindsModule m, TextStream? name)
    {
        var ttd = m.Foundation.Memory.Create<KindTemplateDefinition>();
        ttd.TemplateName = Str.Duplicate(name);
        return ttd;
    }

    public static KindTemplateDefinition? ParseName(KindsModule m, TextStream? name)
    {
        foreach (var ttd in m.Foundation.Memory.LoopOver<KindTemplateDefinition>())
            if (Str.Eq(name, ttd.TemplateName))
                return ttd;
        return null;
    }

    public static bool Recording(KindsModule m) => m.CurrentKindTemplate is not null;

    public static void Begin(KindsModule m, TextStream? name, TextFilePosition? tfp)
    {
        if (m.CurrentKindTemplate is not null)
            NeptuneFiles.Error(m, name, Str.Literal("first stt still recording"), tfp);
        if (ParseName(m, name) is not null)
            NeptuneFiles.Error(m, name, Str.Literal("duplicate definition of source text template"), tfp);
        m.CurrentKindTemplate = New(m, name);
        m.CurrentKindTemplate.TemplateText = OpenSpool(m);
    }

    public static void RecordLine(KindsModule m, TextStream line, TextFilePosition? tfp) => RecordToSpool(m, line, tfp);

    public static void End(KindsModule m, TextStream? command, TextFilePosition? tfp)
    {
        if (m.CurrentKindTemplate is null)
            NeptuneFiles.Error(m, command, Str.Literal("no stt currently recording"), tfp);
        else
            CloseSpool(m);
        m.CurrentKindTemplate = null;
    }

    /// <summary>Records the intention to transcribe a template for a constructor.</summary>
    public static void Note(KindsModule m, KindTemplateDefinition? ttd, KindConstructor con, TextFilePosition? tfp)
    {
        var i = m.Foundation.Memory.Create<StarInvention>();
        i.Template = ttd;
        i.Apropos = con;
        i.Origin = tfp;
    }

    /// <summary>
    /// Acts on the intentions recorded: a template applied to a protocol is applied to every
    /// definite base kind conforming to it.
    /// </summary>
    public static void TranscribeAll(KindsModule m, ParseNodeTree t)
    {
        foreach (var i in m.Foundation.Memory.LoopOver<StarInvention>())
        {
            if (i.Apropos!.Group == KindConstructors.ProtocolGrp)
            {
                foreach (var k in Kinds.LoopOverBaseKinds(m))
                    if (KindsBehaviour.Definite(m, k) && !Kinds.Eq(k, m.KNil) && !Kinds.Eq(k, m.KVoid) &&
                        Kinds.ConformsTo(m, k, Kinds.BaseConstruction(m, i.Apropos)))
                        Transcribe(m, t, i.Template, k.Construct, i.Origin);
            }
            else
            {
                Transcribe(m, t, i.Template, i.Apropos, i.Origin);
            }
        }
    }

    /// <summary>Applies a single template to a definitely known constructor.</summary>
    public static void Transcribe(KindsModule m, ParseNodeTree t, KindTemplateDefinition? ttd, KindConstructor con,
        TextFilePosition? tfp)
    {
        if (ttd is null)
        {
            NeptuneFiles.Error(m, null, Str.Literal("tried to transcribe missing source text template"), tfp);
            return;
        }
        if (m.CoreModulePresent && m.ParsingFeatureInactive is not null && m.ParsingFeatureInactive() &&
            Str.Eq(ttd.TemplateName, Str.Literal("*UNDERSTOOD-VARIABLE")))
            return;
        var p = ttd.TemplateText;
        var i = 0;
        while (Str.GetAt(p, i) != 0)
        {
            if (Str.GetAt(p, i) == '\n' || Str.GetAt(p, i) == ' ')
            {
                i++;
                continue;
            }
            var templateLineBuffer = Str.New();
            var terminator = 0;
            // Transcribe one line of the template into the line buffer
            while (Str.GetAt(p, i) != 0 && Str.GetAt(p, i) != '\n')
            {
                if (Str.GetAt(p, i) == '<')
                {
                    var templateWildcardBuffer = Str.New();
                    i++;
                    while (Str.GetAt(p, i) != 0 && Str.GetAt(p, i) != '\n' && Str.GetAt(p, i) != '>')
                        Streams.PutC(Str.GetAt(p, i++), templateWildcardBuffer);
                    i++;
                    // Transcribe the template wildcard
                    if (Str.EqWideString(templateWildcardBuffer, "kind"))
                        TranscribeConstructorName(m, templateLineBuffer, con, false);
                    else if (Str.EqWideString(templateWildcardBuffer, "lower-case-kind"))
                        TranscribeConstructorName(m, templateLineBuffer, con, true);
                    else if (Str.EqWideString(templateWildcardBuffer, "say-function"))
                        m.Foundation.WriteTo(templateLineBuffer, "%S", con.PrintIdentifier);
                    else if (Str.EqWideString(templateWildcardBuffer, "compare-function"))
                        m.Foundation.WriteTo(templateLineBuffer, "%S", con.ComparisonRoutine);
                    else
                        NeptuneFiles.Error(m, templateWildcardBuffer,
                            Str.Literal("no such source text template wildcard"), tfp);
                }
                else Streams.PutC(Str.GetAt(p, i++), templateLineBuffer);
            }
            if (Str.GetLastChar(templateLineBuffer) == '.')
            {
                Str.DeleteLastCharacter(templateLineBuffer);
                terminator = '.';
            }
            if (Str.GetLastChar(templateLineBuffer) == ':')
            {
                Str.DeleteLastCharacter(templateLineBuffer);
                terminator = ':';
            }
            if (Str.Len(templateLineBuffer) > 0)
            {
                var xw = m.Words.Feeds.FeedText(templateLineBuffer);
                if (terminator != 0) Sentences.MakeNode(t, xw, (char)terminator);
            }
        }
    }

    public static void TranscribeConstructorName(KindsModule m, TextStream? output, KindConstructor con, bool lowerCase)
    {
        var f = m.Foundation;
        var w = Wordings.EmptyWording;
        if (con.DtTag is not null) w = KindConstructors.GetName(m, con, false);
        if (Wordings.Nonempty(w))
        {
            if (KindConstructors.Arity(con) > 0)
            {
                var fullLength = Wordings.Length(w);
                var w1 = Wordings.FirstWn(w);
                for (var i = 0; i < fullLength; i++)
                {
                    if (i > 0) Streams.PutC(' ', output);
                    var ve = m.Words.Lexer.Word(w1 + i);
                    if (ve == m.Words.Vocabulary.StrokeV) break;
                    if (ve == m.Words.LoadPreform.CapitalKV || ve == m.Words.LoadPreform.CapitalLV) f.WriteTo(output, "value");
                    else f.WriteTo(output, "%V", ve);
                }
            }
            else
            {
                if (lowerCase) f.WriteTo(output, "%+W", w);
                else f.WriteTo(output, "%W", w);
            }
        }
    }

    // ------------------------------------------------------------------------
    // Recording mode

    public static TextStream OpenSpool(KindsModule m)
    {
        m.KindRecording = Str.New();
        return m.KindRecording;
    }

    public static void RecordToSpool(KindsModule m, TextStream line, TextFilePosition? tfp)
    {
        if (m.KindRecording is null)
            NeptuneFiles.Error(m, line, Str.Literal("can't record outside recording"), tfp);
        else
            m.Foundation.WriteTo(m.KindRecording, "%S\n", line);
    }

    public static void CloseSpool(KindsModule m) => m.KindRecording = null;
}
