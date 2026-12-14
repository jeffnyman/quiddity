// Ported from Inform 7, imperative module: Chapter 4/Cinders and Deferrals.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public PcalcPropDeferral? CurrentPdef; // current_pdef
}

public static partial class Cinders
{
    private const string W = "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w";

    public static int NeedsToBeCindered(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, (uint)CoreModule.ConstantNt)) return 0;
        if (Lvalues.IsGlobalVariable(cm, spec) != 0) return 0;
        return 1;
    }

    public static int Count(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef)
    {
        var N = 0;
        for (var atom = prop; atom is not null; atom = atom.Next)
            for (var i = 0; i < atom.Arity; i++)
                N = CountInTerm(cm, ref atom.Terms[i], N);
        return N;
    }

    public static int CountInTerm(CompilerModule cm, ref PcalcTerm pt, int N)
    {
        if (pt.Function is not null) return CountInTerm(cm, ref pt.Function.FnOf, N);
        if (pt.Constant is not null)
            if (NeedsToBeCindered(cm, pt.Constant) != 0)
                N++;
        return N;
    }

    public static int CompileCinderedValues(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef)
    {
        var im = cm.Imperative;
        var saveCurrentPdef = im.CurrentPdef;
        im.CurrentPdef = pdef;
        int N = 0, overflowed = 0;
        for (var atom = prop; atom is not null; atom = atom.Next)
            for (var i = 0; i < atom.Arity; i++)
                N = CompileCinderedValueInTerm(cm, ref atom.Terms[i], N, ref overflowed);
        im.CurrentPdef = saveCurrentPdef;
        if (overflowed != 0)
        {
            cm.Syntax.CurrentSentence = pdef!.DeferredFrom;
            StandardProblems.SentenceProblem(cm.Problems, Task.SyntaxTree(cm),
                new Sigil("PM_CinderOverflow", W, 81),
                "this complicated condition makes use of too many temporary values",
                "and will have to be simplified.");
        }
        return N;
    }

    public static int CompileCinderedValueInTerm(CompilerModule cm, ref PcalcTerm pt, int N, ref int overflowed)
    {
        if (pt.Function is not null)
            return CompileCinderedValueInTerm(cm, ref pt.Function.FnOf, N, ref overflowed);
        if (pt.Constant is not null)
        {
            if (NeedsToBeCindered(cm, pt.Constant) != 0)
            {
                if (N >= ImperativeModule.MaxCindersPerDeferral)
                {
                    overflowed = 1;
                }
                else
                {
                    pt.Cinder = N++;
                    CompileValues.ToCodeVal(cm, pt.Constant);
                    cm.Imperative.CurrentPdef!.CinderKinds[pt.Cinder] = Specifications.ToKind(cm, pt.Constant);
                }
            }
            else
            {
                pt.Cinder = -1;
            }
        }
        return N;
    }

    public static void Declare(CompilerModule cm, PcalcProp? prop, PcalcPropDeferral? pdef)
    {
        var im = cm.Imperative;
        var saveCurrentPdef = im.CurrentPdef;
        im.CurrentPdef = pdef;
        var N = 0;
        for (var atom = prop; atom is not null; atom = atom.Next)
            for (var i = 0; i < atom.Arity; i++)
                N = CindDeclareInTerm(cm, N, ref atom.Terms[i]);
        im.CurrentPdef = saveCurrentPdef;
    }

    public static int CindDeclareInTerm(CompilerModule cm, int N, ref PcalcTerm pt)
    {
        if (pt.Function is not null)
            return CindDeclareInTerm(cm, N, ref pt.Function.FnOf);
        if (pt.Constant is not null && pt.Cinder >= 0)
        {
            var cinderName = Str.New();
            cm.Foundation.WriteTo(cinderName, "const_%d", N++);
            LocalVariables.NewOtherAsSymbol(cm, cinderName);
        }
        return N;
    }

    public static LocalVariable? FindCinderVar(CompilerModule cm, int v)
    {
        var T = Str.New();
        cm.Foundation.WriteTo(T, "const_%d", v);
        return LocalVariables.ByIdentifier(cm, T);
    }

    public static Kind? KindOfTerm(CompilerModule cm, PcalcTerm pt)
    {
        if (pt.Variable >= 0)
        {
            if (pt.TermCheckedAsKind is not null) return pt.TermCheckedAsKind;
            return cm.Kinds.KObject;
        }
        if (pt.Constant is not null)
        {
            if (pt.Cinder >= 0)
            {
                var pdef = cm.Imperative.CurrentPdef;
                if (pdef is null)
                    InternalErrorException.Raise("cindered term outside of deferral", "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w", 160);
                if (pt.Cinder >= ImperativeModule.MaxCindersPerDeferral)
                    InternalErrorException.Raise("cinder out of range", "inform7/imperative-module/Chapter 4/Cinders and Deferrals.w", 162);
                return pdef!.CinderKinds[pt.Cinder];
            }
            if (Specifications.IsPhrasal(cm, pt.Constant) != 0)
                Dash.CheckValue(cm, pt.Constant, null);
            return Specifications.ToKind(cm, pt.Constant);
        }
        if (pt.Function is not null) return cm.Kinds.KObject;
        return null;
    }
}
