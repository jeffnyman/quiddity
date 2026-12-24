// Ported from Inform 7, arch module: Chapter 2/Target Virtual Machines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Arch;

/// <summary>
/// A choice of both Inter architecture and a format for final code generation,
/// such as "16-bit with debugging, generated to Inform 6" (upstream's <c>target_vm</c>).
/// </summary>
public sealed class TargetVM
{
    /// <summary>The number of target VMs created before this one.</summary>
    public int AllocationId { get; init; }

    /// <summary>Such as <c>32d</c>.</summary>
    public required InterArchitecture Architecture { get; init; }

    /// <summary>Such as <c>3.1.2</c>.</summary>
    public SemanticVersionNumber Version;

    /// <summary>Such as <c>i6</c>.</summary>
    public required TextStream TranspiledExtension { get; init; }

    /// <summary>Such as <c>z8</c>.</summary>
    public required TextStream VMUnblorbedExtension { get; init; }

    /// <summary>The extension when blorbed up.</summary>
    public required TextStream VMBlorbedExtension { get; init; }

    /// <summary>Filename of the image for the icon used in the index.</summary>
    public required TextStream VMImage { get; init; }

    /// <summary>Such as <c>Parchment</c>.</summary>
    public required TextStream DefaultBrowserInterpreter { get; init; }

    /// <summary>Such as <c>zcode</c>: see the Treaty of Babel.</summary>
    public required TextStream IFictionFormatName { get; init; }

    /// <summary>The transpiler format, such as <c>Inform6</c> or <c>C</c>.</summary>
    public required TextStream TranspilerFamily { get; init; }

    /// <summary>Such as <c>Inform6/32d/v3.1.2</c>.</summary>
    public required TextStream FullFormat { get; init; }

    public bool SupportsFloatingPoint { get; init; }

    /// <summary>The upper limit on local variables per stack frame.</summary>
    public int MaxLocals { get; init; }

    public List<TextStream> FormatOptions { get; } = [];
}

/// <summary>Target virtual machines: the standard set, finding them from text, and their provisions.</summary>
public sealed class TargetVMs
{
    private readonly ArchModule arch;
    // Copied on each addition, so that a thread can read the VMs while another adds one
    // (intest runs its cases in threads sharing one module, and finding a format with
    // options makes a VM)
    private readonly Lock adding = new();
    private TargetVM[] all = [];

    internal TargetVMs(ArchModule arch) => this.arch = arch;

    /// <summary>Every target VM, in creation order (upstream's <c>LOOP_OVER</c>).</summary>
    public IReadOnlyList<TargetVM> All => Volatile.Read(ref all);

    /// <summary>Makes the basic set of target VMs, when the module starts up.</summary>
    internal void Create()
    {
        var a = arch.Architectures;
        // hat tip: Joel Berez and Marc Blank, 1979, and later hands
        Standard(a, "16", "Inform6", "5", "i6", "z5", "zblorb", "Parchment");
        Standard(a, "16d", "Inform6", "5", "i6", "z5", "zblorb", "Parchment");

        Standard(a, "16", "Inform6", "8", "i6", "z8", "zblorb", "Parchment");
        Standard(a, "16d", "Inform6", "8", "i6", "z8", "zblorb", "Parchment");

        // hat tip: Andrew Plotkin, 2000
        Standard(a, "32", "Inform6", "3.1.2", "i6", "ulx", "gblorb", "Quixe");
        Standard(a, "32d", "Inform6", "3.1.2", "i6", "ulx", "gblorb", "Quixe");

        // hat tip: modesty forbids
        foreach (var family in (ReadOnlySpan<string>)["Binary", "Text"])
            foreach (var code in (ReadOnlySpan<string>)["16", "16d", "32", "32d"])
                Standard(a, code, family, "1", "c", "", "", "");

        // C support added September 2021
        Standard(a, "32", "C", "1", "c", "", "", "");
        Standard(a, "32d", "C", "1", "c", "", "", "");

        // Inventory support added March 2022
        foreach (var code in (ReadOnlySpan<string>)["16", "16d", "32", "32d"])
            Standard(a, code, "Inventory", "1", "c", "", "", "");
    }

    private void Standard(Architectures a, string code, string format, string version,
        string trans, string unblorbed, string blorbed, string interpreter) =>
        New(a.FromCodename(Str.Literal(code)), Str.Literal(format),
            VersionNumbers.FromText(Str.Literal(version)), Str.Literal(trans), Str.Literal(unblorbed),
            Str.Literal(blorbed), Str.Literal(interpreter), null);

    public TargetVM New(InterArchitecture? architecture, TextStream format, SemanticVersionNumber v,
        TextStream? trans, TextStream? unblorbed, TextStream? blorbed, TextStream? interpreter,
        List<TextStream>? opts)
    {
        if (architecture is null) throw new InternalErrorException("no such architecture");
        lock (adding) return Add(architecture, format, v, trans, unblorbed, blorbed, interpreter, opts);
    }

