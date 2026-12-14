// Ported from Inform 7, inter/final-module: Chapter 4/Inform 6 Objects.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Arch;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>
/// Declaring Inform 6 objects, classes, attributes and properties (upstream's
/// <c>I6TargetObjects::</c>). Inform 6's own objects, classes, properties and
/// attributes are called VM-objects and so on here, since they do not match the
/// Inform 7 features of similar names.
/// </summary>
public static class I6TargetObjects
{
    /// <summary>How many VM-attributes the Z-machine has to give away to properties not from kits.</summary>
    public const int AttributeSlotsToGiveAway = 9;

    public static void CreateGenerator(CodeGenerator gtr)
    {
        gtr.DeclareProperty = DeclareProperty;
        gtr.DeclareKind = DeclareKind;
        gtr.EndKind = EndKind;
        gtr.DeclareInstance = DeclareInstance;
        gtr.EndInstance = EndInstance;
        gtr.AssignProperty = AssignProperty;
        gtr.AssignProperties = AssignProperties;
        gtr.PseudoObject = PseudoObject;
    }

    // ------------------------------------------------------------------------
    // Property declarations

    /// <summary>
    /// Decides whether a property is stored in a VM-attribute, a declared VM-property
    /// or an undeclared one, declares it, and compiles the two opening words of its
    /// metadata array: 2 or 1 (VM-attribute or VM-property), then which.
    /// </summary>
    public static void DeclareProperty(CodeGenerator gtr, CodeGeneration gen, InterSymbol propS,
        List<InterSymbol> allForms)
    {
        var f = gen.Module.Foundation;
        var innerName = VanillaObjects.InnerPropertyName(gen, propS);

        // Find whether this property has been assimilated from a kit
        var originatedInAKit = false;
        foreach (var p in allForms)
            if (SymbolAnnotation.GetB(p, SymbolAnnotation.AssimilatedIann))
                originatedInAKit = true;

        // Decide whether to store this in a VM-attribute: 0, 1, or 2 for not applicable
        var storeInVMAttribute = 0;
        if (VanillaObjects.IsEitherOrProperty(propS))
        {
            storeInVMAttribute = 2;
            // Any either/or property which can belong to a value instance is ineligible
            foreach (var p in allForms)
                if (VanillaObjects.IsPropertyOfValues(gen, p))
                    storeInVMAttribute = 0;
            // An either/or property coming from a kit must be chosen
            if (originatedInAKit)
                storeInVMAttribute = 1;
            // Otherwise give away attribute slots on a first-come-first-served basis
            if (storeInVMAttribute == 2)
            {
                if (TargetVMs.Is16Bit(gen.ForVM))
                {
                    if (I6Target.Data(gen).DiscretionaryAttributeSlotsUsed++ < AttributeSlotsToGiveAway)
                        storeInVMAttribute = 1;
                    else
                        storeInVMAttribute = 0;
                }
                else
                {
                    storeInVMAttribute = 1;
                }
            }
        }
        if (storeInVMAttribute == 1)
        {
            foreach (var p in allForms)
                InterSymbol.SetFlag(p, InterSymbol.AttributeMarkIsymf);
            I6Target.Data(gen).TotalAttributeSlotsUsed++;
        }
        else if (storeInVMAttribute == 0)
        {
            foreach (var p in allForms)
                InterSymbol.ClearFlag(p, InterSymbol.AttributeMarkIsymf);
            if (VanillaObjects.IsEitherOrProperty(propS))
            {
                foreach (var p in allForms)
                    InterSymbol.SetFlag(p, InterSymbol.AttributePropertyMarkIsymf);
            }
        }
        else
        {
            InternalErrorException.Raise("No decision was taken", "inter/final-module/Chapter 4/Inform 6 Objects.w", 128);
        }

        if (storeInVMAttribute != 0)
        {
            // Declare a VM-attribute to store this in
            var saved = CodeGen.Select(gen, I6Target.AttributesI7cgs);
            f.WriteTo(CodeGen.Current(gen), "Attribute %S;\n", innerName);
            CodeGen.Deselect(gen, saved);
        }
        else if (originatedInAKit)
        {
            // Declare a VM-property to store this in
            var saved = CodeGen.Select(gen, I6Target.PropertiesI7cgs);
            f.WriteTo(CodeGen.Current(gen), "Property %S;\n", innerName);
            CodeGen.Deselect(gen, saved);
        }
        else
        {
            // Store this in an undeclared VM-property, stubbed in case it is never given
            var saved = CodeGen.Select(gen, I6Target.PropertyStubsI7cgs);
            f.WriteTo(CodeGen.Current(gen), "#ifndef %S; Constant %S = 0; #endif;\n",
                innerName, innerName);
            CodeGen.Deselect(gen, saved);
        }

        // Compile the two opening words of the property metadata, by way of a
        // "subterfuge" constant, since not every VM-property name can be an array entry
        {
            I6Target.Data(gen).SubterfugeCount++;
            var saved = CodeGen.Select(gen, I6Target.ConstantsI7cgs);
            f.WriteTo(CodeGen.Current(gen), "Constant subterfuge_%d = %S;\n",
                I6Target.Data(gen).SubterfugeCount, innerName);
            CodeGen.Deselect(gen, saved);

            var val = Str.New();
            f.WriteTo(val, "%d", storeInVMAttribute != 0 ? 2 : 1);
            Generators.ArrayEntry(gen, val, Generators.WordArrayFormat);
            Str.Clear(val);
            f.WriteTo(val, "subterfuge_%d", I6Target.Data(gen).SubterfugeCount);
            Generators.ArrayEntry(gen, val, Generators.WordArrayFormat);
        }
    }

