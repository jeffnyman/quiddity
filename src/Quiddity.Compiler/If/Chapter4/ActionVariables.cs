// Ported from Inform 7, if module: Chapter 4/Action Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public SharedVariableAccessList? AllNonemptyStackedActionVars; // all_nonempty_stacked_action_vars
}

public sealed partial class IFNonterminals
{
    private int ActionVariableC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = 1; break;
            case 1:
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_BadMatchingSyntax", "Action Variables.w", 111));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, which I am reading as a request to make " +
                        "a new named variable for an action - a value associated " +
                        "with a action and which has a name. The request seems to " +
                        "say in parentheses that the name in question is '%2', but " +
                        "I only recognise the form '(matched as \"some text\")' here.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    x = ActionVariables.NotApplicable;
                    break;
                }
            case 2: x = 0; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ActionVariableNameC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                {
                    var pm = cm.Problems;
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, w);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_ActionVarAnd", "Action Variables.w", 125));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, which I am reading as a request to make " +
                        "a new named variable for an action - a value associated " +
                        "with a action and which has a name. The request seems to " +
                        "say that the name in question is '%2', but I'd prefer to " +
                        "avoid 'and', 'or', 'with', or 'having' in such names, please.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    x = ActionVariables.NotApplicable;
                    break;
                }
            case 1: x = 1; break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class ActionVariables
{
    internal const int NotApplicable = 2; // NOT_APPLICABLE

    public static int ActionsOfferedProperty(CompilerModule cm, Kind? K, ParseNode? owner, ParseNode? prop)
    {
        if (Quiddity.Kinds.Kinds.Eq(K, cm.If.KActionName))
        {
            var an = ARvalues.ToActionName(cm, owner);
            if (an is null) InternalErrorException.Raise("failed to extract action-name structure", "inform7/if-module/Chapter 4/Action Variables.w", 13);
            if (cm.Assertions.GlobalPassState.Pass == 1)
            {
                var pm = cm.Problems;
                // Require the variable to have an explicit name
                if (Node.GetType(prop) != (uint)CoreModule.PropertycalledNt)
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_ActionVarUncalled", "Action Variables.w", 36));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, which I am reading as a request to make a new named " +
                        "variable for an action - a value associated with a action and which " +
                        "has a name. But since you only give a kind, not a name, I'm stuck. " +
                        "('The taking action has a number called tenacity' is right, 'The " +
                        "taking action has a number' is too vague.)");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    return 1;
                }
                // Determine the kind of the variable
                Kind? VK = null;
                var KW = Node.GetText(prop!.Down);
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, KW) != 0)
                {
                    VK = (Kind?)cm.Words.Nonterminals.MostRecentResultP;
                }
                else
                {
                    ParseNode? spec = null;
                    if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, KW) != 0)
                        spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    if (Specifications.IsDescription(cm, spec) != 0)
                    {
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, KW);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            ActionsSigils.P("PM_ActionVarOverspecific", "Action Variables.w", 57));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "You wrote %1, which I am reading as a request to make a new named " +
                            "variable for an action - a value associated with a action and which " +
                            "has a name. The request seems to say that the value in question is " +
                            "'%2', but this is too specific a description. (Instead, a kind of " +
                            "value (such as 'number') or a kind of object (such as 'room' or " +
                            "'thing') should be given. To get a property whose contents can be " +
                            "any kind of object, use 'object'.)");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                    else
                    {
                        cm.Foundation.Log("Offending SP: $T", spec);
                        Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                        Quiddity.Problems.Problems.QuoteWording(pm, 2, KW);
                        StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                            ActionsSigils.P("PM_ActionVarUnknownKOV", "Action Variables.w", 72));
                        Quiddity.Problems.Problems.IssueProblemSegment(pm,
                            "You wrote %1, but '%2' is not the name of a kind of value which " +
                            "I know (such as 'number' or 'text').");
                        Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    }
                    return 1;
                }
                if (!KindsBehaviour.Definite(cm.Kinds, VK))
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, KW);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_ActionVarValue", "Action Variables.w", 85));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, but saying that a variable is a 'value' does not give me " +
                        "a clear enough idea what it will hold. You need to say what kind of " +
                        "value: for instance, 'A door has a number called street address.' is " +
                        "allowed because 'number' is specific about the kind of value.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    return 1;
                }
                var NW = Node.GetText(prop.Down!.Next);
                var MW = Wordings.EmptyWording;
                // Determine the name and optional match wording
                var nts = cm.If.Nonterminals;
                if (cm.Words.Preform.ParseNtAgainstWordRange(nts.ActionVariable, NW) != 0)
                {
                    if (cm.Words.Nonterminals.MostRecentResult == NotApplicable) return 1;
                    NW = nts.ActionVariableName.GetRW(1);
                    if (cm.Words.Nonterminals.MostRecentResult != 0)
                    {
                        MW = nts.ActionVariable.GetRW(1);
                        var wn = Wordings.FirstWn(MW);
                        cm.Words.Word.Dequote(wn);
                        MW = cm.Words.Feeds.FeedWideStringFull(cm.Words.Lexer.WordText(wn), false, null, false);
                    }
                }
                if (Wordings.Length(MW) > 1)
                {
                    Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                    Quiddity.Problems.Problems.QuoteWording(pm, 2, MW);
                    StandardProblems.HandmadeProblem(pm, Task.SyntaxTree(cm),
                        ActionsSigils.P("PM_MatchedAsTooLong", "Action Variables.w", 152));
                    Quiddity.Problems.Problems.IssueProblemSegment(pm,
                        "You wrote %1, which I am reading as a request to make " +
                        "a new named variable for an action - a value associated " +
                        "with a action and which has a name. You say that it should " +
                        "be '(matched as \"%2\")', but I can only recognise such " +
                        "matches when a single keyword is used to introduce the " +
                        "clause, and this is more than one word.");
                    Quiddity.Problems.Problems.IssueProblemEnd(pm);
                    return 1;
                }
                New(cm, an, VK, NW, MW);
            }
            return 1;
        }
        return 0;
    }

    public static void New(CompilerModule cm, ActionName? an, Kind? K, Wording NW, Wording MW)
    {
        cm.If.AllNonemptyStackedActionVars ??= SharedVariables.NewAccessList(cm);
        if (SharedVariables.SetEmpty(cm, an!.ActionVariables) != 0)
            SharedVariables.AddSetToAccessList(cm, cm.If.AllNonemptyStackedActionVars, an.ActionVariables);
        var stv = SharedVariables.New(cm, an.ActionVariables, NW, K, 0);
        if (Wordings.Nonempty(MW))
            SharedVariables.SetMatchingText(cm, stv, MW);
        cm.Foundation.LogIf(IFModule.ActionCreationsDa, "Created action variable for $l: %W (%u)\n", an, NW, K);
        if (Wordings.Nonempty(MW))
            cm.Foundation.LogIf(IFModule.ActionCreationsDa, "Match with text: %W + SP\n", MW);
    }

    public static SharedVariable? ParseMatchClause(CompilerModule cm, ActionName? an, Wording W) =>
        SharedVariables.ParseMatchClause(cm, an!.ActionVariables, W);
}
