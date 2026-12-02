// Ported from Inform 7, arch module: Chapter 3/Feature Manager.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Arch;

/// <summary>
/// An optional, named piece of compiler functionality, which can be activated or
/// deactivated (upstream's <c>compiler_feature</c>).
/// </summary>
public sealed class CompilerFeature
{
    /// <summary>The number of features created before this one.</summary>
    public int AllocationId { get; init; }

    public required TextStream TextualName { get; init; }

    public CompilerFeature? ParentFeature { get; init; }

    public Action? ActivationFunction { get; init; }

    public bool Active;

    public bool PermanentlyActive;

    public bool ActivationFunctionRun;
}

/// <summary>Creating, activating or deactivating compiler features.</summary>
public sealed class Features
{
    public const int MaxCompilerFeatures = 32;

    private readonly ArchModule arch;
    private readonly List<CompilerFeature> all = [];
    private bool allowActivationFunctionsToBeRun;

    internal Features(ArchModule arch) => this.arch = arch;

    /// <summary>Every feature, in creation order (upstream's <c>LOOP_OVER</c>).</summary>
    public IReadOnlyList<CompilerFeature> All => all;

    /// <summary>
    /// The activation function of the dialogue feature, which the if module supplies
    /// (upstream's <c>Dialogue::start</c> when <c>IF_MODULE</c> is present). Set it
    /// before <see cref="ActivateCore"/>.
    /// </summary>
    public Action? DialogueStart { get; set; }

    public CompilerFeature? CoreFeature { get; private set; }

    public CompilerFeature? ExperimentalFeature { get; private set; }

    public CompilerFeature? DialogueFeature { get; private set; }

    public CompilerFeature? ConceptsFeature { get; private set; }

    public CompilerFeature New(Action? starter, TextStream? tname, CompilerFeature? set)
    {
        var f = new CompilerFeature
        {
            AllocationId = all.Count,
            TextualName = Str.Duplicate(tname),
            ActivationFunction = starter,
            Active = false,
            ParentFeature = set,
            ActivationFunctionRun = false,
        };
        all.Add(f);
        if (f.AllocationId >= MaxCompilerFeatures)
            throw new InternalErrorException("too many features");
        return f;
    }

    public CompilerFeature? FromName(TextStream? s)
    {
        foreach (var f in all)
            if (Str.EqInsensitive(f.TextualName, s))
                return f;
        return null;
    }

    public static bool IsActive(CompilerFeature f) => f.Active;

    /// <summary>
    /// Lists, comma-separated, the features whose state is <paramref name="state"/>,
    /// leaving out those which are part of <paramref name="except"/> if that is given.
    /// </summary>
    public void List(TextStream? output, bool state, CompilerFeature? except)
    {
        var c = 0;
        foreach (var f in all)
            if (f.Active == state)
                if (except is null || !PartOf(f, except))
                {
                    if (c > 0) arch.Foundation.WriteTo(output, ", ");
                    arch.Foundation.WriteTo(output, "%S", f.TextualName);
                    c++;
                }
    }

    /// <summary>Activates every feature which is permanently active, for supervisor.</summary>
    public void ActivateBareMinimum()
    {
        foreach (var f in all)
            if (f.PermanentlyActive && !f.Active)
                Activate(f);
    }

    public static void MakePermanentlyActive(CompilerFeature? f)
    {
        if (f is null) throw new InternalErrorException("no feature");
        f.PermanentlyActive = true;
    }

    public static bool PartOf(CompilerFeature? f, CompilerFeature? g)
    {
        while (f != g && f is not null) f = f.ParentFeature;
        return f == g;
    }

    /// <summary>Activates a feature and, recursively, its children.</summary>
    public void Activate(CompilerFeature? f)
    {
        if (f is not null && !f.Active)
        {
            f.Active = true;
            RunActivationFunction(f);
            foreach (var g in all)
                if (g.ParentFeature == f)
                    Activate(g);
        }
    }

    /// <summary>Deactivates a feature and its children; false if one is permanently active.</summary>
    public bool Deactivate(CompilerFeature? f)
    {
        if (f is not null && f.Active)
        {
            if (f.PermanentlyActive) return false;
            f.Active = false;
            foreach (var g in all)
                if (g.ParentFeature == f)
                    if (!Deactivate(g))
                        return false;
        }
        return true;
    }

    public void AllowActivationFunctions() => allowActivationFunctionsToBeRun = true;

    public void RunActivationFunctions()
    {
        foreach (var f in all)
            if (f.Active)
                RunActivationFunction(f);
    }

    public void RunActivationFunction(CompilerFeature? f)
    {
        if (allowActivationFunctionsToBeRun && f is not null && !f.ActivationFunctionRun)
        {
            f.ActivationFunctionRun = true;
            f.ActivationFunction?.Invoke();
        }
    }

    /// <summary>Creates the basic features present in all three Inform compiler tools.</summary>
    public void ActivateCore()
    {
        CoreFeature = New(null, Str.Literal("core"), null);
        MakePermanentlyActive(CoreFeature);

        ExperimentalFeature = New(null, Str.Literal("experimental features"), null);
        DialogueFeature = New(DialogueStart, Str.Literal("dialogue"), ExperimentalFeature);
        ConceptsFeature = New(null, Str.Literal("concepts"), DialogueFeature);
    }
}
