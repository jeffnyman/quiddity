// Ported from Inform 7, if module: Chapter 3/Everywhere, Nowhere and Here.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

public sealed partial class IFModule
{
    public UpFamily? EverywhereUpFamily; // everywhere_up_family
    public UpFamily? NowhereUpFamily; // nowhere_up_family
    public UpFamily? HereUpFamily; // here_up_family
    public UnaryPredicate? EverywhereUp; // everywhere_up
    public UnaryPredicate? NowhereUp; // nowhere_up
    public UnaryPredicate? HereUp; // here_up
}

public static partial class WherePredicates
{
    private static Sigil P(string name, int line) =>
        new(name, "inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w", line);

    public static void Start(CompilerModule cm)
    {
        var m = cm.If;
        var c = cm.Calculus;

        var e = UnaryPredicateFamilies.New(c);
        m.EverywhereUpFamily = e;
        e.Methods.Add(UnaryPredicateFamilies.StockUpfMtid, (UpfStock)((self, n) => StockEverywhere(cm, self, n)));
        e.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, OUT, up) => LogEverywhere(cm, self, OUT, up)));
        e.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckEverywhere(cm, self, up, prop, vta, tck)));
        e.Methods.Add(UnaryPredicateFamilies.AssertUpfMtid,
            (UpfAssert)((self, up, nowNegated, prop) => AssertEverywhere(cm, self, up, nowNegated, prop)));
        e.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, K) => RTSpatial.SchemaEverywhere(cm, self, task, up, asch, K)));

        var no = UnaryPredicateFamilies.New(c);
        m.NowhereUpFamily = no;
        no.Methods.Add(UnaryPredicateFamilies.StockUpfMtid, (UpfStock)((self, n) => StockNowhere(cm, self, n)));
        no.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, OUT, up) => LogNowhere(cm, self, OUT, up)));
        no.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckNowhere(cm, self, up, prop, vta, tck)));
        no.Methods.Add(UnaryPredicateFamilies.AssertUpfMtid,
            (UpfAssert)((self, up, nowNegated, prop) => AssertNowhere(cm, self, up, nowNegated, prop)));
        no.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, K) => RTSpatial.SchemaNowhere(cm, self, task, up, asch, K)));

        var h = UnaryPredicateFamilies.New(c);
        m.HereUpFamily = h;
        h.Methods.Add(UnaryPredicateFamilies.StockUpfMtid, (UpfStock)((self, n) => StockHere(cm, self, n)));
        h.Methods.Add(UnaryPredicateFamilies.LogUpfMtid, (UpfLog)((self, OUT, up) => LogHere(cm, self, OUT, up)));
        h.Methods.Add(UnaryPredicateFamilies.TypecheckUpfMtid,
            (UpfTypecheck)((self, up, prop, vta, tck) => TypecheckHere(cm, self, up, prop, vta, tck)));
        h.Methods.Add(UnaryPredicateFamilies.AssertUpfMtid,
            (UpfAssert)((self, up, nowNegated, prop) => AssertHere(cm, self, up, nowNegated, prop)));
        h.Methods.Add(UnaryPredicateFamilies.SchemaUpfMtid,
            (UpfSchema)((self, task, up, asch, K) => RTSpatial.SchemaHere(cm, self, task, up, asch, K)));

        // Upstream's calculus module reads these globals of the if module directly.
        c.WorldModelProvider = () => new WorldModelHooks
        {
            RContainment = m.RContainment,
            RRegionalContainment = m.RRegionalContainment,
            RDialogueContainment = m.RDialogueContainment,
            RRoomContainment = m.RRoomContainment,
            KRoom = m.KRoom,
            KRegion = m.KRegion,
            KBackdrop = m.KBackdrop,
            KDialogueBeat = m.KDialogueBeat,
            KDialogueLine = m.KDialogueLine,
            KDialogueChoice = m.KDialogueChoice,
            EverywhereUp = t => EverywhereUp(cm, t)!,
            NowhereUp = t => NowhereUp(cm, t)!,
        };
    }

    public static PcalcProp? EverywhereUp(CompilerModule cm, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(cm.If.EverywhereUp, t);

    public static PcalcProp? NowhereUp(CompilerModule cm, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(cm.If.NowhereUp, t);

    public static PcalcProp? HereUp(CompilerModule cm, PcalcTerm t) =>
        Atoms.UnaryPredicateNew(cm.If.HereUp, t);

    public static void StockEverywhere(CompilerModule cm, UpFamily? self, int n)
    {
        if (n == 1) cm.If.EverywhereUp = UnaryPredicates.New(cm.If.EverywhereUpFamily!);
    }

    public static void StockNowhere(CompilerModule cm, UpFamily? self, int n)
    {
        if (n == 1) cm.If.NowhereUp = UnaryPredicates.New(cm.If.NowhereUpFamily!);
    }

    public static void StockHere(CompilerModule cm, UpFamily? self, int n)
    {
        if (n == 1) cm.If.HereUp = UnaryPredicates.New(cm.If.HereUpFamily!);
    }

    private static int TypecheckObject(CompilerModule cm, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck,
        Sigil sigil, string message)
    {
        var actuallyFind = TypecheckPropositions.KindOfTerm(cm.Calculus, ref prop!.Terms[0], vta!, tck!);
        if (Quiddity.Kinds.Kinds.Compatible(cm.Kinds, actuallyFind, cm.Kinds.KObject) == Quiddity.Kinds.Kinds.NeverMatch)
        {
            if (tck!.LogToI6Text)
                cm.Foundation.Log("Term $0 is %u not an object\n", new PcalcTermBox(prop.Terms[0]), actuallyFind);
            CoreProblems.QuoteKind(cm, 4, actuallyFind);
            CoreStandardProblems.TcpProblem(cm, sigil, tck, message);
            return Quiddity.Kinds.Kinds.NeverMatch;
        }
        return Quiddity.Kinds.Kinds.AlwaysMatch;
    }

    public static int TypecheckEverywhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        TypecheckObject(cm, prop, vta, tck, P("PM_EverywhereMisapplied", 81),
            "that seems to say that a value - specifically, %4 - is everywhere. " +
            "To Inform, everywhere means 'in every room', and only objects " +
            "can be everywhere - in fact not even all of those, as it's a " +
            "privilege reserved for backdrops. (For instance, 'The sky is a " +
            "backdrop. The sky is everywhere.' is allowed.)");

    public static int TypecheckNowhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        TypecheckObject(cm, prop, vta, tck, P("PM_NowhereMisapplied", 99),
            "that seems to say that a value - specifically, %4 - is nowhere. " +
            "To Inform, nowhere means 'in no room', and only things can be " +
            "nowhere. (For instance, 'Godot is nowhere.' is allowed - it means " +
            "Godot exists, but is not initially part of the drama.)");

    public static int TypecheckHere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, PcalcProp? prop, VariableTypeAssignment? vta, TcProblemKit? tck) =>
        TypecheckObject(cm, prop, vta, tck, P("BelievedImpossible", 120),
            "that seems to say that a value - specifically, %4 - is here. " +
            "To Inform, here means 'in the room we're talking about', so only " +
            "objects can be 'here'.");

    public static void AssertEverywhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop)
    {
        if (nowNegated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                P("PM_CantAssertNegatedEverywhere", 137),
                "that seems to say that something isn't everywhere",
                "which is too vague. You must say where it is.");
            return;
        }
        var subj = Assert.SubjectOfTerm(cm, prop!.Terms[0]);
        var ox = InstanceSubjects.ToObjectInstance(cm, subj);
        Backdrops.InferPresenceEverywhere(cm, ox);
    }

    public static void AssertNowhere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop)
    {
        var subj = Assert.SubjectOfTerm(cm, prop!.Terms[0]);
        var ox = InstanceSubjects.ToObjectInstance(cm, subj);
        if (nowNegated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("BelievedImpossible", 157),
                "that seems to say that something isn't nowhere",
                "which is too vague. You must say where it is.");
            return;
        }
        if (ox is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("BelievedImpossible", 163),
                "that seems to say that something generic is 'nowhere'",
                "which suggests it could some day have a physical location.");
            return;
        }
        Spatial.InferPresenceNowhere(cm, ox);
    }

    public static void AssertHere(CompilerModule cm, UpFamily? self, UnaryPredicate? up, int nowNegated, PcalcProp? prop)
    {
        var subj = Assert.SubjectOfTerm(cm, prop!.Terms[0]);
        var ox = InstanceSubjects.ToObjectInstance(cm, subj);
        if (nowNegated != 0)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("BelievedImpossible", 182),
                "that seems to say that something isn't here",
                "which is too vague. You must say where it is.");
            return;
        }
        if (ox is null)
        {
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm), P("PM_NonInstanceHere", 188),
                "that seems to say that something generic is 'here'",
                "which would give it a physical location. (It would be like saying " +
                "'A number is here' - well, numbers are everywhere and nowhere.)");
            return;
        }
        Spatial.InferPresenceHere(cm, ox);
    }

    public static void LogEverywhere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        cm.Foundation.WriteTo(OUT, "everywhere");

    public static void LogNowhere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        cm.Foundation.WriteTo(OUT, "nowhere");

    public static void LogHere(CompilerModule cm, UpFamily? self, TextStream? OUT, UnaryPredicate? up) =>
        cm.Foundation.WriteTo(OUT, "here");
}
