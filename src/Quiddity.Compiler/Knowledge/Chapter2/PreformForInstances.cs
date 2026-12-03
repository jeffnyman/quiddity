// Ported from Inform 7, knowledge module: Chapter 2/Preform for Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeNonterminals
{
    /// <summary><c>&lt;s-object-instance&gt;</c>: the name of an object instance, as an rvalue.</summary>
    private int SObjectInstanceR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, LexiconModule.NounMC + LexiconModule.ExactNounMC, w);
        if (p is not null)
        {
            var nu = Nouns.Disambiguate(cm.Linguistics, p, false);
            var nt = nu!.NounUsed;
            if (Nouns.IsProper(nt))
            {
                var I = Rvalues.ToObjectInstance(cm, (ParseNode?)Nouns.Meaning(nt));
                xp = Rvalues.FromInstance(cm, I);
                return 1;
            }
        }
        return 0;
    }

    /// <summary><c>&lt;s-non-object-instance&gt;</c>: the name of an instance of an enumerated kind.</summary>
    private int SNonObjectInstanceR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, (uint)ValuesModule.NamedConstantMc, w);
        if (p is not null)
        {
            xp = p;
            return 1;
        }
        return 0;
    }

    private int SInstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int InstanceOfObjectR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        if (cm.Words.Preform.ParseNtAgainstWordRange(SObjectInstance, w) != 0)
        {
            xp = Rvalues.ToInstance(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
            return 1;
        }
        return 0;
    }

    private int InstanceOfNonObjectR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        if (cm.Words.Preform.ParseNtAgainstWordRange(SNonObjectInstance, w) != 0)
        {
            xp = Rvalues.ToInstance(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP);
            return 1;
        }
        return 0;
    }

    private int InstanceC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class InstancesPreform
{
    public static void CreateAsNoun(CompilerModule cm, Instance? I, Kind? K, Wording W)
    {
        var exactParsing = true;
        var anyParsing = true;
        var mc = (uint)ValuesModule.NamedConstantMc;
        var cp = Properties.PropertyWithSameNameAs(cm, K);
        if (cp is not null && ConditionsOfSubjects.OfWhat(cm, cp) is not null) anyParsing = false;
        if (KindsBehaviour.IsObject(cm.Kinds, K)) exactParsing = false;
        if (CoreCompilationSettings.UsingExactParsingOption(cm) != 0 ||
            (cm.Kinds.KAbstractObject is not null && KindsK.ConformsTo(cm.Kinds, K, cm.Kinds.KAbstractObject)))
        {
            exactParsing = true;
            mc = LexiconModule.ExactNounMC;
        }
        if (anyParsing)
        {
            if (!exactParsing) mc = LexiconModule.NounMC;
            I!.AsNoun = Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                mc, Rvalues.FromInstance(cm, I), Task.LanguageOfSyntax(cm));
        }
        else
        {
            I!.AsNoun = Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, 0,
                mc, null, Task.LanguageOfSyntax(cm));
        }
        NameResolution.Initialise(cm, I.AsNoun);
    }
}
