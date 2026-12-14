// Ported from Inform 7, runtime module: Chapter 5/Conjugations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>verb_conjugation_compilation_data</c>.</summary>
public sealed class VerbConjugationCompilationData
{
    public InterName? VcIname;
    public ParseNode? WhereVcCreated;
}

/// <summary>Upstream's <c>verb_compilation_data</c>.</summary>
public sealed class VerbCompilationData
{
    public PackageRequest? VerbPackage;
}

/// <summary>Upstream's <c>verb_form_compilation_data</c>.</summary>
public sealed class VerbFormCompilationData
{
    public PackageRequest? VfPackage;
    public InterName? VfIname;
    public ParseNode? WhereVfCreated;
}

/// <summary>Compiling verbs, their conjugations and forms (upstream's <c>RTVerbs::</c>).</summary>
public static partial class RTVerbs
{
    private static VerbCompilationData VData(Verb V)
    {
        if (V.CompilationData is not VerbCompilationData d)
        {
            d = new VerbCompilationData();
            V.CompilationData = d;
        }
        return d;
    }

    private static VerbConjugationCompilationData VcData(VerbConjugation vc)
    {
        if (vc.CompilationData is not VerbConjugationCompilationData d)
        {
            d = new VerbConjugationCompilationData();
            vc.CompilationData = d;
        }
        return d;
    }

    private static VerbFormCompilationData VfData(VerbForm vf)
    {
        if (vf.VerbFormCompilation is not VerbFormCompilationData d)
        {
            d = new VerbFormCompilationData();
            vf.VerbFormCompilation = d;
        }
        return d;
    }

    public static void CompileGenericConstants(CompilerModule cm)
    {
        var CV_POS_iname = Hierarchy.Find(cm, CvPosHl);
        var CV_NEG_iname = Hierarchy.Find(cm, CvNegHl);
        var CV_MODAL_INAME_iname = Hierarchy.Find(cm, CvModalHl);
        var CV_MEANING_iname = Hierarchy.Find(cm, CvMeaningHl);

        Emit.NamedNumericConstantSigned(cm, CV_POS_iname, -1);
        Emit.NamedNumericConstantSigned(cm, CV_NEG_iname, -2);
        Emit.NamedNumericConstantSigned(cm, CV_MODAL_INAME_iname, -3);
        Emit.NamedNumericConstantSigned(cm, CV_MEANING_iname, -4);

        Hierarchy.MakeAvailable(cm, CV_POS_iname);
        Hierarchy.MakeAvailable(cm, CV_NEG_iname);
        Hierarchy.MakeAvailable(cm, CV_MODAL_INAME_iname);
        Hierarchy.MakeAvailable(cm, CV_MEANING_iname);
    }

    public static void InitialiseVerb(CompilerModule cm, Verb? V) => VData(V!).VerbPackage = null;

    public static PackageRequest? Package(CompilerModule cm, Verb? V, ParseNode? where)
    {
        if (V is null) InternalErrorException.Raise("no verb identity", "inform7/runtime-module/Chapter 5/Conjugations.w", 46);
        var d = VData(V!);
        d.VerbPackage ??= Hierarchy.LocalPackageTo(cm, VerbsHap, where);
        return d.VerbPackage;
    }

    public static PackageRequest? ModalPackage(CompilerModule cm, ParseNode? where) =>
        Hierarchy.LocalPackageTo(cm, MverbsHap, where);

    public static void InitialiseVc(CompilerModule cm, VerbConjugation? vc)
    {
        var d = VcData(vc!);
        d.VcIname = null;
        d.WhereVcCreated = cm.Syntax.CurrentSentence;
    }

