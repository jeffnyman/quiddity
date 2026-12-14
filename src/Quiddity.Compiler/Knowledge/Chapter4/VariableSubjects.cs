// Ported from Inform 7, knowledge module: Chapter 4/Variable Subjects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public InferenceSubjectFamily? NlvFamily; // nlv_family
}

public static partial class VariableSubjects
{
    private const string Section = "Chapter 4/Variable Subjects.w";
    private static readonly ObjectAnnotation<Kind> KindOfValue = new(CoreModule.KindOfValueAnnot);

    public static InferenceSubjectFamily? Family(CompilerModule cm)
    {
        if (cm.Knowledge.NlvFamily is null)
        {
            var f = InferenceSubjects.NewFamily(cm)!;
            cm.Knowledge.NlvFamily = f;
            f.Methods!.Add(KnowledgeModule.GetDefaultCertaintyInfsMtid, (InfsGetDefaultCertaintyMethod)Certainty);
            f.Methods.Add(KnowledgeModule.CheckModelInfsMtid, (InfsCheckModelMethod)CheckModel);
            f.Methods.Add(KnowledgeModule.GetNameTextInfsMtid, (InfsGetNameTextMethod)GetName);
            f.Methods.Add(KnowledgeModule.EmitAllInfsMtid, (InfsEmitAllMethod)RTVariables.Compile);
        }
        return cm.Knowledge.NlvFamily;
    }

    public static int Certainty(CompilerModule cm, InferenceSubjectFamily? f, InferenceSubject? infs) =>
        Linguistics.Certainty.CertainCe;

    public static NonlocalVariable? ToVariable(CompilerModule cm, InferenceSubject? infs)
    {
        if (infs is not null && infs.InfsFamily == cm.Knowledge.NlvFamily)
            return (NonlocalVariable?)infs.Represents;
        return null;
    }

    public static InferenceSubject? New(CompilerModule cm, NonlocalVariable? nlv) =>
        InferenceSubjects.New(cm, cm.Knowledge.GlobalVariables, Family(cm), nlv, null);

    public static void GetName(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? from, ref Wording W)
    {
        var nlv = ToVariable(cm, from);
        W = nlv!.Name;
    }

    public static Inference? GetInitialValueInference(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (nlv is not null)
        {
            var infs = NonlocalVariables.ToSubject(cm, nlv);
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
                if (PropertyInferences.GetProperty(cm, inf) == cm.Knowledge.PVariableInitialValue)
                    return inf;
        }
        return null;
    }

    public static ParseNode? GetInitialValue(CompilerModule cm, NonlocalVariable? nlv)
    {
        var inf = GetInitialValueInference(cm, nlv);
        if (inf is not null) return PropertyInferences.GetValue(cm, inf);
        return Specifications.NewUNKNOWN(cm, Wordings.EmptyWording);
    }

    public static ParseNode? OriginOfInitialValue(CompilerModule cm, NonlocalVariable? nlv)
    {
        var inf = GetInitialValueInference(cm, nlv);
        if (inf is not null) return Inferences.WhereInferred(cm, inf);
        return null;
    }

    public static int HasInitialValueSet(CompilerModule cm, NonlocalVariable? nlv) =>
        nlv is not null && OriginOfInitialValue(cm, nlv) is not null ? 1 : 0;

