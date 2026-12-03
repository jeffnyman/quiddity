// Ported from Inform 7, core module: Chapter 1/Core Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Core;

public sealed partial class CoreModule
{
    public const int TaskQueueDa = 28; // TASK_QUEUE_DA
    public const int InterDa = 29; // INTER_DA
    public const int InformInterDa = 30; // INFORM_INTER_DA

    public CompilerFeature? NamingFeature; // naming_feature
    public CompilerFeature? CountingFeature; // counting_feature
}

public sealed partial class CoreModule
{
    public static void Start(CompilerModule cm)
    {
        var features = cm.Arch.Features;
        features.ActivateCore();
        cm.Core.NamingFeature = features.New(() => Naming.Start(cm), Str.Literal("naming"), features.CoreFeature);
        cm.Core.CountingFeature = features.New(() => InstanceCounting.Start(cm), Str.Literal("instance counting"),
            features.CoreFeature);

        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(TaskQueueDa, "task queue", false, false);
        log.DeclareAspect(InterDa, "inter", false, false);
        log.DeclareAspect(InformInterDa, "inform inter", false, false);

        cm.Foundation.Writers.RegisterWriter('B', (stream, format, data) => Writer(cm, stream, format, data is bool b ? (b ? 1 : 0) : (int)data!));
        CorePreform.SetCoreInternalNTIs(cm);
        CoreSyntax.DeclareAnnotations(cm);
        InternalTests.Begin(cm);
    }

    public static void End(CompilerModule cm)
    {
    }

    /// <summary>
    /// Writes the compiler's version, as the <c>%B</c> escape: its build number if
    /// <paramref name="wn"/> is set, and otherwise its full name.
    /// </summary>
    public static void Writer(CompilerModule cm, TextStream? OUT, string? formatString, int wn)
    {
        if (cm.Foundation.Time.Fixed)
        {
            if (wn != 0) Writers.WriteLiteral(OUT, "9Z99");
            else Writers.WriteLiteral(OUT, "Inform 7.99.99");
        }
        else
        {
            if (wn != 0) Writers.WriteLiteral(OUT, "6Y13");
            else Writers.WriteLiteral(OUT, "Inform 10.2.0");
        }
    }
}

/// <summary>
/// Upstream's <c>_p_(X)</c> in the core module: a problem's sigil, with the <c>.w</c>
/// file and line where upstream writes it.
/// </summary>
internal static class CoreSigil
{
    public static Sigil P(string name, string section, int line) => new(name, "inform7/core-module/" + section, line);
}
