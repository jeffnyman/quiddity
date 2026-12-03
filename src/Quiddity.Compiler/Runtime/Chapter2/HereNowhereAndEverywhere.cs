// Ported from Inform 7, runtime module: Chapter 2/Here, Nowhere and Everywhere.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

/// <summary>
/// Schemas for the unary predicates "here", "everywhere" and "nowhere"
/// (upstream's <c>RTSpatial::</c>).
/// </summary>
public static partial class RTSpatial
{
    private const string SectionFile = "inform7/runtime-module/Chapter 2/Here, Nowhere and Everywhere.w";

    public static void SchemaHere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K)
    {
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!, "LocationOf(*1) == location");
                break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
            case BinaryPredicateFamilies.NowAtomFalseTask:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("BelievedImpossible", SectionFile, 19),
                    "being 'here' is not something which can be changed during play",
                    "so it cannot be brought about or cancelled out with 'now'.");
                asch!.Schema = null;
                break;
        }
    }

    public static void SchemaEverywhere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K)
    {
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!, "BackdropEverywhere(*1)");
                break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!,
                    "MoveObject(*1, FoundEverywhere); MoveFloatingObjects();");
                break;
            case BinaryPredicateFamilies.NowAtomFalseTask:
                StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                    new Sigil("PM_CantChangeEverywhere", SectionFile, 41),
                    "not being 'everywhere' is not something which can be changed " +
                    "during play using 'now'",
                    "because it's not exact enough about what needs to be done.");
                asch!.Schema = null;
                break;
        }
    }

    public static void SchemaNowhere(CompilerModule cm, UpFamily? self, int task, UnaryPredicate? up, AnnotatedI6Schema? asch, Kind? K)
    {
        switch (task)
        {
            case BinaryPredicateFamilies.TestAtomTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!, "LocationOf(*1) == nothing");
                break;
            case BinaryPredicateFamilies.NowAtomTrueTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!, "RemoveFromPlay(*1);");
                break;
            case BinaryPredicateFamilies.NowAtomFalseTask:
                Schemas.Modify(cm.Calculus, asch!.Schema!,
                    "MoveObject(*1, real_location, 1, false);");
                break;
        }
    }
}
