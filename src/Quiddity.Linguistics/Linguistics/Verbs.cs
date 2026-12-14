// Ported from Inform 7, linguistics module: Chapter 3/Verbs.w, Chapter 3/Verb Meanings.w
// and Chapter 3/Special Meanings.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Linguistics;

/// <summary>A verb, such as "to carry" (upstream's <c>verb</c>).</summary>
public sealed class Verb : Allocated
{
    public VerbConjugation? Conjugation;
    public VerbForm? FirstForm;
    public VerbForm? BaseForm;
    public LinguisticStockItem InStock = null!;

    /// <summary>Upstream's <c>compilation_data</c>, with <c>VERB_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public object? CompilationData;
}

/// <summary>A verb with prepositions, such as "to be on" (upstream's <c>verb_form</c>).</summary>
public sealed class VerbForm : Allocated
{
    public Verb UnderlyingVerb = null!;
    public Preposition? Preposition;
    public Preposition? SecondClausePreposition;

    /// <summary>A bitmap of the <c>*FsBit</c> values of <see cref="Verbs"/>.</summary>
    public int FormStructures;

    /// <summary>For example, "translate into".</summary>
    public WordAssemblage InfinitiveReferenceText;

    /// <summary>For example, "translate into".</summary>
    public WordAssemblage PosReferenceText;

    /// <summary>For example, "do not translate into".</summary>
    public WordAssemblage NegReferenceText;

    public VerbSense? ListOfSenses;

    /// <summary>
    /// The sense holding the first unspecial meaning (upstream's <c>first_unspecial_meaning</c>,
    /// a pointer to that sense's meaning).
    /// </summary>
    public VerbSense? FirstUnspecialMeaning;

    /// <summary>Within the linked list for the verb.</summary>
    public VerbForm? NextForm;

    public LinguisticStockItem InStock = null!;

    /// <summary>Upstream's <c>verb_form_compilation</c>, with <c>VERB_FORM_COMPILATION_LINGUISTICS_CALLBACK</c>.</summary>
    public object? VerbFormCompilation;
}

/// <summary>One sense of a verb form (upstream's <c>verb_sense</c>).</summary>
public sealed class VerbSense : Allocated
{
    /// <summary>
    /// The meaning: upstream keeps the structure in the sense itself, so this object
    /// belongs to the sense, and is overwritten in place rather than replaced.
    /// </summary>
    public VerbMeaning Vm { get; } = new();

    /// <summary>Within the linked list for the verb form.</summary>
    public VerbSense? NextSense;
}

/// <summary>
/// What a verb means (upstream's <c>verb_meaning</c>, a structure passed by value: use
/// <see cref="Copy"/> where upstream copies one).
/// </summary>
public sealed class VerbMeaning
{
    /// <summary>True if this has been reversed.</summary>
    public bool TakeMeaningReversed;

    /// <summary>In <c>inform7</c>, a binary predicate.</summary>
    public IVerbMeaningRelation? RegularMeaning;

    public SpecialMeaningHolder? SpecialMeaning;

    public Verb? TakeMeaningFrom;

    /// <summary>At which sentence this is assigned to a form.</summary>
    public ParseNode? WhereAssigned;

    public VerbMeaning Copy() => (VerbMeaning)MemberwiseClone();

    /// <summary>Upstream's structure assignment into this object.</summary>
    public void CopyFrom(VerbMeaning vm)
    {
        TakeMeaningReversed = vm.TakeMeaningReversed;
        RegularMeaning = vm.RegularMeaning;
        SpecialMeaning = vm.SpecialMeaning;
        TakeMeaningFrom = vm.TakeMeaningFrom;
        WhereAssigned = vm.WhereAssigned;
    }
}

/// <summary>A special meaning of a verb (upstream's <c>special_meaning_holder</c>).</summary>
public sealed class SpecialMeaningHolder : Allocated
{
    public SpecialMeaningFn? SmFunc;
    public TextStream SmName = null!;
    public int MetadataN;
}

/// <summary>Verbs (upstream's <c>Verbs::</c>).</summary>
public static class Verbs
{
    /// <summary>Upstream's form structure bits.</summary>
    public const int SvoFsBit = 1;
    public const int VoFsBit = 2;
    public const int SvooFsBit = 4;
    public const int VooFsBit = 8;

