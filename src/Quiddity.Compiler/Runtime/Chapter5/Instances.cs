// Ported from Inform 7, runtime module: Chapter 5/Instances.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Building.Primitives;
using static Quiddity.Compiler.Runtime.RuntimeModule;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>instance_compilation_data</c>.</summary>
public sealed class InstanceCompilationData
{
    public PackageRequest? InstancePackage;
    public InterName? InstanceIname;
    public List<ParseNode>? Usages;
    public int DeclarationSequenceNumber;
    public int HasExplicitRuntimeValue;
    public int ExplicitRuntimeValue;
    public TextStream? AccessibilityName;
}

public sealed partial class RuntimeModule
{
    public const int AbbrevRoomsTo = 2; // ABBREV_ROOMS_TO
}

public sealed partial class RuntimeNonterminals
{
    private int MapNameAbbreviationOmissionWordsC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }
}

/// <summary>Compiling instances (upstream's <c>RTInstances::</c>).</summary>
public static partial class RTInstances
{
    public static InstanceCompilationData? NewCompilationData(CompilerModule cm, Instance? I)
    {
        var icd = new InstanceCompilationData
        {
            InstancePackage = Hierarchy.LocalPackage(cm, InstancesHap),
        };
        var W = Nouns.Nominative(cm.Linguistics, I!.AsNoun!, false);
        icd.InstanceIname = Hierarchy.MakeInameWithMemo(cm, InstanceHl, icd.InstancePackage, W);
        icd.DeclarationSequenceNumber = -1;
        icd.HasExplicitRuntimeValue = 0;
        icd.ExplicitRuntimeValue = 0;
        icd.Usages = [];
        icd.AccessibilityName = null;
        NounIdentifiers.SetIname(cm, I.AsNoun, icd.InstanceIname);
        Hierarchy.MakeAvailableOnePerNameOnly(cm, icd.InstanceIname);
        return icd;
    }

    public static InterName? ValueIname(CompilerModule cm, Instance? I) =>
        I?.CompilationData.InstanceIname;

    public static PackageRequest? Package(CompilerModule cm, Instance? I) =>
        I!.CompilationData.InstancePackage;

    public static void NoteUsage(CompilerModule cm, Instance? I, ParseNode? NB)
    {
        if (NB is not null)
        {
            var usages = I!.CompilationData.Usages!;
            foreach (var where in usages)
                if (NB == where)
                    return;
            usages.Add(NB);
        }
    }

    public static void SetAccessibilityName(CompilerModule cm, Instance? I, TextStream? name) =>
        I!.CompilationData.AccessibilityName = Str.Duplicate(name);

    public static int CompileAll(CompilerModule cm, InferenceSubjectFamily? family, int ignored)
    {
        var km = cm.Kinds;
        var n = 0;
        foreach (var I in OrderingInstances.LoopThroughInstanceOrdering(cm))
            I.CompilationData.DeclarationSequenceNumber = n++;
        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
            if (!KindsBehaviour.IsObject(km, Instances.ToKind(cm, I)))
                I.CompilationData.DeclarationSequenceNumber = n++;

        foreach (var I in cm.Foundation.Memory.LoopOver<Instance>())
        {
            var K = Instances.ToKind(cm, I);
            if (RTKindConstructors.IsNonstandardEnumeration(cm, K) != 0)
            {
                var kc = Quiddity.Kinds.Kinds.GetConstruct(K);
                var kccd = RTKindConstructors.Data(cm, kc);
                if (kccd.EnumerationChecked == 0)
                {
                    kccd.EnumerationChecked = 1;
                    var maxVal = 0;
                    foreach (var I2 in cm.Foundation.Memory.LoopOver<Instance>())
                        if (Quiddity.Kinds.Kinds.Eq(Instances.ToKind(cm, I2), K))
                            if (maxVal < I2.CompilationData.ExplicitRuntimeValue)
                                maxVal = I2.CompilationData.ExplicitRuntimeValue;
                    foreach (var I2 in cm.Foundation.Memory.LoopOver<Instance>())
                        if (Quiddity.Kinds.Kinds.Eq(Instances.ToKind(cm, I2), K) &&
                            I2.CompilationData.HasExplicitRuntimeValue == 0)
                        {
                            I2.CompilationData.ExplicitRuntimeValue = ++maxVal;
                            I2.CompilationData.HasExplicitRuntimeValue = 1;
                        }
                }
            }
            var desc = Str.New();
            cm.Foundation.WriteTo(desc, "instance ");
            Instances.Write(cm, desc, I);
            Sequence.Queue(cm, CompilationAgent, I, desc);
        }
        return 1;
    }

