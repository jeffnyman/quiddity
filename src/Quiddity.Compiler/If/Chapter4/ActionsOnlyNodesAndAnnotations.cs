// Ported from Inform 7, if module: Chapter 4/Actions-Only Nodes and Annotations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

using NA = Quiddity.Compiler.Assertions.AssertionsNodeAnnotations;

public sealed partial class IFModule
{
    public const long ActionNt = 2147483717; // ACTION_NT
    public const int ActionMeaningAnnot = 122; // action_meaning_ANNOT
    public const int ConstantActionNameAnnot = 123; // constant_action_name_ANNOT
    public const int ConstantActionPatternAnnot = 124; // constant_action_pattern_ANNOT
    public const int ConstantExplicitActionAnnot = 125; // constant_explicit_action_ANNOT
    public const int ConstantNamedActionPatternAnnot = 126; // constant_named_action_pattern_ANNOT
    public const int NoDefinedNtValues = 70; // NO_DEFINED_NT_VALUES
}

public static partial class ActionsNodes
{
    public static void NodesAndAnnotations(CompilerModule cm)
    {
        var sx = cm.Syntax;
        NodeType.New(sx, (uint)IFModule.ActionNt, Str.Literal("ACTION_NT"), 0, NodeType.Infty, Diagrams.L3Ncat, NodeType.AssertNflag);

        Annotations.DeclareType(sx, IFModule.ActionMeaningAnnot, (o, p) => WriteActionMeaningANNOT(cm, o, p));
        Annotations.Allow(sx, (uint)IFModule.ActionNt, IFModule.ActionMeaningAnnot);

        Annotations.DeclareType(sx, IFModule.ConstantActionNameAnnot, (o, p) => WriteConstantActionNameANNOT(cm, o, p));
        Annotations.DeclareType(sx, IFModule.ConstantActionPatternAnnot, (o, p) => WriteConstantActionPatternANNOT(cm, o, p));
        Annotations.DeclareType(sx, IFModule.ConstantExplicitActionAnnot, (o, p) => WriteConstantExplicitActionANNOT(cm, o, p));
        Annotations.DeclareType(sx, IFModule.ConstantNamedActionPatternAnnot, (o, p) => WriteConstantNamedActionPatternANNOT(cm, o, p));
        Annotations.Allow(sx, (uint)CoreModule.ConstantNt, IFModule.ConstantActionNameAnnot);
        Annotations.Allow(sx, (uint)CoreModule.ConstantNt, IFModule.ConstantActionPatternAnnot);
        Annotations.Allow(sx, (uint)CoreModule.ConstantNt, IFModule.ConstantNamedActionPatternAnnot);
        Annotations.Allow(sx, (uint)CoreModule.ConstantNt, IFModule.ConstantExplicitActionAnnot);
    }

    public static void WriteActionMeaningANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (NA.ActionMeaning.Get(p) is { } ap)
        {
            cm.Foundation.WriteTo(OUT, " {action meaning: ");
            ActionPatterns.Write(cm, OUT, ap);
            cm.Foundation.WriteTo(OUT, "}");
        }
    }

    public static void WriteConstantActionNameANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (NA.ConstantActionName.Get(p) is { } an)
            cm.Foundation.WriteTo(OUT, " {action name: %W}", ActionNameNames.Tensed(cm, an, Lcon.IsTense));
    }

    public static void WriteConstantActionPatternANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (NA.ConstantActionPattern.Get(p) is { } ap)
        {
            cm.Foundation.WriteTo(OUT, " {action pattern: ");
            ActionPatterns.Write(cm, OUT, ap);
            cm.Foundation.WriteTo(OUT, "}");
        }
    }

    public static void WriteConstantExplicitActionANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (NA.ConstantExplicitAction.Get(p) is { } ea)
        {
            cm.Foundation.WriteTo(OUT, " {explicit action: ");
            ActionPatterns.Write(cm, OUT, ea.AsDescribed);
            cm.Foundation.WriteTo(OUT, "}");
        }
    }

    public static void WriteConstantNamedActionPatternANNOT(CompilerModule cm, TextStream? OUT, ParseNode? p)
    {
        if (NA.ConstantNamedActionPattern.Get(p) is { } nap)
        {
            cm.Foundation.WriteTo(OUT, " {named action pattern: ");
            Nouns.Write(cm.Linguistics, OUT, nap.AsNoun);
            cm.Foundation.WriteTo(OUT, "}");
        }
    }

    public static int IsActionlike(CompilerModule cm, ParseNode? p)
    {
        if (Node.GetType(p) == (uint)IFModule.ActionNt) return 1;
        if (cm.If.KStoredAction is not null && Node.GetType(p) == Diagrams.ProperNounNt)
        {
            var spec = NA.Evaluation.Get(p);
            if (Rvalues.IsCONSTANTOfKind(cm, spec, cm.If.KStoredAction) != 0) return 1;
        }
        return 0;
    }

    public static void ConvertStoredActionConstant(CompilerModule cm, ParseNode? p)
    {
        if (Node.GetType(p) == Diagrams.ProperNounNt)
        {
            var spec = NA.Evaluation.Get(p);
            if (Rvalues.IsCONSTANTOfKind(cm, spec, cm.If.KStoredAction) != 0)
            {
                var ea = NA.ConstantExplicitAction.Get(spec);
                ConvertToACTIONNode(cm, p, ea!.AsDescribed);
            }
        }
    }

    public static void ConvertToACTIONNode(CompilerModule cm, ParseNode? p, ActionPattern? ap)
    {
        Node.SetType(p!, (uint)IFModule.ActionNt);
        NA.ActionMeaning.Set(p!, ap);
        p!.Down = null;
    }

    public static int Creation(CompilerModule cm, ParseNode? px, ParseNode? py)
    {
        if (IsActionlike(cm, px) != 0 && Node.GetType(py) == (uint)CoreModule.CreatedNt)
            Node.SetType(py!, (uint)IFModule.ActionNt);
        if (IsActionlike(cm, px) != 0 && IsActionlike(cm, py) != 0)
        {
            ConvertStoredActionConstant(cm, px);
            ConvertStoredActionConstant(cm, py);
        }
        if (Node.GetType(px) == (uint)IFModule.ActionNt && Node.GetType(py) == Diagrams.KindNt)
            Node.SetType(px!, (uint)CoreModule.CreatedNt);
        return 0;
    }

    public static int UnusualPropertyValueNode(CompilerModule cm, ParseNode? py)
    {
        if (Node.GetType(py) == (uint)IFModule.ActionNt)
        {
            var ap = NA.ActionMeaning.Get(py);
            if (ap is not null)
            {
                var val = ARvalues.FromActionPattern(cm, ap);
                if (Rvalues.IsCONSTANTOfKind(cm, val, cm.If.KStoredAction) != 0)
                {
                    Refiner.GiveSpecToNoun(cm, py, val);
                    return 1;
                }
            }
        }
        return 0;
    }
}
