// Ported from Inform 7, inflections module: Chapter 3/Lexical Clusters.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Inflections;

/// <summary>
/// A set of noun or adjective forms, perhaps in several languages, which share a
/// meaning (upstream's <c>lexical_cluster</c>).
/// </summary>
public sealed class LexicalCluster
{
    public List<IndividualForm> Listed { get; } = [];
}

/// <summary>One form in a cluster, declined into cases (upstream's <c>individual_form</c>).</summary>
public sealed class IndividualForm
{
    public IndividualForm(Declension declined) => Declined = declined;

    public Declension Declined { get; set; }
}

/// <summary>Lexical clusters (upstream's <c>Clusters::</c>).</summary>
public static class Clusters
{
    public static LexicalCluster New() => new();

    /// <summary>Adds a single form.</summary>
    public static IndividualForm AddOne(InflectionsModule m, LexicalCluster forms, Wording wd, object? nl,
        int gender, int number)
    {
        nl = DefaultLanguage.Get(m, nl);
        var inf = new IndividualForm(Declensions.OfNoun(m, wd, nl, gender, number));
        forms.Listed.Add(inf);
        return inf;
    }

    /// <summary>
    /// Adds a form and, if <paramref name="pluralise"/> and it is singular, every plural
    /// known or made for it: the list of forms added.
    /// </summary>
    public static List<IndividualForm> Add(InflectionsModule m, LexicalCluster forms, Wording wd, object? nl,
        int gender, int number, bool pluralise)
    {
        var list = new List<IndividualForm>();
        var inf = AddOne(m, forms, wd, nl, gender, number);
        list.Add(inf);
        if (pluralise && number == Lcon.SingularNumber)
        {
            PluralDictionaryEntry? pde = null;
            var k = 0;
            do
            {
                k++;
                pde = Pluralisation.Make(m, wd, out var pw, pde, nl);
                if (Wordings.Nonempty(pw))
                {
                    m.Foundation.LogIf(m.ConstructedPluralsDA, "(%d) Plural of <%W>: <%W>\n", k, wd, pw);
                    var pin = AddOne(m, forms, pw, nl, gender, Lcon.PluralNumber);
                    list.Add(pin);
                }
            } while (pde is not null);
        }
        return list;
    }

    /// <summary>
    /// Adds an adjective with all its agreements in gender and number. As upstream,
    /// the forms for languages other than the default are chosen by the number alone,
    /// not the gender.
    /// </summary>
    public static void AddWithAgreements(InflectionsModule m, LexicalCluster cl, Wording wd, object? nl)
    {
        nl = DefaultLanguage.Get(m, nl);
        if (nl == DefaultLanguage.Get(m, null))
        {
            Add(m, cl, wd, nl, Lcon.NeuterGender, Lcon.SingularNumber, false);
            return;
        }
        for (var formNumber = 0; formNumber < Lcon.NoKnownNumbers; formNumber++)
            for (var formGender = 1; formGender < Lcon.NoKnownGenders; formGender++)
            {
                // Upstream switches on the number where it means the gender.
                Nonterminal? step1 = null, step2 = null;
                var nts = m.Nonterminals;
                switch (formNumber)
                {
                    case Lcon.SingularNumber:
                        switch (formNumber)
                        {
                            case Lcon.NeuterGender:
                                break;
                            case Lcon.MasculineGender:
                                step1 = nts.AdjectiveToMasculineSingular; break;
                            case Lcon.FeminineGender:
                                step1 = nts.AdjectiveToFeminineSingular; break;
                        }
                        break;
                    case Lcon.PluralNumber:
                        switch (formNumber)
                        {
                            case Lcon.NeuterGender:
                                step1 = nts.AdjectiveToPlural; break;
                            case Lcon.MasculineGender:
                                step1 = nts.AdjectiveToMasculineSingular;
                                step2 = nts.AdjectiveToMasculinePlural; break;
                            case Lcon.FeminineGender:
                                step1 = nts.AdjectiveToFeminineSingular;
                                step2 = nts.AdjectiveToFemininePlural; break;
                        }
                        break;
                }
                var wa = m.Words.WordAssemblages.FromWording(wd);
                if (step1 is not null)
                    wa = Inflect.FirstWord(m, wa,
                        m.Words.PreformUtilities.DefineTrie(step1, Tries.TrieEnd, DefaultLanguage.Get(m, nl)));
                if (step2 is not null)
                    wa = Inflect.FirstWord(m, wa,
                        m.Words.PreformUtilities.DefineTrie(step2, Tries.TrieEnd, DefaultLanguage.Get(m, nl)));
                var fw = m.Words.WordAssemblages.ToWording(wa);
                Add(m, cl, fw, nl, formGender, formNumber, false);
            }
    }

    /// <summary>Forces the plural of a cluster to the given text, replacing the first plural form if there is one.</summary>
    public static void SetPluralInLanguage(InflectionsModule m, LexicalCluster cl, Wording wd, object? nl)
    {
        foreach (var inf in cl.Listed)
            if (GetNumberOfForm(inf) == Lcon.PluralNumber)
            {
                inf.Declined = Declensions.OfNoun(m, wd, nl, Lcon.NeuterGender, Lcon.PluralNumber);
                return;
            }
        Add(m, cl, wd, null, Lcon.NeuterGender, Lcon.PluralNumber, false);
    }

    /// <summary>The earliest form with the given number.</summary>
    public static Wording GetForm(InflectionsModule m, LexicalCluster cl, bool pluralFlag)
    {
        var numberSought = pluralFlag ? Lcon.PluralNumber : Lcon.SingularNumber;
        foreach (var inf in cl.Listed)
            if (GetNumberOfForm(inf) == numberSought)
                return GetNominativeOfForm(m, inf);
        return Wordings.EmptyWording;
    }

    /// <summary>The earliest form with the given number in the language, or failing that in any.</summary>
    public static Wording GetFormInLanguage(InflectionsModule m, LexicalCluster cl, bool pluralFlag, object? nl)
    {
        var numberSought = pluralFlag ? Lcon.PluralNumber : Lcon.SingularNumber;
        foreach (var inf in cl.Listed)
            if (GetNumberOfForm(inf) == numberSought && LanguageOfForm(inf) == nl)
                return GetNominativeOfForm(m, inf);
        return GetForm(m, cl, pluralFlag);
    }

    /// <summary>The earliest form in the language with the number and gender sought, either of which may be -1 for any.</summary>
    public static Wording GetFormGeneral(InflectionsModule m, LexicalCluster cl, object? nl, int numberSought,
        int genderSought)
    {
        foreach (var inf in cl.Listed)
            if ((numberSought == -1 || numberSought == GetNumberOfForm(inf)) &&
                (genderSought == -1 || genderSought == GetGenderOfForm(inf)) &&
                LanguageOfForm(inf) == nl)
                return GetNominativeOfForm(m, inf);
        return Wordings.EmptyWording;
    }

    public static object? LanguageOfForm(IndividualForm inf) => inf.Declined.WithinLanguage;

    public static Wording GetNominativeOfForm(InflectionsModule m, IndividualForm inf) =>
        Declensions.InCase(m, inf.Declined, Lcon.NominativeCase);

    public static int GetLconOfForm(IndividualForm inf) => inf.Declined.LconCased[Lcon.NominativeCase];

    public static int GetNumberOfForm(IndividualForm inf) => Lcon.GetNumber(inf.Declined.LconCased[Lcon.NominativeCase]);

    public static int GetGenderOfForm(IndividualForm inf) => Lcon.GetGender(inf.Declined.LconCased[Lcon.NominativeCase]);
}
