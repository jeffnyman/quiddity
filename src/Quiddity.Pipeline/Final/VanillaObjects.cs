// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla Objects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>
/// How Vanilla handles instances, kinds and properties (upstream's
/// <c>VanillaObjects::</c>).
/// </summary>
public static class VanillaObjects
{
    // ------------------------------------------------------------------------
    // Properties

    /// <summary>
    /// Declares the properties. Properties are grouped by their final identifiers, the
    /// assimilated ones (from kits) first, so that the first of each group is the
    /// definitive source of the property: each group becomes one metadata array.
    /// </summary>
    public static void DeclareProperties(CodeGeneration gen)
    {
        var firstWithName = Dictionaries.New(1024, false);
        var lastWithName = Dictionaries.New(1024, false);
        var allWithName = Dictionaries.New(1024, false);

        foreach (var propName in gen.AssimilatedProperties) GroupByName(propName, lastWithName, allWithName);
        foreach (var propName in gen.UnassimilatedProperties) GroupByName(propName, lastWithName, allWithName);
        foreach (var propName in gen.AssimilatedProperties)
            DeclareOneForEachNameGroup(gen, propName, firstWithName, lastWithName, allWithName);
        foreach (var propName in gen.UnassimilatedProperties)
            DeclareOneForEachNameGroup(gen, propName, firstWithName, lastWithName, allWithName);
    }

    private static void GroupByName(InterSymbol propName, Dict lastWithName, Dict allWithName)
    {
        var name = InterSymbol.Trans(propName);
        if (Dictionaries.Find(lastWithName, name) is null)
        {
            var innerName = Str.Duplicate(name);
            Dictionaries.Create(lastWithName, innerName);
            Dictionaries.WriteValue(lastWithName, innerName, propName);
            var L = new List<InterSymbol> { propName };
            Dictionaries.Create(allWithName, innerName);
            Dictionaries.WriteValue(allWithName, innerName, L);
        }
        else
        {
            Dictionaries.WriteValue(lastWithName, name, propName);
            var L = (List<InterSymbol>)Dictionaries.ReadValue(allWithName, name)!;
            L.Add(propName);
        }
    }

    /// <summary>
    /// Each property has two names: its translation becomes the metadata array
    /// (<c>A_privately_named</c>, say), and its "inner name" keeps the original
    /// identifier, for the generator to use for the storage.
    /// </summary>
    private static void DeclareOneForEachNameGroup(CodeGeneration gen, InterSymbol propName, Dict firstWithName,
        Dict lastWithName, Dict allWithName)
    {
        var m = gen.Module;
        var f = m.Foundation;
        var name = InterSymbol.Trans(propName);
        TextStream innerName;
        if (Dictionaries.Find(firstWithName, name) is null)
        {
            f.LogIf(m.PropertyAllocationDA, "! NEW name=%S   sname=%S   eor=%d   assim=%d\n",
                name, InterSymbol.Identifier(propName), IsEitherOrProperty(propName),
                SymbolAnnotation.GetB(propName, SymbolAnnotation.AssimilatedIann));
            innerName = Str.Duplicate(name);
            Dictionaries.Create(firstWithName, innerName);
            Dictionaries.WriteValue(firstWithName, innerName, propName);
            SymbolAnnotation.SetT(gen.From, InterSymbol.Package(propName), propName,
                SymbolAnnotation.InnerPropertyNameIann, innerName);
            SetTranslationToNewMetadataArray(gen, propName, name, innerName, lastWithName, allWithName);
        }
        else
        {
            f.LogIf(m.PropertyAllocationDA, "! OLD name=%S   sname=%S   eor=%d   assim=%d\n",
                name, InterSymbol.Identifier(propName), IsEitherOrProperty(propName),
                SymbolAnnotation.GetB(propName, SymbolAnnotation.AssimilatedIann));
            var existingPropName = (InterSymbol)Dictionaries.ReadValue(firstWithName, name)!;
            innerName = InnerPropertyName(gen, existingPropName);
            InterSymbol.SetTranslate(propName, InterSymbol.Trans(existingPropName));
            SymbolAnnotation.SetT(gen.From, InterSymbol.Package(propName), propName,
                SymbolAnnotation.InnerPropertyNameIann, innerName);
        }
        f.LogIf(m.PropertyAllocationDA, "! Translation %S, inner name %S\n",
            InterSymbol.Trans(propName), InnerPropertyName(gen, propName));
    }

