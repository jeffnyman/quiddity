// Ported from Inform 7, assertions module: Chapter 3/Define by Table Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsNonterminals
{
    private int DefinedBySentenceObjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = r[1]; xp = rp[1]; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DefinedBySentenceObjectInnerC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                if (Rvalues.IsCONSTANTOfKind(cm, (ParseNode?)rp[1], cm.Kinds.KTable) != 0)
                {
                    x = 1;
                    xp = rp[1];
                }
                else
                {
                    x = 0;
                }
                break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), DefineByTable.P("PM_TableUndefined", 100),
                    "you can only use 'defined by' in terms of a table",
                    "which lists the value names in the first column.");
                x = 0;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int DefinedBySentenceSubjectC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0: x = 1; xp = rp[2]; break;
            case 1: x = 1; xp = rp[1]; break;
            case 2: x = 0; xp = rp[1]; break;
            case 3:
                DefineByTable.TableDefiningTheImpossibleProblem(Module!);
                x = DefineByTable.NotApplicable;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int UnfortunateTableColumnPropertyC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                Quiddity.Problems.Problems.QuoteWording(cm.Problems, 3, w);
                CoreStandardProblems.TableProblem(cm, DefineByTable.P("PM_TableColumnLocation", 418),
                    cm.Assertions.TableBeingExamined, null, cm.Assertions.TableCellNode,
                    "In %1, the column name %3 cannot be used, because there would be too " +
                    "much ambiguity arising from its ordinary meaning referring to the " +
                    "physical position of something.");
                x = AssertionsModule.NewTcProblem;
                break;
            default: x = r[0]; break;
        }
        return 1;
    }
}

public static partial class DefineByTable
{
    private const string SourceFile = "inform7/assertions-module/Chapter 3/Define by Table Requests.w";

