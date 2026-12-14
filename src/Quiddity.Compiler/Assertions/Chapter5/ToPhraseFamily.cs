// Ported from Inform 7, assertions module: Chapter 5/To Phrase Family.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;
using Pb = Quiddity.Problems.Problems;

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>to_family_data</c>.</summary>
public sealed class ToFamilyData : Allocated
{
    public Wording PrototypeText;
    public Wording ConstantName;
    public Wording PhDocumentationSymbol;
    public ConstantPhrase? AsConstant;
    public int ExplicitNameUsedInMaths;
    public Wording ExplicitNameForInverse;
    public int ToBegin;
    public ImperativeDefn? NextInLogicalOrder;
    public int SequenceCount;
}

/// <summary>Upstream's <c>constant_phrase</c>.</summary>
public sealed class ConstantPhrase : Allocated
{
    public Noun? Name;
    public ImperativeDefn? DefnMeant;
    public Kind? CphrKind;
    public InterName? CphrIname;
    public Wording AssociatedPreambleText;
    public TextStream? InterAlias;
}

public sealed partial class AssertionsModule
{
    public const int BeforePh = -3; // BEFORE_PH
    public const int SubschemaPh = -1; // SUBSCHEMA_PH
    public const int EqualPh = 0; // EQUAL_PH
    public const int SuperschemaPh = 1; // SUPERSCHEMA_PH
    public const int IncomparablePh = 2; // INCOMPARABLE_PH
    public const int AfterPh = 3; // AFTER_PH
    public const int ConflictedPh = 4; // CONFLICTED_PH

    public ImperativeDefnFamily? ToPhraseIdf; // to_phrase_idf
    public int NoNowPhrases; // no_now_phrases
    public ImperativeDefn? FirstInLogicalOrder; // first_in_logical_order
}

public sealed partial class AssertionsNonterminals
{
    private int ToPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var cm = Module!;
        switch (r[0])
        {
            case 0:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ToPhraseFamily.P("PM_BareTo", 81),
                    "'to' what? No name is given",
                    "which means that this would not define a new phrase.");
                x = 4;
                break;
            case 1:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), ToPhraseFamily.P("PM_DontCallPhrasesWithCalled", 87),
                    "phrases aren't named using 'called'",
                    "and instead use 'this is...'. For example, 'To salute (called saluting)' " +
                    "isn't allowed, but 'To salute (this is saluting)' is.");
                x = 4;
                break;
            case 2: x = 1; break;
            case 3: x = 2; break;
            case 4: x = 3; break;
            case 5: x = 4; break;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int NowPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int BeginPhrasePreambleC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

public static partial class ToPhraseFamily
{
    private const string SourceFile = "inform7/assertions-module/Chapter 5/To Phrase Family.w";

    internal static Sigil P(string name, int line) => new(name, SourceFile, line);

    public static void CreateFamily(CompilerModule cm)
    {
        var f = ImperativeDefinitionFamilies.New(cm, Str.Literal("TO_PHRASE_EFF"), 1)!;
        cm.Assertions.ToPhraseIdf = f;
        f.Methods!.Add(AssertionsModule.IdentifyImpDefnMtid, (ImpDefnMethod)Claim);
        f.Methods.Add(AssertionsModule.AssessImpDefnMtid, (ImpDefnMethod)Assess);
        f.Methods.Add(AssertionsModule.RegisterImpDefnMtid, (ImpFamilyMethod)Register);
        f.Methods.Add(AssertionsModule.GivenBodyImpDefnMtid, (ImpDefnMethod)GivenBody);
        f.Methods.Add(AssertionsModule.AllowsInlineImpDefnMtid, (ImpDefnIntMethod)AllowsInline);
        f.Methods.Add(AssertionsModule.CompileImpDefnMtid, (ImpCompileMethod)Compile);
        f.Methods.Add(AssertionsModule.PhrasebookIndexImpDefnMtid, (ImpDefnIntMethod)IncludeInPhrasebookIndex);
    }

    public static ToFamilyData? NewData(CompilerModule cm)
    {
        var tfd = cm.Foundation.Memory.Create<ToFamilyData>();
        tfd.PrototypeText = Wordings.EmptyWording;
        tfd.ConstantName = Wordings.EmptyWording;
        tfd.PhDocumentationSymbol = Wordings.EmptyWording;
        tfd.AsConstant = null;
        tfd.ExplicitNameUsedInMaths = 0;
        tfd.ExplicitNameForInverse = Wordings.EmptyWording;
        tfd.ToBegin = 0;
        tfd.SequenceCount = -1;
        tfd.NextInLogicalOrder = null;
        return tfd;
    }