    private static void SetTranslationToNewMetadataArray(CodeGeneration gen, InterSymbol propName, TextStream? name,
        TextStream innerName, Dict lastWithName, Dict allWithName)
    {
        var f = gen.Module.Foundation;
        var arrayName = Str.New();
        f.WriteTo(arrayName, "A_%S", innerName);
        InterSymbol.SetTranslate(propName, arrayName);

        var allForms = (List<InterSymbol>)Dictionaries.ReadValue(allWithName, name)!;

        var saved = new StrongBox<SegmentationPos>();
        Generators.BeginArray(gen, arrayName, propName, null, Generators.WordArrayFormat, -1, saved);
        Generators.DeclareProperty(gen, propName, allForms);

        // Write the either-or flag
        Generators.ArrayEntry(gen, Str.Literal(IsEitherOrProperty(propName) ? "1" : "0"), Generators.WordArrayFormat);

        // Write the property name in double quotes, from the last property in the set,
        // which will come from an I7 source text definition
        var lastPropName = (InterSymbol)Dictionaries.ReadValue(lastWithName, name)!;
        var pname = Metadata.OptionalTextual(InterSymbol.Package(lastPropName), Str.Literal("^name"))
            ?? Str.Literal("<nameless>");
        var entry = Str.New();
        CodeGen.SelectTemporary(gen, entry);
        Generators.CompileLiteralText(gen, pname, true);
        CodeGen.DeselectTemporary(gen);
        Generators.ArrayEntry(gen, entry, Generators.WordArrayFormat);

        WritePermissions(gen, allForms);
        Generators.MangledArrayEntry(gen, Str.Literal("NULL"), Generators.WordArrayFormat);
        Generators.EndArray(gen, Generators.WordArrayFormat, -1, saved);
    }