    internal const int NotApplicable = 2;

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    internal static void TableDefiningTheImpossibleProblem(CompilerModule cm) =>
        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_TableDefiningTheImpossible", 122),
            "you can only use 'defined by' to set up values and things",
            "as created with sentences like 'The tree species are defined by Table 1.' " +
            "or 'Some men are defined by the Table of Eligible Bachelors.'");

    public static int DefinedBySMF(CompilerModule cm, int task, ParseNode? V, Wording[]? NPs)
    {
        var SW = NPs is not null ? NPs[0] : Wordings.EmptyWording;
        var OW = NPs is not null ? NPs[1] : Wordings.EmptyWording;
        switch (task)
        {
            case SpecialMeanings.AcceptSmft:
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.DefinedBySentenceObject, OW) != 0)
                {
                    var O = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    cm.Words.Preform.ParseNtAgainstWordRange(cm.Linguistics.Nonterminals.NpUnparsed, SW);
                    V!.Next = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
                    V.Next!.Next = O;
                    return 1;
                }
                break;
            case AssertionsModule.Pass1Smft:
            case AssertionsModule.Pass2Smft:
                KindDefinedByTable(cm, V);
                break;
        }
        return 0;
    }

    public static void KindDefinedByTable(CompilerModule cm, ParseNode? V)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        var preform = cm.Words.Preform;
        var km = cm.Kinds;
        var gps = cm.Assertions.GlobalPassState;
        var SPW = Node.GetText(V!.Next);
        var LTW = Node.GetText(V.Next!.Next);
        f.LogIf(ValuesModule.TablesDa, "Traverse %d: I now want to define <%W> by table <%W>\n",
            gps.Pass, SPW, LTW);
        preform.ParseNtAgainstWordRange(nts.DefinedBySentenceObjectInner, LTW);
        if (cm.Words.Nonterminals.MostRecentResult == 0) return;
        var t = Rvalues.ToTable(cm, (ParseNode?)cm.Words.Nonterminals.MostRecentResultP)!;
        if (gps.Pass == 1)
        {
            // Create whatever is in column 1
            Kind? K = null;
            // Determine the kind of what to make
            preform.ParseNtAgainstWordRange(nts.DefinedBySentenceSubject, SPW);
            if (cm.Words.Nonterminals.MostRecentResult == NotApplicable) return;
            var what = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (cm.Words.Nonterminals.MostRecentResult != 0)
            {
                // Rewrite in a KIND subtree
                var oldNode = V.Next;
                var toNode = V.Next.Next;
                var newNode = Diagrams.NewKind(cm.Linguistics, SPW, oldNode);
                var KW = nts.DefinedBySentenceSubject.GetRW(1);
                Node.SetText(oldNode, KW);
                oldNode.Next = null;
                V.Next = newNode;
                V.Next!.Next = toNode;
                what = null;
                if (preform.ParseNtAgainstWordRange(km.Nonterminals.KKind, KW) != 0)
                    what = Descriptions.FromKind(cm, (Kind?)cm.Words.Nonterminals.MostRecentResultP, 0);
            }
            var definingObjects = 0;
            if (Specifications.IsKindLike(cm, what) != 0)
            {
                K = Specifications.ToKind(cm, what);
            }
            else if (Specifications.ObjectExactlyDescribedIfAny(cm, what) is not null)
            {
                StandardProblems.SentenceProblem(pm, tree, P("PM_TableDefiningObject", 183),
                    "you can only use 'defined by' to set up values and things",
                    "as created with sentences like 'The tree species are defined by Table 1.' " +
                    "or 'Some men are defined by the Table of Eligible Bachelors.' - trying to " +
                    "define a single specific object, as here, is not allowed.");
                return;
            }
            else if (Specifications.IsDescription(cm, what) != 0)
            {
                // Check that this is a description which in principle can be asserted
                if (Quiddity.Calculus.Propositions.ContainsQuantifier(Specifications.ToProposition(cm, what)))
                {
                    StandardProblems.SentenceProblem(pm, tree, P("PM_TableOfQuantifiedKind", 225),
                        "you can't use 'defined by' a table while also talking about the " +
                        "number of things to be defined",
                        "since that could too easily lead to contradictions. (So 'Six doors are " +
                        "defined by the Table of Portals' is not allowed - suppose there are ten " +
                        "rows in the Table, making ten doors?)");
                    return;
                }
                K = Specifications.ToKind(cm, what);
            }
            else
            {
                f.Log("Error at: $T", what);
                TableDefiningTheImpossibleProblem(cm);
                return;
            }
            if (KindsBehaviour.IsObject(km, K)) definingObjects = 1;
            if (t is not null) Tables.UseToDefine(cm, t, definingObjects, V.Next);

            // Check that this is a kind where it makes sense to enumerate new values
            if (!KindsBehaviour.IsObject(km, K) &&
                !KindsBehaviour.HasNamedConstantValues(km, K))
            {
                f.Log("K is %u\n", K);
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_TableOfBuiltInKind", 196));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, but this would mean making each of the names in " +
                    "the first column %2 that's new. This is a kind which can't have " +
                    "entirely new values, so I can't make these definitions.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
            if (KindsBehaviour.HasNamedConstantValues(km, K) &&
                !KindsBehaviour.IsUncertainlyDefined(K))
            {
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                CoreProblems.QuoteKind(cm, 2, K);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_TableOfExistingKind", 209));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, but this would mean making each of the names in " +
                    "the first column %2 that's new. That looks reasonable, since this is a " +
                    "kind which does have named values, but one of the restrictions on " +
                    "definitions-by-table is that all of the values of the kind have " +
                    "to be made by the table: you can't have some defined in ordinary " +
                    "sentences and others in the table.");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                return;
            }
            var KWeak = Quiddity.Kinds.Kinds.Weaken(km, K, km.KObject);
            if (KindsBehaviour.IsObject(km, KWeak))
            {
                t!.KindDefinedInThisTable = K;
            }
            else
            {
                RTTables.Defines(cm, t, KWeak);
                t!.KindDefinedInThisTable = KWeak;
            }
            TablesColumns.SetKind(cm, t.Columns[0].ColumnIdentity, t, K);
            if (!CreateColumnOneValues(cm, V, t, K)) return;
        }
        // Assign properties for these values as enumerated in subsequent columns
        for (var i = 1; i < t.NoColumns; i++)
        {
            var tc = t.Columns[i].ColumnIdentity!;
            // Ensure that a property with the same name as the column name exists
            var PW = Nouns.NominativeSingular(cm.Linguistics, tc.Name);
            preform.ParseNtAgainstWordRange(nts.UnfortunateTableColumnProperty, PW);
            var P2 = ValueProperties.Obtain(cm, PW);
            if (ValueProperties.Kind(cm, P2) is null)
            {
                var CK = TablesColumns.GetKind(cm, tc);
                if (Quiddity.Kinds.Kinds.GetConstruct(CK) == km.ConRule ||
                    Quiddity.Kinds.Kinds.GetConstruct(CK) == km.ConRulebook)
                {
                    Quiddity.Kinds.Kinds.BinaryConstructionMaterial(CK, out var K1, out var K2);
                    if (Quiddity.Kinds.Kinds.Eq(K1, km.KValue) && Quiddity.Kinds.Kinds.Eq(K1, km.KValue))
                    {
                        CK = Quiddity.Kinds.Kinds.BinaryCon(km,
                            Quiddity.Kinds.Kinds.GetConstruct(CK)!, km.KActionName, km.KNil);
                        TablesColumns.SetKind(cm, tc, t, CK);
                    }
                }
                if (CK is not null) ValueProperties.SetKind(cm, P2, CK);
            }
            if (gps.Pass == 1)
                Assert.TrueAbout(cm,
                    PropositionsAbstract.ToProvideProperty(cm, P2),
                    KindSubjects.FromKind(cm, t.KindDefinedInThisTable),
                    cm.Knowledge.PrevailingMood);
            if (t.ContainsPropertyValuesAtRunTime != 0)
            {
                // Passively allow the column to become the property values
                if (gps.Pass == 1)
                    RTPropertyPermissions.SetTableStorageIname(cm, RTTables.TcuIname(cm, t.Columns[i]));
            }
            else
            {
                // Actively assert the column entries as property values
                ParseNode? nameEntry, dataEntry;
                for (nameEntry = t.Columns[0].Entries!.Down, dataEntry = t.Columns[i].Entries!.Down;
                    nameEntry is not null && dataEntry is not null;
                    nameEntry = nameEntry.Next, dataEntry = dataEntry.Next)
                {
                    ProblemBuffer.RedirectProblemSentence(pm, cm.Syntax.CurrentSentence, nameEntry, dataEntry);
                    // Make an assertion that this name has that property
                    var subj = Anaphora.NodeSubject(nameEntry);
                    if (gps.Pass == 2)
                    {
                        if (Wordings.Nonempty(Node.GetText(dataEntry)) &&
                            preform.ParseNtAgainstWordRange(nts.TableCellBlank, Node.GetText(dataEntry)) == 0)
                        {
                            var val = Annotations.ReadObject(dataEntry, CoreModule.EvaluationAnnot) as ParseNode;
                            if (Node.Is(val, NodeType.UnknownNt))
                            {
                                if (f.Errors.ProblemCount == 0) InternalErrorException.Raise("misevaluated cell", "inform7/assertions-module/Chapter 3/Define by Table Requests.w", 466);
                            }
                            else
                            {
                                Refiner.GiveSpecToNoun(cm, dataEntry, val);
                                AssertionsPropertyKnowledge.AssertPropertyValueFromPropertySubtreeInfs(cm,
                                    P2, subj, dataEntry);
                            }
                        }
                    }
                }
                ProblemBuffer.RedirectProblemSentence(pm, cm.Syntax.CurrentSentence, null, null);
            }
        }
    }

    /// <summary>
    /// Create values for this kind as enumerated by names in the first column:
    /// false where upstream returns from <c>DefineByTable::kind_defined_by_table</c>.
    /// </summary>
    private static bool CreateColumnOneValues(CompilerModule cm, ParseNode V, Table t, Kind? K)
    {
        var f = cm.Foundation;
        var pm = cm.Problems;
        var tree = Task.SyntaxTree(cm);
        var nts = cm.Assertions.Nonterminals;
        var preform = cm.Words.Preform;
        int objections = 0, blankObjections = 0, rowCount;
        ParseNode? nameEntry;
        for (nameEntry = t.Columns[0].Entries!.Down, rowCount = 1; nameEntry is not null;
            nameEntry = nameEntry.Next, rowCount++)
        {
            var NW = Node.GetText(nameEntry);
            f.LogIf(ValuesModule.TablesDa, "So I want to create: <%W>\n", NW);
            if (preform.ParseNtAgainstWordRange(nts.TableCellBlank, NW) != 0)
            {
                // Issue a problem for trying to create a blank name
                if (blankObjections == 0)
                {
                    Quiddity.Problems.Problems.QuoteNumber(pm, 4, rowCount);
                    CoreStandardProblems.TableProblem(cm, P("PM_TableWithBlankNames", 300),
                        t, null, nameEntry,
                        "%1 is being used to create values, so that the first column needs " +
                        "to contain names for these new things. It's not allowed to contain " +
                        "blanks, but row %4 does (see %3).");
                }
                objections++; blankObjections++; continue;
            }
            ParseNode? evaluation = null;
            if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, Node.GetText(nameEntry)) != 0)
                evaluation = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            Refiner.GiveSpecToNoun(cm, nameEntry, evaluation);
            if (Specifications.IsKindLike(cm, evaluation) != 0)
            {
                // Issue a problem for trying to create an existing kind as a new instance
                Quiddity.Problems.Problems.QuoteNumber(pm, 4, rowCount);
                CoreStandardProblems.TableProblem(cm, P("PM_TableEntryGeneric", 315),
                    t, null, nameEntry,
                    "In row %4 of %1, the entry %3 is the name of a kind of value, " +
                    "so it can't be the name of a new object.");
                objections++; continue;
            }
            if (evaluation is not null && !Node.Is(evaluation, NodeType.UnknownNt))
            {
                // Issue a problem for trying to create any existing meaning as a new instance
                f.Log("Existing meaning was: $P\n", evaluation);
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(pm, 2, nameEntry);
                CoreProblems.QuoteKindOf(cm, 3, evaluation);
                CoreProblems.QuoteKind(cm, 4, K);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, rowCount);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_TableCreatedClash", 328));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, and row %5 of the first column of that table is %2, which " +
                    "I ought to create as a new value of %4. But I can't do that: it already " +
                    "has a meaning (as %3).");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                objections++; continue;
            }
            if (cm.If.KDirection is not null &&
                preform.ParseNtAgainstWordRange(cm.If.Nonterminals.NotableMapNounPhrases, NW) != 0)
            {
                // Issue a problem for trying to create above or below as a new instance
                Quiddity.Problems.Problems.QuoteSource(pm, 1, cm.Syntax.CurrentSentence);
                Quiddity.Problems.Problems.QuoteSource(pm, 2, nameEntry);
                CoreProblems.QuoteKindOf(cm, 3, evaluation);
                CoreProblems.QuoteKind(cm, 4, K);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, rowCount);
                StandardProblems.HandmadeProblem(pm, tree, P("PM_TableCreatedMapClash", 342));
                Quiddity.Problems.Problems.IssueProblemSegment(pm,
                    "You wrote %1, and row %5 of the first column of that table is %2, which " +
                    "I ought to create as a new value of %4. But I can't do that: it already " +
                    "has a meaning (it refers to a map direction).");
                Quiddity.Problems.Problems.IssueProblemEnd(pm);
                objections++; continue;
            }
            AssertionsCreator.TabularDefinitions(cm, t);
            NounPhrases.AnnotateByArticles(cm.Linguistics, nameEntry);
            ProblemBuffer.RedirectProblemSentence(pm, cm.Syntax.CurrentSentence, nameEntry, V.Next);
            if (Refiner.RefineCoupling(cm, nameEntry, V.Next, 0) != 0)
                AssertionsAssertions.MakeCoupling(cm, nameEntry, V.Next);
            ProblemBuffer.RedirectProblemSentence(pm, null, null, null);
            Node.SetText(nameEntry, NW);
            evaluation = null;
            if (preform.ParseNtAgainstWordRange(cm.Kinds.Nonterminals.KKind, NW) != 0)
                evaluation = Specifications.FromKind(cm, (Kind?)cm.Words.Nonterminals.MostRecentResultP);
            else if (preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, Node.GetText(nameEntry)) != 0)
                evaluation = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            Refiner.GiveSpecToNoun(cm, nameEntry, evaluation);
            AssertionsCreator.TabularDefinitions(cm, null);
            if (Anaphora.NodeSubject(nameEntry) is null)
            {
                // Issue a problem to say that the creation failed
                f.Log("Eval is $P\n", evaluation);
                Quiddity.Problems.Problems.QuoteSource(pm, 4, nameEntry);
                Quiddity.Problems.Problems.QuoteNumber(pm, 5, rowCount);
                CoreStandardProblems.TableProblem(cm, P("PM_TableDefiningNothing", 354),
                    t, null, nameEntry,
                    "In row %5 of %1, the entry %4 seems not to have defined " +
                    "a thing there, so perhaps the first column did not consist " +
                    "of new names?");
                objections++; continue;
            }
        }
        if (objections > 0) return false;
        return true;
    }
}
