// Ported from Inform 7, imperative module: Chapter 2/Compile Rvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using QKinds = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>cached_understanding</c>.</summary>
public sealed class CachedUnderstanding : Allocated
{
    public Wording UnderstandingText;
    public InterName? CuIname;
}

public static partial class CompileRvalues
{
    private const string SourceFile = "inform7/imperative-module/Chapter 2/Compile Rvalues.w";

    private static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static void Compile(CompilerModule cm, ValueHolster? VH, ParseNode? value)
    {
        switch ((long)Node.GetType(value))
        {
            case CoreModule.PhraseToDecideValueNt:
                CompileInvocations.List(cm, VH, value!.Down!.Down, Node.GetText(value), 0);
                break;
            case CoreModule.ConstantNt:
                {
                    var kindOfConstant = AssertionsNodeAnnotations.KindOfValue.Get(value);
                    int ccm = KindsBehaviour.GetConstantCompilationMethod(kindOfConstant);
                    if (ccm == KindConstructors.NoneCcm && KindsBehaviour.IsAnEnumeration(cm.Kinds, kindOfConstant))
                        ccm = KindConstructors.NamedConstantCcm;
                    switch (ccm)
                    {
                        case KindConstructors.NoneCcm:
                            cm.Foundation.Log("SP: $P; kind: %u\n", value, kindOfConstant);
                            InternalErrorException.Raise("Tried to compile CONSTANT SP for a disallowed kind", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 22);
                            return;
                        case KindConstructors.LiteralCcm:
                            {
                                int N = Rvalues.ToInt(cm, value);
                                if (Holsters.ValuePairAllowed(VH))
                                    Holsters.HolsterPair(VH, InterValuePairs.Number((uint)N));
                                return;
                            }
                        case KindConstructors.NamedConstantCcm:
                            {
                                var I = AssertionsNodeAnnotations.ConstantInstance.Get(value);
                                if (I is not null)
                                {
                                    if (Holsters.ValuePairAllowed(VH))
                                    {
                                        var N = RTInstances.ValueIname(cm, I);
                                        if (N is not null) Emit.HolsterIname(cm, VH, N);
                                        else InternalErrorException.Raise("no iname for instance", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 52);
                                    }
                                }
                                else InternalErrorException.Raise("no instance", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 54);
                                return;
                            }
                        case KindConstructors.SpecialCcm:
                            CompileSpecial(cm, VH, value!, kindOfConstant);
                            return;
                    }
                    break;
                }
        }
    }

