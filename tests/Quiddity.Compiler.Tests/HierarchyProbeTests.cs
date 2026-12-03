using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Compiler.Runtime;
using Quiddity.Foundation;
using Quiddity.Pipeline;

namespace Quiddity.Compiler.Tests;

/// <summary>
/// Makes the calls of <c>Data/runtime/hierarchy-probe.c</c>, a probe compiled against the
/// oracle's <c>inform7</c> split, and compares the output with its transcript
/// (<c>Data/runtime/hierarchy-oracle.txt</c>): every hierarchy location and attachment
/// point which <c>Hierarchy::establish</c> declares, inames and packages made through them,
/// metadata, an array, configuration constants, deprecated use option definitions, the
/// expansion of Inform 6 inclusions, and the resulting tree as textual Inter.
/// </summary>
public sealed class HierarchyProbeTests
{
    private static readonly string DataDir = Path.Combine(AppContext.BaseDirectory, "Data", "runtime");

    [Fact]
    public void MatchesOracle()
    {
        var OUT = Streams.NewInMemory();
        var f = new FoundationModule(OUT, OUT) { PlatformName = "linux" };
        var bytecode = new BytecodeModule(f);
        var building = new BuildingModule(bytecode, null, 66, RuntimeModule.NoDefinedHlValues,
            RuntimeModule.NoDefinedHapValues);
        var cm = new CompilerModule { Foundation = f, Bytecode = bytecode, Building = building };
        var I = Emit.CreateEmissionTree(cm);
        Hierarchy.Establish(cm);

        void Req(LocationRequirement r) =>
            f.WriteTo(OUT, " req{sid=%S exact=%d notyet=%d type=%S encl=%d plug=%d}",
                r.AnySubmodulePackageOfThisIdentity?.SubmoduleName, r.ThisExactPackage is not null ? 1 : 0,
                r.ThisExactPackageNotYetCreated, r.AnyPackageOfThisType, r.AnyEnclosure ? 1 : 0,
                r.MustBePlug ? 1 : 0);
        void Trans(NameTranslation t)
        {
            f.WriteTo(OUT, " trans{to=%S uniq=%d", t.TranslateTo, t.ThenMakeUnique ? 1 : 0);
            if (t.NameGenerator is not null)
                f.WriteTo(OUT, " gen=%d/%S/%S/%S", t.NameGenerator.Ingen, t.NameGenerator.NameStem,
                    t.NameGenerator.DerivedPrefix, t.NameGenerator.DerivedSuffix);
            f.WriteTo(OUT, " derive=%d impose=%d}", t.Derive ? 1 : 0, t.ByImposition ? 1 : 0);
        }

        f.WriteTo(OUT, "== hierarchy locations\n");
        for (var id = 0; id < RuntimeModule.NoDefinedHlValues; id++)
        {
            HierarchyLocation hl;
            try { hl = HierarchyLocations.IdToHL(I, id); }
            catch (InternalErrorException) { f.WriteTo(OUT, "HL %d: undeclared\n", id); continue; }
            f.WriteTo(OUT, "HL %d: %S fn=%S datum=%S ptype=%S", hl.AccessNumber, hl.AccessName,
                hl.FunctionPackageName, hl.DatumPackageName, hl.PackageType);
            Trans(hl.Trans);
            Req(hl.Requirements);
            f.WriteTo(OUT, "\n");
        }
        f.WriteTo(OUT, "== attachment points\n");
        for (var id = 0; id < RuntimeModule.NoDefinedHapValues; id++)
        {
            HierarchyAttachmentPoint hap;
            try { hap = HierarchyLocations.IdToHAP(I, id); }
            catch (InternalErrorException) { f.WriteTo(OUT, "HAP %d: undeclared\n", id); continue; }
            f.WriteTo(OUT, "HAP %d: %S type=%S", hap.HapId, hap.NameStem, hap.Type);
            Req(hap.Requirements);
            f.WriteTo(OUT, "\n");
        }

        f.WriteTo(OUT, "== inames\n");
        int[] ids = [RuntimeModule.I7VersionNumberHl, RuntimeModule.SubmainHl, RuntimeModule.MemoryHeapSizeHl,
            RuntimeModule.SelfHl, RuntimeModule.NullHl, RuntimeModule.MaxPositiveNumberHl, KitHierarchy.NothingHl,
            KitHierarchy.GpropertyHl];
        foreach (var id in ids)
            f.WriteTo(OUT, "find %d: %n\n", id, Hierarchy.Find(cm, id));
        var pack = Hierarchy.CompletionPackage(cm, RuntimeModule.HeadingsHap);
        var hid = Hierarchy.MakeInameIn(cm, RuntimeModule.HeadingIdHl, pack);
        Emit.NumericConstant(cm, hid, 561);
        Hierarchy.ApplyMetadata(cm, pack, RuntimeModule.HeadingTextMdHl, Str.Literal("Source text"));
        Hierarchy.ApplyMetadataFromNumber(cm, pack, RuntimeModule.HeadingLevelMdHl, 0);
        f.WriteTo(OUT, "heading id: %n\n", hid);
        var pack2 = Hierarchy.CompletionPackage(cm, RuntimeModule.DebuggingAspectsHap);
        Hierarchy.ApplyMetadata(cm, pack2, RuntimeModule.DebuggingAspectNameMdHl, Str.Literal("memory usage"));
        Hierarchy.ApplyMetadataFromNumber(cm, pack2, RuntimeModule.DebuggingAspectUsedMdHl, 1);
        var ver = Hierarchy.Find(cm, RuntimeModule.I7VersionNumberHl);
        Emit.TextConstant(cm, ver, Str.Literal("10.2.0"));
        Hierarchy.MakeAvailable(cm, ver);
        var heap = Hierarchy.Find(cm, RuntimeModule.MemoryHeapSizeHl);
        Emit.NumericConstant(cm, heap, 4096);
        Hierarchy.MakeAvailable(cm, heap);
        var nn = Emit.NamedNumericConstantHex(cm, Hierarchy.Find(cm, RuntimeModule.MaxFrameSizeNeededHl), 0x1234);
        Hierarchy.MakeAvailable(cm, nn);

        f.WriteTo(OUT, "== arrays and configuration\n");
        var arr = Hierarchy.Find(cm, RuntimeModule.SubmainHl);
        var arrIname = InterNames.ExplicitlyNamed(Str.Literal("ProbeArray"),
            Hierarchy.CompletionPackage(cm, RuntimeModule.HeadingsHap));
        var save = EmitArrays.BeginUnchecked(cm, arrIname);
        EmitArrays.NumericEntry(cm, 17);
        EmitArrays.InameEntry(cm, null);
        EmitArrays.NullEntry(cm);
        EmitArrays.TextEntry(cm, Str.Literal("hello"));
        EmitArrays.DwordEntry(cm, Str.Literal("xyzzy"));
        EmitArrays.PluralDwordEntry(cm, Str.Literal("frobs"));
        for (var i = 0; i < 40; i++) EmitArrays.NumericEntry(cm, (uint)(i * i));
        EmitArrays.End(cm, save);
        f.WriteTo(OUT, "array: %n (submain %n)\n", arrIname, arr);
        var UO = Str.New();
        RTUseOptions.UoIdentifier(cm, UO, Str.Literal("BasicInformKit"), Str.Literal("MAX_ARRAY"), 0);
        f.WriteTo(OUT, "uo identifier: %S\n", UO);
        RTUseOptions.DefineConfigConstant(cm, UO, 1000);
        f.WriteTo(OUT, "deprecated: %d\n",
            RTUseOptions.HandleDeprecatedDefinition(cm, Str.Literal(" Constant FROB = {N} * 3 ; "), 1, 7));
        f.WriteTo(OUT, "deprecated: %d\n",
            RTUseOptions.HandleDeprecatedDefinition(cm, Str.Literal("Constant GLOB=12;"), 1, 7));
        f.WriteTo(OUT, "deprecated: %d\n",
            RTUseOptions.CheckDeprecatedDefinition(cm, Str.Literal("Global x = 3;")));
        var X = Interventions.ExpandBracketPlus(cm, Str.Literal("[ Fn x; x = (y+1) + {z}; return x; ];"));
        f.WriteTo(OUT, "expanded: %S\n", X);

        f.WriteTo(OUT, "== tree\n");
        TextualInter.Write(OUT, I, null);

        var expected = File.ReadAllText(Path.Combine(DataDir, "hierarchy-oracle.txt"));
        Assert.Equal(expected, OUT.ToString());
    }
}