    public static InterName? ConjugationFnIname(CompilerModule cm, VerbConjugation? vc)
    {
        var f = cm.Foundation;
        var d = VcData(vc!);
        if (d.VcIname is null)
        {
            if (vc!.VcConjugates is null)
            {
                var R = ModalPackage(cm, d.WhereVcCreated);
                var ANT = Str.New();
                f.WriteTo(ANT, "%A (modal)",
                    vc.Tabulations[Lcon.ActiveVoice].VcText[Lcon.IsTense, Lcon.PositiveSense, Lcon.ThirdPerson, Lcon.SingularNumber]);
                Hierarchy.ApplyMetadata(cm, R, MverbNameMdHl, ANT);
                var INFT = Str.New();
                f.WriteTo(INFT, "%A", vc.Infinitive);
                Hierarchy.ApplyMetadata(cm, R, MverbInfinitiveMdHl, INFT);
                Hierarchy.ApplyMetadataFromNumber(cm, R, MverbAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(d.WhereVcCreated)));
                d.VcIname = Hierarchy.MakeInameIn(cm, ModalConjugationFnHl, R);
            }
            else
            {
                var R = Package(cm, (Verb)vc.VcConjugates, d.WhereVcCreated);
                var ANT = Str.New();
                f.WriteTo(ANT, "to %A", vc.Infinitive);
                Hierarchy.ApplyMetadata(cm, R, VerbNameMdHl, ANT);
                var INFT = Str.New();
                f.WriteTo(INFT, "%A", vc.Infinitive);
                Hierarchy.ApplyMetadata(cm, R, VerbInfinitiveMdHl, INFT);
                if (vc.VcConjugates is null && !vc.AuxiliaryOnly && vc.InstanceOfVerb)
                    Hierarchy.ApplyMetadataFromNumber(cm, R, VerbMeaninglessMdHl, 1);
                else
                    Hierarchy.ApplyMetadataFromNumber(cm, R, VerbMeaninglessMdHl, 0);
                var MEANING = Str.New();
                ShowMeaning(cm, MEANING, vc);
                if (Str.Len(MEANING) > 0) Hierarchy.ApplyMetadata(cm, R, VerbMeaningMdHl, MEANING);
                TabulateUsages(cm, R, vc, Lcon.IsTense, VerbPresentMdHl);
                TabulateUsages(cm, R, vc, Lcon.WasTense, VerbPastMdHl);
                TabulateUsages(cm, R, vc, Lcon.HasbeenTense, VerbPresentPerfectMdHl);
                TabulateUsages(cm, R, vc, Lcon.HadbeenTense, VerbPastPerfectMdHl);
                Hierarchy.ApplyMetadataFromNumber(cm, R, VerbAtMdHl,
                    (uint)Wordings.FirstWn(Node.GetText(d.WhereVcCreated)));
                d.VcIname = Hierarchy.MakeInameIn(cm, NonmodalConjugationFnHl, R);
            }
        }
        return d.VcIname;
    }

    public static void ShowMeaning(CompilerModule cm, TextStream? OUT, VerbConjugation? vc)
    {
        foreach (var vu in cm.Foundation.Memory.LoopOver<VerbUsage>())
            if (vu.VuLexEntry == vc)
            {
                if (vu.WhereVuCreated is not null)
                    RTAdjectives.IndexLink(cm, OUT, Wordings.FirstWn(Node.GetText(vu.WhereVuCreated)));
                var vf = Verbs.BaseForm(VerbUsages.GetVerb(cm.Linguistics, vu));
                ShowRelation(cm, OUT, vf);
                return;
            }
        foreach (var prep in cm.Foundation.Memory.LoopOver<Preposition>())
            if (prep.PrepLexEntry == vc)
            {
                if (prep.WherePrepCreated is not null)
                    RTAdjectives.IndexLink(cm, OUT, Wordings.FirstWn(Node.GetText(prep.WherePrepCreated)));
                var vf = Verbs.FindForm(cm.Linguistics.CopularVerb, prep, null);
                ShowRelation(cm, OUT, vf);
                return;
            }
        cm.Foundation.WriteTo(OUT, "(for saying only)");
    }

    public static void ShowRelation(CompilerModule cm, TextStream? OUT, VerbForm? vf)
    {
        var bp = (BinaryPredicate?)VerbMeanings.GetRegularMeaningOfForm(cm.Linguistics, vf);
        if (bp is not null)
        {
            if (!bp.RightWayRound)
            {
                bp = bp.Reversal!;
                cm.Foundation.WriteTo(OUT, "reversed ");
            }
            cm.Words.WordAssemblages.Index(OUT, bp.RelationName);
        }
        else if (Verbs.HasSpecialMeanings(vf))
            cm.Foundation.WriteTo(OUT, " (a meaning internal to Inform)");
        else
            cm.Foundation.WriteTo(OUT, " (for saying only)");
    }

    public static void TabulateUsages(CompilerModule cm, PackageRequest? R, VerbConjugation? vc, int tense, int hl)
    {
        var f = cm.Foundation;
        var USAGES = Str.New();
        var c = 0;
        var by = WideText.FromString("by");
        foreach (var vu in f.Memory.LoopOver<VerbUsage>())
            if (vu.VuLexEntry == vc && !VerbUsages.IsUsedNegatively(vu) &&
                VerbUsages.GetTenseUsed(vu) == tense)
            {
                var lastword = WordAssemblages.LastWord(vu.VuText);
                if (c++ > 0) f.WriteTo(USAGES, "; ");
                var isBy = Wide.Cmp(Vocabulary.GetExemplar(lastword!, false).AsSpan(), by.AsSpan()) == 0;
                f.WriteTo(USAGES, isBy ? "B " : "A ");
                cm.Words.WordAssemblages.Index(USAGES, vu.VuText);
                f.WriteTo(USAGES, isBy ? "A" : "B");
            }
        if (Str.Len(USAGES) > 0) Hierarchy.ApplyMetadata(cm, R, hl, USAGES);
    }

    public static void CompileConjugations(CompilerModule cm)
    {
        var f = cm.Foundation;
        foreach (var vc in f.Memory.LoopOver<VerbConjugation>())
        {
            var desc = Str.New();
            f.WriteTo(desc, "conjugation of '%A'", vc.Infinitive);
            Sequence.Queue(cm, VcCompilationAgent, vc, desc);
        }
        foreach (var prep in f.Memory.LoopOver<Preposition>())
        {
            var desc = Str.New();
            f.WriteTo(desc, "preposition '%A'", prep.PrepText);
            Sequence.Queue(cm, PrepCompilationAgent, prep, desc);
        }
    }

    public static void PrepCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var prep = (Preposition)t!.Data!;
        var pack = Hierarchy.LocalPackageTo(cm, PrepositionsHap, prep.WherePrepCreated);
        var ANT = Str.New();
        cm.Foundation.WriteTo(ANT, "%A", prep.PrepText);
        Hierarchy.ApplyMetadata(cm, pack, PrepositionNameMdHl, ANT);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, PrepositionAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(prep.WherePrepCreated)));
    }

    public static void VcCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var vc = (VerbConjugation)t!.Data!;
        var KValue = cm.Kinds.KValue;
        var save = ImperativeFunctions.Begin(cm, ConjugationFnIname(cm, vc));
        var fn_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("fn"));
        var vp_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("vp"));
        var t_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("t"));
        var modal_to_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("modal_to"));

        EmitCode.Inv(cm, SwitchBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, fn_s);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitConjCase(cm, 1, vc, vc.Infinitive, modal_to_s);
        EmitConjCase(cm, 2, vc, vc.PastParticiple, modal_to_s);
        EmitConjCase(cm, 3, vc, vc.PresentParticiple, modal_to_s);

        var tab = vc.Tabulations[Lcon.ActiveVoice];
        var modalVerb = false;
        for (var sense = 0; sense < Lcon.NoKnownSenses; sense++)
            for (var tense = 0; tense < Lcon.NoKnownTenses; tense++)
                for (var person = 0; person < Lcon.NoKnownPersons; person++)
                    for (var number = 0; number < Lcon.NoKnownNumbers; number++)
                        if (tab.ModalAuxiliaryUsage[tense, sense, person, number] != 0)
                            modalVerb = true;

        var vi = (Verb?)vc.VcConjugates;
        var vm = vi is not null ? Verbs.FirstUnspecialMeaningOfVerbForm(Verbs.BaseForm(vi)) : null;
        var meaning = (BinaryPredicate?)VerbMeanings.GetRegularMeaning(cm.Linguistics, vm);
        var relIname = Hierarchy.Find(cm, MeaninglessRrHl);
        var copular = cm.Linguistics.CopularVerb;
        if (copular is not null && vc == copular.Conjugation)
            relIname = RTRelations.Iname(cm, cm.Calculus.REquality);
        else if (meaning is not null) relIname = RTRelations.Iname(cm, meaning);

        EmitCode.Inv(cm, CaseBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, CvModalHl));
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        if (modalVerb) EmitCode.Rtrue(cm);
        else EmitCode.Rfalse(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Inv(cm, CaseBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, CvMeaningHl));
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, relIname);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        for (var sense = 0; sense < 2; sense++)
        {
            var senseIname = Hierarchy.Find(cm, CvPosHl);
            if (sense == 1) senseIname = Hierarchy.Find(cm, CvNegHl);
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, senseIname);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, SwitchBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, KValue, t_s);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitTenseCases(cm, vc, sense, vp_s, modal_to_s);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        ImperativeFunctions.End(cm, save);
    }

    private static void EmitConjCase(CompilerModule cm, uint n, VerbConjugation vc, WordAssemblage wa, InterSymbol? modal_to_s)
    {
        EmitCode.Inv(cm, CaseBip);
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, n);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        ConjFromWa(cm, ref wa, vc, modal_to_s, 0);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
    }

    private static void EmitTenseCases(CompilerModule cm, VerbConjugation vc, int sense, InterSymbol? vp_s, InterSymbol? modal_to_s)
    {
        var KValue = cm.Kinds.KValue;
        var tab = vc.Tabulations[Lcon.ActiveVoice];
        for (var tense = 0; tense < Lcon.NoKnownTenses; tense++)
        {
            bool someExist = false, someDontExist = false, someDiffer = false,
                someExcept3PSDiffer = false, someAreModal = false;
            WordAssemblage? common = null, commonExcept3PS = null;
            for (var person = 0; person < Lcon.NoKnownPersons; person++)
                for (var number = 0; number < Lcon.NoKnownNumbers; number++)
                {
                    var wa = tab.VcText[tense, sense, person, number];
                    if (WordAssemblages.Nonempty(wa))
                    {
                        if (someExist)
                        {
                            if (!WordAssemblages.Eq(wa, common!.Value))
                                someDiffer = true;
                            if (person != Lcon.ThirdPerson || number != Lcon.SingularNumber)
                            {
                                if (commonExcept3PS is null) commonExcept3PS = wa;
                                else if (!WordAssemblages.Eq(wa, commonExcept3PS.Value))
                                    someExcept3PSDiffer = true;
                            }
                        }
                        else
                        {
                            someExist = true;
                            common = wa;
                            if (person != Lcon.ThirdPerson || number != Lcon.SingularNumber)
                                commonExcept3PS = wa;
                        }
                        if (tab.ModalAuxiliaryUsage[tense, sense, person, number] != 0)
                            someAreModal = true;
                    }
                    else someDontExist = true;
                }
            if (!someExist) continue;
            EmitCode.Inv(cm, CaseBip);
            EmitCode.Down(cm);
            EmitCode.ValNumber(cm, (uint)(tense + 1));
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            if (someDiffer || someAreModal)
            {
                if (someExcept3PSDiffer || someDontExist || someAreModal)
                {
                    EmitCode.Inv(cm, SwitchBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, vp_s);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    for (var person = 0; person < Lcon.NoKnownPersons; person++)
                        for (var number = 0; number < Lcon.NoKnownNumbers; number++)
                        {
                            var wa = tab.VcText[tense, sense, person, number];
                            if (WordAssemblages.Nonempty(wa))
                            {
                                EmitCode.Inv(cm, CaseBip);
                                EmitCode.Down(cm);
                                var part = (uint)person + 3 * (uint)number + 1;
                                EmitCode.ValNumber(cm, part);
                                EmitCode.Code(cm);
                                EmitCode.Down(cm);
                                var mau = tab.ModalAuxiliaryUsage[tense, sense, person, number];
                                ConjFromWa(cm, ref wa, vc, modal_to_s, mau);
                                EmitCode.Up(cm);
                                EmitCode.Up(cm);
                            }
                        }
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
                else
                {
                    EmitCode.Inv(cm, IfelseBip);
                    EmitCode.Down(cm);
                    EmitCode.Inv(cm, EqBip);
                    EmitCode.Down(cm);
                    EmitCode.ValSymbol(cm, KValue, vp_s);
                    EmitCode.ValNumber(cm, 3);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    var wa3 = tab.VcText[tense, sense, Lcon.ThirdPerson, Lcon.SingularNumber];
                    ConjFromWa(cm, ref wa3, vc, modal_to_s, 0);
                    EmitCode.Up(cm);
                    EmitCode.Code(cm);
                    EmitCode.Down(cm);
                    var wa1 = tab.VcText[tense, sense, Lcon.FirstPerson, Lcon.SingularNumber];
                    ConjFromWa(cm, ref wa1, vc, modal_to_s, 0);
                    EmitCode.Up(cm);
                    EmitCode.Up(cm);
                }
            }
            else
            {
                var wa = tab.VcText[tense, sense, Lcon.FirstPerson, Lcon.SingularNumber];
                ConjFromWa(cm, ref wa, vc, modal_to_s, 0);
            }
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static void ConjugateVerbInvokeEmit(CompilerModule cm, VerbConjugation? vc, VerbConjugation? modal, int negated)
    {
        var KValue = cm.Kinds.KValue;
        var cvPos = Hierarchy.Find(cm, CvPosHl);
        var cvNeg = Hierarchy.Find(cm, CvNegHl);
        if (modal is not null)
        {
            EmitCode.Call(cm, ConjugationFnIname(cm, modal));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, negated != 0 ? cvNeg : cvPos);
            EmitCode.Call(cm, Hierarchy.Find(cm, PntovpHl));
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, StoryTenseHl));
            EmitCode.ValIname(cm, KValue, ConjugationFnIname(cm, vc));
            EmitCode.Up(cm);
        }
        else
        {
            EmitCode.Call(cm, ConjugationFnIname(cm, vc));
            EmitCode.Down(cm);
            EmitCode.ValIname(cm, KValue, negated != 0 ? cvNeg : cvPos);
            EmitCode.Call(cm, Hierarchy.Find(cm, PntovpHl));
            EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, StoryTenseHl));
            EmitCode.Up(cm);
        }
        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefIname(cm, cm.Kinds.KNumber, Hierarchy.Find(cm, Say_PHl));
        EmitCode.ValNumber(cm, 1);
        EmitCode.Up(cm);
    }

    public static void InitialiseVerbForm(CompilerModule cm, VerbForm? VF)
    {
        var d = VfData(VF!);
        d.VfPackage = null;
        d.VfIname = null;
        d.WhereVfCreated = cm.Syntax.CurrentSentence;
    }

    public static PackageRequest? FormPackage(CompilerModule cm, VerbForm? vf)
    {
        var d = VfData(vf!);
        if (d.VfPackage is null)
        {
            var R = Package(cm, vf!.UnderlyingVerb, d.WhereVfCreated);
            d.VfPackage = Hierarchy.PackageWithin(cm, VerbFormsHap, R);
        }
        return d.VfPackage;
    }

    public static InterName? FormFnIname(CompilerModule cm, VerbForm? vf)
    {
        var d = VfData(vf!);
        d.VfIname ??= Hierarchy.MakeInameIn(cm, FormFnHl, FormPackage(cm, vf));
        return d.VfIname;
    }

    public static void CompileForms(CompilerModule cm)
    {
        foreach (var vf in cm.Foundation.Memory.LoopOver<VerbForm>())
            if (VerbFormIsInstance(cm, vf) != 0)
            {
                var desc = Str.New();
                cm.Foundation.WriteTo(desc, "form of '%A'", vf.UnderlyingVerb.Conjugation!.Infinitive);
                Sequence.Queue(cm, VfCompilationAgent, vf, desc);
            }
    }

    public static int VerbFormIsInstance(CompilerModule cm, VerbForm? vf)
    {
        var vc = vf!.UnderlyingVerb.Conjugation;
        if (vc is not null && !vc.AuxiliaryOnly && vc.InstanceOfVerb &&
            (vf.Preposition is null || vf.UnderlyingVerb != cm.Linguistics.CopularVerb))
            return 1;
        return 0;
    }

    public static void VfCompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var vf = (VerbForm)t!.Data!;
        var KValue = cm.Kinds.KValue;

        var P = FormPackage(cm, vf);
        Emit.InameConstant(cm, Hierarchy.MakeInameIn(cm, FormValueMdHl, P), KValue, FormFnIname(cm, vf));
        Emit.NumericConstant(cm, Hierarchy.MakeInameIn(cm, FormSortingMdHl, P), (uint)vf.AllocationId);

        var vc = vf.UnderlyingVerb.Conjugation!;
        var save = ImperativeFunctions.Begin(cm, FormFnIname(cm, vf));
        var fn_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("fn"));
        var vp_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("vp"));
        var t_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("t"));
        var modal_to_s = LocalVariables.NewOtherAsSymbol(cm, Str.Literal("modal_to"));

        var C = Str.New();
        cm.Foundation.WriteTo(C, "%A", vf.InfinitiveReferenceText);
        EmitCode.Comment(cm, C);

        EmitCode.Inv(cm, StoreBip);
        EmitCode.Down(cm);
        EmitCode.RefSymbol(cm, KValue, t_s);
        EmitCode.Call(cm, ConjugationFnIname(cm, vc));
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, fn_s);
        EmitCode.ValSymbol(cm, KValue, vp_s);
        EmitCode.ValSymbol(cm, KValue, t_s);
        EmitCode.ValSymbol(cm, KValue, modal_to_s);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, fn_s);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, CvModalHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, t_s);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        var vm = vf.ListOfSenses!.Vm;
        var relIname = Hierarchy.Find(cm, MeaninglessRrHl);
        var meaning = (BinaryPredicate?)VerbMeanings.GetRegularMeaning(cm.Linguistics, vm);
        var copular = cm.Linguistics.CopularVerb;
        if (copular is not null && vc == copular.Conjugation)
            relIname = RTRelations.Iname(cm, cm.Calculus.REquality);
        else if (meaning is not null) relIname = RTRelations.Iname(cm, meaning);

        EmitCode.Inv(cm, IfBip);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, KValue, fn_s);
        EmitCode.ValIname(cm, KValue, Hierarchy.Find(cm, CvMeaningHl));
        EmitCode.Up(cm);
        EmitCode.Code(cm);
        EmitCode.Down(cm);
        EmitCode.Inv(cm, ReturnBip);
        EmitCode.Down(cm);
        EmitCode.ValIname(cm, KValue, relIname);
        EmitCode.Up(cm);
        EmitCode.Up(cm);
        EmitCode.Up(cm);

        if (vf.Preposition is not null)
        {
            var T = Str.New();
            cm.Foundation.WriteTo(T, " %A", vf.Preposition.PrepText);
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, T);
            EmitCode.Up(cm);
        }

        ImperativeFunctions.End(cm, save);
    }

    public static void ConjFromWa(CompilerModule cm, ref WordAssemblage wa, VerbConjugation? vc, InterSymbol? modalToS, int mau)
    {
        EmitCode.Inv(cm, PrintBip);
        EmitCode.Down(cm);
        var OUT = Str.New();
        var inf = vc!.Infinitive;
        if (TakesContractionForm(cm, ref wa) == 0 && TakesContractionForm(cm, ref inf) != 0)
            cm.Foundation.WriteTo(OUT, " ");
        var words = WordAssemblages.AsArray(wa, out var n);
        for (var i = 0; i < n; i++)
        {
            if (i > 0) cm.Foundation.WriteTo(OUT, " ");
            cm.Foundation.WriteTo(OUT, "%V", words[i]);
        }
        EmitCode.ValText(cm, OUT);
        EmitCode.Up(cm);
        if (mau != 0)
        {
            EmitCode.Inv(cm, IfBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, modalToS);
            EmitCode.Code(cm);
            EmitCode.Down(cm);
            EmitCode.Inv(cm, PrintBip);
            EmitCode.Down(cm);
            EmitCode.ValText(cm, Str.Literal(" "));
            EmitCode.Up(cm);
            EmitCode.Inv(cm, Indirect1vBip);
            EmitCode.Down(cm);
            EmitCode.ValSymbol(cm, cm.Kinds.KValue, modalToS);
            EmitCode.ValNumber(cm, (uint)mau);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
            EmitCode.Up(cm);
        }
    }

    public static int TakesContractionForm(CompilerModule cm, ref WordAssemblage wa)
    {
        var ve = WordAssemblages.FirstWord(wa);
        if (ve is null) return 0;
        var p = Vocabulary.GetExemplar(ve, false);
        if (p[0] == '\'') return 1;
        return 0;
    }
}
