// Ported from Inform 7, assertions module: Chapter 5/Imperative Definition Families.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

/// <summary>Upstream's <c>imperative_defn_family</c>.</summary>
public sealed class ImperativeDefnFamily : Allocated
{
    public TextStream? FamilyName;
    public MethodSet? Methods;
    public int CompileLast;
}

public sealed partial class AssertionsModule
{
    public const int IdentifyImpDefnMtid = 75; // IDENTIFY_IMP_DEFN_MTID
    public const int AssessImpDefnMtid = 76; // ASSESS_IMP_DEFN_MTID
    public const int GivenBodyImpDefnMtid = 77; // GIVEN_BODY_IMP_DEFN_MTID
    public const int RegisterImpDefnMtid = 78; // REGISTER_IMP_DEFN_MTID
    public const int ToRcdImpDefnMtid = 79; // TO_RCD_IMP_DEFN_MTID
    public const int AssessmentCompleteImpDefnMtid = 80; // ASSESSMENT_COMPLETE_IMP_DEFN_MTID
    public const int AllowsRuleOnlyPhrasesImpDefnMtid = 81; // ALLOWS_RULE_ONLY_PHRASES_IMP_DEFN_MTID
    public const int AllowsEmptyImpDefnMtid = 82; // ALLOWS_EMPTY_IMP_DEFN_MTID
    public const int AllowsInlineImpDefnMtid = 83; // ALLOWS_INLINE_IMP_DEFN_MTID
    public const int CompileImpDefnMtid = 84; // COMPILE_IMP_DEFN_MTID
    public const int PhrasebookIndexImpDefnMtid = 85; // PHRASEBOOK_INDEX_IMP_DEFN_MTID

    public ImperativeDefnFamily? UnknownIdf; // unknown_idf
}

/// <summary>An imperative definition family's method taking a definition (<c>IDENTIFY</c>, <c>ASSESS</c>, <c>GIVEN_BODY</c>).</summary>
public delegate void ImpDefnMethod(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id);

/// <summary>An imperative definition family's method answering a question about a definition.</summary>
public delegate int ImpDefnIntMethod(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id);

/// <summary>An imperative definition family's method taking no definition (<c>REGISTER</c>, <c>ASSESSMENT_COMPLETE</c>).</summary>
public delegate void ImpFamilyMethod(CompilerModule cm, ImperativeDefnFamily? self);

/// <summary>An imperative definition family's <c>TO_RCD</c> method.</summary>
public delegate void ImpToRcdMethod(CompilerModule cm, ImperativeDefnFamily? self, ImperativeDefn? id, IdRuntimeContextData? rcd);

/// <summary>An imperative definition family's <c>COMPILE</c> method.</summary>
public delegate void ImpCompileMethod(CompilerModule cm, ImperativeDefnFamily? self, ref int totalPhrasesCompiled, int totalPhrasesToCompile);

public static partial class ImperativeDefinitionFamilies
{
    public static void Create(CompilerModule cm)
    {
        cm.Assertions.UnknownIdf = New(cm, Str.Literal("unknown-idf"), 0);
        AdjectivalDefinitionFamily.CreateFamily(cm);
        ToPhraseFamily.CreateFamily(cm);
        RuleFamily.CreateFamily(cm);
    }

    public static ImperativeDefnFamily? New(CompilerModule cm, TextStream? name, int last)
    {
        var family = cm.Foundation.Memory.Create<ImperativeDefnFamily>();
        family.FamilyName = Str.Duplicate(name);
        family.Methods = new MethodSet();
        family.CompileLast = last;
        return family;
    }

    public static void Identify(CompilerModule cm, ImperativeDefn? id)
    {
        id!.Family = cm.Assertions.UnknownIdf;
        foreach (var f in cm.Foundation.Memory.LoopOver<ImperativeDefnFamily>())
            if (id.Family == cm.Assertions.UnknownIdf)
                f.Methods?.VoidCall<ImpDefnMethod>(AssertionsModule.IdentifyImpDefnMtid, m => m(cm, f, id));
    }

    public static void Assess(CompilerModule cm, ImperativeDefn? id)
    {
        var f = id!.Family;
        f?.Methods?.VoidCall<ImpDefnMethod>(AssertionsModule.AssessImpDefnMtid, m => m(cm, f, id));
    }

    public static void GivenBody(CompilerModule cm, ImperativeDefn? id)
    {
        var f = id!.Family;
        f?.Methods?.VoidCall<ImpDefnMethod>(AssertionsModule.GivenBodyImpDefnMtid, m => m(cm, f, id));
    }

    public static void Register(CompilerModule cm, ImperativeDefnFamily? f) =>
        f?.Methods?.VoidCall<ImpFamilyMethod>(AssertionsModule.RegisterImpDefnMtid, m => m(cm, f));

    public static IdRuntimeContextData? ToPhrcd(CompilerModule cm, ImperativeDefn? id)
    {
        cm.Syntax.CurrentSentence = id!.At;
        Frames.MakeCurrent(cm, id.BodyOfDefn!.CompilationData.IdStackFrame);
        var phrcd = RuntimeContextData.New(cm);
        var f = id.Family;
        f?.Methods?.VoidCall<ImpToRcdMethod>(AssertionsModule.ToRcdImpDefnMtid, m => m(cm, f, id, phrcd));
        Frames.RemoveCurrent(cm);
        return phrcd;
    }

    public static void AssessmentComplete(CompilerModule cm, ImperativeDefnFamily? f) =>
        f?.Methods?.VoidCall<ImpFamilyMethod>(AssertionsModule.AssessmentCompleteImpDefnMtid, m => m(cm, f));

    private static int IntCall(CompilerModule cm, ImperativeDefn? id, int mtid)
    {
        var f = id!.Family;
        return f?.Methods?.IntCall<ImpDefnIntMethod>(mtid, m => m(cm, f, id)) ?? 0;
    }

    public static int GoesInRulebooks(CompilerModule cm, ImperativeDefn? id) =>
        IntCall(cm, id, AssertionsModule.AllowsRuleOnlyPhrasesImpDefnMtid);

    public static int AllowsEmpty(CompilerModule cm, ImperativeDefn? id) =>
        IntCall(cm, id, AssertionsModule.AllowsEmptyImpDefnMtid);

    public static int AllowsInline(CompilerModule cm, ImperativeDefn? id) =>
        IntCall(cm, id, AssertionsModule.AllowsInlineImpDefnMtid);

    public static void Compile(CompilerModule cm, ImperativeDefnFamily? f, ref int totalPhrasesCompiled, int totalPhrasesToCompile)
    {
        if (f?.Methods is null) return;
        var compiled = totalPhrasesCompiled;
        f.Methods.VoidCall<ImpCompileMethod>(AssertionsModule.CompileImpDefnMtid,
            m => m(cm, f, ref compiled, totalPhrasesToCompile));
        totalPhrasesCompiled = compiled;
    }

    public static int IncludeInPhrasebookIndex(CompilerModule cm, ImperativeDefn? id) =>
        IntCall(cm, id, AssertionsModule.PhrasebookIndexImpDefnMtid);
}
