// Ported from Inform 7, inter/final-module: Chapter 5/C Object Model.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using System.Runtime.CompilerServices;
using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Final;

/// <summary>
/// Something which can have properties at run time: a class, an object, or a value
/// property holder (upstream's <c>C_property_owner</c>).
/// </summary>
public sealed class CPropertyOwner
{
    public int Id;
    public bool IsClass;
    public TextStream Name = null!;
    public TextStream Class = null!;
    public readonly List<CPvPair> PropertyValues = [];
    public CPropertyOwner? InitialParent;
    public CPropertyOwner? InitialSibling;
    public CPropertyOwner? InitialChild;
}

/// <summary>
/// A property as the C generator sees it (upstream's <c>C_property</c>). These are
/// created through the object registry, since upstream loops over all of them.
/// </summary>
public sealed class CProperty : Allocated
{
    public TextStream Name = null!;
    public int Id;
    public bool EitherOr;
}

/// <summary>A property value given to an owner (upstream's <c>C_pv_pair</c>).</summary>
public sealed class CPvPair
{
    public CProperty Prop = null!;
    public TextStream Val = null!;
    public bool Inlined;
}

/// <summary>
/// How objects, classes, properties and value property holders are compiled to C
/// (upstream's <c>CObjectModel::</c>).
/// </summary>
public static class CObjectModel
{
    /// <summary>Upstream's <c>MAX_C_OBJECT_TREE_DEPTH</c>.</summary>
    public const int MaxCObjectTreeDepth = 256;

    /// <summary>Upstream's <c>C_generation_object_model_data</c>.</summary>
    public sealed class Data
    {
        public int OwnerIdCount;
        public readonly CPropertyOwner?[] ArrowChain = new CPropertyOwner?[MaxCObjectTreeDepth];
        public int PropertyIdCounter;
        public CPropertyOwner? CurrentOwner;
        public Dict DeclaredProperties = null!;
        public List<CPropertyOwner> DeclaredOwners = [];
        public CPropertyOwner? CompassInstance;
        public CPropertyOwner? DirectionKind;
        public bool ValueRangesNeeded;
        public bool ValuePropertyHoldersNeeded;
        public bool ClassEitherOrPropertiesNotSet;
    }

    public static void Initialise(CodeGenerator gtr)
    {
        gtr.PseudoObject = PseudoObject;
        gtr.DeclareInstance = DeclareInstance;
        gtr.DeclareKind = DeclareKind;

        gtr.DeclareProperty = DeclareProperty;
        gtr.AssignProperty = AssignProperty;
        gtr.AssignProperties = AssignProperties;
    }

    public static void InitialiseData(CodeGeneration gen)
    {
        var d = CTarget.Data(gen).Objdata;
        d.OwnerIdCount = 1;
        d.PropertyIdCounter = 0;
        d.DeclaredProperties = Dictionaries.New(1024, false);
        d.DeclaredOwners = [];
        for (var i = 0; i < 128; i++) d.ArrowChain[i] = null;
        d.CompassInstance = null;
        d.ValueRangesNeeded = false;
        d.ValuePropertyHoldersNeeded = false;
        d.ClassEitherOrPropertiesNotSet = true;
    }

    public static void Begin(CodeGeneration gen)
    {
        InitialiseData(gen);
        DeclareMetaclasses(gen);
    }

    public static void End(CodeGeneration gen)
    {
        WriteI7Initialiser(gen);
        WriteI7InitialiseObjectTree(gen);
        DefineObjectValueRegions(gen);
        CompileOfclassArray(gen);
        CompileGpropFunctions(gen);
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define i7_max_objects I7VAL_STRINGS_BASE\n");
        CTarget.W(gen, OUT, "#define i7_no_property_ids %d\n", CTarget.Data(gen).Objdata.PropertyIdCounter);
        CodeGen.Deselect(gen, saved);
        MakeEnumeratedPropertyArrays(gen);
    }

