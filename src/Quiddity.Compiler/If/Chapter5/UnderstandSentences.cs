// Ported from Inform 7, if module: Chapter 5/Understand Sentences.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>understanding_item</c>.</summary>
public sealed class UnderstandingItem
{
    public Wording QuotedText;
    public Property? QuotedProperty;
    public UnderstandingItem? Next;
}

/// <summary>Upstream's <c>understanding_reference</c>.</summary>
public sealed class UnderstandingReference
{
    public Wording ReferenceText;
    public int CgResult;
    public int Mistaken;
    public Wording MistakeText;
    public int PluralisedReference;
    public int ReversedReference;
    public ActionName? AnReference;
    public ParseNode? SpecReference;
    public Property? PropertyReference;
    public Wording TokenText;
    public Wording WhenText;
    public UnderstandingReference? Next;
}

public sealed partial class IFModule
{
    public const int TraverseForGrammarSmft = 7; // TRAVERSE_FOR_GRAMMAR_SMFT
    public const int CommandUnderstandForm = 1; // COMMAND_UNDERSTAND_FORM
    public const int PropertyUnderstandForm = 2; // PROPERTY_UNDERSTAND_FORM
    public const int GrammarUnderstandForm = 3; // GRAMMAR_UNDERSTAND_FORM
    public const int NothingUnderstandForm = 4; // NOTHING_UNDERSTAND_FORM
    public const int NoUnderstandForm = 5; // NO_UNDERSTAND_FORM
    public const int NoDefinedSmftValues = 8; // NO_DEFINED_SMFT_VALUES
    public const int NoDefinedFormValues = 5; // NO_DEFINED_FORM_VALUES

    public int BaseProblemCount; // base_problem_count
    public UnderstandingReference UrBeingParsed = new(); // ur_being_parsed
}