    internal static void CreateCategory(LinguisticsModule m)
    {
        m.VerbsCategory = Stock.NewCategory(m, Str.Literal("verb"));
        m.VerbsCategory.LogItem = (cat, data) => LogVerb(m, m.Foundation.DebugLog, (Verb?)data);
    }

    public static Verb? FromLcon(LinguisticsModule m, int lcon) => (Verb?)Stock.FromLcon(m, lcon)?.Data;

    public static int ToLcon(Verb v) => Stock.ToLcon(v.InStock);

    /// <summary>Creates a verb, which is copular if <paramref name="cop"/> and none has been made yet.</summary>
    public static Verb NewVerb(LinguisticsModule m, VerbConjugation? vc, bool cop)
    {
        var v = m.Foundation.Memory.Create<Verb>();
        v.Conjugation = vc;
        v.FirstForm = null;
        v.BaseForm = null;
        m.VerbCompilationCallback?.Invoke(v);
        // Give the new verb a single meaningless form
        AddForm(m, v, null, null, VerbMeanings.Meaninglessness(m), SvoFsBit);
        // If this is the first copular verb, remember that
        if (cop && m.CopularVerb is null && vc is not null && WordAssemblages.Nonempty(vc.Infinitive))
            m.CopularVerb = v;
        v.InStock = Stock.New(m, m.VerbsCategory, v);
        m.Foundation.LogIf(m.VerbFormsDA, "New verb: $w\n", v);
        return v;
    }

    /// <summary>The <c>$w</c> logger.</summary>
    public static void LogVerb(LinguisticsModule m, TextStream? output, Verb? v)
    {
        var f = m.Foundation;
        if (v is null) f.WriteTo(output, "<no-V>");
        else
        {
            if (v.Conjugation is not null) f.WriteTo(output, "%A", v.Conjugation.Infinitive);
            else f.WriteTo(output, "(unconjugated)");
            f.WriteTo(output, "(%d)", v.AllocationId);
        }
    }

    public static Verb NewOperatorVerb(LinguisticsModule m, VerbMeaning vm)
    {
        var v = NewVerb(m, null, false);
        AddForm(m, v, null, null, vm, SvoFsBit);
        return v;
    }

    internal static void CreateFormsCategory(LinguisticsModule m)
    {
        m.VerbFormsCategory = Stock.NewCategory(m, Str.Literal("verb_form"));
        m.VerbFormsCategory.LogItem = (cat, data) => LogForm(m, (VerbForm)data!);
    }

    public static void LogForm(LinguisticsModule m, VerbForm vf)
    {
        var f = m.Foundation;
        f.Log("$w + $p + $p", vf.UnderlyingVerb, vf.Preposition, vf.SecondClausePreposition);
        if ((vf.FormStructures & SvoFsBit) != 0) f.Log(" SVO");
        if ((vf.FormStructures & VoFsBit) != 0) f.Log(" VO");
        if ((vf.FormStructures & SvooFsBit) != 0) f.Log(" SVOO");
        if ((vf.FormStructures & VooFsBit) != 0) f.Log(" VOO");
    }

    public static VerbForm? BaseForm(Verb? v) => v?.BaseForm;

    public static VerbForm? FindForm(Verb? v, Preposition? prep, Preposition? secondPrep)
    {
        if (v is not null)
            for (var vf = v.FirstForm; vf is not null; vf = vf.NextForm)
                if (vf.Preposition == prep && vf.SecondClausePreposition == secondPrep)
                    return vf;
        return null;
    }