    public static int TypecheckInitialValue(CompilerModule cm, NonlocalVariable? nlv, ParseNode? val, int modelCheckingStage)
    {
        if (nlv is null) InternalErrorException.Raise("tried to initialise null variable", "inform7/knowledge-module/Chapter 4/Variable Subjects.w", 106);
        var kindAsDeclared = NonlocalVariables.Kind(cm, nlv);
        var constantKind = Specifications.ToKind(cm, val);
        // Allow the empty list to be used as a list of any kind
        if (KindsK.GetConstruct(constantKind) == cm.Kinds.ConListOf &&
            KindsK.Eq(KindsK.UnaryConstructionMaterial(constantKind), cm.Kinds.KNil) &&
            Lists.LengthOfLl(cm, Node.GetText(val)) == 0 &&
            KindsK.GetConstruct(kindAsDeclared) == cm.Kinds.ConListOf)
        {
            Lists.SetKindOfListAt(cm, Node.GetText(val), kindAsDeclared);
            KindOfValue.Set(val!, kindAsDeclared);
            constantKind = kindAsDeclared;
        }
        var outcome = KindsK.Compatible(cm.Kinds, constantKind, kindAsDeclared);
        var throwProblem = false;
        if (outcome == KindsK.NeverMatch) throwProblem = true;
        if (modelCheckingStage != 0 && outcome == KindsK.SometimesMatch) throwProblem = true;
        if (throwProblem)
        {
            // Issue a problem for an initial value of the wrong kind
            cm.Foundation.Log("Variable: %u; constant: %u\n", kindAsDeclared, constantKind);
            PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
            PM.QuoteWording(cm.Problems, 2, nlv!.Name);
            PM.QuoteWording(cm.Problems, 3, Node.GetText(val));
            CoreProblems.QuoteKind(cm, 4, kindAsDeclared);
            CoreProblems.QuoteKind(cm, 5, constantKind);
            if (KindsBehaviour.IsSubkindOfObject(cm.Kinds, kindAsDeclared) &&
                Rvalues.IsNothingObjectConstant(cm, val) != 0)
            {
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_QuantityKindNothing", Section, 142));
                PM.IssueProblemSegment(cm.Problems,
                    "The sentence %1 tells me that '%2', which should be %4 that varies, is to " +
                    "have the initial value 'nothing'. This is allowed as an 'object which varies', " +
                    "but the rules are stricter for %4.");
                PM.IssueProblemEnd(cm.Problems);
            }
            else
            {
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_GlobalKindWrong", Section, 149));
                PM.IssueProblemSegment(cm.Problems,
                    "The sentence %1 tells me that '%2', which is %4 that varies, " +
                    "should start out with the value '%3', but this is %5 and not %4.");
                if (KindsBehaviour.IsObject(cm.Kinds, constantKind) &&
                    !KindsBehaviour.IsObject(cm.Kinds, kindAsDeclared))
                    PM.IssueProblemSegment(cm.Problems,
                        " %PIn sentences like this, when I can't understand some text, " +
                        "I often assume that it's meant to be a new object. So it may " +
                        "be that you intended '%3' to be something quite different, " +
                        "but I just didn't get it.");
                UsingProblems.DiagnoseFurther(cm);
                PM.IssueProblemEnd(cm.Problems);
            }
            return 0;
        }
        return 1;
    }

    public static void CheckModel(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs)
    {
        var nlv = ToVariable(cm, infs);
        if (nlv is not null)
        {
            // Check that a variable defined in a kit is not given an initial value here
            if (RTVariables.IsInitialisable(cm, nlv) == 0 &&
                nlv.AliasSubject is null &&
                HasInitialValueSet(cm, nlv) != 0)
            {
                cm.Syntax.CurrentSentence = OriginOfInitialValue(cm, nlv);
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(cm.Problems, 2, nlv.Name);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_InaccessibleVariable", Section, 196));
                PM.IssueProblemSegment(cm.Problems,
                    "The sentence %1 tells me that '%2' has a specific initial value, " +
                    "but this is a variable which has been translated into an Inter variable " +
                    "defined in a kit. Any initial value must be given there, and not here.");
                PM.IssueProblemEnd(cm.Problems);
            }
            cm.Syntax.CurrentSentence = OriginOfInitialValue(cm, nlv);
            if (HasInitialValueSet(cm, nlv) != 0)
            {
                var init = GetInitialValue(cm, nlv);
                TypecheckInitialValue(cm, nlv, init, 1);
            }
        }
    }
}