    // ------------------------------------------------------------------------
    // Kinds, instances and property values

    private static bool IsObjectKind(CodeGeneration gen, InterSymbol? kindS) =>
        kindS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym) ||
        VanillaObjects.IsKindOfObject(gen, kindS);

    /// <summary>
    /// A kind of object becomes a VM-class; an enumeration with properties becomes a
    /// VM-object called its value property holder.
    /// </summary>
    public static void DeclareKind(CodeGenerator gtr, CodeGeneration gen, InterSymbol kindS,
        StrongBox<SegmentationPos>? saved)
    {
        var f = gen.Module.Foundation;
        if (IsObjectKind(gen, kindS))
        {
            saved!.Value = CodeGen.Select(gen, I6Target.ClassesI7cgs);
            var className = InterSymbol.Trans(kindS);
            TextStream? superClass = null;
            var superName = TypenameInstruction.Super(kindS);
            if (superName is not null) superClass = InterSymbol.Trans(superName);

            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "Class %S\n", className);
            if (Str.Len(superClass) > 0) f.WriteTo(OUT, "  class %S\n", superClass);
        }
        else if (VanillaObjects.ValueKindWithProperties(gen, kindS))
        {
            var instanceName = Str.New();
            f.WriteTo(instanceName, "VPH_%d", VanillaObjects.WeakId(kindS));
            VMObjectHeader(gen, Str.Literal("Object"), instanceName, null, -1, false, saved!);
        }
    }

    public static void EndKind(CodeGenerator gtr, CodeGeneration gen, InterSymbol kindS, SegmentationPos saved)
    {
        if (IsObjectKind(gen, kindS))
        {
            var OUT = CodeGen.Current(gen);
            gen.Module.Foundation.WriteTo(OUT, ";\n");
            CodeGen.Deselect(gen, saved);
        }
        else if (VanillaObjects.ValueKindWithProperties(gen, kindS))
        {
            VMObjectFooter(gen, saved);
        }
    }

    /// <summary>
    /// An instance of a kind of object becomes a VM-object; an instance of an
    /// enumerated kind becomes a constant equal to its enumeration number.
    /// </summary>
    public static void DeclareInstance(CodeGenerator gtr, CodeGeneration gen, InterSymbol instS, InterSymbol? kindS,
        int enumeration, StrongBox<SegmentationPos>? saved)
    {
        if (IsObjectKind(gen, kindS))
        {
            var c = VanillaObjects.SpatialDepth(instS);
            var isDir = false;
            var KDirection = RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.DirectionKindRpsym);
            if (KDirection is not null) isDir = TypenameInstruction.IsA(kindS, KDirection);
            VMObjectHeader(gen, InterSymbol.Trans(kindS), InterSymbol.Trans(instS), null, c, isDir, saved!);
        }
        else
        {
            var val = Str.New();
            gen.Module.Foundation.WriteTo(val, "%d", enumeration);
            Generators.DeclareConstant(gen, instS, Generators.RawGdcform, val);
        }
    }

    public static void EndInstance(CodeGenerator gtr, CodeGeneration gen, InterSymbol instS, InterSymbol? kindS,
        SegmentationPos saved)
    {
        if (IsObjectKind(gen, kindS))
            VMObjectFooter(gen, saved);
    }

    /// <summary>
    /// The I6 object header: the hardwired short name is left blank, the spatial depth
    /// becomes arrows, and directions are placed in the VM-object <c>Compass</c>.
    /// </summary>
    public static void VMObjectHeader(CodeGeneration gen, TextStream? className, TextStream? instanceName,
        TextStream? printedName, int acount, bool isDir, StrongBox<SegmentationPos> saved)
    {
        var f = gen.Module.Foundation;
        saved.Value = CodeGen.Select(gen, I6Target.ObjectsI7cgs);
        var OUT = CodeGen.Current(gen);
        f.WriteTo(OUT, "%S", className);
        for (var i = 0; i < acount; i++) f.WriteTo(OUT, " ->");
        f.WriteTo(OUT, " %S", instanceName);
        if (isDir) f.WriteTo(OUT, " Compass");
    }

    public static void VMProperty(CodeGeneration gen, InterSymbol? propS, TextStream? val)
    {
        var f = gen.Module.Foundation;
        var OUT = CodeGen.Current(gen);
        var propertyName = VanillaObjects.InnerPropertyName(gen, propS!);
        if (InterSymbol.GetFlag(propS, InterSymbol.AttributeMarkIsymf))
        {
            if (Str.Eq(val, Str.Literal("0"))) f.WriteTo(OUT, "    has ~%S\n", propertyName);
            else f.WriteTo(OUT, "    has %S\n", propertyName);
        }
        else
        {
            f.WriteTo(OUT, "    with %S %S\n", propertyName, val);
        }
    }

    public static void VMObjectFooter(CodeGeneration gen, SegmentationPos saved)
    {
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, ";\n");
        CodeGen.Deselect(gen, saved);
    }

    /// <summary>Pseudo-objects, such as <c>Compass</c> and <c>thedark</c>, become concealed VM-objects.</summary>
    public static void PseudoObject(CodeGenerator gtr, CodeGeneration gen, TextStream? objName)
    {
        var saved = new StrongBox<SegmentationPos>();
        VMObjectHeader(gen, Str.Literal("Object"), objName, null, 0, false, saved);
        var OUT = CodeGen.Current(gen);
        gen.Module.Foundation.WriteTo(OUT, " \"(%S object)\"\n    has concealed\n", objName);
        VMObjectFooter(gen, saved.Value);
    }

    /// <summary>
    /// A property value; one which is a small array marked inline is written with I6's
    /// inline property array syntax, as in <c>with name 'hoochie' 'coochie' 'band'</c>.
    /// </summary>
    public static void AssignProperty(CodeGenerator gtr, CodeGeneration gen, InterSymbol? propS, InterPair pair,
        InterTreeNode X)
    {
        var val = Str.New();
        CodeGen.SelectTemporary(gen, val);
        var inlineThis = false;
        if (InterValuePairs.IsSymbolic(pair))
        {
            var S = InterValuePairs.ToSymbolAt(pair, X);
            if (ConstantInstruction.IsInline(S))
            {
                var P = InterSymbol.Definition(S);
                var OUT = CodeGen.Current(gen);
                for (var i = 0; i < ConstantInstruction.ListLen(P); i++)
                {
                    if (i > 0) gen.Module.Foundation.WriteTo(OUT, " ");
                    CodeGen.Pair(gen, P, ConstantInstruction.ListEntry(P, i));
                }
                inlineThis = true;
            }
        }

        if (!inlineThis) CodeGen.Pair(gen, X, pair);
        CodeGen.DeselectTemporary(gen);
        VMProperty(gen, propS, val);
    }

    /// <summary>Assigns a stick of property values for a property of a value kind.</summary>
    public static void AssignProperties(CodeGenerator gtr, CodeGeneration gen, InterSymbol kindName,
        InterSymbol propS, TextStream array) =>
        VMProperty(gen, propS, array);

    // ------------------------------------------------------------------------
    // A few resources

    public static void EndGeneration(CodeGenerator gtr, CodeGeneration gen)
    {
        var f = gen.Module.Foundation;
        var data = I6Target.Data(gen);
        if (!data.DebugAttributeSeen) // hardly ever happens
        {
            // The I6 veneer expects a DebugAttribute function to exist
            var saved = CodeGen.Select(gen, I6Target.FunctionsI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "[ DebugAttribute a anames str;\n");
            f.WriteTo(OUT, "    print \"<attribute \", a, \">\";\n");
            f.WriteTo(OUT, "];\n");
            CodeGen.Deselect(gen, saved);
        }
        if (data.ValueRangesNeeded) // almost always happens
        {
            // The largest valid enumeration count for each enumerative kind, by weak ID
            var saved = CodeGen.Select(gen, I6Target.ArraysI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "Array value_ranges --> 0");
            var maxWeakId = InterSymbolsTable.UrlToSymbol(gen.From, Str.Literal("/main/synoptic/kinds/BASE_KIND_HWM"));
            if (maxWeakId is not null)
            {
                var M = InterSymbol.EvaluateToInt(maxWeakId);
                for (var w = 1; w < M; w++)
                {
                    var written = false;
                    foreach (var kindName in gen.KindsInDeclarationOrder)
                    {
                        if (VanillaObjects.WeakId(kindName) == w)
                        {
                            if (VanillaObjects.ValueKindWithProperties(gen, kindName))
                            {
                                written = true;
                                f.WriteTo(OUT, " %d", TypenameInstruction.InstanceCount(kindName));
                            }
                        }
                    }
                    if (!written) f.WriteTo(OUT, " 0");
                }
                f.WriteTo(OUT, ";\n");
            }
            CodeGen.Deselect(gen, saved);
        }
        if (data.ValuePropertyHoldersNeeded) // almost always happens
        {
            // The VM-objects which are the value property holders, by weak ID
            var saved = CodeGen.Select(gen, I6Target.ArraysI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "Array value_property_holders --> 0");
            var maxWeakId = InterSymbolsTable.UrlToSymbol(gen.From, Str.Literal("/main/synoptic/kinds/BASE_KIND_HWM"));
            if (maxWeakId is not null)
            {
                var M = InterSymbol.EvaluateToInt(maxWeakId);
                for (var w = 1; w < M; w++)
                {
                    var written = false;
                    foreach (var kindName in gen.KindsInDeclarationOrder)
                    {
                        if (VanillaObjects.WeakId(kindName) == w)
                        {
                            if (VanillaObjects.ValueKindWithProperties(gen, kindName))
                            {
                                written = true;
                                f.WriteTo(OUT, " VPH_%d", w);
                            }
                        }
                    }
                    if (!written) f.WriteTo(OUT, " 0");
                }
                f.WriteTo(OUT, ";\n");
            }
            CodeGen.Deselect(gen, saved);
        }
        if (!TargetVMs.Is16Bit(gen.ForVM))
        {
            // On Glulx, room for the attributes: 8 per byte, in 3 mod 4 bytes
            var N = data.TotalAttributeSlotsUsed;
            if (N < 48) N = 48;
            var bytes = N / 8;
            if (N % 8 != 0) bytes++;
            while (bytes % 4 != 3) bytes++;
            var saved = CodeGen.Select(gen, I6Target.ICLDirectivesI7cgs);
            var OUT = CodeGen.Current(gen);
            f.WriteTo(OUT, "!%% $NUM_ATTR_BYTES=%d\n", bytes);
            CodeGen.Deselect(gen, saved);
        }
    }
}