    /// <summary>Adds a form, or a sense of an existing form, to a verb.</summary>
    public static void AddForm(LinguisticsModule m, Verb? v, Preposition? prep, Preposition? secondPrep,
        VerbMeaning vm, int formStructs)
    {
        vm = vm.Copy();
        if (!VerbMeanings.IsMeaningless(vm))
            m.Foundation.LogIf(m.VerbFormsDA, "  Adding form: $w + $p + $p = $y\n", v, prep, secondPrep, vm);
        VerbMeanings.SetWhereAssigned(vm, m.Syntax.CurrentSentence);
        if (v is null) InternalErrorException.Raise("added form to null verb", "services/linguistics-module/Chapter 3/Verbs.w", 239);
        VerbForm? vf;
        // Find or create the verb form structure for this combination
        vf = FindForm(v, prep, secondPrep);
        if (vf is null)
        {
            vf = m.Foundation.Memory.Create<VerbForm>();
            vf.UnderlyingVerb = v!;
            vf.Preposition = prep;
            vf.SecondClausePreposition = secondPrep;
            vf.FormStructures = formStructs;
            vf.ListOfSenses = null;
            vf.NextForm = null;
            vf.FirstUnspecialMeaning = null;
            m.VerbFormCompilationCallback?.Invoke(vf);
            // Compose the reference texts for the new verb form
            var vc = v!.Conjugation;
            if (vc is not null)
            {
                var p = VerbUsages.AdaptivePerson(m, vc.DefinedIn);
                var n = VerbUsages.AdaptiveNumber(m, vc.DefinedIn);
                var weForm = vc.Tabulations[Lcon.ActiveVoice].VcText[Lcon.IsTense, Lcon.PositiveSense, p, n];
                var weDontForm = vc.Tabulations[Lcon.ActiveVoice].VcText[Lcon.IsTense, Lcon.NegativeSense, p, n];
                vf.InfinitiveReferenceText = vc.Infinitive;
                vf.PosReferenceText = weForm;
                vf.NegReferenceText = weDontForm;
                if (prep is not null)
                {
                    vf.InfinitiveReferenceText = WordAssemblages.Join(vf.InfinitiveReferenceText, prep.PrepText);
                    vf.PosReferenceText = WordAssemblages.Join(vf.PosReferenceText, prep.PrepText);
                    vf.NegReferenceText = WordAssemblages.Join(vf.NegReferenceText, prep.PrepText);
                }
                if (secondPrep is not null)
                {
                    var plus = WordAssemblages.Lit1(m.Words.Vocabulary.PlusV);
                    vf.InfinitiveReferenceText = WordAssemblages.Join(vf.InfinitiveReferenceText, plus);
                    vf.PosReferenceText = WordAssemblages.Join(vf.PosReferenceText, plus);
                    vf.NegReferenceText = WordAssemblages.Join(vf.NegReferenceText, plus);
                    vf.InfinitiveReferenceText = WordAssemblages.Join(vf.InfinitiveReferenceText, secondPrep.PrepText);
                    vf.PosReferenceText = WordAssemblages.Join(vf.PosReferenceText, secondPrep.PrepText);
                    vf.NegReferenceText = WordAssemblages.Join(vf.NegReferenceText, secondPrep.PrepText);
                }
            }
            else
            {
                vf.InfinitiveReferenceText = WordAssemblages.NewAssemblage();
                vf.PosReferenceText = WordAssemblages.NewAssemblage();
                vf.NegReferenceText = WordAssemblages.NewAssemblage();
            }
            // Insert the new verb form into the list for the verb, in order of length of preposition
            VerbForm? prev = null, evf = v.FirstForm;
            for (; evf is not null; prev = evf, evf = evf.NextForm)
                if (Prepositions.Length(prep) > Prepositions.Length(evf.Preposition)) break;
            if (prev is null)
            {
                vf.NextForm = v.FirstForm;
                v.FirstForm = vf;
            }
            else
            {
                vf.NextForm = prev.NextForm;
                prev.NextForm = vf;
            }
            if (prep is null && secondPrep is null) v.BaseForm = vf;
            vf.InStock = Stock.New(m, m.VerbFormsCategory, vf);
        }
        vf.FormStructures |= formStructs;
        if (!VerbMeanings.IsMeaningless(vm) || vf.ListOfSenses is null)
        {
            // Add this meaning as a new sense of the verb form
            VerbSense? vs = vf.ListOfSenses, prevSense = null;
            while (vs is not null)
            {
                if (VerbMeanings.IsMeaningless(vs.Vm))
                {
                    vs.Vm.CopyFrom(vm);
                    break;
                }
                prevSense = vs;
                vs = vs.NextSense;
            }
            if (vs is null)
            {
                vs = m.Foundation.Memory.Create<VerbSense>();
                vs.Vm.CopyFrom(vm);
                vs.NextSense = null;
                if (prevSense is null) vf.ListOfSenses = vs;
                else prevSense.NextSense = vs;
            }
            if (VerbMeanings.GetSpecialMeaning(vs.Vm) is null)
            {
                vf.FirstUnspecialMeaning = vs;
            }
            else
            {
                if (vf.FirstUnspecialMeaning == vs) vf.FirstUnspecialMeaning = null;
            }
        }
    }

