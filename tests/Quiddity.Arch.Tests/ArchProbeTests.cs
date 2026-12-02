using System.Text;
using Quiddity.Arch;
using Quiddity.Foundation;

namespace Quiddity.Arch.Tests;

/// <summary>
/// Reproduces, call by call, the oracle probe <c>Data/arch-probe.c</c>, which exercises
/// architectures, target VMs, compatibility specifications and compiler features in
/// the reference build of <c>inter</c> (standard output and standard error together);
/// the transcripts must be identical (<c>Data/arch-oracle.txt</c>).
/// </summary>
public sealed class ArchProbeTests
{
    private static readonly string DataDirectory =
        Path.Combine(GoldenMaster.RepositoryRoot, "tests", "Quiddity.Arch.Tests", "Data");

    private readonly FoundationModule f;
    private readonly ArchModule a;
    private readonly TextStream o;
    private int starts;

    public ArchProbeTests()
    {
        o = Streams.NewInMemory();
        f = new FoundationModule(o, o, new ToolIdentity("inter", "inter", "", "", ""));
        a = new ArchModule(f);
    }

    [Fact]
    public void MatchesOracleTranscript()
    {
        Architectures();
        Vms();
        CompatibilitySection();
        FeaturesSection();
        Finding();
        Vms();

        var expected = Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(DataDirectory, "arch-oracle.txt")));
        var actual = Encoding.UTF8.GetString(Streams.AsUtf8String(o));
        Assert.Equal(expected, actual);
    }

    private static TextStream T(string s) => Str.Literal(s);

    private void Write(string format, params ReadOnlySpan<object?> args) => f.WriteTo(o, format, args);

    private static int B(bool b) => b ? 1 : 0;

    private void ShowTri(bool? x) => Write("%s", x switch { true => "yes", false => "no", null => "n/a" });

    private static readonly bool?[] Hints = [false, true, null];

    private void DumpVm(TargetVM vm)
    {
        Write("%S\tarch=%S\tv=%v\ttrans=%S\tunblorbed=%S\tblorbed=%S\timage=%S\tinterp=%S\tifiction=%S\tfamily=%S\tfloat=%d\tlocals=%d\topts=%d",
            vm.FullFormat, vm.Architecture.Shorthand, vm.Version, vm.TranspiledExtension,
            vm.VMUnblorbedExtension, vm.VMBlorbedExtension, vm.VMImage,
            vm.DefaultBrowserInterpreter, vm.IFictionFormatName, vm.TranspilerFamily,
            B(vm.SupportsFloatingPoint), vm.MaxLocals, vm.FormatOptions.Count);
        foreach (var opt in vm.FormatOptions) Write(" [%S]", opt);
        Write("\t16=%d\tdebug=%d\tfp=%d\tlocals15=%d\tlocals16=%d\tlocals256=%d\tlocals257=%d",
            B(TargetVMs.Is16Bit(vm)), B(TargetVMs.DebugEnabled(vm)), B(TargetVMs.SupportsFloatingPoint(vm)),
            B(TargetVMs.AllowThisManyLocals(vm, 15)), B(TargetVMs.AllowThisManyLocals(vm, 16)),
            B(TargetVMs.AllowThisManyLocals(vm, 256)), B(TargetVMs.AllowThisManyLocals(vm, 257)));
        foreach (var setting in (ReadOnlySpan<string>)["MAX_LOCAL_VARIABLES", "max_local_variables", "DICT_CHAR_SIZE",
            "DICT_WORD_SIZE", "MAX_STATIC_DATA"])
            Write("\t%s=%d", setting, B(TargetVMs.AllowMemorySetting(vm, T(setting))));
        Write("\n");
    }

    private void Architectures()
    {
        Write("== architectures\n");
        foreach (var arch in a.Architectures.All)
        {
            var p = Pathnames.FromText(T("Kits/BasicInformKit"));
            Write("%S\t16=%d\tdebug=%d\t%f\t%f\n", Quiddity.Arch.Architectures.ToCodename(arch),
                B(Quiddity.Arch.Architectures.Is16Bit(arch)), B(Quiddity.Arch.Architectures.DebugEnabled(arch)),
                Quiddity.Arch.Architectures.CanonicalBinary(f, p, arch),
                Quiddity.Arch.Architectures.CanonicalTextual(f, null, arch));
        }
        foreach (var name in (ReadOnlySpan<string>)["16", "16D", "32d", "32", "64", "", "16 ", "d"])
        {
            foreach (var h in Hints)
            {
                var b = a.Architectures.FromCodenameWithHint(T(name), h);
                Write("'%s' hint ", name);
                ShowTri(h);
                Write(": %S\n", b is not null ? b.Shorthand : T("(none)"));
            }
            var c = a.Architectures.FromCodename(T(name));
            Write("'%s': %S\n", name, c is not null ? c.Shorthand : T("(none)"));
        }
    }

    private void Vms()
    {
        Write("== vms\n");
        foreach (var vm in a.TargetVMs.All) DumpVm(vm);
    }

    private void Finding()
    {
        Write("== finding\n");
        string[] formats = ["", "Inform6", "inform6", "Inform6/16", "Inform6/16d", "Inform6/32d",
            "Inform6/32", "Inform6/v8", "Inform6/16/v5", "Inform6/V5", "Inform6/v3", "Inform6/v3.1",
            "Inform6/v3.1.0", "Inform6/v3.2", "Inform6/v2.9.3", "Inform6/16/v3.1.2", "C", "C/32d", "C/16",
            "C/32d/no-halt/stack=240", "C/32d/stack=240/no-halt", "C/32d/no-halt/stack=240",
            "C//32//", "/C/32", "C/32d/v1/x", "C/32d/v2", "Binary", "Text/16d", "Inventory/32",
            "ulx", ".ULX", "z8", "z5", "zblorb", "i6", "Glulx", "C/vx", "C/v", "C/x/v1",
            "Inform6/32/32d", "Inform6/32d/32", "Inform6/16d/opt", "Inform6/16d/opt"];
        foreach (var format in formats)
        {
            foreach (var h in Hints)
            {
                Write("'%s' hint ", format);
                ShowTri(h);
                Write(": ");
                var vm = a.TargetVMs.FindWithHint(T(format), h);
                if (vm is not null) Write("%S (#%d)\n", vm.FullFormat, vm.AllocationId);
                else Write("(none)\n");
            }
            var found = a.TargetVMs.Find(T(format));
            Write("'%s': ", format);
            a.TargetVMs.Write(o, found);
            Write("\n");
        }
        Write("null: ");
        a.TargetVMs.Write(o, null);
        Write("\n");
    }

    private void CompatibilitySection()
    {
        Write("== compatibility\n");
        string[] texts = ["", "for all", "all", "not for all", "for none", "  ( For Glulx Only )  ",
            "(for glulx only)", "for glulx only", "not for glulx", "not for glulx only", "for z-machine",
            "for z-machine version 5", "for z-machine versions 5 or 8", "for z-machine version",
            "for z-machine version 9", "for z-machine version 5, 8", "for z-machine versions 5, 8 or 3",
            "for glulx version 3.1.2", "for glulx version 3", "for glulx version 3.1", "version 5",
            "for 5", "for inform6 version 3.1.2 with debugging", "for inform6 with debugging",
            "for c with debugging", "for c without debugging", "for c, binary",
            "for c or binary without debugging", "for with debugging", "for 16-bit with debugging or",
            "for 32-bit or or 16-bit", "for marzipan", "for c or marzipan", "for z-machine or",
            "for z-machine glulx", "for glulx z-machine", "for z-machine version 8 glulx",
            "for inventory version 1", "for text versions 1", "for text version 1 with debugging",
            "for glulx with debugging, or z-machine", "for 16-bit,", "for 16-bit, 32-bit",
            "for z-machine with debugging version 5", "for z-machine versions 5 or 8 with debugging",
            "for 32-bit without debugging,z-machine", "not", "for", "only", "not none", "for all only",
            "for c version 1 or 2", "for inform6 version 5 or 3.1.2"];
        foreach (var text in texts)
        {
            Write("'%s': ", text);
            var c = a.Compatibility.FromText(T(text));
            a.Compatibility.Write(o, c);
            if (c is not null)
            {
                Write("\n\tparsed=<%S> universal=%d", c.ParsedFrom, B(Compatibility.TestUniversal(c)));
                foreach (var arch in a.Architectures.All)
                    Write(" %S=%d", arch.Shorthand, B(a.Compatibility.TestArchitecture(c, arch)));
                Write("\n\t");
                foreach (var vm in a.TargetVMs.All) Write("%d", B(Compatibility.Test(c, vm)));
            }
            else
            {
                Write(" universal=%d", B(Compatibility.TestUniversal(c)));
            }
            Write("\n");
        }
        var all = Compatibility.All();
        var first = a.TargetVMs.All[0];
        var last = a.TargetVMs.All[^1];
        Write("add %d ", B(Compatibility.AddException(all, first)));
        Write("add %d ", B(Compatibility.AddException(all, last)));
        Write("add %d: ", B(Compatibility.AddException(all, first)));
        a.Compatibility.Write(o, all);
        Compatibility.Reverse(all);
        Write("; reversed: ");
        a.Compatibility.Write(o, all);
        Write("\nnull: ");
        a.Compatibility.Write(o, null);
        Write("\n");
    }

    private void StarterA() => Write("[start a %d]", ++starts);

    private void StarterB() => Write("[start b %d]", ++starts);

    private void ListFeatures(string label)
    {
        var features = a.Features;
        Write("%s: active {", label);
        features.List(o, true, null);
        Write("} inactive {");
        features.List(o, false, null);
        Write("} inactive-not-experimental {");
        features.List(o, false, features.ExperimentalFeature);
        Write("}\n");
    }

    private void FeaturesSection()
    {
        var features = a.Features;
        Write("== features\n");
        features.ActivateCore();
        var ifp = features.New(StarterA, T("interactive fiction"), null);
        var sp = features.New(StarterB, T("spatial"), ifp);
        var map = features.New(null, T("map"), sp);
        var mm = features.New(StarterA, T("multimedia"), null);
        Features.MakePermanentlyActive(sp);
        ListFeatures("start");
        foreach (var feature in features.All)
        {
            Write("%S #%d:", feature.TextualName, feature.AllocationId);
            foreach (var g in features.All) Write("%d", B(Features.PartOf(feature, g)));
            Write(" null=%d\n", B(Features.PartOf(feature, null)));
        }
        foreach (var name in (ReadOnlySpan<string>)["core", "CORE", "Dialogue", "spatial", "nothing", ""])
        {
            var found = features.FromName(T(name));
            Write("'%s': %S\n", name, found is not null ? found.TextualName : T("(none)"));
        }
        features.Activate(ifp);
        Write("\n");
        ListFeatures("activated if");
        Write("deactivate if: %d\n", B(features.Deactivate(ifp)));
        ListFeatures("after");
        Write("deactivate map: %d\n", B(features.Deactivate(map)));
        ListFeatures("after");
        features.ActivateBareMinimum();
        Write("\n");
        ListFeatures("bare minimum");
        features.Activate(features.ExperimentalFeature);
        Write("\n");
        ListFeatures("experimental");
        features.AllowActivationFunctions();
        features.RunActivationFunctions();
        Write("\n");
        features.Activate(mm);
        Write("\n");
        features.RunActivationFunctions();
        Write("\n");
        Write("deactivate core: %d\n", B(features.Deactivate(features.CoreFeature)));
        Write("deactivate experimental: %d\n", B(features.Deactivate(features.ExperimentalFeature)));
        Write("deactivate null: %d\n", B(features.Deactivate(null)));
        ListFeatures("end");
        features.Activate(ifp);
        Write("\n");
        ListFeatures("reactivated");
        foreach (var feature in features.All)
            Write("%S: active=%d permanent=%d run=%d\n", feature.TextualName, B(Features.IsActive(feature)),
                B(feature.PermanentlyActive), B(feature.ActivationFunctionRun));
    }
}