    private TargetVM Add(InterArchitecture architecture, TextStream format, SemanticVersionNumber v,
        TextStream? trans, TextStream? unblorbed, TextStream? blorbed, TextStream? interpreter,
        List<TextStream>? opts)
    {
        var f = arch.Foundation;
        var sixteen = Architectures.Is16Bit(architecture);
        TextStream iFiction;
        if (Str.Eq(format, Str.Literal("Inform6")))
        {
            iFiction = sixteen ? Str.Literal("zcode") : Str.Literal("glulx");
        }
        else
        {
            iFiction = Str.New();
            f.WriteTo(iFiction, "Inform+%S", format);
        }
        var vm = new TargetVM
        {
            AllocationId = all.Length,
            Version = v,
            TranspiledExtension = Str.Duplicate(trans),
            VMUnblorbedExtension = Str.Duplicate(unblorbed),
            VMBlorbedExtension = Str.Duplicate(blorbed),
            DefaultBrowserInterpreter = Str.Duplicate(interpreter),
            Architecture = architecture,
            SupportsFloatingPoint = !sixteen,
            MaxLocals = sixteen ? 15 : 256,
            VMImage = sixteen ? Str.Literal("vm_z8.png") : Str.Literal("vm_glulx.png"),
            IFictionFormatName = iFiction,
            TranspilerFamily = Str.Duplicate(format),
            FullFormat = Str.New(),
        };
        f.WriteTo(vm.FullFormat, "%S/%S/v%v", vm.TranspilerFamily, Architectures.ToCodename(vm.Architecture), v);
        if (opts is not null)
            foreach (var opt in opts)
            {
                f.WriteTo(vm.FullFormat, "/%S", opt);
                vm.FormatOptions.Add(opt);
            }
        // Seen by readers only once it's complete
        Volatile.Write(ref all, [.. all, vm]);
        return vm;
    }

    /// <summary>A copy of an existing VM with the given format options, as asked for by <c>-format</c>.</summary>
    public TargetVM NewVariant(TargetVM existing, List<TextStream>? opts) =>
        New(existing.Architecture, existing.TranspilerFamily, existing.Version, existing.TranspiledExtension,
            existing.VMUnblorbedExtension, existing.VMBlorbedExtension, existing.DefaultBrowserInterpreter, opts);

    /// <summary>The longhand form of the VM name, or <c>none</c>.</summary>
    public void Write(TextStream? output, TargetVM? vm)
    {
        if (vm is null) arch.Foundation.WriteTo(output, "none");
        else arch.Foundation.WriteTo(output, "%S", vm.FullFormat);
    }

    public static TextStream GetFullFormatText(TargetVM? vm) => Checked(vm).FullFormat;

    public TargetVM? Find(TextStream? format) => FindWithHint(format, null);

    /// <summary>
    /// Finds the VM described by a <c>-format</c> text such as <c>Inform6/32d</c>. The
    /// <paramref name="debug"/> hint (null for none) chooses between debugging and
    /// non-debugging architectures where the text does not say.
    /// </summary>
    public TargetVM? FindWithHint(TextStream? format, bool? debug)
    {
        if (Str.Len(format) == 0) format = Str.Literal("Inform6");
        TextStream? wantedLanguage = null;
        InterArchitecture? wantedArch = null;
        var wantedVersion = VersionNumbers.Null();
        var wantedOpts = new List<TextStream>();

        // Parse the text supplied into these variables
        var criterion = Str.New();
        for (var i = 0; i < Str.Len(format); i++)
        {
            var c = Str.GetAt(format, i);
            if (c == '/')
            {
                if (Str.Len(criterion) > 0) AcceptCriterion();
                Str.Clear(criterion);
            }
            else
            {
                Streams.PutC(c, criterion);
            }
        }
        if (Str.Len(criterion) > 0) AcceptCriterion();

        if (wantedArch is not null && Architectures.DebugEnabled(wantedArch)) debug = true;

        // Try to find a VM which is a perfect match
        TargetVM? result = null;
        foreach (var vm in All)
            if (Str.EqInsensitive(vm.TranspilerFamily, wantedLanguage) &&
                (wantedArch is null || vm.Architecture == wantedArch) &&
                (debug is null || DebugEnabled(vm) == debug) &&
                VersionsMatch(vm, wantedVersion) &&
                OptionsMatch(vm, wantedOpts))
                result = vm;
        if (result is not null) return result;

        // Try to find a VM which would be a match except for the options
        foreach (var vm in All)
            if (Str.EqInsensitive(vm.TranspilerFamily, wantedLanguage) &&
                (wantedArch is null || vm.Architecture == wantedArch) &&
                (debug is null || DebugEnabled(vm) == debug) &&
                VersionsMatch(vm, wantedVersion))
                result = vm;
        if (result is not null) return NewVariant(result, wantedOpts);

        // Try to find a VM in the now-deprecated old notation
        var fileExtension = Str.New();
        Str.Copy(fileExtension, format);
        if (Str.GetFirstChar(fileExtension) == '.') Str.DeleteFirstCharacter(fileExtension);
        for (var i = 0; i < Str.Len(fileExtension); i++)
            Str.PutAt(fileExtension, i, Characters.ToLower(Str.GetAt(fileExtension, i)));
        foreach (var vm in All)
            // Upstream compares a TRUE/FALSE flag with the hint, so no hint matches nothing.
            if (Str.EqInsensitive(vm.VMUnblorbedExtension, fileExtension) &&
                debug is not null && DebugEnabled(vm) == debug)
                result = vm;
        if (result is not null)
        {
            arch.Foundation.WriteTo(arch.Foundation.StdOut, "(-format=%S is deprecated: try -format=%S/%S instead)\n",
                format, result.TranspilerFamily, Architectures.ToCodename(result.Architecture));
            return result;
        }
        return null;

        void AcceptCriterion()
        {
            if (wantedLanguage is null)
            {
                wantedLanguage = Str.Duplicate(criterion);
                return;
            }
            var a = arch.Architectures.FromCodenameWithHint(criterion, debug);
            if (a is not null)
            {
                wantedArch = a;
            }
            else if ((Str.GetAt(criterion, 0) == 'v' || Str.GetAt(criterion, 0) == 'V') &&
                Characters.IsDigit(Str.GetAt(criterion, 1)))
            {
                Str.DeleteFirstCharacter(criterion);
                wantedVersion = VersionNumbers.FromText(criterion);
            }
            else
            {
                wantedOpts.Add(Str.Duplicate(criterion));
            }
        }
    }

