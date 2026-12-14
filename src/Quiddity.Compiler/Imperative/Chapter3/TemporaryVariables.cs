// Ported from Inform 7, imperative module: Chapter 3/Temporary Variables.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

public sealed partial class ImperativeModule
{
    public int FormalParVarsMade; // formal_par_vars_made
    public NonlocalVariable?[] FormalParVar = new NonlocalVariable?[8]; // formal_par_VAR
    public int FormalParBase; // formal_par_base
}

public static partial class TemporaryVariables
{
    public static NonlocalVariable? FromIname(CompilerModule cm, InterName? tempIname, Kind? K)
    {
        var temp = NonlocalVariables.TemporaryGlobalVariable(cm);
        RTVariables.StoreInThisIname(cm, temp, tempIname);
        NonlocalVariables.SetKind(cm, temp, K);
        return temp;
    }

    public static NonlocalVariable? FromExistingVariable(CompilerModule cm, NonlocalVariable? existing, Kind? K)
    {
        var temp = NonlocalVariables.TemporaryGlobalVariable(cm);
        RTVariables.SetNVEFromExisting(cm, temp, existing);
        NonlocalVariables.SetKind(cm, temp, K);
        return temp;
    }

    public static NonlocalVariable? FromNve(CompilerModule cm, NonlocalVariableEmission? nve, Kind? K)
    {
        var temp = NonlocalVariables.TemporaryGlobalVariable(cm);
        RTVariables.SetNVE(cm, temp, nve);
        NonlocalVariables.SetKind(cm, temp, K);
        return temp;
    }

    public static int ClaimFormalParameters(CompilerModule cm, int howMany)
    {
        var im = cm.Imperative;
        im.FormalParBase += howMany;
        if (im.FormalParBase + howMany > 8) InternalErrorException.Raise("overflow on formal parameters", "inform7/imperative-module/Chapter 3/Temporary Variables.w", 41);
        return im.FormalParBase + howMany;
    }

    public static void ReleaseFormalParameters(CompilerModule cm, int howMany)
    {
        var im = cm.Imperative;
        im.FormalParBase -= howMany;
        if (im.FormalParBase < 0) InternalErrorException.Raise("underflow on formal parameters", "inform7/imperative-module/Chapter 3/Temporary Variables.w", 46);
    }

    public static NonlocalVariable? FormalParameter(CompilerModule cm, int i)
    {
        var im = cm.Imperative;
        i += im.FormalParBase;
        if (i >= 8) InternalErrorException.Raise("too many formal parameter variables", "inform7/imperative-module/Chapter 3/Temporary Variables.w", 50);
        if (im.FormalParVarsMade == 0)
        {
            for (int j = 0; j < 8; j++)
            {
                im.FormalParVar[j] = NonlocalVariables.New(cm, Wordings.EmptyWording, cm.Kinds.KObject, null);
                RTVariables.SetHierarchyLocation(cm, im.FormalParVar[j], HlOfFormalParameter(cm, j));
            }
            im.FormalParVarsMade = 1;
        }
        return im.FormalParVar[i];
    }

    public static InterName? InameOfFormalParameter(CompilerModule cm, int n)
    {
        n += cm.Imperative.FormalParBase;
        return Hierarchy.Find(cm, HlOfFormalParameter(cm, n));
    }

    public static int HlOfFormalParameter(CompilerModule cm, int n)
    {
        switch (n)
        {
            case 0: return KitHierarchy.FormalPar0Hl;
            case 1: return KitHierarchy.FormalPar1Hl;
            case 2: return KitHierarchy.FormalPar2Hl;
            case 3: return KitHierarchy.FormalPar3Hl;
            case 4: return KitHierarchy.FormalPar4Hl;
            case 5: return KitHierarchy.FormalPar5Hl;
            case 6: return KitHierarchy.FormalPar6Hl;
            case 7: return KitHierarchy.FormalPar7Hl;
        }
        InternalErrorException.Raise("bad formal par number", "inform7/imperative-module/Chapter 3/Temporary Variables.w", 79);
        return -1;
    }
}
