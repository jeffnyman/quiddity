// Ported from Inform 7, runtime module: Chapter 7/Name Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>parsing_compilation_data</c>.</summary>
public sealed class ParsingCompilationData
{
    public PackageRequest? ParsingPackage;
    public InterName? NameArrayIname;
    public InterName? ParseNameFnIname;
}

public static partial class Name
{
    // Upstream's PARSING_DATA_FOR_SUBJ.
    private static ParsingData? Data(CompilerModule cm, InferenceSubject? subj) =>
        (ParsingData?)subj!.AdditionalDataForFeatures[cm.If.ParsingFeature!.AllocationId];

    public static ParsingCompilationData? NewCompilationData(CompilerModule cm, InferenceSubject? subj)
    {
        var pcd = new ParsingCompilationData
        {
            ParsingPackage = null,
            NameArrayIname = null,
            ParseNameFnIname = null,
        };
        return pcd;
    }

    public static PackageRequest? Package(CompilerModule cm, InferenceSubject? subj)
    {
        var cd = Data(cm, subj)!.CompilationData;
        if (cd.ParsingPackage is null)
            cd.ParsingPackage = Hierarchy.CompletionPackage(cm, RuntimeModule.ObjectNounsHap);
        return cd.ParsingPackage;
    }

    public static InterName? GetNameArrayIname(CompilerModule cm, InferenceSubject? subj)
    {
        var cd = Data(cm, subj)!.CompilationData;
        if (cd.NameArrayIname is null)
            cd.NameArrayIname = Hierarchy.MakeInameIn(cm, RuntimeModule.NameArrayHl, Package(cm, subj));
        return cd.NameArrayIname;
    }

    public static InterName? GetParseNameFnIname(CompilerModule cm, InferenceSubject? subj)
    {
        var cd = Data(cm, subj)!.CompilationData;
        if (cd.ParseNameFnIname is null)
            cd.ParseNameFnIname = Hierarchy.MakeInameIn(cm, RuntimeModule.ParseNameFnHl, Package(cm, subj));
        return cd.ParseNameFnIname;
    }

    public static ParseNode? NamePropertyArray(CompilerModule cm, Instance? I, Wording W, Wording PW, int fromKind)
    {
        var f = cm.Foundation;
        var nameArray = GetNameArrayIname(cm, I!.AsSubject);
        var save = EmitArrays.BeginInline(cm, nameArray, cm.Kinds.KValue);
        var entryCount = 0;

        for (var j = Wordings.FirstWn(W); j >= 0 && j <= Wordings.LastWn(W); j++)
        {
            var ve = cm.Words.Lexer.Word(j)!;
            ve = PreformUtilities.FindCorrespondingWord(ve,
                cm.Linguistics.Nonterminals.SecondPersonPossessivePronounTable,
                cm.Linguistics.Nonterminals.FirstPersonPossessivePronounTable);
            var p = Vocabulary.GetExemplar(ve, false);
            var content = Str.New();
            f.WriteTo(content, "%w", p);
            EmitArrays.DwordEntry(cm, content); entryCount++;
        }
        if (fromKind != 0 && cm.Core.GlobalCompilationSettings.NoAutoPluralNames == 0)
            for (var j = Wordings.FirstWn(PW); j >= 0 && j <= Wordings.LastWn(PW); j++)
            {
                var additional = true;
                for (var k = Wordings.FirstWn(W); k >= 0 && k <= Wordings.LastWn(W); k++)
                    if (cm.Words.Lexer.Word(j) == cm.Words.Lexer.Word(k))
                        additional = false;
                if (additional)
                {
                    var content = Str.New();
                    f.WriteTo(content, "%w", cm.Words.Lexer.WordText(j));
                    EmitArrays.PluralDwordEntry(cm, content); entryCount++;
                }
            }

        if (Data(cm, I.AsSubject)!.UnderstandAsThisSubject is not null)
            entryCount +=
                RTCommandGrammarLines.ListTakeOutOneWordGrammar(cm,
                    Data(cm, I.AsSubject)!.UnderstandAsThisSubject);

        for (var infs = KindSubjects.FromKind(cm, Instances.ToKind(cm, I));
            infs is not null; infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs))
        {
            if (Data(cm, infs) is not null)
            {
                if (Data(cm, infs)!.UnderstandAsThisSubject is not null)
                    entryCount +=
                        RTCommandGrammarLines.ListTakeOutOneWordGrammar(cm,
                            Data(cm, infs)!.UnderstandAsThisSubject);
            }
        }

        if (entryCount >= 32 && TargetVMs.Is16Bit(Task.Vm(cm)))
        {
            cm.Syntax.CurrentSentence = Instances.GetCreatingSentence(cm, I);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_TooManySynonymWords", "inform7/runtime-module/Chapter 7/Name Properties.w", 117),
                "either this has a very long name, or too many uses of " +
                "'understand ... as ...' have been made for the same thing",
                "exceeding the limit of 32. (This limit can be removed by " +
                "switching the project to Glulx in the Settings.)");
        }

        EmitArrays.End(cm, save);
        return Rvalues.FromIname(cm, nameArray);
    }
}
