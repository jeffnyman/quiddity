// Ported from Inform 7, inbuild/supervisor-module: Chapter 6/The Options File.w and
// Chapter 6/Virtual Machine Grammar.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Supervisor;

public sealed partial class SupervisorModule
{
    /// <summary>The words read from the options file, if any (upstream's <c>options_file_wording</c>).</summary>
    internal Wording OptionsFileWording { get; set; } = Wordings.EmptyWording;

    /// <summary>
    /// Hook for the core module: acts on a use option found in the options file at once
    /// (upstream's <c>CompilationSettings::set(R[1], -1, NULL, NULL)</c>, under
    /// <c>#ifdef CORE_MODULE</c>), given the result of <c>&lt;notable-use-option-name&gt;</c>.
    /// </summary>
    public Action<int>? SetUseOptionImmediately { get; set; }
}

/// <summary>The optional file of use options applied to all of a user's projects (upstream's <c>OptionsFile::</c>).</summary>
public static class OptionsFile
{
    /// <summary>Reads the options file, once only.</summary>
    public static void Read(SupervisorModule s, Filename F)
    {
        if (Wordings.Empty(s.OptionsFileWording))
        {
            var feeds = s.Words.Feeds;
            var id = feeds.Begin();
            TextFiles.Read(s.Foundation, F, true, null, false, (line, tfp, state) => ReadHelper(state, line), null, s);
            s.OptionsFileWording = feeds.End(id);
        }
    }

    public static void ReadHelper(SupervisorModule s, TextStream line)
    {
        s.Foundation.WriteTo(line, "\n");
        var W = s.Words.Feeds.FeedText(line);
        s.Words.Preform.ParseNtAgainstWordRange(s.Nonterminals.UseOptionSentenceShape, W);
    }
}

public sealed partial class SupervisorNonterminals
{
    private int UseOptionSentenceShapeC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ImmediateUseC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        switch (r[0])
        {
            case 0:
                x = 0;
                xp = null;
                return Supervisor!.Words.Preform.PreformLookaheadMode ? 1 : 0;
            default: x = r[0]; break;
        }
        return 1;
    }

    private int ImmediateUseTailC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        x = r[0];
        return 1;
    }

    private int ImmediateUseEntryC(ref int x, ref object? xp, int[] r, object?[] rp, Wording[] fw, Wording w)
    {
        var s = Supervisor!;
        switch (r[0])
        {
            case 0:
                // Act on this use option immediately
                if (s.CoreModulePresent) s.SetUseOptionImmediately?.Invoke(r[1]);
                break;
            default: x = r[0]; break;
        }
        return 1;
    }

    // Virtual Machine Grammar

    /// <summary>Matches a version number such as <c>2.7.6</c> or <c>3/990505</c>, held in a <see cref="SemanticVersionNumberHolder"/>.</summary>
    private int VersionNumberM(Wording w, ref int x, ref object? xp)
    {
        var vtext = Str.New();
        Supervisor!.Foundation.WriteTo(vtext, "%W", w);
        var V = VersionNumbers.FromText(vtext);
        if (!VersionNumbers.IsNull(V))
        {
            xp = new SemanticVersionNumberHolder { Version = V };
            return 1;
        }
        return 0;
    }

    /// <summary>Matches any valid description of a virtual machine.</summary>
    private int VirtualMachineM(Wording w, ref int x, ref object? xp)
    {
        var s = Supervisor!;
        var vtext = Str.New();
        s.Foundation.WriteTo(vtext, "%W", w);
        var C = s.Arch.Compatibility.FromText(vtext);
        if (C is not null)
        {
            xp = C;
            return 1;
        }
        return 0;
    }
}