    private static void CompileSpecial(CompilerModule cm, ValueHolster? VH, ParseNode value, Kind? kindOfConstant)
    {
        var km = cm.Kinds;
        if (PluginCalls.CompileConstant(cm, VH, kindOfConstant, value) != 0)
            return;
        var con = QKinds.GetConstruct(kindOfConstant);
        if (con == km.ConActivity)
        {
            var act = Rvalues.ToActivity(cm, value);
            var N = RTActivities.Iname(cm, act);
            if (N is not null) Emit.HolsterIname(cm, VH, N);
            return;
        }
        if (con == km.ConCombination)
        {
            int NC = 0;
            for (var term = value.Down; term is not null; term = term.Next) NC++;
            int NT = 0, downs = 0;
            for (var term = value.Down; term is not null; term = term.Next)
            {
                NT++;
                if (NT < NC)
                {
                    EmitCode.Inv(cm, Primitives.SequentialBip);
                    EmitCode.Down(cm); downs++;
                }
                CompileValues.ToCodeVal(cm, term);
            }
            while (downs > 0) { EmitCode.Up(cm); downs--; }
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KEquation))
        {
            var eqn = Rvalues.ToEquation(cm, value);
            var N = RTEquations.Identifier(cm, eqn);
            if (N is not null) Emit.HolsterIname(cm, VH, N);
            return;
        }
        if (con == km.ConDescription)
        {
            Deferrals.CompileMultipleUseProposition(cm, VH, value, QKinds.UnaryConstructionMaterial(kindOfConstant));
            return;
        }
        if (con == km.ConListOf)
        {
            var W = Node.GetText(value);
            var ll = Lists.FindLiteral(cm, Wordings.FirstWn(W) + 1);
            if (ll is not null)
            {
                var N = ListLiterals.CompileLiteralList(cm, ll);
                if (N is not null) Emit.HolsterIname(cm, VH, N);
            }
            return;
        }
        if (con == km.ConPhrase)
        {
            var cphr = Rvalues.ToConstantPhrase(cm, value);
            var N = Closures.Iname(cm, cphr);
            if (N is not null) Emit.HolsterIname(cm, VH, N);
            return;
        }
        if (KindsBehaviour.IsObject(km, kindOfConstant))
        {
            if (Annotations.ReadInt(value, CoreModule.SelfObjectAnnot) != 0)
            {
                if (Holsters.ValuePairAllowed(VH))
                    Emit.HolsterIname(cm, VH, Hierarchy.Find(cm, RuntimeModule.SelfHl));
            }
            else if (Annotations.ReadInt(value, CoreModule.NothingObjectAnnot) != 0)
            {
                if (Holsters.ValuePairAllowed(VH))
                    Holsters.HolsterPair(VH, InterValuePairs.Number(0));
            }
            else
            {
                var I = Rvalues.ToInstance(cm, value);
                if (I is not null)
                {
                    var N = RTInstances.ValueIname(cm, I);
                    if (N is not null) Emit.HolsterIname(cm, VH, N);
                }
                var NB = ImperativeFunctions.LineBeingCompiled(cm);
                if (NB is not null) RTInstances.NoteUsage(cm, I, NB);
            }
            return;
        }
        if (con == km.ConProperty)
        {
            var prn = Rvalues.ToProperty(cm, value);
            if (prn is null) InternalErrorException.Raise("PROPERTY SP with null property", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 211);

            if (Properties.IsEitherOr(cm, prn) != 0)
            {
                int parity = 1;
                var prnToEval = prn;
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NegatedClause, Node.GetText(value)) != 0)
                    parity = -1;
                if (RTProperties.StoredInNegation(cm, prn) != 0)
                {
                    parity = -parity;
                    prnToEval = EitherOrProperties.GetNegation(cm, prnToEval);
                }
                if (Holsters.ValuePairAllowed(VH))
                {
                    if (parity == 1)
                    {
                        Emit.HolsterIname(cm, VH, RTProperties.Iname(cm, prnToEval));
                    }
                    else
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("Untestable", 226),
                            "this refers to an either-or property with a negative " +
                            "that I can't unravel'",
                            "which normally never happens. (Are you using 'change' " +
                            "instead of 'now'?");
                    }
                }
            }
            else
            {
                if (Holsters.ValuePairAllowed(VH))
                    Emit.HolsterIname(cm, VH, RTProperties.Iname(cm, prn));
            }
            return;
        }
        if (con == km.ConRelation)
        {
            var bp = Rvalues.ToBinaryPredicate(cm, value);
            var N = RTRelations.Iname(cm, bp);
            if (N is not null) Emit.HolsterIname(cm, VH, N);
            return;
        }
        if (con == km.ConRule)
        {
            var R = Rvalues.ToRule(cm, value);
            Emit.HolsterIname(cm, VH, RTRules.Iname(cm, R));
            return;
        }
        if (con == km.ConRulebook)
        {
            var B = Rvalues.ToRulebook(cm, value);
            Emit.HolsterIname(cm, VH, RTRulebooks.IdIname(cm, B));
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KRulebookOutcome))
        {
            var rbno = Rvalues.ToNamedRulebookOutcome(cm, value);
            Emit.HolsterIname(cm, VH, RTRulebooks.NroIname(cm, rbno));
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KTable))
        {
            var t = Rvalues.ToTable(cm, value);
            Emit.HolsterIname(cm, VH, RTTables.Identifier(cm, t));
            return;
        }
        if (con == km.ConTableColumn)
        {
            var tc = Rvalues.ToTableColumn(cm, value);
            if (Holsters.ValuePairAllowed(VH))
                Emit.HolsterIname(cm, VH, RTTableColumns.IdIname(cm, tc));
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KText))
        {
            Text(cm, VH, value);
            return;
        }
        if (km.KUnderstanding is not null && QKinds.Eq(kindOfConstant, km.KUnderstanding))
        {
            if (Wordings.Empty(Node.GetText(value)))
                InternalErrorException.Raise("Text no longer available for CONSTANT/UNDERSTANDING", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 170);
            var val = CompileUnderstanding(cm, Node.GetText(value));
            if (Holsters.ValuePairAllowed(VH)) Holsters.HolsterPair(VH, val);
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KUseOption))
        {
            var uo = Rvalues.ToUseOption(cm, value);
            Emit.HolsterIname(cm, VH, RTUseOptions.UoIname(cm, uo));
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KVerb))
        {
            var vf = Rvalues.ToVerbForm(cm, value);
            Emit.HolsterIname(cm, VH, RTVerbs.FormFnIname(cm, vf));
            return;
        }
        if (QKinds.Eq(kindOfConstant, km.KResponse))
        {
            var R = Rvalues.ToRule(cm, value);
            int c = Annotations.ReadInt(value, CoreModule.ResponseCodeAnnot);
            var iname = Responses.FutureConstantIname(cm, R, c);
            Emit.HolsterIname(cm, VH, iname);
            Rules.NowRuleNeedsResponse(cm, R, c, Wordings.EmptyWording);
            return;
        }

        cm.Foundation.Log("Kov is %u\n", kindOfConstant);
        InternalErrorException.Raise("no special ccm provided", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 195);
    }

    public static int ActionKinds(CompilerModule cm, ValueHolster? VH, Kind? K, ParseNode? value)
    {
        if (!Holsters.ValuePairAllowed(VH)) InternalErrorException.Raise("action in void context", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 244);
        if (QKinds.Eq(K, cm.If.KActionName))
        {
            var N = RTActions.DoubleSharp(cm, ARvalues.ToActionName(cm, value));
            Emit.HolsterIname(cm, VH, N);
            return 1;
        }
        if (QKinds.Eq(K, cm.If.KDescriptionOfAction))
        {
            if (CompileValues.CompilingInConstantMode(cm) != 0)
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_APAsConstant", 252),
                    "this is a description of an action which is too vague to be used " +
                    "as a constant value",
                    "and should either be something like 'taking action' (for the action " +
                    "in the abstract) or 'taking the beach ball' (for a definitely " +
                    "specific action), but not something like 'taking' or 'taking a " +
                    "container' which refer to a whole collection of possible actions.");
                return 1;
            }
            var ap = AssertionsNodeAnnotations.ConstantActionPattern.Get(value);
            RTActionPatterns.CompilePatternMatch(cm, ap);
            return 1;
        }
        if (QKinds.Eq(K, cm.If.KStoredAction))
        {
            var ea = AssertionsNodeAnnotations.ConstantExplicitAction.Get(value);
            if (CompileValues.CompilingInConstantMode(cm) != 0)
                Emit.HolsterIname(cm, VH, StoredActionLiterals.SmallBlock(cm, ea));
            else
                CompileExplicitAction(cm, ea, 1);
            return 1;
        }
        if (QKinds.Eq(K, cm.Kinds.KVersionNumber))
        {
            var V = Rvalues.ToVersion(cm, value);
            Emit.HolsterIname(cm, VH, VersionNumberLiterals.SmallBlock(cm, V));
            return 1;
        }
        return 0;
    }

    public static void Text(CompilerModule cm, ValueHolster? VH, ParseNode? str)
    {
        if (!Holsters.ValuePairAllowed(VH)) InternalErrorException.Raise("text in void context", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 293);
        if (Annotations.ReadInt(str, CoreModule.ExplicitLiteralAnnot) != 0)
        {
            var explicitIname = Annotations.ReadObject(str, CoreModule.ExplicitInameAnnot) as InterName;
            if (explicitIname is not null)
            {
                if (Holsters.ValuePairAllowed(VH))
                    Emit.HolsterIname(cm, VH, explicitIname);
                else InternalErrorException.Raise("unvalued SCG", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 323);
            }
            else
            {
                int A = Annotations.ReadInt(str, CoreModule.ConstantNumberAnnot);
                if (Holsters.ValuePairAllowed(VH))
                    Holsters.HolsterPair(VH, InterValuePairs.Number((uint)A));
            }
        }
        else
        {
            var SW = Node.GetText(str);
            int unescaped = Annotations.ReadInt(str, CoreModule.TextUnescapedAnnot);
            if (Wordings.Empty(SW)) InternalErrorException.Raise("text without wording", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 299);
            if (Wordings.Length(SW) >= 2 &&
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.ResponseLetter,
                    Wordings.OneWord(Wordings.LastWn(SW) - 1)) != 0)
            {
                var R = RTRules.RuleCurrentlyBeingCompiled(cm);
                int marker = cm.Words.Nonterminals.MostRecentResult;
                if (R is null || Rules.RuleAllowsResponses(cm, R) == 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ResponseContextWrong", 334),
                        "lettered responses can only be used in named rules",
                        "not in any of the other contexts in which quoted text can appear.");
                    return;
                }
                if (Rules.GetResponse(cm, R, marker) is not null)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_ResponseDuplicated", 340),
                        "this duplicates a response letter",
                        "which is not allowed: if a bracketed letter like (A) is used to mark " +
                        "some text as a response, then it can only occur once in its rule.");
                    return;
                }
                Responses.SetViaSourceText(cm, VH, R, marker, SW);
            }
            else if (unescaped == 0 &&
                cm.Words.Vocabulary.TestFlags(Wordings.FirstWn(SW), Vocabulary.TextWithSubsMC) != 0)
            {
                TextSubstitutions.TextSubstitutionCue(cm, VH, SW);
            }
            else if (unescaped != 0)
            {
                var valIname = TextLiterals.ToValueUnescaped(cm, SW);
                Emit.HolsterIname(cm, VH, valIname);
            }
            else
            {
                var valIname = TextLiterals.ToValue(cm, SW);
                Emit.HolsterIname(cm, VH, valIname);
            }
        }
    }

    public static InterPair CompileUnderstanding(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.SubjectPronoun, W) != 0)
            return InterValuePairs.Number(0);
        foreach (var cu in cm.Foundation.Memory.LoopOver<CachedUnderstanding>())
            if (cm.Words.Wordings.Match(cu.UnderstandingText, W))
                return Emit.ToValuePair(cm, cu.CuIname);
        var cg = Understand.Consultation(cm, W);
        var iname = RTCommandGrammars.GetConsultFnIname(cm, cg);
        if (iname is null) InternalErrorException.Raise("no consultation iname", "inform7/imperative-module/Chapter 2/Compile Rvalues.w", 379);
        var created = cm.Foundation.Memory.Create<CachedUnderstanding>();
        created.UnderstandingText = W;
        created.CuIname = iname;
        return Emit.ToValuePair(cm, iname);
    }

    public static void CompileExplicitAction(CompilerModule cm, ExplicitAction? ea, int asValue)
    {
        var n = ea!.FirstNoun;
        var s = ea.SecondNoun;
        var a = ea.Actor;
        var km = cm.Kinds;
        var pronoun = cm.Linguistics.Nonterminals.SubjectPronoun;

        if (km.KUnderstanding is not null && Rvalues.IsCONSTANTOfKind(cm, n, km.KUnderstanding) != 0 &&
            cm.Words.Preform.ParseNtAgainstWordRange(pronoun, Node.GetText(n)) == 0)
            n = Rvalues.FromWording(cm, Node.GetText(n));
        if (km.KUnderstanding is not null && Rvalues.IsCONSTANTOfKind(cm, s, km.KUnderstanding) != 0 &&
            cm.Words.Preform.ParseNtAgainstWordRange(pronoun, Node.GetText(s)) == 0)
            s = Rvalues.FromWording(cm, Node.GetText(s));

        var an = ea.Action;

        int flagBits = 0;
        if (QKinds.Eq(Specifications.ToKind(cm, n), km.KText)) flagBits += 16;
        if (QKinds.Eq(Specifications.ToKind(cm, s), km.KText)) flagBits += 32;
        if (flagBits > 0) TheHeap.EnsureBasicHeapPresent(cm);

        if (ea.Request != 0) flagBits += 1;

        EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.TryactionHl));
        EmitCode.Down(cm);
        EmitCode.ValNumber(cm, (uint)flagBits);
        if (a is not null) CompileEaParameter(cm, a, km.KObject);
        else EmitCode.ValIname(cm, km.KObject, Hierarchy.Find(cm, KitHierarchy.PlayerHl));
        EmitCode.ValIname(cm, cm.If.KActionName, RTActions.DoubleSharp(cm, an));
        if (n is not null) CompileEaParameter(cm, n, IfActionSemantics.KindOfNoun(cm, an));
        else EmitCode.ValNumber(cm, 0);
        if (s is not null) CompileEaParameter(cm, s, IfActionSemantics.KindOfSecond(cm, an));
        else EmitCode.ValNumber(cm, 0);
        if (asValue != 0)
        {
            EmitCode.Call(cm, Hierarchy.Find(cm, KitHierarchy.StoredActionTyCurrentHl));
            EmitCode.Down(cm);
            Frames.EmitNewLocalValue(cm, cm.If.KStoredAction);
            EmitCode.Up(cm);
        }
        EmitCode.Up(cm);
    }

    public static void CompileEaParameter(CompilerModule cm, ParseNode? term, Kind? requiredKind)
    {
        var km = cm.Kinds;
        if (km.KUnderstanding is not null && QKinds.Eq(requiredKind, km.KUnderstanding))
        {
            var K = Specifications.ToKind(cm, term);
            if (QKinds.Compatible(km, K, km.KUnderstanding) != QKinds.NeverMatch ||
                QKinds.Compatible(km, K, km.KText) != QKinds.NeverMatch)
                requiredKind = null;
        }
        if (Dash.CheckValue(cm, term, requiredKind) != 0)
            CompileValues.ToCodeValOfKind(cm, term, km.KObject);
    }
}