    private static SpatialData SpatialDataOf(CompilerModule cm, Instance? I) =>
        (SpatialData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.SpatialFeature!.AllocationId]!;

    private static MapData MapDataOf(CompilerModule cm, Instance? I) =>
        (MapData)Instances.AsSubject(cm, I)!.AdditionalDataForFeatures[cm.If.MapFeature!.AllocationId]!;

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? t)
    {
        var f = cm.Foundation;
        var km = cm.Kinds;
        var I = (Instance)t!.Data!;
        var pack = I.CompilationData.InstancePackage;
        var name = Str.New();
        Instances.WriteName(cm, name, I);
        Hierarchy.ApplyMetadata(cm, pack, InstanceNameMdHl, name);
        var pname = Str.New();
        ParseNode? none = null;
        var V = PropertyInferences.ValueAndWhere(cm, Instances.AsSubject(cm, I), cm.Knowledge.PPrintedName, ref none);
        if (Rvalues.IsCONSTANTOfKind(cm, V, km.KText) != 0 && Wordings.Nonempty(Node.GetText(V)))
        {
            var wn = Wordings.FirstWn(Node.GetText(V));
            f.WriteTo(pname, "%+W", Wordings.OneWord(wn));
            if (Str.GetFirstChar(pname) == '"') Str.DeleteFirstCharacter(pname);
            if (Str.GetLastChar(pname) == '"') Str.DeleteLastCharacter(pname);
        }
        Hierarchy.ApplyMetadata(cm, pack, InstancePrintedNameMdHl, name);
        var abbrev = Str.New();
        ComposeAbbreviation(cm, I, abbrev);
        Hierarchy.ApplyMetadata(cm, pack, InstanceAbbreviationMdHl, abbrev);
        Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(I.CreatingSentence)));

        var C = Instances.GetKindSetSentence(cm, I);
        if (C is not null) Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceKindSetAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(C)));

        C = Spatial.ProgenitorSetAt(cm, I);
        if (C is not null) Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceProgenitorSetAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(C)));
        C = Regions.InRegionSetAt(cm, I);
        if (C is not null) Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceRegionSetAtMdHl,
            (uint)Wordings.FirstWn(Node.GetText(C)));

        Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceValueMdHl, I.CompilationData.InstanceIname);
        var knIname = Hierarchy.MakeInameIn(cm, InstanceKindMdHl, pack);
        var K = Instances.ToKind(cm, I);
        var KT = Str.New();
        f.WriteTo(KT, "%u", K);
        Hierarchy.ApplyMetadata(cm, pack, InstanceIndexKindMdHl, KT);
        var KC = Str.New();
        {
            var IK = Instances.ToKind(cm, I);
            var i = 0;
            while (IK != km.KObject && IK is not null)
            {
                i++;
                IK = Latticework.Super(km, IK);
            }
            for (var j = i - 1; j >= 0; j--)
            {
                IK = Instances.ToKind(cm, I);
                for (var k = 0; k < j; k++) IK = Latticework.Super(km, IK);
                if (j != i - 1) f.WriteTo(KC, " &gt; ");
                var W = KindsBehaviour.GetName(km, IK, false);
                f.WriteTo(KC, "%+W", W);
            }
        }
        Hierarchy.ApplyMetadata(cm, pack, InstanceIndexKindChainMdHl, KC);

        RTKindIDs.DefineConstantAsStrongId(cm, knIname, K);
        Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceKindXrefMdHl,
            RTKindConstructors.XrefIname(cm, K!.Construct));
        if (KindsBehaviour.IsSubkindOfObject(km, K))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsObjectMdHl, 1);
        var mm = cm.Multimedia;
        if (mm.KSoundName is not null && Quiddity.Kinds.Kinds.Eq(K, mm.KSoundName))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsSoundMdHl, 1);
        if (cm.If.KDialogueBeat is not null && Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueBeat))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsDbMdHl, 1);
        if (cm.If.KDialogueLine is not null && Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueLine))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsDlMdHl, 1);
        if (cm.If.KDialogueChoice is not null && Quiddity.Kinds.Kinds.Eq(K, cm.If.KDialogueChoice))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsDcMdHl, 1);
        if (mm.KFigureName is not null && Quiddity.Kinds.Kinds.Eq(K, mm.KFigureName))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsFigureMdHl, 1);
        if (mm.KExternalFile is not null && Quiddity.Kinds.Kinds.Eq(K, mm.KExternalFile))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsExfMdHl, 1);
        if (mm.KInternalFile is not null && Quiddity.Kinds.Kinds.Eq(K, mm.KInternalFile))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsInfMdHl, 1);
        if (Instances.OfKind(cm, I, cm.If.KThing) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsThingMdHl, 1);
        if (Instances.OfKind(cm, I, cm.If.KSupporter) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsSupporterMdHl, 1);
        if (Instances.OfKind(cm, I, cm.If.KPerson) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsPersonMdHl, 1);
        if (Spatial.ObjectIsARoom(cm, I) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsRoomMdHl, 1);
        if (Map.InstanceIsADoor(cm, I) != 0)
        {
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsDoorMdHl, 1);
            var S = PropertyInferences.ValueOf(cm, Instances.AsSubject(cm, I), cm.If.POtherSide);
            if (S is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceDoorOtherSideMdHl,
                    ValueIname(cm, Rvalues.ToObjectInstance(cm, S)));
            var IA = MapDataOf(cm, I).MapConnectionA;
            var IB = MapDataOf(cm, I).MapConnectionB;
            if (IA is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceDoorSideAMdHl, ValueIname(cm, IA));
            if (IB is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceDoorSideBMdHl, ValueIname(cm, IB));
        }
        if (Regions.ObjectIsARegion(cm, I) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsRegionMdHl, 1);
        if (Map.ObjectIsADirection(cm, I) != 0)
        {
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsDirectionMdHl, 1);
            if (Map.GetValueOfOppositeProperty(cm, I) is not null)
                Hierarchy.ApplyMetadataFromIname(cm, pack, InstanceOppositeDirectionMdHl,
                    ValueIname(cm, Map.GetValueOfOppositeProperty(cm, I)));
        }
        if (Backdrops.ObjectIsABackdrop(cm, I) != 0)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsBackdropMdHl, 1);

        XrefMetadata(cm, I, InstanceRegionEnclosingMdHl, Regions.Enclosing(cm, I));
        if (Features.IsActive(cm.If.SpatialFeature!))
        {
            XrefMetadata(cm, I, InstanceSiblingMdHl, SpatialDataOf(cm, I).ObjectTreeSibling);
            XrefMetadata(cm, I, InstanceChildMdHl, SpatialDataOf(cm, I).ObjectTreeChild);
            XrefMetadata(cm, I, InstanceProgenitorMdHl, Spatial.Progenitor(cm, I));
            XrefMetadata(cm, I, InstanceIncorpSiblingMdHl, SpatialDataOf(cm, I).IncorpTreeSibling);
            XrefMetadata(cm, I, InstanceIncorpChildMdHl, SpatialDataOf(cm, I).IncorpTreeChild);
        }

        if (Spatial.ObjectIsARoom(cm, I) != 0)
        {
            var save1 = EmitArrays.BeginWord(cm, Hierarchy.MakeInameIn(cm, InstanceMapMdHl, pack), km.KValue);
            for (var i = 0; i < Map.NoDirections(cm); i++)
            {
                var T = MapDataOf(cm, I).Exits[i];
                EmitArrays.InameEntry(cm, ValueIname(cm, T));
                var at = MapDataOf(cm, I).ExitsSetAt[i];
                if (at is not null) EmitArrays.NumericEntry(cm, (uint)Wordings.FirstWn(Node.GetText(at)));
                else EmitArrays.NumericEntry(cm, 0);
            }
            EmitArrays.End(cm, save1);
        }
        if (Backdrops.ObjectIsABackdrop(cm, I) != 0)
        {
            var save2 = EmitArrays.BeginWord(cm, Hierarchy.MakeInameIn(cm, InstanceBackdropPresencesMdHl, pack), km.KValue);
            foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), cm.If.FoundInInf))
            {
                var L = Backdrops.GetInferredLocation(cm, inf);
                EmitArrays.InameEntry(cm, ValueIname(cm, L));
            }
            EmitArrays.End(cm, save2);
        }

        var save = EmitArrays.BeginWord(cm, Hierarchy.MakeInameIn(cm, InstanceUsagesMdHl, pack), km.KValue);
        foreach (var at in I.CompilationData.Usages!)
        {
            var sf = cm.Words.Lexer.FileOfOrigin(Wordings.FirstWn(Node.GetText(at)));
            if (Projects.DrawsFromSourceFile(Task.Project(cm), sf))
                EmitArrays.NumericEntry(cm, (uint)Wordings.FirstWn(Node.GetText(at)));
        }
        EmitArrays.End(cm, save);

        foreach (var inf in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), cm.Knowledge.PropertyInf))
            if (PropertyInferences.GetProperty(cm, inf) == cm.If.PWorn)
            {
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsWornMdHl, 1);
                break;
            }
        foreach (var _ in Inferences.PositiveKnowledgeLoop(cm, Instances.AsSubject(cm, I), cm.If.FoundEverywhereInf))
        {
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsEverywhereMdHl, 1);
            break;
        }
        RTInferences.Index(cm, pack, InstanceBriefInferencesMdHl, Instances.AsSubject(cm, I), 1);
        RTInferences.IndexSpecific(cm, pack, InstanceSpecificInferencesMdHl, Instances.AsSubject(cm, I));
        if (Features.IsActive(cm.If.SpatialFeature!))
        {
            if (SpatialDataOf(cm, I).PartFlag != 0)
                Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsAPartMdHl, 1);
        }
        if (I == cm.If.IYourself)
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsYourselfMdHl, 1);
        if (I == Spatial.GetBenchmarkRoom(cm))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsBenchmarkRoomMdHl, 1);
        if (I == Player.GetStartRoom(cm))
            Hierarchy.ApplyMetadataFromNumber(cm, pack, InstanceIsStartRoomMdHl, 1);

        if (RTShowmeCommand.NeededForInstance(cm, I) != 0)
        {
            var iname = Hierarchy.MakeInameIn(cm, InstShowmeFnHl, Package(cm, I));
            RTShowmeCommand.CompileInstanceShowmeFn(cm, iname, I);
            Hierarchy.ApplyMetadataFromIname(cm, Package(cm, I), InstShowmeMdHl, iname);
        }

        if (Str.Len(I.CompilationData.AccessibilityName) > 0)
        {
            var conIname = Hierarchy.MakeInameIn(cm, InstanceAliasHl, Package(cm, I));
            InterNames.SetTranslation(conIname!, I.CompilationData.AccessibilityName);
            Emit.InameConstant(cm, conIname, null, ValueIname(cm, I));
            InterNames.ClearFlag(conIname!, InterSymbol.MakeNameUniqueIsymf);
            Hierarchy.MakeAvailable(cm, conIname);
        }

        var val = (uint)I.EnumerationIndex;
        var hasValue = 1;
        if (val == 0) hasValue = 0;
        if (I.CompilationData.HasExplicitRuntimeValue != 0)
            val = (uint)I.CompilationData.ExplicitRuntimeValue;
        Emit.Instance(cm, ValueIname(cm, I), Instances.ToKind(cm, I), val, hasValue);
        if (I.CompilationData.DeclarationSequenceNumber >= 0)
        {
            var req = InterNames.Location(ValueIname(cm, I));
            Hierarchy.ApplyMetadataFromNumber(cm, req, InstanceDeclarationOrderMdHl,
                (uint)I.CompilationData.DeclarationSequenceNumber);
        }
        RTPropertyPermissions.CompilePermissionsForInstance(cm, I);
        RTPropertyValues.CompileValuesForInstance(cm, I);

        if (KindsBehaviour.IsObject(km, Instances.ToKind(cm, I)))
        {
            var AC = Spatial.GetDefinitionDepth(cm, I);
            var req = InterNames.Location(ValueIname(cm, I));
            if (AC > 0) Hierarchy.ApplyMetadataFromNumber(cm, req, InstanceSpatialDepthMdHl, (uint)AC);
        }

        RTRegionInstances.CompileExtra(cm, I);
        RTBackdropInstances.CompileExtra(cm, I);
        RTScenes.CompileExtra(cm, I);
    }

    /// <summary>The abbreviation of an instance's name, as used on the map.</summary>
    private static void ComposeAbbreviation(CompilerModule cm, Instance I, TextStream abbrev)
    {
        var W = Instances.GetName(cm, I, 0);
        if (!Wordings.Nonempty(W)) return;
        var omit = cm.Runtime.Nonterminals.MapNameAbbreviationOmissionWords;
        var c = 0;
        for (var i = Wordings.FirstWn(W); i <= Wordings.LastWn(W); i++)
        {
            if (i > Wordings.FirstWn(W) && i < Wordings.LastWn(W) &&
                cm.Words.Preform.ParseNtAgainstWordRange(omit, Wordings.OneWord(i)) != 0) continue;
            var p = cm.Words.Lexer.WordRawText(i);
            if (c++ < AbbrevRoomsTo) Streams.PutC(Characters.ToUpper(p[0]), abbrev);
        }
        for (var i = Wordings.FirstWn(W); i <= Wordings.LastWn(W); i++)
        {
            if (i > Wordings.FirstWn(W) && i < Wordings.LastWn(W) &&
                cm.Words.Preform.ParseNtAgainstWordRange(omit, Wordings.OneWord(i)) != 0) continue;
            var p = cm.Words.Lexer.WordRawText(i);
            for (var j = 1; p[j] != 0; j++)
                if (!Characters.Vowel(p[j]))
                    if (c++ < AbbrevRoomsTo) Streams.PutC(p[j], abbrev);
            if (c++ < AbbrevRoomsTo && p[1] != 0) Streams.PutC(p[1], abbrev);
        }
    }

    public static void XrefMetadata(CompilerModule cm, Instance? I, int hl, Instance? X)
    {
        if (X is not null)
            Hierarchy.ApplyMetadataFromIname(cm, Package(cm, I), hl, ValueIname(cm, X));
    }

    public static void SetExplicitRuntimeValue(CompilerModule cm, Instance? I, int val)
    {
        I!.CompilationData.HasExplicitRuntimeValue = 1;
        I.CompilationData.ExplicitRuntimeValue = val;
    }

    public static int OutOfPlace(CompilerModule cm, Instance? I)
    {
        if (I!.CompilationData.HasExplicitRuntimeValue == 0) return 0;
        if (I.CompilationData.ExplicitRuntimeValue == I.EnumerationIndex) return 0;
        return 1;
    }

    public static void SetTranslation(CompilerModule cm, Instance? I, TextStream? identifier)
    {
        var iname = ValueIname(cm, I);
        InterNames.SetTranslation(iname!, identifier);
        InterNames.ClearFlag(iname!, InterSymbol.MakeNameUniqueIsymf);
        Hierarchy.MakeAvailableOnePerNameOnly(cm, iname);
    }

    public static int EmitElementOfCondition(CompilerModule cm, InferenceSubjectFamily? family, InferenceSubject? infs, InterSymbol? t0S)
    {
        var I = InstanceSubjects.ToInstance(cm, infs);
        EmitCode.Inv(cm, EqBip);
        EmitCode.Down(cm);
        EmitCode.ValSymbol(cm, cm.Kinds.KValue, t0S);
        EmitCode.ValIname(cm, cm.Kinds.KValue, ValueIname(cm, I));
        EmitCode.Up(cm);
        return 1;
    }
}
