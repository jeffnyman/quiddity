// Ported from Inform 7, kinds module: Chapter 4/Neptune Files.w and Chapter 4/Macros.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Kinds;

/// <summary>Reading Neptune files of kind constructor commands (upstream's <c>NeptuneFiles::</c>).</summary>
public static class NeptuneFiles
{
    /// <summary>
    /// Reads a Neptune file, one command per line. Each command is given its own copy of
    /// the file position, since commands recorded into macros and star templates keep
    /// their positions for errors found later (upstream keeps a pointer to a position
    /// which no longer exists by then).
    /// </summary>
    public static void Load(KindsModule m, Filename f)
    {
        var cs = m.Syntax.CurrentSentence;
        m.Syntax.CurrentSentence = null;
        TextFiles.Read(m.Foundation, f, false, "unable to read kinds file", true,
            (text, tfp, state) => ReadCommand(m, text, tfp.Clone()), null, m);
        m.Syntax.CurrentSentence = cs;
    }

    /// <summary>
    /// Performs one command of a Neptune file, skipping blank lines and comments. (The
    /// core module also calls this for the Neptune files of kits, through the supervisor.)
    /// </summary>
    public static void ReadCommand(KindsModule m, TextStream command, TextFilePosition? tfp)
    {
        Str.TrimWhiteSpace(command);
        if (Str.GetFirstChar(command) == '!' || Str.GetFirstChar(command) == 0) return; // skip blanks and comments
        var stc = NeptuneSyntax.ParseCommand(m, command, tfp);
        if (stc.Completed) return;
        if (NeptuneMacros.Recording(m)) NeptuneMacros.RecordIntoMacro(m, stc, tfp);
        else if (stc.DefinedFor is not null) KindCommands.Apply(m, stc, stc.DefinedFor);
        else Error(m, command, Str.Literal("kind command describes unspecified kind"), tfp);
    }

    public static void Error(KindsModule m, TextStream? command, TextStream? error, TextFilePosition? tfp)
    {
        var e = Str.New();
        if (tfp is not null)
            m.Foundation.WriteTo(e, "error in Neptune file '%f', line %d ('%S'): %S",
                tfp.TextFileFilename, tfp.LineCount, command, error);
        else
            m.Foundation.WriteTo(e, "error in Neptune command execution: %S", error);
        m.ProblemHandler(KindsModule.NeptuneErrorKindError, null, e, null, null);
    }

    public static void Warning(KindsModule m, TextStream? command, TextStream? error, TextFilePosition? tfp)
    {
        var e = Str.New();
        if (tfp is not null)
            m.Foundation.WriteTo(e, "warning on Neptune file '%f', line %d ('%S'): %S",
                tfp.TextFileFilename, tfp.LineCount, command, error);
        else
            m.Foundation.WriteTo(e, "warning on Neptune command execution: %S", error);
        m.ProblemHandler(KindsModule.NeptuneErrorKindError, null, e, null, null);
    }
}

/// <summary>A named macro of kind commands (upstream's <c>kind_macro_definition</c>).</summary>
public sealed class KindMacroDefinition : Allocated
{
    /// <summary>Including the sharp, for example <c>#UNIT</c>.</summary>
    public TextStream? KindMacroName;

    public int KindMacroLineCount;

    public SingleKindCommand[] KindMacroLine = new SingleKindCommand[NeptuneMacros.MaxKindMacroLength];
}

/// <summary>Neptune's named macros, which are only lists of kind commands (upstream's <c>NeptuneMacros::</c>).</summary>
public static class NeptuneMacros
{
    /// <summary>Upstream's <c>MAX_KIND_MACRO_LENGTH</c>: the maximum number of commands in any one macro.</summary>
    public const int MaxKindMacroLength = 20;

    public static KindMacroDefinition New(KindsModule m, TextStream? name)
    {
        var tmd = m.Foundation.Memory.Create<KindMacroDefinition>();
        tmd.KindMacroLineCount = 0;
        tmd.KindMacroName = Str.Duplicate(name);
        return tmd;
    }

    public static KindMacroDefinition? ParseName(KindsModule m, TextStream? name)
    {
        foreach (var tmd in m.Foundation.Memory.LoopOver<KindMacroDefinition>())
            if (Str.Eq(name, tmd.KindMacroName))
                return tmd;
        return null;
    }

    public static bool Recording(KindsModule m) => m.CurrentKm is not null;

    public static void Begin(KindsModule m, TextStream? name, TextFilePosition? tfp)
    {
        if (ParseName(m, name) is not null)
            NeptuneFiles.Error(m, name, Str.Literal("duplicate definition of kind command macro"), tfp);
        else
            m.CurrentKm = New(m, name);
    }

    public static void RecordIntoMacro(KindsModule m, SingleKindCommand stc, TextFilePosition? tfp)
    {
        var km = m.CurrentKm;
        if (km is null)
            NeptuneFiles.Error(m, null, Str.Literal("kind macro not being recorded"), tfp);
        else if (km.KindMacroLineCount >= MaxKindMacroLength)
            NeptuneFiles.Error(m, km.KindMacroName, Str.Literal("kind macro contains too many lines"), tfp);
        else km.KindMacroLine[km.KindMacroLineCount++] = stc;
    }

    public static void End(KindsModule m, TextFilePosition? tfp)
    {
        if (m.CurrentKm is null)
            NeptuneFiles.Error(m, null, Str.Literal("ended kind macro outside one"), tfp);
        m.CurrentKm = null;
    }

    /// <summary>Despatches the stored commands in sequence to the constructor.</summary>
    public static void PlayBack(KindsModule m, KindMacroDefinition? macro, KindConstructor con, TextFilePosition? tfp)
    {
        var f = m.Foundation;
        if (macro is null) NeptuneFiles.Error(m, null, Str.Literal("no such kind macro to play back"), tfp);
        f.LogIf(m.KindCreationsDA, "Macro %S on %S (%d lines)\n",
            macro!.KindMacroName, con.ExplicitIdentifier, macro.KindMacroLineCount);
        Streams.Indent(f.DebugLog);
        for (var i = 0; i < macro.KindMacroLineCount; i++)
            KindCommands.Apply(m, macro.KindMacroLine[i], con);
        Streams.Outdent(f.DebugLog, f.Errors.HaveOccurred);
        f.LogIf(m.KindCreationsDA, "Macro %S ended\n", macro.KindMacroName);
    }
}