    /// <summary>The first meaning of the form which is not special (upstream caches it).</summary>
    public static VerbMeaning? FirstUnspecialMeaningOfVerbForm(VerbForm? vf) => vf?.FirstUnspecialMeaning?.Vm;

    public static bool HasSpecialMeanings(VerbForm? vf)
    {
        if (vf is not null)
            for (var vs = vf.ListOfSenses; vs is not null; vs = vs.NextSense)
                if (VerbMeanings.GetSpecialMeaning(vs.Vm) is not null)
                    return true;
        return false;
    }
}

/// <summary>Verb meanings (upstream's <c>VerbMeanings::</c>).</summary>
public static class VerbMeanings
{
    public static IVerbMeaningRelation? ReverseVMT(LinguisticsModule m, IVerbMeaningRelation? recto)
    {
        if (m.VerbMeaningReversal is not null) return m.VerbMeaningReversal(recto!);
        return recto;
    }

    public static VerbMeaning Meaninglessness(LinguisticsModule m) => new()
    {
        RegularMeaning = null,
        SpecialMeaning = null,
        TakeMeaningReversed = false,
        TakeMeaningFrom = null,
        WhereAssigned = m.Syntax.CurrentSentence,
    };

    public static bool IsMeaningless(VerbMeaning? vm)
    {
        vm = FollowIndirection(vm);
        if (vm is null) return true;
        return vm.RegularMeaning is null && vm.SpecialMeaning is null;
    }

    public static VerbMeaning Regular(LinguisticsModule m, IVerbMeaningRelation? rel)
    {
        var vm = Meaninglessness(m);
        vm.RegularMeaning = rel;
        return vm;
    }

    public static VerbMeaning Special(LinguisticsModule m, SpecialMeaningHolder? sm)
    {
        var vm = Meaninglessness(m);
        vm.SpecialMeaning = sm;
        return vm;
    }

    public static VerbMeaning Indirected(LinguisticsModule m, Verb? from, bool reversed)
    {
        var vm = Meaninglessness(m);
        vm.TakeMeaningReversed = reversed;
        vm.TakeMeaningFrom = from;
        return vm;
    }

    public static VerbMeaning? FollowIndirection(VerbMeaning? vm)
    {
        if (vm?.TakeMeaningFrom is not null)
            return Verbs.FirstUnspecialMeaningOfVerbForm(Verbs.BaseForm(vm.TakeMeaningFrom));
        return vm;
    }

    public static ParseNode? GetWhereAssigned(VerbMeaning? vm) => vm?.WhereAssigned;

    public static void SetWhereAssigned(VerbMeaning? vm, ParseNode? pn)
    {
        if (vm is not null) vm.WhereAssigned = pn;
        else InternalErrorException.Raise("assigned location to null meaning", "services/linguistics-module/Chapter 3/Verb Meanings.w", 125);
    }

    public static IVerbMeaningRelation? GetRegularMeaning(LinguisticsModule m, VerbMeaning? vm)
    {
        if (vm is null) return null;
        var rev = vm.TakeMeaningReversed;
        vm = FollowIndirection(vm);
        if (vm is null) return null;
        var rel = vm.RegularMeaning;
        if (rev && rel is not null) return ReverseVMT(m, rel);
        return rel;
    }

    public static IVerbMeaningRelation? GetRegularMeaningOfForm(LinguisticsModule m, VerbForm? vf) =>
        GetRegularMeaning(m, Verbs.FirstUnspecialMeaningOfVerbForm(vf));

    public static SpecialMeaningHolder? GetSpecialMeaning(VerbMeaning? vm)
    {
        vm = FollowIndirection(vm);
        return vm?.SpecialMeaning;
    }