    private static ToFamilyData Data(ImperativeDefn id) => (ToFamilyData)id.FamilySpecificData!;

    public static void Claim(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var W = Node.GetText(id!.At);
        var nt = cm.Assertions.Nonterminals.ToPhrasePreamble;
        if (cm.Words.Preform.ParseNtAgainstWordRange(nt, W) != 0)
        {
            id.Family = cm.Assertions.ToPhraseIdf;
            var tfd = NewData(cm)!;
            id.FamilySpecificData = tfd;
            var form = cm.Words.Nonterminals.MostRecentResult;
            if (form != 4)
            {
                var RW = nt.GetRW(2);
                if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.STypeExpression, RW) != 0)
                {
                    StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_PhraseNameDuplicated", 105),
                        "that name for this new phrase is not allowed",
                        "because it already has a meaning.");
                }
                else
                {
                    tfd.ConstantName = RW;
                    if (ParseConstant(cm, RW) is null)
                        CreateConstant(cm, RW, nt.GetRW(1));
                }
                if ((form == 1) || (form == 2)) tfd.ExplicitNameUsedInMaths = 1;
                if (form == 1) tfd.ExplicitNameForInverse = Wordings.FirstWord(nt.GetRW(3));
            }
            var PW = nt.GetRW(1);
            tfd.PhDocumentationSymbol = cm.Html.DocReferences.PositionOfSymbol(ref PW);
            tfd.PrototypeText = PW;
            id.LogText = PW;
        }
    }

    public static void Assess(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var tfd = Data(id!);

        if (Wordings.Nonempty(tfd.ConstantName))
        {
            var NW = tfd.ConstantName;
            var cphr = ParseConstant(cm, NW)!;
            if (!KindsBehaviour.Definite(cm.Kinds, cphr.CphrKind))
            {
                var idb = BodyOfConstant(cm, cphr);
                if (idb is not null) cm.Syntax.CurrentSentence = ImperativeDefinitions.BodyAt(cm, idb);
                Pb.QuoteSource(cm.Problems, 1,
                    Diagrams.NewUnparsedNoun(cm.Linguistics, Nouns.NominativeSingular(cm.Linguistics, cphr.Name)));
                Pb.QuoteWording(cm.Problems, 2, Nouns.NominativeSingular(cm.Linguistics, cphr.Name));
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NamedGeneric", 172));
                Pb.IssueProblemSegment(cm.Problems,
                    "I can't allow %1, because the phrase it gives a name to is generic, that is, " +
                    "it has a kind which is too vague. That means there isn't any single phrase " +
                    "which '%2' could refer to - there would have to be different versions " +
                    "for every setting where it might be needed, and we can't predict in advance " +
                    "which one '%2' might need to be.");
                Pb.IssueProblemEnd(cm.Problems);
            }
            tfd.AsConstant = cphr;
        }

        var W = tfd.PrototypeText;
        if ((cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.NowPhrasePreamble, W) != 0) &&
            (cm.Assertions.NoNowPhrases++ == 1))
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_RedefinedNow", 143),
                "creating new variants on 'now' is not allowed",
                "because 'now' plays a special role in the language. It has a wide-ranging " +
                "ability to make a condition become immediately true. (To give it wider " +
                "abilities, the idea is to create new relations.)");
        }
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Assertions.Nonterminals.BeginPhrasePreamble, W) != 0)
            tfd.ToBegin = 1;
    }

    public static void GivenBody(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id)
    {
        var a = cm.Assertions;
        var body = id!.BodyOfDefn!;
        CompileImperativeDefn.PrepareForRequests(cm, body);

        ParsingIDTypeData.Parse(cm, id.BodyOfDefn!.TypeData, GetPrototypeText(cm, id));

        ImperativeDefn? previousId = null;
        var currentId = a.FirstInLogicalOrder;

        if (a.FirstInLogicalOrder is null)
        {
            a.FirstInLogicalOrder = id;
        }
        else
        {
            while ((currentId is not null) &&
                   (Cmp(cm, body, currentId.BodyOfDefn) >= 0))
            {
                previousId = currentId;
                currentId = GetNext(cm, currentId);
            }
            if (previousId is null)
            {
                SetNext(cm, id, a.FirstInLogicalOrder);
                a.FirstInLogicalOrder = id;
            }
            else
            {
                SetNext(cm, previousId, id);
                SetNext(cm, id, currentId);
            }
        }
    }

    public static ImperativeDefn? GetNext(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) InternalErrorException.Raise("not a To", "inform7/assertions-module/Chapter 5/To Phrase Family.w", 225);
        return Data(id).NextInLogicalOrder;
    }

    public static void SetNext(CompilerModule cm, ImperativeDefn? id, ImperativeDefn? next)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) InternalErrorException.Raise("not a To", "inform7/assertions-module/Chapter 5/To Phrase Family.w", 231);
        Data(id).NextInLogicalOrder = next;
    }

    public static int Cmp(CompilerModule cm, IdBody? idb1, IdBody? idb2)
    {
        var f = cm.Foundation;
        var r = IDTypeData.Comparison(cm, idb1!.TypeData, idb2!.TypeData);

        if (f.DebuggingLog.AspectSwitchedOn(ImperativeModule.PhraseComparisonsDa) || (r == AssertionsModule.ConflictedPh))
        {
            f.Log("Phrase comparison (");
            ImperativeDefinitions.WriteHTMLRepresentation(cm, f.DebugLog, idb1, AssertionsModule.PastePhraseFormat);
            f.Log(") ");
            switch (r)
            {
                case AssertionsModule.IncomparablePh: f.Log("~~"); break;
                case AssertionsModule.SubschemaPh: f.Log("<="); break;
                case AssertionsModule.SuperschemaPh: f.Log(">="); break;
                case AssertionsModule.EqualPh: f.Log("=="); break;
                case AssertionsModule.BeforePh: f.Log("<"); break;
                case AssertionsModule.AfterPh: f.Log(">"); break;
                case AssertionsModule.ConflictedPh: f.Log("!!"); break;
            }
            f.Log(" (");
            ImperativeDefinitions.WriteHTMLRepresentation(cm, f.DebugLog, idb2, AssertionsModule.PastePhraseFormat);
            f.Log(")\n");
        }

        if (r == AssertionsModule.ConflictedPh)
        {
            Pb.QuoteSource(cm.Problems, 1, ImperativeDefinitions.BodyAt(cm, idb1));
            Pb.QuoteSource(cm.Problems, 2, ImperativeDefinitions.BodyAt(cm, idb2));
            StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_ConflictedReturnKinds", 273));
            Pb.IssueProblemSegment(cm.Problems,
                "The two phrase definitions %1 and %2 make the same wording produce two " +
                "different kinds of value, which is not allowed.");
            Pb.IssueProblemEnd(cm.Problems);
        }

        return r;
    }

    public static void Register(CompilerModule cm, ImperativeDefnFamily? self)
    {
        var c = 0;
        for (var id = cm.Assertions.FirstInLogicalOrder; id is not null; id = GetNext(cm, id))
        {
            cm.Syntax.CurrentSentence = id.At;
            ParseInvocations.RegisterExcerpt(cm, id.BodyOfDefn);
            Data(id).SequenceCount = c++;
        }
    }

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile)
    {
        var mem = cm.Foundation.Memory;
        foreach (var idb in mem.LoopOver<IdBody>())
        {
            var K = IDTypeData.Kind(cm, idb.TypeData);
            if (KindsBehaviour.Definite(cm.Kinds, K))
                if (idb.CompilationData.AtLeastOneCompiledFormNeeded != 0)
                    PhraseRequests.SimpleRequest(cm, idb, K);
        }
        foreach (var idb in mem.LoopOver<IdBody>())
        {
            var KR = IDTypeData.GetReturnKind(cm, idb.TypeData);
            if ((!KindsBehaviour.Semidefinite(cm.Kinds, KR)) &&
                (IDTypeData.ArithmeticOperation(cm, idb) == -1))
            {
                cm.Syntax.CurrentSentence = ImperativeDefinitions.BodyAt(cm, idb);
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                    P("PM_ReturnKindVague", 327));
                Pb.IssueProblemSegment(cm.Problems,
                    "The declaration %1 tries to set up a phrase which decides a value which is " +
                    "too vaguely described. For example, 'To decide which number is the target: " +
                    "...' is fine, because 'number' is clear about what kind of value should " +
                    "emerge; but 'To decide which value is the target: ...' is not clear enough.");
                Pb.IssueProblemEnd(cm.Problems);
            }
            for (var k = 1; k <= 26; k++)
                if (KindsBehaviour.InvolvesVar(cm.Kinds, KR, k) &&
                    (IDTypeData.TokenContainsVariable(cm, idb.TypeData, k) == 0))
                {
                    cm.Syntax.CurrentSentence = ImperativeDefinitions.BodyAt(cm, idb);
                    var varLetter = Str.New();
                    Streams.PutC((uint)('A' + k - 1), varLetter);
                    Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                    Pb.QuoteStream(cm.Problems, 2, varLetter);
                    StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm),
                        P("PM_ReturnKindUndetermined", 344));
                    Pb.IssueProblemSegment(cm.Problems,
                        "The declaration %1 tries to set up a phrase which decides a value which " +
                        "is too vaguely described, because it involves a kind variable (%2) which " +
                        "it can't determine through usage.");
                    Pb.IssueProblemEnd(cm.Problems);
                }
        }
        foreach (var idb in mem.LoopOver<IdBody>())
            if ((IDTypeData.InvokedInline(cm, idb) != 0) &&
                (HasNameAsConstant(cm, idb.HeadOfDefn) != 0))
            {
                cm.Syntax.CurrentSentence = ImperativeDefinitions.BodyAt(cm, idb);
                Pb.QuoteSource(cm.Problems, 1, cm.Syntax.CurrentSentence);
                StandardProblems.HandmadeProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NamedInline", 361));
                Pb.IssueProblemSegment(cm.Problems,
                    "The declaration %1 tries to give a name to a phrase which is defined using " +
                    "inline Inform 6 code in (- markers -). Such phrases can't be named and used " +
                    "as constants because they have no independent existence, being instead made " +
                    "fresh each time they are used.");
                Pb.IssueProblemEnd(cm.Problems);
            }
    }

    public static IdBody? MeaningAsPhrase(CompilerModule cm, ExcerptMeaning? em)
    {
        if (em is null) return null;
        return (IdBody?)em.Data;
    }

    public static int SequenceCount(CompilerModule cm, IdBody? idb)
    {
        if (idb is null) return 0;
        if (idb.HeadOfDefn!.Family != cm.Assertions.ToPhraseIdf)
            InternalErrorException.Raise("sequence count on what is not a To", "inform7/assertions-module/Chapter 5/To Phrase Family.w", 381);
        var tfd = Data(idb.HeadOfDefn);
        if (tfd.SequenceCount == -1)
        {
            ImperativeDefinitions.LogBody(cm, idb);
            InternalErrorException.Raise("Sequence count not ready", "inform7/assertions-module/Chapter 5/To Phrase Family.w", 386);
        }
        return tfd.SequenceCount;
    }

    public static int AllowsInline(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) => 1;

    public static int IncludeInPhrasebookIndex(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id) => 1;

    public static IdBody? Inverse(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return null;
        var tfd = Data(id);
        if (Wordings.Nonempty(tfd.ExplicitNameForInverse))
        {
            foreach (var idb in cm.Foundation.Memory.LoopOver<IdBody>())
            {
                var W = GetEquationForm(cm, idb.HeadOfDefn);
                if (Wordings.Nonempty(W))
                    if (cm.Words.Wordings.Match(W, tfd.ExplicitNameForInverse))
                        return idb;
            }
        }
        return null;
    }

    public static ConstantPhrase? ConstantPhrase(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return null;
        return Data(id).AsConstant;
    }

    public static Wording GetPrototypeText(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return Wordings.EmptyWording;
        return Data(id).PrototypeText;
    }

    public static Wording ConstantName(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return Wordings.EmptyWording;
        return Data(id).ConstantName;
    }

    public static int HasNameAsConstant(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return 0;
        var tfd = Data(id);
        if ((tfd.AsConstant is not null) &&
            (tfd.ExplicitNameUsedInMaths == 0) &&
            Wordings.Nonempty(Nouns.NominativeSingular(cm.Linguistics, tfd.AsConstant.Name))) return 1;
        return 0;
    }

    public static Wording GetEquationForm(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return Wordings.EmptyWording;
        var tfd = Data(id);
        if (tfd.ExplicitNameUsedInMaths != 0)
            return Wordings.FirstWord(Nouns.NominativeSingular(cm.Linguistics, tfd.AsConstant!.Name));
        return Wordings.EmptyWording;
    }

    public static Wording DocRef(CompilerModule cm, ImperativeDefn? id)
    {
        if (id!.Family != cm.Assertions.ToPhraseIdf) return Wordings.EmptyWording;
        return Data(id).PhDocumentationSymbol;
    }

    public static ConstantPhrase? CreateConstant(CompilerModule cm, Wording NW, Wording RW)
    {
        var cphr = cm.Foundation.Memory.Create<ConstantPhrase>();
        cphr.DefnMeant = null;
        cphr.CphrKind = null;
        cphr.AssociatedPreambleText = RW;
        cphr.Name = Nouns.NewProperNoun(cm.Linguistics, NW, Lcon.NeuterGender, Nouns.AddToLexiconNtopt,
            ValuesModule.PhraseConstantMc, Rvalues.FromConstantPhrase(cm, cphr), Task.LanguageOfSyntax(cm));
        cphr.CphrIname = null;
        cphr.InterAlias = null;
        return cphr;
    }

    public static ConstantPhrase? ParseConstant(CompilerModule cm, Wording NW)
    {
        if (cm.Words.Preform.ParseNtAgainstWordRange(cm.Values.Nonterminals.SValue, NW) != 0)
        {
            var spec = (ParseNode?)cm.Words.Nonterminals.MostRecentResultP;
            if (Rvalues.IsCONSTANTConstruction(cm, spec, cm.Kinds.ConPhrase) != 0)
            {
                var cphr = Rvalues.ToConstantPhrase(cm, spec);
                Kind(cm, cphr);
                return cphr;
            }
        }
        return null;
    }

    public static void Translates(CompilerModule cm, Wording W, ParseNode? p2)
    {
        var cphr = ParseConstant(cm, W);
        if (cphr is not null)
        {
            cphr.InterAlias = Str.New();
            cm.Foundation.WriteTo(cphr.InterAlias, "%N", Wordings.FirstWn(Node.GetText(p2)));
        }
        else
        {
            cm.Foundation.Log("Tried %W\n", W);
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_TranslatesNonPhrase", 515),
                "this is not the name of a phrase",
                "so cannot be translated.");
        }
    }

    public static Kind? Kind(CompilerModule cm, ConstantPhrase? cphr)
    {
        if (cphr is null) return null;
        if (cm.Assertions.GlobalPassState.Pass < 2)
            return KindsOps.BinaryCon(cm.Kinds, cm.Kinds.ConPhrase!, cm.Kinds.KValue, cm.Kinds.KValue);
        if (cphr.CphrKind is null)
        {
            var idtd = IDTypeData.New(cm);
            ParsingIDTypeData.Parse(cm, idtd, cphr.AssociatedPreambleText);
            cphr.CphrKind = IDTypeData.Kind(cm, idtd);
        }
        return cphr.CphrKind;
    }

    public static IdBody? BodyOfConstant(CompilerModule cm, ConstantPhrase? cphr)
    {
        if (cphr is null) InternalErrorException.Raise("null cphr", "inform7/assertions-module/Chapter 5/To Phrase Family.w", 542);
        if (cphr!.DefnMeant is null)
        {
            foreach (var id in cm.Foundation.Memory.LoopOver<ImperativeDefn>())
            {
                if (ConstantPhrase(cm, id) == cphr)
                {
                    cphr.DefnMeant = id;
                    break;
                }
            }
        }
        if (cphr.DefnMeant is null) return null;
        return cphr.DefnMeant.BodyOfDefn;
    }

    public static ImperativeDefn? ToBegin(CompilerModule cm)
    {
        ImperativeDefn? beginner = null;
        foreach (var id in cm.Foundation.Memory.LoopOver<ImperativeDefn>())
            if (id.Family == cm.Assertions.ToPhraseIdf)
            {
                var tfd = Data(id);
                if (tfd.ToBegin != 0)
                {
                    if (beginner is not null)
                    {
                        StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 568),
                            "there seem to be multiple 'to begin' phrases",
                            "and in Basic mode, Inform expects to see exactly one of " +
                            "these, specifying where execution should begin.");
                    }
                    else
                    {
                        if (CompileImperativeDefn.IsInline(cm, id.BodyOfDefn) != 0)
                        {
                            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 574),
                                "the 'to begin' phrase seems to be defined inline",
                                "which in Basic mode is not allowed.");
                        }
                        else
                        {
                            beginner = id;
                        }
                    }
                }
            }
        if (beginner is null)
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("...", 584),
                "there seems not to be a 'to begin' phrase",
                "and in Basic mode, Inform expects to see exactly one of " +
                "these, specifying where execution should begin.");
        return beginner;
    }
}
