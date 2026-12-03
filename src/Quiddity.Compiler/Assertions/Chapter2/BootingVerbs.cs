// Ported from Inform 7, assertions module: Chapter 2/Booting Verbs.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public sealed partial class AssertionsModule
{
    public const int EqualityRelationName = 0; // EQUALITY_RELATION_NAME
    public const int UniversalRelationName = 1; // UNIVERSAL_RELATION_NAME
    public const int MeaningRelationName = 2; // MEANING_RELATION_NAME
    public const int EmptyRelationName = 3; // EMPTY_RELATION_NAME
    public const int ProvisionRelationName = 4; // PROVISION_RELATION_NAME
    public const int GeRelationName = 5; // GE_RELATION_NAME
    public const int GtRelationName = 6; // GT_RELATION_NAME
    public const int LeRelationName = 7; // LE_RELATION_NAME
    public const int LtRelationName = 8; // LT_RELATION_NAME
    public const int AdjacencyRelationName = 9; // ADJACENCY_RELATION_NAME
    public const int RegionalContainmentRelationName = 10; // REGIONAL_CONTAINMENT_RELATION_NAME
    public const int ContainmentRelationName = 11; // CONTAINMENT_RELATION_NAME
    public const int SupportRelationName = 12; // SUPPORT_RELATION_NAME
    public const int IncorporationRelationName = 13; // INCORPORATION_RELATION_NAME
    public const int CarryingRelationName = 14; // CARRYING_RELATION_NAME
    public const int HoldingRelationName = 15; // HOLDING_RELATION_NAME
    public const int WearingRelationName = 16; // WEARING_RELATION_NAME
    public const int PossessionRelationName = 17; // POSSESSION_RELATION_NAME
    public const int VisibilityRelationName = 18; // VISIBILITY_RELATION_NAME
    public const int AudibilityRelationName = 19; // AUDIBILITY_RELATION_NAME
    public const int TouchabilityRelationName = 20; // TOUCHABILITY_RELATION_NAME
    public const int ConcealmentRelationName = 21; // CONCEALMENT_RELATION_NAME
    public const int EnclosureRelationName = 22; // ENCLOSURE_RELATION_NAME
    public const int RoomContainmentRelationName = 23; // ROOM_CONTAINMENT_RELATION_NAME
    public const int DialogueContainmentRelationName = 24; // DIALOGUE_CONTAINMENT_RELATION_NAME
}

public sealed partial class AssertionsNonterminals
{
    private int BootstrapVerbC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("bootstrap_verb_NTMC");

    private int RelationNamesC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w) =>
        throw Seam.NotPorted("relation_names_NTMC");
}

public static partial class BootVerbs
{
    public static void MakeBuiltIn(CompilerModule cm) =>
        throw Seam.NotPorted("BootVerbs__make_built_in");
}