    public static bool GetReversalStatusOfSmf(VerbMeaning? vm) => vm is not null && vm.TakeMeaningReversed;

    /// <summary>The <c>$y</c> logger.</summary>
    public static void Log(LinguisticsModule m, TextStream? output, VerbMeaning? vm)
    {
        var f = m.Foundation;
        if (vm is null)
        {
            f.WriteTo(output, "<none>");
            return;
        }
        if (vm.TakeMeaningReversed) f.WriteTo(output, "reversed-");
        if (vm.TakeMeaningFrom is not null) f.WriteTo(output, "<$w>=", vm.TakeMeaningFrom);
        var rel = GetRegularMeaning(m, vm);
        if (rel is not null)
        {
            if (m.CoreModulePresent) f.WriteTo(output, "(%S)", rel.DebuggingLogName);
            else f.WriteTo(output, "(regular)");
        }
        else if (vm.SpecialMeaning is not null) f.WriteTo(output, "(special)");
        else f.WriteTo(output, "(meaningless)");
    }
}

/// <summary>Special meanings of verbs (upstream's <c>SpecialMeanings::</c>).</summary>
public static class SpecialMeanings
{
    /// <summary>Upstream's <c>ACCEPT_SMFT</c>, the only task this module asks of a special meaning.</summary>
    public const int AcceptSmft = 0;

    /// <summary>The meaning used when none is given: it accepts every noun phrase, unparsed.</summary>
    public static int GenericSmf(LinguisticsModule m, int task, ParseNode v, Wording[]? nps)
    {
        switch (task)
        {
            case AcceptSmft:
                {
                    var a = v;
                    for (var i = 0; i < 3; i++)
                    {
                        var w = nps is not null ? nps[i] : Wordings.EmptyWording;
                        if (Wordings.Nonempty(w))
                        {
                            m.Words.Preform.ParseNtAgainstWordRange(m.Nonterminals.NpUnparsed, w);
                            var p = (ParseNode?)m.Words.Nonterminals.MostRecentResultP;
                            a.Next = p;
                            a = p!;
                        }
                    }
                    return 1;
                }
        }
        return 0;
    }

    public static SpecialMeaningHolder Declare(LinguisticsModule m, SpecialMeaningFn? func, TextStream name, int p)
    {
        var smh = m.Foundation.Memory.Create<SpecialMeaningHolder>();
        func ??= m.GenericSmfFunction;
        smh.SmFunc = func;
        smh.SmName = Str.Duplicate(name);
        smh.MetadataN = p;
        return smh;
    }

    public static SpecialMeaningHolder? FindFromWording(LinguisticsModule m, Wording wd)
    {
        var name = Str.New();
        m.Foundation.WriteTo(name, "%W", wd);
        foreach (var smh in m.Foundation.Memory.LoopOver<SpecialMeaningHolder>())
            if (Str.EqInsensitive(smh.SmName, name))
                return smh;
        return null;
    }

    public static int GetMetadataN(SpecialMeaningHolder? smh) => smh is null ? 0 : smh.MetadataN;

    public static TextStream? GetName(SpecialMeaningHolder? smh) => smh?.SmName;

    public static bool Is(SpecialMeaningHolder? smh, SpecialMeaningFn func) =>
        smh is not null && smh.SmFunc == func;

    public static int Call(SpecialMeaningHolder? smh, int task, ParseNode v, Wording[]? nps)
    {
        if (smh?.SmFunc is null) return 0;
        return smh.SmFunc(task, v, nps);
    }
}

public sealed partial class LinguisticsModule
{
    internal GrammaticalCategory VerbsCategory { get; set; } = null!;

    internal GrammaticalCategory VerbFormsCategory { get; set; } = null!;

    /// <summary>Upstream's <c>copular_verb</c>: the first copular verb created, "to be".</summary>
    public Verb? CopularVerb { get; set; }

    private SpecialMeaningFn? genericSmfFunction;

    /// <summary>Upstream's <c>SpecialMeanings::generic_smf</c>, as a function which can be compared.</summary>
    public SpecialMeaningFn GenericSmfFunction =>
        genericSmfFunction ??= (task, v, nps) => SpecialMeanings.GenericSmf(this, task, v, nps);
}