    /// <summary>Semantic version rules: asking for 3.1.0 matches 3.1.2, but not 2.9.3 or 3.2.1.</summary>
    public static bool VersionsMatch(TargetVM vm, SemanticVersionNumber wanted) =>
        VersionNumbers.IsNull(wanted) ||
        VersionNumberRanges.InRange(vm.Version, VersionNumberRanges.CompatibilityRange(wanted));

    /// <summary>True if the VM has exactly the given options, in any order.</summary>
    public static bool OptionsMatch(TargetVM vm, List<TextStream> supplied) =>
        LlOfTextIsSubset(supplied, vm.FormatOptions) && LlOfTextIsSubset(vm.FormatOptions, supplied);

    public static bool LlOfTextIsSubset(List<TextStream> a, List<TextStream> b)
    {
        foreach (var opt in a)
        {
            var found = false;
            foreach (var opt2 in b)
                if (Str.Eq(opt, opt2)) found = true;
            if (!found) return false;
        }
        return true;
    }

    public static bool Is16Bit(TargetVM? vm) => Architectures.Is16Bit(Checked(vm).Architecture);

    public static bool DebugEnabled(TargetVM? vm) => Architectures.DebugEnabled(Checked(vm).Architecture);

    public static bool SupportsFloatingPoint(TargetVM? vm) => Checked(vm).SupportsFloatingPoint;

    public static bool AllowThisManyLocals(TargetVM? vm, int n)
    {
        var v = Checked(vm);
        return !(v.MaxLocals >= 0 && v.MaxLocals < n);
    }

    public static bool HasArchitecture(TargetVM? vm, InterArchitecture? a) => Checked(vm).Architecture == a;

    /// <summary>Whether to issue a given ICL memory setting to the Inform 6 compiler.</summary>
    public static bool AllowMemorySetting(TargetVM? vm, TextStream? setting)
    {
        var v = Checked(vm);
        if (Str.EqInsensitive(setting, Str.Literal("MAX_LOCAL_VARIABLES"))) return v.MaxLocals > 15;
        if (Str.EqInsensitive(setting, Str.Literal("DICT_CHAR_SIZE"))) return !Is16Bit(v);
        if (Str.EqInsensitive(setting, Str.Literal("DICT_WORD_SIZE"))) return !Is16Bit(v);
        return true;
    }

    public static TextStream GetTranspiledExtension(TargetVM? vm) => Checked(vm).TranspiledExtension;

    public static TextStream GetUnblorbedExtension(TargetVM? vm) => Checked(vm).VMUnblorbedExtension;

    public static TextStream GetBlorbedExtension(TargetVM? vm) => Checked(vm).VMBlorbedExtension;

    public static TextStream GetIFictionFormat(TargetVM? vm) => Checked(vm).IFictionFormatName;

    public static InterArchitecture GetArchitecture(TargetVM? vm) => Checked(vm).Architecture;

    public static TextStream GetDefaultInterpreter(TargetVM? vm) => Checked(vm).DefaultBrowserInterpreter;

    public static TextStream Family(TargetVM? vm) => Checked(vm).TranspilerFamily;

    public static bool CompatibleWith(TargetVM vm, TextStream? token) => Str.EqInsensitive(vm.TranspilerFamily, token);

    /// <summary>The special requests made in the format text, for final code generators.</summary>
    public static List<TextStream> OptionList(TargetVM? vm) => Checked(vm).FormatOptions;

    private static TargetVM Checked(TargetVM? vm) => vm ?? throw new InternalErrorException("no VM");
}
