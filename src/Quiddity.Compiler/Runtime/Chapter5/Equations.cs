// Ported from Inform 7, runtime module: Chapter 5/Equations.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using static Quiddity.Compiler.Runtime.RuntimeModule;
using static Quiddity.Building.Primitives;
using static Quiddity.Pipeline.KitHierarchy;

namespace Quiddity.Compiler.Runtime;

/// <summary>Upstream's <c>equation_compilation_data</c>.</summary>
public sealed class EquationCompilationData
{
    public ParseNode? EqnCreatedAt;
    public PackageRequest? EqnPackage;
    public InterName? EqnIname;
}

/// <summary>Compiling equations (upstream's <c>RTEquations::</c>).</summary>
public static partial class RTEquations
{
    public static EquationCompilationData? NewCompilationData(CompilerModule cm, Equation? eqn) =>
        new()
        {
            EqnCreatedAt = cm.Syntax.CurrentSentence,
            EqnPackage = null,
            EqnIname = null,
        };

    public static PackageRequest? Package(CompilerModule cm, Equation? eqn)
    {
        var cd = eqn!.CompilationData;
        cd.EqnPackage ??= Hierarchy.LocalPackageTo(cm, EquationsHap, cd.EqnCreatedAt);
        return cd.EqnPackage;
    }

    public static InterName? Identifier(CompilerModule cm, Equation? eqn)
    {
        var cd = eqn!.CompilationData;
        cd.EqnIname ??= Hierarchy.MakeInameIn(cm, IdentifierFnHl, Package(cm, eqn));
        return cd.EqnIname;
    }

    public static void Compile(CompilerModule cm)
    {
        foreach (var eqn in cm.Foundation.Memory.LoopOver<Equation>())
        {
            var save = ImperativeFunctions.Begin(cm, Identifier(cm, eqn));
            EmitCode.Rfalse(cm);
            ImperativeFunctions.End(cm, save);
            var pack = Package(cm, eqn);
            var mw = Wordings.LastWn(eqn.EquationNoText);
            if (Wordings.LastWn(eqn.EquationNameText) > mw)
                mw = Wordings.LastWn(eqn.EquationNameText);
            if (mw >= 0)
            {
                var NW = Wordings.UpTo(Node.GetText(eqn.EquationCreatedAt), mw);
                Hierarchy.ApplyMetadataFromRawWording(cm, pack, EquationNameMdHl, NW);
                Hierarchy.ApplyMetadataFromNumber(cm, pack, EquationAtMdHl, (uint)Wordings.FirstWn(NW));
            }
            Hierarchy.ApplyMetadataFromRawWording(cm, pack, EquationTextMdHl, eqn.EquationText);
        }
    }
}
