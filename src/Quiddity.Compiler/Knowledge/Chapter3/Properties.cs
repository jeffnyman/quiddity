// Ported from Inform 7, knowledge module: Chapter 3/Properties.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsK = Quiddity.Kinds.Kinds;
using PM = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Knowledge;

/// <summary>Upstream's <c>property</c>.</summary>
public sealed class Property : Allocated
{
    public Wording Name;
    public int HasOfInTheName;
    public int InterLevelOnly;
    public ParseNode? WhereCreated;
    public List<PropertyPermission>? Permissions;
    public EitherOrPropertyData? EitherOrData;
    public ValuePropertyData? ValueData;
    public PropertyCompilationData CompilationData = new();
    public PossessionMarker Pom = new();
}

public sealed partial class KnowledgeModule
{
    public Property? PDescription; // P_description
    public Property? PSpecification; // P_specification
    public Property? PIndefiniteAppearanceText; // P_indefinite_appearance_text
    public Property? PVariableInitialValue; // P_variable_initial_value
    public Property? PGrammaticalGender; // P_grammatical_gender
}

public sealed partial class KnowledgeNonterminals
{
    private int NotablePropertiesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int PropertyNameConstructionC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int PropertyNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (cm.Words.Wordings.Match(w, prn.Name))
            {
                xp = prn;
                return Wordings.FirstWn(w) + Wordings.Length(prn.Name) - 1;
            }
        return 0;
    }

    private int EitherOrPropertyNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (prn.EitherOrData is not null)
                if (cm.Words.Wordings.Match(w, prn.Name))
                {
                    xp = prn;
                    return 1;
                }
        return 0;
    }

    private int ValuePropertyNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        w = Articles.RemoveThe(cm.Linguistics, w);
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (prn.EitherOrData is null)
                if (cm.Words.Wordings.Match(w, prn.Name))
                {
                    xp = prn;
                    return 1;
                }
        return 0;
    }

    private int PropertyNameVR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (cm.Words.Wordings.StartsWith(w, prn.Name))
            {
                xp = prn;
                return Wordings.FirstWn(w) + Wordings.Length(prn.Name) - 1;
            }
        return 0;
    }

    private int NameLookingLikePropertyTestC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int AmbiguousPropertyNameR(Wording w, ref int x, ref object? xp)
    {
        var cm = Module!;
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (prn.HasOfInTheName != 0)
            {
                if (cm.Words.Wordings.StartsWith(w, prn.Name))
                {
                    xp = prn;
                    return Wordings.FirstWn(w) + Wordings.Length(prn.Name) - 1;
                }
            }
        return 0;
    }
}

public static partial class Properties
{
    private const string Section = "Chapter 3/Properties.w";

    public static Property? Obtain(CompilerModule cm, Wording W, int valued)
    {
        var p = Quiddity.Lexicon.Lexicon.Retrieve(cm.Lexicon, (uint)ValuesModule.PropertyMc, W);
        Property? prn;
        if (p is null)
        {
            prn = Create(cm, W, null, null, valued != 0 ? 0 : 1, null);
            if (valued != 0) ValueProperties.MakeSettingBp(cm, prn, W);
        }
        else
        {
            prn = Rvalues.ToProperty(cm, p);
            if (valued != 0 && prn!.EitherOrData is not null)
                InternalErrorException.Raise("either/or property made into valued", "inform7/knowledge-module/Chapter 3/Properties.w", 54);
            if (valued == 0 && prn!.EitherOrData is null)
                InternalErrorException.Raise("valued property made into either/or", "inform7/knowledge-module/Chapter 3/Properties.w", 56);
        }
        return prn;
    }