public sealed partial class IFNonterminals
{
    private static Sigil UsP(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Understand Sentences.w", line);

    private int Lookahead() => Module!.Words.Preform.PreformLookaheadMode ? 1 : 0;

    private int UnderstandSentenceSpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = IFModule.NothingUnderstandForm; xp = null; break;
            case 1: x = IFModule.PropertyUnderstandForm; xp = rp[1]; break;
            case 2: x = IFModule.CommandUnderstandForm; xp = rp[1]; break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_OldVerbUsage", 157),
                    "this is an outdated form of words",
                    "and Inform now prefers 'Understand the command ...' rather than 'Understand " +
                    "the verb ...'. (Since this change was made in beta-testing, quite a few old " +
                    "source texts still use the old form: the authors of Inform apologise for " +
                    "any nuisance incurred.)");
                x = IFModule.NoUnderstandForm;
                break;
            case 4: x = IFModule.GrammarUnderstandForm; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandRegListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Lookahead();
            case 1: xp = Understand.ListUi(Module!, (UnderstandingItem?)rp[1], (UnderstandingItem?)rp[2]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandRegTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandRegEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: xp = Understand.TextItem(Module!, w); break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropListC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Lookahead();
            case 1: xp = Understand.ListUi(Module!, (UnderstandingItem?)rp[1], (UnderstandingItem?)rp[2]); break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = Understand.PropertyItem(cm, (Property?)rp[1]); break;
            case 1:
                if (!cm.Words.Preform.PreformLookaheadMode)
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        UsP("PM_UnknownUnderstandProperty", 167),
                        "I don't understand what property that refers to",
                        "but it doesn't seem to be a property I know. An example of " +
                        "correct usage is 'understand the transparent property as " +
                        "describing a container.'");
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandTextOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[1]; break;
            case 1: x = 0; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandTextOpUncondC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 0; xp = null; return Lookahead();
            case 1:
                xp = Understand.ListUr(Module!, (UnderstandingReference?)rp[1], (UnderstandingReference?)rp[2]);
                break;
            case 2: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandTextOpTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandTextEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                if (r[1] == -1)
                {
                    xp = null;
                }
                else
                {
                    xp = Understand.PreserveUr(Module!);
                }
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandAsThisC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var ur = cm.If.UrBeingParsed;
        switch (r[0])
        {
            case 0:
                Understand.InitialiseUr(cm, ur, w);
                return 0;
            case 1:
                x = 0;
                ur.CgResult = IFModule.CgIsCommand; ur.Mistaken = 1;
                ur.MistakeText = Wordings.EmptyWording;
                break;
            case 2:
                x = 0;
                ur.CgResult = IFModule.CgIsCommand; ur.Mistaken = 1;
                ur.MistakeText = Wordings.OneWord(r[1]);
                break;
            case 3:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_TextlessMistake", 326),
                    "when 'understand' results in a mistake it can only be followed by a textual " +
                    "message in brackets",
                    "so for instance 'understand \"take\" as a mistake (\"In this sort of game, " +
                    "a noun is required there.\").'");
                x = -1;
                break;
            case 4:
            case 5:
                x = r[1]; xp = rp[1];
                ur.PluralisedReference = 1;
                break;
            case 6:
                x = 0;
                ur.CgResult = IFModule.CgIsToken;
                ur.TokenText = CGTokens.Break(cm,
                    cm.Words.Lexer.WordText(Wordings.FirstWn(ur.ReferenceText)), 1);
                break;
            case 7:
                x = r[1]; xp = rp[1];
                ur.ReversedReference = 1;
                break;
            case 8: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandRefC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        var ur = cm.If.UrBeingParsed;
        switch (r[0])
        {
            case 0:
                x = 0;
                ur.CgResult = IFModule.CgIsCommand;
                ur.AnReference = (ActionName?)rp[1];
                break;
            case 1:
                cm.Foundation.Log("Offending pseudo-meaning is: %W\n", w);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    UsP("PM_UnderstandActionPattern", 345),
                    "this meaning looks like a form of action",
                    "but needs to be written more simply, just as the action itself and without " +
                    "any details about what is acted on. For example, 'Understand ... as examining' " +
                    "is fine, but 'Understand ... as examining a door' is not. (What will be " +
                    "examined depends on what is in the actual command this 'Understand' " +
                    "instruction will try to work on - we cannot know yet whether it will be " +
                    "a door.)");
                x = -1;
                break;
            case 2:
                x = 0;
                ur.SpecReference = (ParseNode?)rp[1];
                break;
            case 3:
                cm.Foundation.Log("Offending pseudo-meaning is: %W\n", w);
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_UnderstandVariable", 335),
                    "this meaning is a value that varies",
                    "whereas I need something fixed. (The most common case of this is saying " +
                    "that something should be understood as 'the player', which is actually a " +
                    "variable, because the perspective of play can change. Writing 'yourself' " +
                    "instead will usually do.)");
                x = -1;
                break;
            case 4:
                cm.Foundation.Log("Offending pseudo-meaning is: %W\n", w);
                Understand.IssuePMUnderstandVague(cm);
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandCommandOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_UnderstandCommandWhen", 387),
                    "'understand the command ... as ...' is not allowed to have a '... when ...' " +
                    "clause",
                    "for the moment at any rate.");
                x = -1;
                break;
            case 1: x = 0; break;
            case 2: x = Wordings.FirstWn(w); break;
            case 3:
                Understand.NotOldCommandProblem(cm);
                x = -1;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropOpC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = -r[1]; xp = rp[1]; break;
            case 1: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropOpUncondC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: x = IFModule.ReferringToVisibilityLevel; xp = rp[1]; break;
            case 1: x = IFModule.DescribingVisibilityLevel; xp = rp[1]; break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_BadUnderstandProperty", 431),
                    "'understand the ... property as ...' is only allowed if followed by 'describing " +
                    "...' or 'referring to ...'",
                    "so for instance 'understand the transparent property as describing a container.'");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnderstandPropRefC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0: xp = KindSubjects.FromKind(cm, (Kind?)rp[1]); break;
            case 1: xp = Instances.AsSubject(cm, (Instance?)rp[1]); break;
            case 2:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), UsP("PM_BadUnderstandPropertyAs", 438),
                    "I don't understand what single thing or kind of thing that refers to",
                    "but it does need to be an object (or kind of object).");
                xp = null;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class Understand
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 5/Understand Sentences.w", line);

    private static bool NewProblems(CompilerModule cm) =>
        cm.Foundation.Errors.ProblemCount > cm.If.BaseProblemCount;

    public static int MakeSpecialMeanings(CompilerModule cm)
    {
        BootVerbs.Declare(cm, UnderstandAsSMF, "understand-as", 1);
        return 0;
    }

    public static void Traverse(CompilerModule cm) =>
        Quiddity.Syntax.SyntaxTree.Traverse(Task.SyntaxTree(cm)!, p => Visit(cm, p));

    public static void Visit(CompilerModule cm, ParseNode? p)
    {
        if (p!.NodeTypeId == NodeType.SentenceNt && p.Down is not null)
            MajorNodes.TrySpecialMeaning(cm, IFModule.TraverseForGrammarSmft, p.Down);
    }

    public static int UnderstandAsSMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        var O2W = NPs is not null ? NPs[2] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, O2W);
                V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, OW);
                V.Next!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                return 1;
            case IFModule.TraverseForGrammarSmft:
                cm.If.BaseProblemCount = cm.Foundation.Errors.ProblemCount;
                UnderstandSentence(cm, Node.GetText(V!.Next), Node.GetText(V.Next!.Next));
                break;
        }
        return 0;
    }

    public static UnderstandingItem? TextItem(CompilerModule cm, Wording W)
    {
        if (cm.Words.Preform.PreformLookaheadMode) return null;
        var ui = new UnderstandingItem
        {
            QuotedText = W,
            QuotedProperty = null,
            Next = null,
        };
        return ui;
    }

    public static UnderstandingItem? PropertyItem(CompilerModule cm, Property? p)
    {
        if (cm.Words.Preform.PreformLookaheadMode) return null;
        var ui = new UnderstandingItem
        {
            QuotedText = Wordings.EmptyWording,
            QuotedProperty = p,
            Next = null,
        };
        return ui;
    }

    public static UnderstandingItem? ListUi(CompilerModule cm, UnderstandingItem? ui1, UnderstandingItem? ui2)
    {
        if (ui1 is null) return ui2;
        if (ui2 is null) return ui1;
        ui1.Next = ui2;
        return ui1;
    }

    public static UnderstandingReference? ListUr(CompilerModule cm, UnderstandingReference? ur1, UnderstandingReference? ur2)
    {
        if (ur1 is null) return ur2;
        if (ur2 is null) return ur1;
        ur1.Next = ur2;
        return ur1;
    }

    public static void InitialiseUr(CompilerModule cm, UnderstandingReference? ur, Wording W)
    {
        ur!.ReferenceText = W;
        ur.CgResult = IFModule.CgIsSubject;
        ur.Mistaken = 0;
        ur.MistakeText = Wordings.EmptyWording;
        ur.PluralisedReference = 0;
        ur.ReversedReference = 0;
        ur.AnReference = null;
        ur.SpecReference = null;
        ur.PropertyReference = null;
        ur.TokenText = Wordings.EmptyWording;
        ur.WhenText = Wordings.EmptyWording;
        ur.Next = null;
    }

    public static UnderstandingReference? PreserveUr(CompilerModule cm)
    {
        var p = cm.If.UrBeingParsed;
        var ur = new UnderstandingReference
        {
            ReferenceText = p.ReferenceText,
            CgResult = p.CgResult,
            Mistaken = p.Mistaken,
            MistakeText = p.MistakeText,
            PluralisedReference = p.PluralisedReference,
            ReversedReference = p.ReversedReference,
            AnReference = p.AnReference,
            SpecReference = p.SpecReference,
            PropertyReference = p.PropertyReference,
            TokenText = p.TokenText,
            WhenText = p.WhenText,
            Next = p.Next,
        };
        return ur;
    }

    public static void IssuePMUnderstandVague(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UnderstandVague", 362),
            "'understand ... as ...' should be followed by a meaning",
            "which might be an action (e.g., 'understand \"take [something]\" as taking'), " +
            "a thing ('understand \"stove\" as the oven') or more generally a value " +
            "('understand \"huitante\" as 80'), or a named token for use in further " +
            "grammar ('understand \"near [something]\" as \"[location phrase]\"'). " +
            "Also, the meaning needs to be precise, so 'understand \"x\" as a number' " +
            "is not allowed - it does not say which number.");

    internal static void NotOldCommandProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NotOldCommand", 398),
            "'understand the command ... as ...' should end with a command " +
            "already defined",
            "as in 'understand the command \"steal\" as \"take\"'. (This problem is " +
            "sometimes seen when the wrong sort of Understand... sentence has been used: " +
            "'Understand the command \"steal\" as \"take\".' tells me to treat the " +
            "command STEAL as a synonym for TAKE when reading the player's commands, " +
            "whereas 'Understand \"steal [something]\" as taking.' tells me that here is " +
            "a specific grammar for what can be said using the STEAL command.)");

    public static void UnderstandSentence(CompilerModule cm, Wording W, Wording ASW)
    {
        var nts = cm.If.Nonterminals;
        var res = cm.Words.Nonterminals;
        cm.Foundation.LogIf(IFModule.GrammarDa, "Parsing understand <%W> as <%W>\n", W, ASW);
        if (NewProblems(cm)) return;
        cm.Words.Preform.ParseNtAgainstWordRange(nts.UnderstandSentenceSp, W);
        if (NewProblems(cm)) return;
        var uiList = (UnderstandingItem?)res.MostRecentResultP;
        var form = res.MostRecentResult;
        switch (form)
        {
            case IFModule.CommandUnderstandForm:
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.UnderstandCommandOp, ASW);
                    if (NewProblems(cm)) return;
                    var CW = res.MostRecentResult != 0 ? Wordings.OneWord(res.MostRecentResult) : Wordings.EmptyWording;
                    for (var ui = uiList; ui is not null; ui = ui.Next)
                    {
                        if (NewProblems(cm)) break;
                        CommandBlock(cm, ui.QuotedText, CW);
                    }
                    break;
                }
            case IFModule.PropertyUnderstandForm:
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.UnderstandPropOp, ASW);
                    if (NewProblems(cm)) return;
                    var UW = Wordings.EmptyWording;
                    var subj = (InferenceSubject?)res.MostRecentResultP;
                    if (res.MostRecentResult < 0) UW = nts.UnderstandPropOp.GetRW(1);
                    var level = res.MostRecentResult; if (level < 0) level = -level;
                    for (var ui = uiList; ui is not null; ui = ui.Next)
                    {
                        if (NewProblems(cm)) break;
                        PropertyBlock(cm, ui.QuotedProperty, level, subj, UW);
                    }
                    break;
                }
            case IFModule.GrammarUnderstandForm:
            case IFModule.NothingUnderstandForm:
                {
                    cm.Words.Preform.ParseNtAgainstWordRange(nts.UnderstandTextOp, ASW);
                    if (NewProblems(cm)) return;
                    var urList = (UnderstandingReference?)res.MostRecentResultP;
                    var UW = Wordings.EmptyWording;
                    if (res.MostRecentResult == 1) UW = nts.UnderstandTextOp.GetRW(1);
                    if (form == IFModule.NothingUnderstandForm)
                    {
                        for (var ur = urList; ur is not null; ur = ur.Next)
                        {
                            if (NewProblems(cm)) break;
                            NothingBlock(cm, ur, UW);
                        }
                    }
                    else
                    {
                        for (var ui = uiList; ui is not null; ui = ui.Next)
                        {
                            for (var ur = urList; ur is not null; ur = ur.Next)
                            {
                                if (NewProblems(cm)) break;
                                ur.WhenText = UW;
                                TextBlock(cm, ui.QuotedText, ur);
                            }
                        }
                    }
                    break;
                }
        }
    }

    // Upstream's paragraph "Make sure this command isn't already defined": false where it returns.
    private static bool NotAlreadyDefined(CompilerModule cm, Wording W)
    {
        var cg = CommandGrammars.ForCommandVerb(cm, W);
        if (cg is not null)
        {
            if (CommandGrammars.IsEmpty(cm, cg) != 0)
            {
                cm.Foundation.Memory.Destroy(cg);
            }
            else
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NotNewCommand", 562),
                    "'understand the command ... as ...' is only allowed when the new " +
                    "command has no meaning already",
                    "so for instance 'understand \"drop\" as \"throw\"' is not allowed " +
                    "because \"drop\" already has a meaning.");
                return false;
            }
        }
        return true;
    }

    public static void CommandBlock(CompilerModule cm, Wording W, Wording ASW)
    {
        W = Wordings.LastWord(W);
        cm.Words.Word.Dequote(Wordings.FirstWn(W));
        var p = cm.Words.Lexer.WordText(Wordings.FirstWn(W));
        for (var i = 0; p[i] != 0; i++)
            if (p[i] == ' ')
            {
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_SpacyCommand", 525),
                    "'understand the command ... as ...' is only allowed when the old " +
                    "command is a single word",
                    "so for instance 'understand the command \"capture\" as \"get\"' is " +
                    "okay, but 'understand the command \"capture the flag\" as \"get\"' " +
                    "is not.");
                break;
            }

        if (Wordings.Empty(ASW))
        {
            // Make the command word no longer understood
            var cg = CommandGrammars.ForCommandVerb(cm, W);
            if (cg is not null) CommandGrammars.RemoveCommand(cm, cg, W);
        }
        else
        {
            if (!NotAlreadyDefined(cm, W)) return;
            // Make the command word a synonym for an existing command
            if (!NotAlreadyDefined(cm, W)) return;
            cm.Words.Word.Dequote(Wordings.FirstWn(ASW));
            var asGv = CommandGrammars.ForCommandVerb(cm, ASW);
            if (asGv is null)
            {
                NotOldCommandProblem(cm);
            }
            else
            {
                CommandGrammars.AddAlias(cm, asGv, W);
            }
        }
    }

    public static void PropertyBlock(CompilerModule cm, Property? pr, int level, InferenceSubject? subj, Wording WHENW)
    {
        var K = KindSubjects.ToKind(cm, subj);
        if (K is null)
        {
            var I = InstanceSubjects.ToInstance(cm, subj);
            K = Instances.ToKind(cm, I);
        }
        if (K is not null && !KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_UnderstandPropertyAsNonObjectKind", 593),
                "a property can be understood as referring to a single object (or a kind of " +
                "object) but not to something of any other kind",
                "and this refers to something which is not an object.");
            return;
        }
        var PK = ValueProperties.Kind(cm, pr);
        if (Properties.IsEitherOr(cm, pr) == 0 &&
            RTKindConstructors.RecognitionOnlyGPRProvidedByKit(cm, PK) == 0 &&
            (KindsBehaviour.IsObject(cm.Kinds, PK) ||
                !KindsBehaviour.IsUnderstandable(cm.Kinds, PK)))
        {
            if (KindsBehaviour.IsObject(cm.Kinds, PK))
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_ThingReferringProperty", 606),
                    "the value of that property is itself a kind of object",
                    "so that it cannot be understand as describing or referring to " +
                    "something. I can understand either/or properties, properties " +
                    "with a limited list of named possible values, numbers, times " +
                    "of day, or units.");
            else
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_BadReferringProperty", 614),
                    "that property is of a kind which I can't recognise in " +
                    "typed commands",
                    "so that it cannot be understand as describing or referring to " +
                    "something. I can understand either/or properties, properties " +
                    "with a limited list of named possible values, numbers, times " +
                    "of day, or units; but certain built-into-Inform kinds of value " +
                    "(like snippet or rulebook, for instance) I can't use.");
        }
        if (Visibility.Set(cm, pr, subj, level, WHENW) == 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_UnknownUnpermittedProperty", 625),
                "that property is not allowed for the thing or kind in question",
                "just as (ordinarily) 'understand the open property as describing a " +
                "device' would not be allowed because it makes no sense to call a " +
                "device 'open'.");
        }
    }

    public static void NothingBlock(CompilerModule cm, UnderstandingReference? ur, Wording WHENW)
    {
        if (ur is null || ur.AnReference is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_UnderstandNothingNonAction", 641),
                "'Understand nothing as ...' must be followed by an action",
                "such as 'Understand nothing as taking.'");
        }
        else if (Wordings.Nonempty(WHENW))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_UnderstandNothingWhen", 646),
                "'Understand nothing as ...' must be unconditional",
                "so your 'when' or 'while' condition will have to go.");
        }
        else
        {
            var an = ur.AnReference;
            cm.Foundation.LogIf(IFModule.GrammarConstructionDa, "Understand nothing as: $l\n", an);
            Actions.RemoveAllCommandGrammar(cm, an);
        }
    }

    public static CommandGrammar? Consultation(CompilerModule cm, Wording W)
    {
        cm.If.BaseProblemCount = cm.Foundation.Errors.ProblemCount;
        CommandGrammars.PrepareConsultationCg(cm);
        for (var k = Wordings.FirstWn(W); k >= 0 && k <= Wordings.LastWn(W); k++)
        {
            var TW = Wordings.OneWord(k);
            if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Words.BasicNonterminals.QuotedText, TW) != 0)
            {
                var ur = new UnderstandingReference();
                InitialiseUr(cm, ur, TW);
                ur.CgResult = IFModule.CgIsConsult;
                TextBlock(cm, TW, ur);
            }
        }
        return CommandGrammars.GetConsultationCg(cm);
    }

    private static void CompoundTextProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_UnderstandAsCompoundText", 747),
            "if 'understand ... as ...' gives the meaning as text then it must describe " +
            "a single new token",
            "so that 'Understand \"group four/five/six\" as \"[department]\"' is legal " +
            "(defining a new token \"[department]\", or adding to its definition if it " +
            "already existed) but 'Understand \"take [thing]\" as \"drop [thing]\"' is " +
            "not allowed, and would not make sense, because \"drop [thing]\" is a " +
            "combination of two existing tokens - not a single new one.");

    public static void TextBlock(CompilerModule cm, Wording W, UnderstandingReference? ur)
    {
        if (NewProblems(cm)) return;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        // Make sure the text is a single quoted word with matching brackets
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Words.BasicNonterminals.QuotedText, W) == 0)
        {
            if (ur!.CgResult == IFModule.CgIsConsult)
                StandardProblems.SentenceProblem(pm, tree, P("BelievedImpossible", 717),
                    "the topic here should be in the form of a textual description",
                    "as in 'asking about \"[something]\"'.");
            else
                StandardProblems.SentenceProblem(pm, tree, P("PM_NontextualUnderstand", 721),
                    "'understand' should be followed by a textual description",
                    "as in 'understand \"take [something]\" as taking the noun'.");
            return;
        }
        if (Quiddity.Words.Word.WellFormedTextRoutine(cm.Words.Lexer.WordText(Wordings.FirstWn(W))) == false)
        {
            StandardProblems.SentenceProblem(pm, tree, P("PM_UnderstandMismatch", 727),
                "'understand' should be followed by text in which brackets '[' and ']' match",
                "so for instance 'understand \"take [something]\" as taking the noun' " +
                "is fine, but 'understand \"take]\" as taking' is not.");
            return;
        }
        // If the meaning is a token, make sure it is a single new one
        if (Wordings.Nonempty(ur!.TokenText))
        {
            var cc = 0;
            for (var i = Wordings.FirstWn(ur.TokenText); i >= 0 && i <= Wordings.LastWn(ur.TokenText); i++)
                if (cm.Words.Lexer.Word(i) == cm.Words.Vocabulary.CommaV) cc++;
            cm.Words.Word.Dequote(Wordings.FirstWn(ur.TokenText));
            if (cm.Words.Lexer.WordText(Wordings.FirstWn(ur.TokenText))[0] != 0)
            {
                CompoundTextProblem(cm);
                return;
            }
            cm.Words.Word.Dequote(Wordings.LastWn(ur.TokenText));
            if (cm.Words.Lexer.WordText(Wordings.LastWn(ur.TokenText))[0] != 0)
            {
                CompoundTextProblem(cm);
                return;
            }
            if (cc != 2)
            {
                CompoundTextProblem(cm);
                return;
            }
        }
        // Make sure a when clause is not applied to a consultation
        if (Wordings.Nonempty(ur.WhenText) && ur.CgResult == IFModule.CgIsConsult)
        {
            StandardProblems.SentenceProblem(pm, tree,
                P("BelievedImpossible", 760),
                "'when' cannot be used with this kind of 'Understand'",
                "for the time being at least.");
            return;
        }

        // Make sure a specific object is not qualified
        {
            var spec = ur.SpecReference;
            if (Specifications.ObjectExactlyDescribedIfAny(cm, spec) is not null)
            {
                if (Descriptions.IsQualified(cm, spec) != 0)
                {
                    cm.Foundation.Log("Offending description: $T", spec);
                    StandardProblems.SentenceProblem(pm, tree,
                        P("PM_UnderstandAsQualified", 772),
                        "I cannot understand text as meaning an object qualified by relative " +
                        "clauses or properties",
                        "only a specific thing, a specific value or a kind. (But the same effect " +
                        "can usually be achieved with a 'when' clause. For instance, although " +
                        "'Understand \"bad luck\" as the broken mirror' is not allowed, " +
                        "'Understand \"bad luck\" as the mirror when the mirror is broken' " +
                        "produces the desired effect.)");
                    return;
                }
            }
        }
        // Make sure the meaning is not vague
        {
            var spec = ur.SpecReference;
            if (Specifications.IsKindLike(cm, spec) != 0 &&
                !KindsBehaviour.IsObject(cm.Kinds, Specifications.ToKind(cm, spec)))
            {
                IssuePMUnderstandVague(cm);
                return;
            }
            if (Specifications.IsPhrasal(cm, spec) != 0)
            {
                IssuePMUnderstandVague(cm);
                return;
            }
            if (Rvalues.IsNothingObjectConstant(cm, spec) != 0)
            {
                IssuePMUnderstandVague(cm);
                return;
            }
        }
        // Make sure a value is of an understandable kind
        {
            var spec = ur.SpecReference;
            if (Rvalues.IsRvalue(cm, spec) != 0)
            {
                var K = AssertionsNodeAnnotations.KindOfValue.Get(spec!);
                if (!KindsBehaviour.IsSubkindOfObject(cm.Kinds, K))
                {
                    ur.CgResult = IFModule.CgIsValue;
                    if (Quiddity.Kinds.Kinds.GetConstruct(K) == cm.Kinds.ConActivity)
                    {
                        StandardProblems.SentenceProblem(pm, tree,
                            P("PM_UnderstandAsActivity", 803),
                            "this 'understand ... as ...' gives text meaning an activity",
                            "rather than an action. Since activities happen when Inform decides " +
                            "they need to happen, not in response to typed commands, this doesn't " +
                            "make sense.");
                        return;
                    }
                    if (!KindsBehaviour.IsUnderstandable(cm.Kinds, K))
                    {
                        StandardProblems.SentenceProblem(pm, tree,
                            P("PM_UnderstandAsBadValue", 812),
                            "'understand ... as ...' gives text meaning a value whose kind " +
                            "is not allowed",
                            "and should be a value such as 100.");
                        return;
                    }
                }
            }
        }

        // Convert an adjectival meaning into a value or property name
        {
            var spec = ur.SpecReference;
            if (Specifications.IsDescription(cm, spec) != 0)
            {
                if (Descriptions.ToInstance(cm, spec) is null &&
                    !KindsBehaviour.IsSubkindOfObject(cm.Kinds, Specifications.ToKind(cm, spec))
                    && Descriptions.NumberOfAdjectivesAppliedTo(cm, spec) == 1
                    && AdjectivalPredicates.Parity(cm,
                        Propositions.FirstUnaryPredicate(cm.Calculus,
                            Specifications.ToProposition(cm, spec), out _)) != 0)
                {
                    var aph =
                        AdjectivalPredicates.ToAdjective(cm,
                            Propositions.FirstUnaryPredicate(cm.Calculus,
                                Specifications.ToProposition(cm, spec), out _));
                    var q = AdjectiveAmbiguity.HasEnumerativeMeaning(cm, aph);
                    if (q is not null)
                    {
                        ur.CgResult = IFModule.CgIsValue;
                        ur.SpecReference = Rvalues.FromInstance(cm, q);
                    }
                    else
                    {
                        var prn = AdjectiveAmbiguity.HasEitherOrPropertyMeaning(cm, aph, (int[]?)null);
                        if (prn is not null)
                        {
                            ur.CgResult = IFModule.CgIsPropertyName;
                            ur.PropertyReference = prn;
                            ur.SpecReference = null;
                        }
                    }
                }
            }
        }

        // Make sure a plural is only applied to objects
        if (ur.PluralisedReference != 0 && ur.CgResult != IFModule.CgIsSubject)
        {
            StandardProblems.SentenceProblem(pm, tree,
                P("PM_UnderstandPluralValue", 852),
                "'understand' as a plural can only apply to things, rooms or kinds " +
                "of things or rooms",
                "so 'Understand \"paperwork\" as the plural of a document.' is fine " +
                "(assuming a document is a kind of thing), but 'Understand \"dozens\" " +
                "as the plural of 12' is not.");
            return;
        }

        CgToken? tokens;
        CgLine? cgl;
        CommandGrammar? cg = null;
        // Tokenise the quoted text W into the raw tokens
        {
            var np = cm.Foundation.Errors.ProblemCount;
            tokens = CGTokens.Tokenise(cm, W);
            if (cm.Foundation.Errors.ProblemCount > np) return;
        }
        // Make the new CG line
        {
            cgl = CGLines.New(cm, W, ur.AnReference, tokens,
                ur.ReversedReference, ur.PluralisedReference);
            if (ur.Mistaken != 0) CGLines.SetMistake(cm, cgl, ur.MistakeText);
            if (Wordings.Nonempty(ur.WhenText))
                CGLines.SetUnderstandWhen(cm, cgl, ur.WhenText);
            if (Descriptions.IsQualified(cm, ur.SpecReference) != 0)
                CGLines.SetUnderstandProp(cm, cgl,
                    Propositions.Copy(cm.Calculus, Descriptions.ToProposition(cm, ur.SpecReference)));
            cm.Foundation.LogIf(IFModule.GrammarConstructionDa, "Line: $g\n", cgl);
        }
        // Find the CG to which the new line should be added
        {
            var f = cm.Foundation;
            switch (ur.CgResult)
            {
                case IFModule.CgIsToken:
                    f.LogIf(IFModule.GrammarConstructionDa, "Add to command grammar of token %W: ", ur.TokenText);
                    cg = CommandGrammars.NewNamedToken(cm,
                        Wordings.TrimBothEnds(Wordings.TrimBothEnds(ur.TokenText)));
                    break;
                case IFModule.CgIsCommand:
                    {
                        var commandW = Wordings.EmptyWording;
                        if (CGTokens.IsLiteral(cm, tokens) != 0)
                            commandW = Wordings.FirstWord(CGTokens.Text(cm, tokens));
                        f.LogIf(IFModule.GrammarConstructionDa, "Add to command grammar of command '%W': ", commandW);
                        cg = CommandGrammars.ForCommandVerbCreating(cm, commandW);
                        break;
                    }
                case IFModule.CgIsSubject:
                    {
                        InferenceSubject? cgOwner = null;
                        var spec = ur.SpecReference;
                        var target = Specifications.ObjectExactlyDescribedIfAny(cm, spec);
                        if (target is not null)
                        {
                            cgOwner = Instances.AsSubject(cm, target);
                        }
                        else if (Specifications.IsDescription(cm, spec) != 0)
                        {
                            var K = Specifications.ToKind(cm, spec);
                            if (K is not null) cgOwner = KindSubjects.FromKind(cm, K);
                        }
                        if (cgOwner is null)
                        {
                            StandardProblems.SentenceProblem(pm, tree,
                                P("BelievedImpossible", 904),
                                "that's not something I can 'Understand ... as ...'",
                                "and should normally be an action or a thing.");
                        }
                        else
                        {
                            f.LogIf(IFModule.GrammarConstructionDa, "Add to command grammar of subject $j: ", cgOwner);
                            cg = CommandGrammars.ForSubject(cm, cgOwner);
                        }
                        break;
                    }
                case IFModule.CgIsValue:
                    f.LogIf(IFModule.GrammarConstructionDa, "Add to command grammar of value $P: ",
                        ur.SpecReference);
                    CGLines.SetSingleTerm(cm, cgl, ur.SpecReference);
                    cg = CommandGrammars.ForKind(cm, AssertionsNodeAnnotations.KindOfValue.Get(ur.SpecReference!));
                    break;
                case IFModule.CgIsPropertyName:
                    f.LogIf(IFModule.GrammarConstructionDa, "Add to command grammar of property $Y: ",
                        ur.PropertyReference);
                    cg = CommandGrammars.ForPrn(cm, ur.PropertyReference);
                    break;
                case IFModule.CgIsConsult:
                    f.LogIf(IFModule.GrammarConstructionDa, "Add to a consultation grammar: ");
                    cg = CommandGrammars.GetConsultationCg(cm);
                    break;
            }
            f.LogIf(IFModule.GrammarConstructionDa, "$G\n", cg);
        }
        if (cg is not null) CommandGrammars.AddLine(cm, cg, cgl);
    }
}