    /// <summary>
    /// Values from 1 up to <c>I7VAL_STRINGS_BASE</c> are objects and classes; strings
    /// and then functions follow.
    /// </summary>
    public static void DefineObjectValueRegions(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "i7word_t i7_metaclass_of[] = {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "0\n");
        foreach (var co in CTarget.Data(gen).Objdata.DeclaredOwners)
        {
            CTarget.W(gen, OUT, ", ");
            if (co.IsClass) Generators.Mangle(gen, OUT, Str.Literal("Class"));
            else Generators.Mangle(gen, OUT, Str.Literal("Object"));
            CTarget.W(gen, OUT, "\n");
        }
        Streams.Outdent(OUT); CTarget.W(gen, OUT, " };\n");
        var b = CTarget.Data(gen).Objdata.OwnerIdCount;
        CTarget.W(gen, OUT, "#define I7VAL_STRINGS_BASE %d\n", b);
        CTarget.W(gen, OUT, "#define I7VAL_FUNCTIONS_BASE %d\n", b + CLiteralsModel.SizeOfStringArea(gen));
        CodeGen.Deselect(gen, saved);
    }

    public static CPropertyOwner NewOwner(CodeGeneration gen, int id, TextStream? name, TextStream? className,
        bool isClass)
    {
        if (Str.Len(name) == 0) InternalErrorException.Raise("nameless property owner", "inter/final-module/Chapter 5/C Object Model.w", 156);
        var co = new CPropertyOwner
        {
            Id = id,
            Name = Str.Duplicate(name),
            Class = Str.Duplicate(className),
            IsClass = isClass,
            InitialParent = null,
            InitialSibling = null,
            InitialChild = null,
        };
        var d = CTarget.Data(gen).Objdata;
        d.CurrentOwner = co;
        d.DeclaredOwners.Add(co);
        return co;
    }