    public static Property? Create(CompilerModule cm, Wording W, PackageRequest? usingPackage, InterName? usingIname, int eo, TextStream? translation)
    {
        var preform = cm.Words.Preform;
        var nts = cm.Words.Nonterminals;
        W = Articles.RemoveArticle(cm.Linguistics, W);
        // Ensure that the new property name is one we can live with
        {
            var unfortunate = false;
            if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0 && nts.MostRecentResultP == cm.Kinds.KValue)
            {
                unfortunate = true;
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("BelievedImpossible", Section, 86),
                    "the single word 'value' cannot be used as the name of a property",
                    "because it has a much broader meaning already. Inform uses the " +
                    "word 'value' to mean any number, time of day, name of something, " +
                    "etcetera: and because of that very broadness, Inform cannot decide " +
                    "what kind of value a simple 'value' might be. So 'A door has " +
                    "a value' is not allowed; but 'A door has a number called the " +
                    "room number' would be fine.");
            }
            if (Wordings.Length(W) > WordAssemblages.MaxWordsInAssemblage - 2)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_PropertyNameTooLong", Section, 97),
                    "this is too long a name for a single property to have",
                    "and would become unwieldy.");
                W = Wordings.Truncate(W, WordAssemblages.MaxWordsInAssemblage - 2);
            }
            if (preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.UnsuitableName, W) != 0)
            {
                unfortunate = true;
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(cm.Problems, 2, W);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_PropertyNameUnsuitable", Section, 107));
                PM.IssueProblemSegment(cm.Problems,
                    "The sentence %1 seems to create a new property called '%2', but " +
                    "this is not a good name, and I think I must have misread what " +
                    "you wanted. Maybe the punctuation is wrong?");
                PM.IssueProblemEnd(cm.Problems);
            }
            if (unfortunate) W = cm.Words.Feeds.FeedText(Str.Literal("problem recovery name"));
        }
        // See if the property name already has a meaning, which may or may not be okay
        if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpressionOrValue, W) != 0)
        {
            var okay = false;
            var spec = (ParseNode?)nts.MostRecentResultP;
            if (Specifications.IsKindLike(cm, spec) != 0) okay = true;
            if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConTableColumn) != 0) okay = true;
            if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConProperty) != 0) okay = true;
            if (Specifications.IsDescription(cm, spec) != 0) okay = true;
            if (Node.Is(spec, (uint)CoreModule.NonlocalVariableNt)) okay = true;
            if (!okay)
            {
                cm.Foundation.Log("Existing meaning: $P", spec);
                PM.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                PM.QuoteWording(cm.Problems, 2, W);
                CoreProblems.QuoteKindOf(cm, 3, spec);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_PropertyNameClash", Section, 135));
                PM.IssueProblemSegment(cm.Problems,
                    "You wrote %1, but '%2' is not free to be the name of a fresh " +
                    "property: it already has a meaning (as %3).");
                PM.IssueProblemEnd(cm.Problems);
            }
        }
        var prn = cm.Foundation.Memory.Create<Property>();
        // Initialise the property name structure
        prn.Name = W;
        prn.HasOfInTheName = preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.NameLookingLikePropertyTest, W);
        prn.WhereCreated = cm.Syntax.CurrentSentence;
        prn.Permissions = [];
        prn.InterLevelOnly = 0;
        RTProperties.InitialisePcd(cm, prn, usingPackage, usingIname, translation);
        if (eo != 0)
        {
            prn.EitherOrData = EitherOrProperties.NewEoData(cm, prn);
            prn.ValueData = null;
        }
        else
        {
            prn.EitherOrData = null;
            prn.ValueData = ValueProperties.NewValueData(cm, prn);
        }
        // Make the property name coincide with a kind, if it has the same name
        if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, W) != 0)
            ValueProperties.MakeCoincideWithKind(cm, prn, (Kind?)nts.MostRecentResultP);
        // Note any notable properties
        {
            var k = cm.Knowledge;
            if (preform.ParseNtAgainstWordRange(k.Nonterminals.NotableProperties, W) != 0)
            {
                switch (nts.MostRecentResult)
                {
                    case 0:
                        k.PDescription = prn;
                        break;
                    case 1:
                        k.PSpecification = prn;
                        ValueProperties.SetKind(cm, prn, cm.Kinds.KText);
                        RTProperties.DoNotCompile(cm, prn);
                        RTProperties.DontShowInIndex(cm, prn);
                        PropertyPermissions.Grant(cm, k.ModelWorld, k.PSpecification, 1);
                        break;
                    case 2:
                        k.PIndefiniteAppearanceText = prn;
                        ValueProperties.SetKind(cm, prn, cm.Kinds.KText);
                        RTProperties.DoNotCompile(cm, prn);
                        RTProperties.DontShowInIndex(cm, prn);
                        PropertyPermissions.Grant(cm, k.GlobalConstants, k.PIndefiniteAppearanceText, 1);
                        break;
                    case 3:
                        k.PVariableInitialValue = prn;
                        RTProperties.DoNotCompile(cm, prn);
                        ValueProperties.SetKind(cm, prn, cm.Kinds.KValue);
                        RTProperties.DontShowInIndex(cm, prn);
                        PropertyPermissions.Grant(cm, k.GlobalVariables, k.PVariableInitialValue, 1);
                        break;
                }
            }
            PluginCalls.NewPropertyNotify(cm, prn);
        }
        if (Wordings.Nonempty(W))
        {
            // Register the property name as a noun
            Nouns.NewProperNoun(cm.Linguistics, W, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                (uint)ValuesModule.PropertyMc, Rvalues.FromProperty(cm, prn), Task.LanguageOfSyntax(cm));
            var wa = PreformUtilities.Merge(cm.Knowledge.Nonterminals.PropertyNameConstruction, 0,
                cm.Words.WordAssemblages.FromWording(W));
            var AW = cm.Words.WordAssemblages.ToWording(in wa);
            Nouns.NewProperNoun(cm.Linguistics, AW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
                (uint)ValuesModule.PropertyMc, Rvalues.FromProperty(cm, prn), Task.LanguageOfSyntax(cm));
        }
        else RTProperties.DontShowInIndex(cm, prn);
        cm.Foundation.LogIf(KnowledgeModule.PropertyCreationsDa, "Created property: $Y\n", prn);
        return prn;
    }

    public static Kind? ToKind(CompilerModule cm, Property? prn)
    {
        if (prn is null) InternalErrorException.Raise("took kind of null property", "inform7/knowledge-module/Chapter 3/Properties.w", 237);
        return KindsK.UnaryCon(cm.Kinds, cm.Kinds.ConProperty!, KindOfContents(cm, prn));
    }

    public static Kind? KindOfContents(CompilerModule cm, Property? prn)
    {
        if (prn is null) InternalErrorException.Raise("took kind of null property", "inform7/knowledge-module/Chapter 3/Properties.w", 242);
        if (prn!.EitherOrData is not null) return cm.Kinds.KTruthState;
        return prn.ValueData!.PropertyValueKind;
    }

    public static int MatchLongest(CompilerModule cm, Wording W)
    {
        var maxlen = -1;
        foreach (var prn in cm.Foundation.Memory.LoopOver<Property>())
            if (cm.Words.Wordings.StartsWith(W, prn.Name))
                if (maxlen < Wordings.Length(prn.Name))
                    maxlen = Wordings.Length(prn.Name);
        return maxlen;
    }

    public static List<PropertyPermission>? GetPermissions(CompilerModule cm, Property? prn) => prn!.Permissions;

    public static Wording GetName(CompilerModule cm, Property? prn) => prn is null ? Wordings.EmptyWording : prn.Name;

    public static PossessionMarker? GetPossessionMarker(CompilerModule cm, Property? prn) => prn!.Pom;

    public static int IsEitherOr(CompilerModule cm, Property? prn) => prn!.EitherOrData is not null ? 1 : 0;

    public static int IsValueProperty(CompilerModule cm, Property? prn) => prn!.ValueData is not null ? 1 : 0;

    /// <summary>Upstream's <c>Properties::log</c>, the <c>$Y</c> logger: writes to the debugging log.</summary>
    public static void Log(CompilerModule cm, Property? prn)
    {
        var f = cm.Foundation;
        LogBasicPname(cm, prn);
        if (Streams.I6EscapesEnabled(f.DebugLog) || prn is null) return;
        if (prn.EitherOrData is not null)
        {
            var neg = EitherOrProperties.GetNegation(cm, prn);
            if (neg is not null) { f.Log("=~"); LogBasicPname(cm, neg); }
        }
        else
        {
            f.Log("=%u", ValueProperties.Kind(cm, prn));
        }
    }

    public static void LogBasicPname(CompilerModule cm, Property? prn)
    {
        var f = cm.Foundation;
        if (prn is null) { f.Log("<null-property>"); return; }
        if (Wordings.Nonempty(prn.Name)) f.Log("'%W'", prn.Name);
        else if (prn.CompilationData.PropIname is not null) f.Log("%n", prn.CompilationData.PropIname);
        else f.Log("nameless");
    }

    private static bool CheckTranslatable(CompilerModule cm, Property? prn)
    {
        if (prn is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_NonPropertyTranslated", Section, 424),
                "this property does not exist",
                "so cannot be translated.");
            return false;
        }
        return true;
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        Property? prn = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, W) != 0)
            prn = (Property?)cm.Words.Nonterminals.MostRecentResultP;
        var text = cm.Words.Lexer.WordText(Wordings.FirstWn(Node.GetText(p2)));
        if (!CheckTranslatable(cm, prn)) return;
        // Check that the property has not been translated twice
        if (RTProperties.HasBeenTranslated(cm, prn) != 0 &&
            !Str.EqWideString(RTProperties.CurrentTranslation(cm, prn), text.ToString()))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                KnowledgeSigils.P("PM_TranslatedTwice", Section, 434),
                "this property has already been translated",
                "so there must be some duplication somewhere.");
            return;
        }
        SetTranslation(cm, prn, text);
        cm.Foundation.LogIf(KnowledgeModule.PropertyTranslationsDa, "Property <$Y> translates as <%w>\n", prn, text);
        if (prn!.EitherOrData is not null)
        {
            // Store this property the opposite way round
            var neg = EitherOrProperties.GetNegation(cm, prn);
            if (neg is not null)
            {
                RTProperties.StoreInNegation(cm, neg);
                cm.Foundation.LogIf(KnowledgeModule.PropertyTranslationsDa, "Storing this way round: $Y\n", prn);
            }
        }
    }

    public static void AccessibleAs(CompilerModule cm, Wording W, ParseNode? p2)
    {
        Property? prn = null;
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Knowledge.Nonterminals.PropertyName, W) != 0)
            prn = (Property?)cm.Words.Nonterminals.MostRecentResultP;
        if (!CheckTranslatable(cm, prn)) return;
        RTProperties.SetAccessible(cm, prn, Node.GetText(p2));
        cm.Foundation.LogIf(KnowledgeModule.PropertyTranslationsDa, "Property <$Y> accessible as <%W>\n", prn, Node.GetText(p2));
    }

    public static void CompileInferredValue(CompilerModule cm, ValueHolster? VH, InferenceSubject? infs, Property? prn)
    {
        if (prn is null || RTProperties.CanBeCompiled(cm, prn) == 0) return;
        while (infs is not null)
        {
            if (CompilePropertyValueInner(cm, VH, infs, prn) != 0) return;
            infs = InferenceSubjects.NarrowestBroaderSubject(cm, infs);
        }
        if (IsEitherOr(cm, prn) != 0)
        {
            if (Holsters.ValuePairAllowed(VH))
                Holsters.HolsterPair(VH, InterValuePairs.Number(0));
        }
        else
        {
            cm.Syntax.CurrentSentence = null;
            if (RTProperties.CompileVpDefaultValue(cm, VH, prn) == 0)
            {
                PM.QuoteWording(cm.Problems, 1, prn.Name);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    KnowledgeSigils.P("PM_PropertyUninitialisable", Section, 498));
                PM.IssueProblemSegment(cm.Problems,
                    "I am unable to put any value into the property '%1', because " +
                    "it seems to have a kind of value which has no actual values.");
                PM.IssueProblemEnd(cm.Problems);
            }
        }
    }

    public static int CompilePropertyValueInner(CompilerModule cm, ValueHolster? VH, InferenceSubject? infs, Property? prn)
    {
        foreach (var inf in Inferences.KnowledgeLoop(cm, infs, cm.Knowledge.PropertyInf))
        {
            if (Inferences.GetInferenceType(cm, inf) == cm.Knowledge.PropertyInf)
            {
                cm.Syntax.CurrentSentence = Inferences.WhereInferred(cm, inf);
                var sense = Inferences.GetCertainty(cm, inf) > 0;
                var inferredProperty = PropertyInferences.GetProperty(cm, inf);
                if (IsEitherOr(cm, prn) != 0)
                {
                    if (inferredProperty == prn)
                    {
                        if (Holsters.ValuePairAllowed(VH))
                            Holsters.HolsterPair(VH, InterValuePairs.Number(sense ? 1u : 0u));
                        return 1;
                    }
                    if (inferredProperty == EitherOrProperties.GetNegation(cm, prn))
                    {
                        if (Holsters.ValuePairAllowed(VH))
                            Holsters.HolsterPair(VH, InterValuePairs.Number(sense ? 0u : 1u));
                        return 1;
                    }
                }
                else
                {
                    if (inferredProperty == prn)
                    {
                        if (sense)
                        {
                            var val = PropertyInferences.GetValue(cm, inf);
                            if (val is null) InternalErrorException.Raise("malformed property inference", "inform7/knowledge-module/Chapter 3/Properties.w", 535);
                            CompileValues.ConstantToHolster(cm, VH, val, ValueProperties.Kind(cm, inferredProperty));
                            return 1;
                        }
                        else
                        {
                            InternalErrorException.Raise("valued property with negative certainty", "inform7/knowledge-module/Chapter 3/Properties.w", 540);
                        }
                    }
                }
            }
        }
        return 0;
    }

    public static int CanNameCoincideWithKind(CompilerModule cm, Kind? K)
    {
        if (K is null) return 0;
        return K.Construct!.CanCoincideWithProperty;
    }

    public static Property? PropertyWithSameNameAs(CompilerModule cm, Kind? K)
    {
        if (K is null) return null;
        return (Property?)K.Construct!.CoincidingProperty;
    }

    public static void MarkKindAsHavingSameNameAs(CompilerModule cm, Kind? K, Property? P)
    {
        if (K is null) return;
        K.Construct!.CoincidingProperty = P;
    }

    public static void SetTranslation(CompilerModule cm, Property? prn, WideText t)
    {
        if (prn is null) InternalErrorException.Raise("translation set for null property", "inform7/knowledge-module/Chapter 3/Properties.w", 583);
        if (IsEitherOr(cm, prn) != 0 && prn!.CompilationData.StoreInNegation != 0)
        {
            SetTranslation(cm, EitherOrProperties.GetNegation(cm, prn), t);
            return;
        }
        var T = Str.New();
        for (var i = 0; t[i] != 0 && i < 31; i++)
        {
            if (Characters.IsAlpha(t[i]) || Characters.IsDigit(t[i]) || t[i] == '_')
                Streams.PutC(t[i], T);
            else
                Streams.PutC('_', T);
        }
        RTProperties.SetTranslationAndMakeAvailable(cm, prn, T);
    }

    public static void SetTranslationFromText(CompilerModule cm, Property? prn, TextStream? t)
    {
        if (prn is null) InternalErrorException.Raise("translation set for null property", "inform7/knowledge-module/Chapter 3/Properties.w", 600);
        if (IsEitherOr(cm, prn) != 0 && prn!.CompilationData.StoreInNegation != 0)
        {
            SetTranslationFromText(cm, EitherOrProperties.GetNegation(cm, prn), t);
            return;
        }
        RTProperties.Iname(cm, prn);
        var T = Str.New();
        for (var i = 0; i < Str.Len(t); i++)
        {
            var c = Str.GetAt(t, i);
            if (Characters.IsAlpha(c) || Characters.IsDigit(c) || c == '_')
                Streams.PutC(c, T);
            else
                Streams.PutC('_', T);
        }
        Str.Truncate(T, 31);
        RTProperties.SetTranslation(cm, prn, T);
    }
}
