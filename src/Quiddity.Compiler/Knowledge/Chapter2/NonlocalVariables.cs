// Ported from Inform 7, knowledge module: Chapter 2/Nonlocal Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>nonlocal_variable</c>.</summary>
public sealed class NonlocalVariable : Allocated
{
    public Wording Name;
    public Kind? NlvKind;
    public SharedVariable? Scope;
    public InferenceSubject? AsSubject;
    public InferenceSubject? AliasSubject;
    public int ConstantAtRunTime;
    public int SubstitutionMarker;
    public int VarIsBibliographic;
    public int VarIsAllowedToBeZero;
    public VariableCompilationData CompilationData = new();
    public ParseNode? NlvCreatedAt;
    public Wording VarDocumentationSymbol;
}

public sealed partial class KnowledgeModule
{
    public NonlocalVariable? TemporaryGlobalVar; // temporary_global_VAR
    public NonlocalVariable? InterNothingVar; // Inter_nothing_VAR
    public NonlocalVariable? CommandPromptVar; // command_prompt_VAR
    public NonlocalVariable? ParameterObjectVar; // parameter_object_VAR
    public NonlocalVariable? LatestNonlocalVariable; // latest_nonlocal_variable
    public int SubstitutionSessionId; // substitution_session_id
}

public sealed partial class KnowledgeNonterminals
{
    private int NotableVariablesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class NonlocalVariables
{
    private const string Section = "Chapter 2/Nonlocal Variables.w";
    private static readonly ObjectAnnotation<NonlocalVariable> ConstantNonlocalVariable = new(CoreModule.ConstantNonlocalVariableAnnot);

    public static NonlocalVariable? NewGlobal(CompilerModule cm, Wording W, Kind? K)
    {
        Inferences.ProtectedModelProcedure(cm);
        var nlv = New(cm, W, K, null)!;
        if (Wordings.Nonempty(nlv.Name))
            Nouns.NewProperNoun(cm.Linguistics, nlv.Name, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                (uint)ValuesModule.VariableMc, Lvalues.NewActualNONLOCALVARIABLE(cm, nlv),
                Task.LanguageOfSyntax(cm));
        return nlv;
    }

    public static NonlocalVariable? ParseGlobal(CompilerModule cm, Wording W)
    {
        W = Articles.RemoveThe(cm.Linguistics, W);
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SGlobalVariable, W) != 0)
        {
            var val = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            return ConstantNonlocalVariable.Get(val);
        }
        return null;
    }

    public static NonlocalVariable? GetLatest(CompilerModule cm) => cm.Knowledge.LatestNonlocalVariable;

    public static NonlocalVariable? New(CompilerModule cm, Wording W, Kind? K, SharedVariable? shv)
    {
        if (K is null) InternalErrorException.Raise("created variable without kind", "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w", 101);
        if (!KindsBehaviour.Definite(cm.Kinds, K))
        {
            if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConPhrase)
            {
                // Issue a problem for a variable of an indefinite phrase kind
                cm.Foundation.Log("W = %W, Domain = %u\n", W, K);
                Problems.Problems.QuoteWording(cm.Problems, 1, W);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_IndefiniteVariable2", Section, 154));
                Problems.Problems.IssueProblemSegment(cm.Problems,
                    "I am unable to create '%1', because the text was too vague about what " +
                    "its kind should be - I can see it's a phrase, but not what kind of phrase. " +
                    "(You may be able to fix this by declaring the kind directly first. For " +
                    "example, rather than 'The magic word is initially my deluxe phrase.', " +
                    "something like 'The magic word is a phrase nothing -> nothing variable. " +
                    "The magic word is initially my deluxe phrase.')");
                Problems.Problems.IssueProblemEnd(cm.Problems);
            }
            else
            {
                // Issue a problem for a variable of an indefinite kind
                Problems.Problems.QuoteWording(cm.Problems, 1, W);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_IndefiniteVariable", Section, 134));
                Problems.Problems.IssueProblemSegment(cm.Problems,
                    "I am unable to create the variable '%1', because its kind (%2) is too " +
                    "vague. I need to know exactly what kind of value goes into each " +
                    "variable: for instance, it's not enough to say 'L is a list of values " +
                    "that varies', because I don't know what the entries have to be - 'L " +
                    "is a list of numbers that varies' would be better.");
                Problems.Problems.IssueProblemEnd(cm.Problems);
            }
        }
        var nlv = cm.Foundation.Memory.Create<NonlocalVariable>();
        cm.Knowledge.LatestNonlocalVariable = nlv;
        nlv.VarDocumentationSymbol = cm.Html.DocReferences.PositionOfSymbol(ref W);
        nlv.Name = W;
        nlv.NlvCreatedAt = cm.Syntax.CurrentSentence;
        nlv.NlvKind = K;
        nlv.AliasSubject = null;
        nlv.ConstantAtRunTime = 0;
        nlv.VarIsAllowedToBeZero = 0;
        nlv.Scope = shv;
        nlv.SubstitutionMarker = 0;
        nlv.AsSubject = VariableSubjects.New(cm, nlv);
        nlv.CompilationData = RTVariables.NewCompilationData(cm)!;
        // Note any notable variables
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.NotableVariables, W) != 0)
        {
            switch (cm.Words.Nonterminals.MostRecentResult)
            {
                case 0: cm.Knowledge.TemporaryGlobalVar = nlv; break;
                case 1: cm.Knowledge.InterNothingVar = nlv; break;
                case 2: cm.Knowledge.CommandPromptVar = nlv; break;
                case 3: cm.Knowledge.ParameterObjectVar = nlv; break;
            }
        }
        PluginCalls.NewVariableNotify(cm, nlv);
        cm.Foundation.LogIf(ValuesModule.VariableCreationsDa, "Created nonlocal variable: $Z\n", nlv);
        return nlv;
    }

    public static NonlocalVariable? NothingPseudoVariable(CompilerModule cm) => cm.Knowledge.InterNothingVar;

    public static NonlocalVariable? CommandPromptVariable(CompilerModule cm) => cm.Knowledge.CommandPromptVar;

    public static NonlocalVariable? ParameterObjectVariable(CompilerModule cm) => cm.Knowledge.ParameterObjectVar;

    public static NonlocalVariable? TemporaryGlobalVariable(CompilerModule cm) => cm.Knowledge.TemporaryGlobalVar;

    /// <summary>Upstream's <c>NonlocalVariables::log</c>, the <c>$Z</c> logger.</summary>
    public static void Log(CompilerModule cm, NonlocalVariable? nlv) => Write(cm, cm.Foundation.DebugLog, nlv);

    public static void Write(CompilerModule cm, TextStream? OUT, NonlocalVariable? nlv)
    {
        var f = cm.Foundation;
        if (nlv is null) { f.WriteTo(OUT, "<null variable>"); return; }
        f.WriteTo(OUT, "'%W'(%s)", nlv.Name, nlv.ConstantAtRunTime != 0 ? "const" : "var");
        KindsTextual.Write(cm.Kinds, OUT, nlv.NlvKind);
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        var nlv = ParseGlobal(cm, W);
        if (nlv is null || nlv.Scope is not null)
        {
            cm.Foundation.Log("Tried %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_NonQuantityTranslated", Section, 239),
                "this is not the name of a variable",
                "or at any rate not one global in scope.");
            return;
        }
        var name = Str.New();
        cm.Foundation.WriteTo(name, "%N", Wordings.FirstWn(Node.GetText(p2)));
        RTVariables.IdentifierTranslates(cm, nlv, name);
        cm.Foundation.LogIf(ValuesModule.VariableCreationsDa,
            "Translated variable: $Z as %N\n", nlv, Wordings.FirstWn(Node.GetText(p2)));
    }

    public static InferenceSubject? ToSubject(CompilerModule cm, NonlocalVariable? nlv) => nlv!.AsSubject;

    public static int IsGlobal(CompilerModule cm, NonlocalVariable? nlv) => nlv!.Scope is not null ? 0 : 1;

    public static Kind? Kind(CompilerModule cm, NonlocalVariable? nlv) => nlv?.NlvKind;

    public static void AllowToBeZero(CompilerModule cm, NonlocalVariable? nlv) => nlv!.VarIsAllowedToBeZero = 1;

    public static void SetKind(CompilerModule cm, NonlocalVariable? nlv, Kind? K)
    {
        if (nlv is null) InternalErrorException.Raise("set kind for null variable", "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w", 284);
        nlv!.NlvKind = K;
    }

    public static Wording InitialValueAsPlainText(CompilerModule cm, NonlocalVariable? nlv)
    {
        var infs = ToSubject(cm, nlv);
        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
            if (PropertyInferences.GetProperty(cm, inf) == cm.Knowledge.PVariableInitialValue)
                return Node.GetText(PropertyInferences.SetValueKind(cm, inf, cm.Kinds.KText));
        return Wordings.EmptyWording;
    }

    public static void MakeConstant(CompilerModule cm, NonlocalVariable? nlv, int bib)
    {
        if (nlv is null) InternalErrorException.Raise("no such var", "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w", 307);
        nlv!.ConstantAtRunTime = 1;
        nlv.VarIsBibliographic = bib;
        RTVariables.MakeInitialisable(cm, nlv);
    }

    public static int IsConstant(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (nlv is null) InternalErrorException.Raise("no such var", "inform7/knowledge-module/Chapter 2/Nonlocal Variables.w", 314);
        return nlv!.ConstantAtRunTime;
    }

    public static int MustBeConstant(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (nlv!.ConstantAtRunTime != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_CantChangeConstants", Section, 321),
                "this is a name for a value which never changes during the story",
                "so it can't be altered with 'now'.");
            return 1;
        }
        return 0;
    }

    public static void WarnAboutChange(CompilerModule cm, NonlocalVariable? nlv)
    {
        var scoreVar = cm.If.ScoreVar;
        if (scoreVar is not null && nlv == scoreVar)
        {
            var sos = cm.Core.GlobalCompilationSettings.ScoringOptionSet;
            if (sos == 0 || sos == 2 /* NOT_APPLICABLE */)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_CantChangeScore", Section, 334),
                    "this is a story with no scoring",
                    "so it makes no sense to change the 'score' value. You can add " +
                    "scoring to the story by including the sentence 'Use scoring.', " +
                    "in which case this problem message will go away; or you can " +
                    "remove it with 'Use no scoring.' (Until 2011, the default was " +
                    "to have scoring, but now it's not to have scoring.)");
            }
        }
    }

    public static ParseNode? SubstituteConstants(CompilerModule cm, ParseNode? spec)
    {
        var sessionId = ++cm.Knowledge.SubstitutionSessionId;
        while (true)
        {
            var nlv = Lvalues.GetNonlocalVariableIfAny(cm, spec);
            if (nlv is not null && nlv.ConstantAtRunTime != 0)
            {
                if (nlv.SubstitutionMarker == sessionId)
                {
                    Problems.Problems.QuoteSource(cm.Problems, 1, nlv.NlvCreatedAt);
                    Problems.Problems.QuoteWording(cm.Problems, 2, nlv.Name);
                    CoreProblems.QuoteKind(cm, 3, nlv.NlvKind);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        KnowledgeSigils.P("PM_MeaningRecursive", Section, 362));
                    Problems.Problems.IssueProblemSegment(cm.Problems,
                        "The sentence %1 tells me that '%2', which should be %3 " +
                        "that varies, is to have an initial value which can't " +
                        "be worked out without going round in circles.");
                    Problems.Problems.IssueProblemEnd(cm.Problems);
                    spec = Specifications.NewUNKNOWN(cm, Node.GetText(spec));
                    break;
                }
                nlv.SubstitutionMarker = sessionId;
                var sspec = VariableSubjects.GetInitialValue(cm, nlv);
                if (!Node.Is(sspec, NodeType.UnknownNt)) { spec = sspec; continue; }
            }
            break;
        }
        return spec;
    }

    public static InferenceSubject? GetAlias(CompilerModule cm, NonlocalVariable? nlv)
    {
        if (nlv is not null)
        {
            var val = VariableSubjects.GetInitialValue(cm, nlv);
            var vals = InferenceSubjects.FromSpecification(cm, val);
            if (vals is not null) return vals;
            return nlv.AliasSubject;
        }
        return null;
    }

    public static void SetAlias(CompilerModule cm, NonlocalVariable? nlv, InferenceSubject? infs) => nlv!.AliasSubject = infs;
}