    /// <summary>
    /// Writes the kinds and objects which are permitted to have the property, for
    /// run-time type checking: accumulated over all the properties in a name set.
    /// </summary>
    private static void WritePermissions(CodeGeneration gen, List<InterSymbol> allForms)
    {
        var I = gen.From;
        foreach (var epropName in allForms)
        {
            var EVL = InterWarehouse.GetNodeList(InterTree.Warehouse(I),
                PropertyInstruction.PermissionsList(epropName));

            // List any kind of object with an explicit permission
            foreach (var kindS in gen.KindsInDeclarationOrder)
                if (IsKindOfObject(gen, kindS))
                    foreach (var X in InterNodeList.Nodes(EVL))
                        if (PermissionInstruction.Owner(X) == kindS)
                            Generators.SymbolArrayEntry(gen, kindS, Generators.WordArrayFormat);

            // List any individual instance with an explicit permission
            foreach (var instS in gen.InstancesInDeclarationOrder)
                if (IsKindOfObject(gen, InstanceInstruction.Typename(instS)))
                    foreach (var X in InterNodeList.Nodes(EVL))
                        if (PermissionInstruction.Owner(X) == instS)
                            Generators.SymbolArrayEntry(gen, instS, Generators.WordArrayFormat);

            // List all top-level kinds if "object" itself has an explicit permission
            foreach (var X in InterNodeList.Nodes(EVL))
            {
                var ownerS = PermissionInstruction.Owner(X);
                if (ownerS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym))
                {
                    Generators.MangledArrayEntry(gen, Str.Literal("K0_kind"), Generators.WordArrayFormat);
                    foreach (var kindS in gen.KindsInDeclarationOrder)
                        if (TypenameInstruction.Super(kindS) ==
                            RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym))
                            Generators.SymbolArrayEntry(gen, kindS, Generators.WordArrayFormat);
                }
            }
        }
    }

    public static TextStream InnerPropertyName(CodeGeneration gen, InterSymbol propName) =>
        SymbolAnnotation.GetT(propName, gen.From, SymbolAnnotation.InnerPropertyNameIann) ?? Str.Literal("<nameless>");

    // ------------------------------------------------------------------------
    // Instances, kinds and values of properties

    public static void DeclareKindsAndInstances(CodeGeneration gen)
    {
        DeclareKindsOfValue(gen);
        DeclareKindsOfObject(gen);
        DeclareInstances(gen);
    }

    /// <summary>
    /// Kinds which have properties but are not kinds of object; marks ensure that no
    /// property is assigned twice for the same kind.
    /// </summary>
    private static void DeclareKindsOfValue(CodeGeneration gen)
    {
        var uniqueKovpId = 0;
        foreach (var kindS in gen.KindsInDeclarationOrder)
        {
            if (!ValueKindWithProperties(gen, kindS)) continue;
            var saved = new StrongBox<SegmentationPos>();
            Generators.DeclareKind(gen, kindS, saved);
            foreach (var propName in gen.UnassimilatedProperties) CodeGen.Unmark(propName);
            // Properties which every instance of this kind of value can have
            WorkThroughPermissions(gen, kindS, TypenameInstruction.PermissionsList(kindS), ref uniqueKovpId);
            // Properties which only some instances of this kind of value can have
            foreach (var instS in gen.InstancesInDeclarationOrder)
                if (TypenameInstruction.IsA(InstanceInstruction.Typename(instS), kindS))
                    WorkThroughPermissions(gen, kindS, InstanceInstruction.PermissionsList(instS), ref uniqueKovpId);
            Generators.EndKind(gen, kindS, saved.Value);
        }
    }

    private static void WorkThroughPermissions(CodeGeneration gen, InterSymbol kindS, InterNodeList? FL,
        ref int uniqueKovpId)
    {
        foreach (var X in InterNodeList.Nodes(FL))
        {
            var propName = PermissionInstruction.Property(X);
            if (propName is null) InternalErrorException.Raise("no property", "inter/final-module/Chapter 2/Vanilla Objects.w", 336);
            if (!CodeGen.Marked(propName))
            {
                CodeGen.Mark(propName);
                AssignPropertyValues(gen, kindS, propName!, X, ref uniqueKovpId);
            }
        }
    }

    /// <summary>
    /// Assigns the values of a property of a kind of value: from its table column if
    /// the instances were created by a table, or else from a "stick" of values compiled
    /// here, laid out like a table column.
    /// </summary>
    private static void AssignPropertyValues(CodeGeneration gen, InterSymbol kindS, InterSymbol propName,
        InterTreeNode X, ref int uniqueKovpId)
    {
        TextStream ident;
        var store = PermissionInstruction.Storage(X);
        if (store is not null)
        {
            ident = InterSymbol.Trans(store)!;
        }
        else
        {
            ident = Str.New();
            gen.Module.Foundation.WriteTo(ident, "KOVP_%d", uniqueKovpId++);
            CompileStick(gen, kindS, propName, ident);
        }
        Generators.AssignProperties(gen, kindS, propName, ident);
    }

    private static void CompileStick(CodeGeneration gen, InterSymbol kindS, InterSymbol propName, TextStream ident)
    {
        var saved = new StrongBox<SegmentationPos>();
        Generators.BeginArray(gen, ident, null, null, Generators.TableArrayFormat, -1, saved);
        Generators.ArrayEntry(gen, Str.Literal("0"), Generators.TableArrayFormat);
        Generators.ArrayEntry(gen, Str.Literal("0"), Generators.TableArrayFormat);
        foreach (var instS in gen.InstancesInDeclarationOrder)
        {
            if (!TypenameInstruction.IsA(InstanceInstruction.Typename(instS), kindS)) continue;
            var found = false;
            WorkThroughValues(gen, InstanceInstruction.PropertiesList(instS), propName, ref found);
            WorkThroughValues(gen, TypenameInstruction.PropertiesList(kindS), propName, ref found);
            if (!found) Generators.ArrayEntry(gen, Str.Literal("0"), Generators.TableArrayFormat);
        }
        Generators.EndArray(gen, Generators.TableArrayFormat, -1, saved);
    }

    private static void WorkThroughValues(CodeGeneration gen, InterNodeList? PVL, InterSymbol propName, ref bool found)
    {
        foreach (var Y in InterNodeList.Nodes(PVL))
        {
            var pName = PropertyValueInstruction.Property(Y);
            if (pName == propName && !found)
            {
                found = true;
                var pair = PropertyValueInstruction.Value(Y);
                var val = Str.New();
                CodeGen.SelectTemporary(gen, val);
                CodeGen.Pair(gen, Y, pair);
                CodeGen.DeselectTemporary(gen);
                Generators.ArrayEntry(gen, val, Generators.TableArrayFormat);
            }
        }
    }

    private static void DeclareKindsOfObject(CodeGeneration gen)
    {
        foreach (var kindS in gen.KindsInDeclarationOrder)
        {
            if (kindS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym) ||
                IsKindOfObject(gen, kindS))
            {
                var saved = new StrongBox<SegmentationPos>();
                Generators.DeclareKind(gen, kindS, saved);
                Append(gen, kindS);
                DeclarePropertiesOf(gen, TypenameInstruction.PropertiesList(kindS));
                Generators.EndKind(gen, kindS, saved.Value);
            }
        }
    }

    private static void DeclareInstances(CodeGeneration gen)
    {
        foreach (var instS in gen.InstancesInDeclarationOrder)
        {
            var instKind = InstanceInstruction.Typename(instS);
            var N = -1;
            var objectKind = RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym);
            if (objectKind is null || !TypenameInstruction.IsA(instKind, objectKind))
                N = unchecked((int)InterValuePairs.ToNumber(InstanceInstruction.EnumeratedValue(instS)));
            var saved = new StrongBox<SegmentationPos>();
            Generators.DeclareInstance(gen, instS, instKind, N, saved);
            if (TypenameInstruction.IsA(instKind,
                    RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym)))
            {
                Append(gen, instS);
                DeclarePropertiesOf(gen, InstanceInstruction.PropertiesList(instS));
            }
            Generators.EndInstance(gen, instS, instKind, saved.Value);
        }
    }

    /// <summary>Assigns the property values of a kind or instance of object.</summary>
    private static void DeclarePropertiesOf(CodeGeneration gen, InterNodeList? FL)
    {
        foreach (var X in InterNodeList.Nodes(FL))
            Generators.AssignProperty(gen, PropertyValueInstruction.Property(X), PropertyValueInstruction.Value(X), X);
    }

    /// <summary>
    /// Passes raw splat matter, given with <c>Include (- ... -) when defining</c>,
    /// down into the declaration of a kind or instance of object.
    /// </summary>
    public static void Append(CodeGeneration gen, InterSymbol symb)
    {
        var OUT = CodeGen.Current(gen);
        var I = gen.From;
        var S = SymbolAnnotation.GetT(symb, I, SymbolAnnotation.AppendIann);
        if (Str.Len(S) > 0) Vanilla.SplatMatter(gen.Module.Foundation, OUT, I, S);
    }

    // ------------------------------------------------------------------------
    // Utility functions

    /// <summary>The weak ID of a kind, a small integer known at compile time.</summary>
    public static int WeakId(InterSymbol kindS)
    {
        var pack = InterPackage.Container(kindS.DefinitionNode);
        var weakS = Metadata.OptionalSymbol(pack, Str.Literal("^weak_id"));
        var altN = -1;
        if (weakS is not null) altN = InterSymbol.EvaluateToInt(weakS);
        if (altN >= 0) return altN;
        return 0;
    }

    /// <summary>True for a kind such as "thing" or "room", but not "object" itself.</summary>
    public static bool IsKindOfObject(CodeGeneration gen, InterSymbol? kindS)
    {
        var objectKind = RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym);
        if (objectKind is null) return false;
        if (kindS == objectKind) return false;
        if (InterTypes.IsUnchecked(InterTypes.FromTypeName(kindS))) return false;
        return TypenameInstruction.IsA(kindS, objectKind);
    }

    /// <summary>True for a kind which can have properties but is not any sort of object.</summary>
    public static bool ValueKindWithProperties(CodeGeneration gen, InterSymbol kindS)
    {
        if (IsKindOfObject(gen, kindS)) return false;
        if (kindS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym)) return false;
        if (InterTypes.IsUnchecked(InterTypes.FromTypeName(kindS))) return false;
        var FL = TypenameInstruction.PermissionsList(kindS);
        if (!InterNodeList.Empty(FL)) return true;
        foreach (var instS in gen.InstancesInDeclarationOrder)
            if (TypenameInstruction.IsA(InstanceInstruction.Typename(instS), kindS) &&
                !InterNodeList.Empty(InstanceInstruction.PermissionsList(instS)))
                return true;
        return false;
    }

    /// <summary>True for a property which might be held by instances which are not objects.</summary>
    public static bool IsPropertyOfValues(CodeGeneration gen, InterSymbol propS)
    {
        var I = gen.From;
        var PL = InterWarehouse.GetNodeList(InterTree.Warehouse(I), PropertyInstruction.PermissionsList(propS));
        if (PL is null) InternalErrorException.Raise("no permissions list", "inter/final-module/Chapter 2/Vanilla Objects.w", 548);
        foreach (var X in InterNodeList.Nodes(PL))
        {
            var ownerS = PermissionInstruction.Owner(X);
            if (ownerS is null) InternalErrorException.Raise("bad owner", "inter/final-module/Chapter 2/Vanilla Objects.w", 552);
            var D = InterSymbol.Definition(ownerS);
            var ownerKindS = Inode.Is(D, InterInstruction.InstanceIst) ? InstanceInstruction.Typename(ownerS) : ownerS;
            if (!IsKindOfObject(gen, ownerKindS)) return true;
        }
        return false;
    }

    public static bool IsEitherOrProperty(InterSymbol propS)
    {
        var type = InterTypes.OfSymbol(propS);
        return InterTypes.ConstructorCode(type) == InterTypes.Int2Itconc;
    }

    /// <summary>An instance's depth in the containment tree (meaningful only in interactive fiction).</summary>
    public static int SpatialDepth(InterSymbol instS)
    {
        var pack = InterSymbol.Package(instS);
        return unchecked((int)Metadata.ReadOptionalNumeric(pack, Str.Literal("^spatial_depth")));
    }
}