    public static void CompileOfclassArray(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "i7word_t i7_class_of[] = { 0");
        foreach (var co in CTarget.Data(gen).Objdata.DeclaredOwners)
        {
            CTarget.W(gen, OUT, ", "); Generators.Mangle(gen, OUT, co.Class);
        }
        CTarget.W(gen, OUT, " };\n");
        CodeGen.Deselect(gen, saved);
    }

    public static void WriteI7InitialiseObjectTree(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CInitialiserI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "void i7_initialise_object_tree(i7process_t *proc) {\n"); Streams.Indent(OUT);
        foreach (var co in CTarget.Data(gen).Objdata.DeclaredOwners)
        {
            if (co.InitialParent is not null)
            {
                CTarget.W(gen, OUT, "proc->state.object_tree_parent[");
                Generators.Mangle(gen, OUT, co.Name);
                CTarget.W(gen, OUT, "] = ");
                Generators.Mangle(gen, OUT, co.InitialParent.Name);
                CTarget.W(gen, OUT, ";\n");
            }
            if (co.InitialSibling is not null)
            {
                CTarget.W(gen, OUT, "proc->state.object_tree_sibling[");
                Generators.Mangle(gen, OUT, co.Name);
                CTarget.W(gen, OUT, "] = ");
                Generators.Mangle(gen, OUT, co.InitialSibling.Name);
                CTarget.W(gen, OUT, ";\n");
            }
            if (co.InitialChild is not null)
            {
                CTarget.W(gen, OUT, "proc->state.object_tree_child[");
                Generators.Mangle(gen, OUT, co.Name);
                CTarget.W(gen, OUT, "] = ");
                Generators.Mangle(gen, OUT, co.InitialChild.Name);
                CTarget.W(gen, OUT, ";\n");
            }
        }
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        CodeGen.Deselect(gen, saved);
    }

    public static void DeclareMetaclasses(CodeGeneration gen)
    {
        NewRuntimeClass(gen, Str.Literal("Class"), null, Str.Literal("Class"));
        NewRuntimeClass(gen, Str.Literal("Object"), null, Str.Literal("Class"));
        NewRuntimeClass(gen, Str.Literal("String"), null, Str.Literal("Class"));
        NewRuntimeClass(gen, Str.Literal("Routine"), null, Str.Literal("Class"));
    }

    public static void DeclareKind(CodeGenerator gtr, CodeGeneration gen, InterSymbol kindS,
        StrongBox<SegmentationPos>? saved)
    {
        if (kindS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym) ||
            VanillaObjects.IsKindOfObject(gen, kindS))
        {
            // Declare a C class for this kind
            var className = InterSymbol.Trans(kindS);
            var printedName = Metadata.OptionalTextual(InterPackage.Container(kindS.DefinitionNode),
                Str.Literal("^printed_name"));
            TextStream? superClass = null;
            var superName = TypenameInstruction.Super(kindS);
            if (superName is not null) superClass = InterSymbol.Trans(superName);
            if (Str.Len(superClass) == 0) superClass = Str.Literal("Class");
            NewRuntimeClass(gen, className, printedName, superClass);
        }
        else if (VanillaObjects.ValueKindWithProperties(gen, kindS))
        {
            VphObject(gen, kindS);
        }
    }

    public static void NewRuntimeClass(CodeGeneration gen, TextStream? className, TextStream? printedName,
        TextStream? superClass)
    {
        var id = CTarget.Data(gen).Objdata.OwnerIdCount++;
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define "); Generators.Mangle(gen, OUT, className); CTarget.W(gen, OUT, " %d\n", id);
        CodeGen.Deselect(gen, saved);
        if (printedName is not null)
        {
            var saved2 = CodeGen.Select(gen, CTarget.CKindsSymbolsI7cgs);
            var OUT2 = CodeGen.Current(gen);
            CTarget.W(gen, OUT2, "#define %S %d\n", CTarget.SymbolsHeaderIdentifier(gen, "K", printedName), id);
            CodeGen.Deselect(gen, saved2);
        }
        NewOwner(gen, id, className, superClass, true);
    }

    public static void PseudoObject(CodeGenerator gtr, CodeGeneration gen, TextStream? objName)
    {
        var obj = NewRuntimeObject(gtr, gen, Str.Literal("Object"), objName, -1, false);
        if (Str.Eq(objName, Str.Literal("Compass"))) CTarget.Data(gen).Objdata.CompassInstance = obj;
    }

    public static void VphObject(CodeGeneration gen, InterSymbol kindS)
    {
        var instanceName = Str.New();
        WriteVphIdentifier(gen, instanceName, kindS);
        NewRuntimeObject(null, gen, Str.Literal("Object"), instanceName, -1, false);
    }

    public static void DeclareInstance(CodeGenerator gtr, CodeGeneration gen, InterSymbol instS, InterSymbol? kindS,
        int enumeration, StrongBox<SegmentationPos>? ignoredSaved)
    {
        var printedName = Metadata.OptionalTextual(InterPackage.Container(instS.DefinitionNode),
            Str.Literal("^printed_name"));
        var isEnumerative = false;
        if (kindS == RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.ObjectKindRpsym) ||
            VanillaObjects.IsKindOfObject(gen, kindS))
        {
            // Declare a C object for this instance
            var c = VanillaObjects.SpatialDepth(instS);
            var isDir = TypenameInstruction.IsA(kindS,
                RunningPipelines.GetSymbol(gen.FromStep, RunningPipelines.DirectionKindRpsym));
            var owner = NewRuntimeObject(gtr, gen, InterSymbol.Trans(kindS), InterSymbol.Trans(instS), c, isDir);
            enumeration = owner.Id;
        }
        else
        {
            isEnumerative = true;
            DefineConstantForEnumeration(gen, kindS, instS, enumeration);
        }
        var seg = isEnumerative ? CTarget.CEnumSymbolsI7cgs : CTarget.CInstancesSymbolsI7cgs;
        var saved = CodeGen.Select(gen, seg);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#define %S %d\n", CTarget.SymbolsHeaderIdentifier(gen, "I", printedName), enumeration);
        CodeGen.Deselect(gen, saved);
    }

    public static CPropertyOwner NewRuntimeObject(CodeGenerator? gtr, CodeGeneration gen, TextStream? className,
        TextStream? instanceName, int acount, bool isDir)
    {
        var d = CTarget.Data(gen).Objdata;
        var id = d.OwnerIdCount++;
        var saved = CodeGen.Select(gen, CTarget.CIdsAndMaximaI7cgs);
        var OUT = CodeGen.Current(gen);
        if (Str.Len(instanceName) == 0) InternalErrorException.Raise("nameless instance", "inter/final-module/Chapter 5/C Object Model.w", 405);
        CTarget.W(gen, OUT, "#define "); Generators.Mangle(gen, OUT, instanceName); CTarget.W(gen, OUT, " %d\n", id);
        CodeGen.Deselect(gen, saved);
        var self = NewOwner(gen, id, instanceName, className, false);
        if (acount >= 0)
        {
            // Place this object in the initial object tree
            if (acount >= MaxCObjectTreeDepth) InternalErrorException.Raise("arrows too deep", "inter/final-module/Chapter 5/C Object Model.w", 414);
            CPropertyOwner? par = null;
            self.InitialParent = null;
            if (acount > 0)
            {
                par = d.ArrowChain[acount - 1];
                if (par is null) InternalErrorException.Raise("arrows misaligned", "inter/final-module/Chapter 5/C Object Model.w", 419);
            }
            else if (isDir)
            {
                par = d.CompassInstance;
            }
            if (par is not null)
            {
                if (par.InitialChild is null)
                {
                    par.InitialChild = self;
                }
                else
                {
                    var older = par.InitialChild;
                    while (older is not null && older.InitialSibling is not null) older = older.InitialSibling;
                    older!.InitialSibling = self;
                }
                self.InitialParent = par;
            }
            d.ArrowChain[acount] = self;
            for (var i = acount + 1; i < MaxCObjectTreeDepth; i++) d.ArrowChain[i] = null;
        }
        return self;
    }

    public static CProperty PropertyByName(CodeGeneration gen, TextStream? name, bool eitherOr)
    {
        var d = CTarget.Data(gen).Objdata;
        var D = d.DeclaredProperties;
        CProperty cp;
        if (Dictionaries.Find(D, name) is null)
        {
            cp = gen.Module.Foundation.Memory.Create<CProperty>();
            cp.Name = Str.Duplicate(name);
            cp.EitherOr = eitherOr;
            cp.Id = d.PropertyIdCounter++;
            Dictionaries.Create(D, name);
            Dictionaries.WriteValue(D, name, cp);
        }
        else
        {
            cp = (CProperty)Dictionaries.ReadValue(D, name)!;
        }
        return cp;
    }

    public static CProperty ExistingPropertyByName(CodeGeneration gen, TextStream? name)
    {
        var D = CTarget.Data(gen).Objdata.DeclaredProperties;
        if (Dictionaries.Find(D, name) is null) InternalErrorException.Raise("no such property", "inter/final-module/Chapter 5/C Object Model.w", 471);
        return (CProperty)Dictionaries.ReadValue(D, name)!;
    }

    public static void DeclareProperty(CodeGenerator gtr, CodeGeneration gen, InterSymbol propS, List<InterSymbol> allForms)
    {
        var name = InterSymbol.Trans(propS);
        var eitherOr = VanillaObjects.IsEitherOrProperty(propS);
        var cp = PropertyByName(gen, name, eitherOr);
        var innerName = VanillaObjects.InnerPropertyName(gen, propS);

        // Define the property name as a constant
        {
            var saved = CodeGen.Select(gen, CTarget.CPredeclarationsI7cgs);
            var OUT = CodeGen.Current(gen);
            CTarget.W(gen, OUT, "#define ");
            Generators.Mangle(gen, OUT, innerName);
            CTarget.W(gen, OUT, " %d\n", cp.Id);
            CodeGen.Deselect(gen, saved);
        }
        // Write the property metadata array entries
        {
            var val = Str.New();
            CTarget.W(gen, val, "0");
            Generators.ArrayEntry(gen, val, Generators.WordArrayFormat);
            Str.Clear(val);
            Generators.Mangle(gen, val, innerName);
            Generators.ArrayEntry(gen, val, Generators.WordArrayFormat);
        }
        // Make a symbols header constant for the property
        {
            var pname = Metadata.OptionalTextual(InterPackage.Container(propS.DefinitionNode), Str.Literal("^name"));
            if (Str.Len(pname) > 0)
            {
                var A = SymbolAnnotation.GetI(propS, SymbolAnnotation.CArrayAddressIann);
                if (A > 0)
                {
                    var saved = CodeGen.Select(gen, CTarget.CPropertySymbolsI7cgs);
                    var OUT = CodeGen.Current(gen);
                    CTarget.W(gen, OUT, "#define %S %d\n", CTarget.SymbolsHeaderIdentifier(gen, "P", pname), A);
                    CodeGen.Deselect(gen, saved);
                }
            }
        }
    }

    public static void AssignProperty(CodeGenerator gtr, CodeGeneration gen, InterSymbol? propS, InterPair pair,
        InterTreeNode X)
    {
        var inlineThis = false;
        if (InterValuePairs.IsSymbolic(pair))
        {
            var S = InterValuePairs.ToSymbolAt(pair, X);
            if (ConstantInstruction.IsInline(S)) inlineThis = true;
        }
        var val = Str.New();
        CodeGen.SelectTemporary(gen, val);
        CodeGen.Pair(gen, X, pair);
        CodeGen.DeselectTemporary(gen);
        var owner = CTarget.Data(gen).Objdata.CurrentOwner!;
        var prop = ExistingPropertyByName(gen, InterSymbol.Trans(propS));
        AssignOneProp(gen, owner, prop, val, inlineThis);
    }

    public static void AssignProperties(CodeGenerator gtr, CodeGeneration gen, InterSymbol kindS, InterSymbol propS,
        TextStream array)
    {
        var mgl = Str.New();
        Generators.Mangle(gen, mgl, array);
        var owner = CTarget.Data(gen).Objdata.CurrentOwner!;
        var prop = ExistingPropertyByName(gen, InterSymbol.Trans(propS));
        AssignOneProp(gen, owner, prop, mgl, false);
    }

    public static void AssignOneProp(CodeGeneration gen, CPropertyOwner owner, CProperty prop, TextStream? val,
        bool inlineThis)
    {
        var pair = new CPvPair
        {
            Prop = prop,
            Val = Str.Duplicate(val),
            Inlined = inlineThis,
        };
        owner.PropertyValues.Add(pair);
    }

    /// <summary>
    /// The initialiser function, which sets up the property values of every owner, with
    /// those of its class and superclasses inherited unless overridden.
    /// </summary>
    public static void WriteI7Initialiser(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CInitialiserI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "void i7_initialiser(i7process_t *proc) {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "for (int id=0; id<i7_max_objects; id++) {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "for (int p=0; p<i7_no_property_ids; p++) {\n"); Streams.Indent(OUT);
        CTarget.W(gen, OUT, "i7_properties[id].address[p] = 0;\n");
        CTarget.W(gen, OUT, "i7_properties[id].len[p] = 0;\n");
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        // Looping over a list which grows if the class Class gains its either-or properties
        var owners = CTarget.Data(gen).Objdata.DeclaredOwners;
        for (var o = 0; o < owners.Count; o++)
        {
            var owner = owners[o];
            var vals = new CPvPair?[1024];
            GatherPropertiesIntoArray(gen, owner, vals);
            for (var i = 0; i < 1024; i++)
            {
                if (vals[i] is not { } pair) continue;
                CTarget.W(gen, OUT, "i7_properties[");
                Generators.Mangle(gen, OUT, owner.Name);
                CTarget.W(gen, OUT, "].address[i7_read_word(proc, ");
                Generators.Mangle(gen, OUT, pair.Prop.Name);
                CTarget.W(gen, OUT, ", 1)] = ");
                if (pair.Inlined)
                {
                    CTarget.W(gen, OUT, "%S;\n", pair.Val);
                }
                else
                {
                    CTarget.W(gen, OUT, "%d; // %S\n", CTarget.Data(gen).Memdata.Himem, pair.Val);
                    CMemoryModel.ArrayEntry(null, gen, pair.Val, Generators.WordArrayFormat);
                }
                CTarget.W(gen, OUT, "i7_properties[");
                Generators.Mangle(gen, OUT, owner.Name);
                CTarget.W(gen, OUT, "].len[i7_read_word(proc, ");
                Generators.Mangle(gen, OUT, pair.Prop.Name);
                CTarget.W(gen, OUT, ", 1)] = ");
                if (pair.Inlined)
                    CTarget.W(gen, OUT, "%S__xt + 1;\n", pair.Val);
                else
                    CTarget.W(gen, OUT, "1;\n");
            }
        }
        Streams.Outdent(OUT); CTarget.W(gen, OUT, "}\n");
        CodeGen.Deselect(gen, saved);
    }

    public static void GatherPropertiesIntoArray(CodeGeneration gen, CPropertyOwner? owner, CPvPair?[] vals)
    {
        var d = CTarget.Data(gen).Objdata;
        CPropertyOwner? super = null;
        foreach (var co in d.DeclaredOwners)
        {
            if (Str.Eq(co.Name, owner!.Class)) { super = co; break; }
        }
        if (Str.Eq(owner!.Name, Str.Literal("Class")))
        {
            // Class has every either-or property, defaulting to false
            if (d.ClassEitherOrPropertiesNotSet)
            {
                d.ClassEitherOrPropertiesNotSet = false;
                foreach (var prop in gen.Module.Foundation.Memory.LoopOver<CProperty>())
                    if (prop.EitherOr)
                        AssignOneProp(gen, owner, prop, Str.Literal("0"), false);
            }
        }
        if (super != owner) GatherPropertiesIntoArray(gen, super, vals);
        foreach (var pair in owner.PropertyValues)
            vals[pair.Prop.Id] = pair;
    }

    public static void DefineConstantForEnumeration(CodeGeneration gen, InterSymbol? kindS, InterSymbol instS,
        int enumeration)
    {
        var val = Str.New();
        CTarget.W(gen, val, "%d", enumeration);
        Generators.DeclareConstant(gen, instS, Generators.RawGdcform, val);
    }

    public static void WriteVphIdentifier(CodeGeneration gen, TextStream? OUT, InterSymbol kindS) =>
        CTarget.W(gen, OUT, "VPH_%d", VanillaObjects.WeakId(kindS));

    public static void MakeEnumeratedPropertyArrays(CodeGeneration gen)
    {
        var d = CTarget.Data(gen).Objdata;
        if (d.ValueRangesNeeded)
        {
            // Make the value ranges array
            CMemoryModel.BeginArray(null, gen, Str.Literal("value_ranges"), null, null, Generators.WordArrayFormat,
                -1, null);
            CMemoryModel.ArrayEntry(null, gen, Str.Literal("0"), Generators.WordArrayFormat);
            var maxWeakId = InterSymbolsTable.UrlToSymbol(gen.From, Str.Literal("/main/synoptic/kinds/BASE_KIND_HWM"));
            if (maxWeakId is not null)
            {
                var M = InterSymbol.EvaluateToInt(maxWeakId);
                for (var w = 1; w < M; w++)
                {
                    var written = false;
                    foreach (var kindS in gen.KindsInDeclarationOrder)
                    {
                        if (VanillaObjects.WeakId(kindS) == w &&
                            VanillaObjects.ValueKindWithProperties(gen, kindS))
                        {
                            written = true;
                            var N = Str.New();
                            CTarget.W(gen, N, "%d", TypenameInstruction.InstanceCount(kindS));
                            CMemoryModel.ArrayEntry(null, gen, N, Generators.WordArrayFormat);
                        }
                    }
                    if (!written) CMemoryModel.ArrayEntry(null, gen, Str.Literal("0"), Generators.WordArrayFormat);
                }
            }
            CMemoryModel.EndArray(null, gen, Generators.WordArrayFormat, -1, null);
        }
        if (d.ValuePropertyHoldersNeeded)
        {
            // Make the value property holders array
            CMemoryModel.BeginArray(null, gen, Str.Literal("value_property_holders"), null, null,
                Generators.WordArrayFormat, -1, null);
            CMemoryModel.ArrayEntry(null, gen, Str.Literal("0"), Generators.WordArrayFormat);
            var maxWeakId = InterSymbolsTable.UrlToSymbol(gen.From, Str.Literal("/main/synoptic/kinds/BASE_KIND_HWM"));
            if (maxWeakId is not null)
            {
                var M = InterSymbol.EvaluateToInt(maxWeakId);
                for (var w = 1; w < M; w++)
                {
                    var written = false;
                    foreach (var kindS in gen.KindsInDeclarationOrder)
                    {
                        if (VanillaObjects.WeakId(kindS) == w &&
                            VanillaObjects.ValueKindWithProperties(gen, kindS))
                        {
                            written = true;
                            var N = Str.New();
                            WriteVphIdentifier(gen, N, kindS);
                            var Mn = Str.New();
                            Generators.Mangle(gen, Mn, N);
                            CMemoryModel.ArrayEntry(null, gen, Mn, Generators.WordArrayFormat);
                        }
                    }
                    if (!written) CMemoryModel.ArrayEntry(null, gen, Str.Literal("0"), Generators.WordArrayFormat);
                }
            }
            CMemoryModel.EndArray(null, gen, Generators.WordArrayFormat, -1, null);
        }
    }

    public static int InvokePrimitive(CodeGeneration gen, uint bip, InterTreeNode P)
    {
        var OUT = CodeGen.Current(gen);
        switch (bip)
        {
            case Primitives.PropertyarrayBip:
                CTarget.W(gen, OUT, "i7_prop_addr(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 3);
                CTarget.W(gen, OUT, ")"); break;
            case Primitives.PropertylengthBip:
                CTarget.W(gen, OUT, "i7_prop_len(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ", "); CTarget.VNode(gen, P, 3);
                CTarget.W(gen, OUT, ")"); break;
            case Primitives.MoveBip:
                CTarget.W(gen, OUT, "i7_move(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", ");
                CTarget.VNode(gen, P, 2); CTarget.W(gen, OUT, ")"); break;
            case Primitives.RemoveBip:
                CTarget.W(gen, OUT, "i7_move(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ", 0)"); break;
            case Primitives.ChildBip:
                CTarget.W(gen, OUT, "i7_child(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.ChildrenBip:
                CTarget.W(gen, OUT, "i7_children(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.ParentBip:
                CTarget.W(gen, OUT, "i7_parent(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.SiblingBip:
                CTarget.W(gen, OUT, "i7_sibling(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            case Primitives.MetaclassBip:
                CTarget.W(gen, OUT, "i7_metaclass(proc, "); CTarget.VNode(gen, P, 1); CTarget.W(gen, OUT, ")"); break;
            default: return CProgramControl.NotApplicable;
        }
        return 0;
    }

    public static void CompileGpropFunctions(CodeGeneration gen)
    {
        var saved = CodeGen.Select(gen, CTarget.CFunctionDeclarationsI7cgs);
        var OUT = CodeGen.Current(gen);
        CTarget.W(gen, OUT, "#ifdef i7_mgl_OBJECT_TY\n");
        CTarget.W(gen, OUT, "int i7_provides_gprop(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {\n");
        CTarget.W(gen, OUT, "    return i7_provides_gprop_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,\n");
        CTarget.W(gen, OUT, "         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
        CTarget.W(gen, OUT, "}\n");
        CTarget.W(gen, OUT, "i7word_t i7_read_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj, i7word_t p) {\n");
        CTarget.W(gen, OUT, "    return i7_read_gprop_value_inner(proc, K, obj, p, i7_mgl_OBJECT_TY,\n");
        CTarget.W(gen, OUT, "         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
        CTarget.W(gen, OUT, "}\n");
        CTarget.W(gen, OUT, "void i7_write_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,\n");
        CTarget.W(gen, OUT, "    i7word_t p, i7word_t val) {\n");
        CTarget.W(gen, OUT, "    i7_write_gprop_value_inner(proc, K, obj, p, val, i7_mgl_OBJECT_TY,\n");
        CTarget.W(gen, OUT, "         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
        CTarget.W(gen, OUT, "}\n");
        CTarget.W(gen, OUT, "void i7_change_gprop_value(i7process_t *proc, i7word_t K, i7word_t obj,\n");
        CTarget.W(gen, OUT, "    i7word_t p, i7word_t val, i7word_t form) {\n");
        CTarget.W(gen, OUT, "    i7_change_gprop_value_inner(proc, K, obj, p, val, form, i7_mgl_OBJECT_TY,\n");
        CTarget.W(gen, OUT, "         i7_mgl_value_ranges, i7_mgl_value_property_holders, i7_mgl_COL_HSIZE);\n");
        CTarget.W(gen, OUT, "}\n");
        CTarget.W(gen, OUT, "#endif\n");
        CodeGen.Deselect(gen, saved);
    }
}
