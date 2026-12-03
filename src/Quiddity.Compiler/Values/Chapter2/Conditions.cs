// Ported from Inform 7, values module: Chapter 2/Conditions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public static partial class Conditions
{
    public static ParseNode? New(CompilerModule cm, TimePeriod? tp)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.TestPropositionNt);
        AttachHistoricRequirement(cm, spec, tp);
        return spec;
    }

    public static ParseNode? NewLOGICALAND(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.LogicalAndNt);
        spec.Down = spec1;
        spec.Down!.Next = spec2;
        return spec;
    }

    public static ParseNode? NewLOGICALOR(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.LogicalOrNt);
        spec.Down = spec1;
        spec.Down!.Next = spec2;
        return spec;
    }

    public static ParseNode? Negate(CompilerModule cm, ParseNode? cond)
    {
        if (Node.Is(cond, SpecAnnot.LogicalNotNt)) return cond!.Down;
        var spec = Node.NewWithWords(cm.Syntax, SpecAnnot.LogicalNotNt, Node.GetText(cond));
        spec.Down = cond;
        return spec;
    }

    public static ParseNode? NewTESTPROPOSITION(CompilerModule cm, PcalcProp? prop)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.TestPropositionNt);
        SpecAnnot.Proposition.Set(spec, prop);
        return spec;
    }

    public static ParseNode? NewTESTPHRASEOPTION(CompilerModule cm, int optNum)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.TestPhraseOptionNt);
        Annotations.WriteInt(spec, CoreModule.PhraseOptionAnnot, optNum);
        return spec;
    }

    public static ParseNode? AttachTense(CompilerModule cm, ParseNode? cond, int t)
    {
        ParseNode? spec;
        var gu = Stock.NewUsage(cm.Linguistics, null, Task.LanguageOfSyntax(cm));
        Stock.AddFormToUsage(gu, Lcon.SetTense(Lcon.Base(), t));
        if (Node.Is(cond, SpecAnnot.LogicalTenseNt))
        {
            spec = cond;
        }
        else
        {
            spec = Node.NewWithWords(cm.Syntax, SpecAnnot.LogicalTenseNt, Node.GetText(cond));
            spec.Down = cond;
        }
        SpecAnnot.TenseMarker.Set(spec!, gu);
        return spec;
    }

    public static ParseNode? AttachHistoricRequirement(CompilerModule cm, ParseNode? cond, TimePeriod? tp)
    {
        if (Node.Is(cond, NodeType.AmbiguityNt))
        {
            ParseNode? amb = null;
            for (cond = cond!.Down; cond is not null; cond = cond.NextAlternative)
            {
                var reading = Node.Duplicate(cond);
                reading.NextAlternative = null;
                reading = AttachHistoricRequirement(cm, reading, tp);
                if (!Node.Is(reading, NodeType.UnknownNt))
                    amb = SyntaxTree.AddReading(amb, reading, Node.GetText(cond));
            }
            return amb;
        }
        ParseNode? spec;
        if (Node.Is(cond, SpecAnnot.LogicalTenseNt))
        {
            spec = cond;
        }
        else
        {
            spec = Node.NewWithWords(cm.Syntax, SpecAnnot.LogicalTenseNt, Node.GetText(cond));
            spec.Down = cond;
        }
        SpecAnnot.ConditionTense.Set(spec!, tp);
        return spec;
    }

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec)
    {
        if (Specifications.IsDescription(cm, spec) != 0)
        {
            Descriptions.WriteOutInEnglish(cm, OUT, spec);
        }
        else if (Node.Is(spec, SpecAnnot.TestValueNt) && Node.Is(spec!.Down, SpecAnnot.ConstantNt))
        {
            var K = Specifications.ToKind(cm, spec.Down);
            if (K is not null)
            {
                KindsTextual.WriteArticled(cm.Kinds, OUT, K);
                return;
            }
        }
        else
        {
            cm.Foundation.WriteTo(OUT, "a condition");
        }
    }

    public static int CompareSpecificityOfCONDITIONs(CompilerModule cm, ParseNode? spec1, ParseNode? spec2)
    {
        if (spec1 is null && spec2 is null) return 0;
        var count1 = Count(cm, spec1);
        var count2 = Count(cm, spec2);
        if (count1 > count2) return 1;
        if (count1 < count2) return -1;
        return 0;
    }

    public static int Count(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) return 0;
        if (Specifications.IsCondition(cm, spec) == 0) return 1;
        switch (Node.GetType(spec))
        {
            case SpecAnnot.LogicalAndNt:
                return Count(cm, spec.Down) + Count(cm, spec.Down!.Next);
            case SpecAnnot.LogicalOrNt:
                return -1;
            case SpecAnnot.LogicalNotNt:
                return Count(cm, spec.Down);
            case SpecAnnot.LogicalTenseNt:
                return Count(cm, spec.Down);
            case SpecAnnot.TestPropositionNt:
                return Propositions.Length(Specifications.ToProposition(cm, spec));
            case SpecAnnot.TestPhraseOptionNt:
            case SpecAnnot.TestValueNt:
                return 1;
        }
        return 0;
    }
}
