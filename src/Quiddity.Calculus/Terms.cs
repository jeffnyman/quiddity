// Ported from Inform 7, calculus module: Chapter 4/Terms.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Kinds;
using Quiddity.Syntax;
using Quiddity.Words;

namespace Quiddity.Calculus;

/// <summary>
/// A term (upstream's <c>pcalc_term</c>, held by value): a variable, a constant, or a
/// function of another term. Exactly one of <see cref="Variable"/> (0 to 25, or -1),
/// <see cref="Constant"/> and <see cref="Function"/> is used.
/// </summary>
public struct PcalcTerm
{
    /// <summary>0 to 25, or -1 for "not a variable".</summary>
    public int Variable;

    /// <summary>Or null for "not a constant".</summary>
    public ParseNode? Constant;

    /// <summary>Or null for "not a function of another term".</summary>
    public PcalcFunc? Function;

    /// <summary>Used to worry about the scope of Inform 6 local variables; -1 for none.</summary>
    public int Cinder;

    /// <summary>The kind found in type-checking, or null if unchecked.</summary>
    public Kind? TermCheckedAsKind;
}

/// <summary>
/// The usage of a function inside a term (upstream's <c>pcalc_func</c>): <c>f_B(t)</c>, where
/// <c>B</c> is a binary predicate having a function of the other term.
/// </summary>
public sealed class PcalcFunc
{
    public BinaryPredicate? Bp;

    /// <summary>Which term of the predicate this derives from.</summary>
    public int FromTerm;

    /// <summary>The term to which we apply the function.</summary>
    public PcalcTerm FnOf;
}

/// <summary>Upstream's <c>Terms::</c>.</summary>
public static class Terms
{
    /// <summary>The letters for variables 0 to 25 (upstream's <c>pcalc_vars</c>).</summary>
    public const string PcalcVars = "xyzabcdefghijklmnopqrstuvw";

    private static PcalcTerm Blank() => new()
    {
        Variable = -1,
        Constant = null,
        Function = null,
        Cinder = -1, // that is, no cinder
        TermCheckedAsKind = null,
    };

    public static PcalcTerm NewVariable(CalculusModule m, int v)
    {
        var pt = Blank();
        if (v < 0 || v >= 26) m.Foundation.Errors.InternalError("bad variable term created", "services/calculus-module/Chapter 4/Terms.w", 67);
        pt.Variable = v;
        return pt;
    }

    public static PcalcTerm NewConstant(ParseNode? c)
    {
        var pt = Blank();
        pt.Constant = c;
        return pt;
    }

    public static PcalcTerm NewFunction(CalculusModule m, BinaryPredicate? bp, PcalcTerm ptof, int t)
    {
        if (t < 0 || t >= Atoms.MaxAtomArity) m.Foundation.Errors.InternalError("term out of range", "services/calculus-module/Chapter 4/Terms.w", 79);
        var pt = Blank();
        var pf = new PcalcFunc { Bp = bp, FnOf = ptof, FromTerm = t };
        pt.Function = pf;
        return pt;
    }

    public static PcalcTerm Copy(CalculusModule m, PcalcTerm pt)
    {
        if (pt.Constant is not null) pt.Constant = Node.Duplicate(pt.Constant);
        if (pt.Function is not null)
            pt = NewFunction(m, pt.Function.Bp, Copy(m, pt.Function.FnOf), pt.Function.FromTerm);
        return pt;
    }

    /// <summary>A constant C, or a chain of functions at the bottom of which is C.</summary>
    public static ParseNode? ConstantUnderlying(in PcalcTerm t)
    {
        if (t.Constant is not null) return t.Constant;
        if (t.Function is not null) return ConstantUnderlying(t.Function.FnOf);
        return null;
    }

    public static int VariableUnderlying(in PcalcTerm t)
    {
        if (t.Variable >= 0) return t.Variable;
        if (t.Function is not null) return VariableUnderlying(t.Function.FnOf);
        return -1;
    }

    /// <summary>
    /// Converts the adjectival form of an adjective which is also a noun into its noun
    /// form (upstream's <c>Terms::adj_to_noun_conversion</c>, compiled only with the core
    /// module, which supplies <see cref="CalculusModule.AdjToNounConstant"/>).
    /// </summary>
    public static PcalcTerm AdjToNounConversion(CalculusModule m, UnaryPredicate tr)
    {
        var c = m.AdjToNounConstant?.Invoke(tr);
        if (c is not null) return NewConstant(c);
        return NewVariable(m, 0);
    }

    /// <summary>And conversely: with the core module only, otherwise null.</summary>
    public static UnaryPredicate? NounToAdjConversion(CalculusModule m, PcalcTerm pt)
    {
        if (m.CoreModulePresent && m.NounToAdjConversionHook is not null) return m.NounToAdjConversionHook(pt);
        return null;
    }

    public static void Log(CalculusModule m, PcalcTermBox? pt) => Write(m, m.Foundation.DebugLog, pt);

    public static void Write(CalculusModule m, TextStream? output, PcalcTermBox? pt)
    {
        if (pt is null) { m.Foundation.WriteTo(output, "<null-term>"); return; }
        Write(m, output, pt.Term);
    }

    /// <summary>
    /// Writes a term unobtrusively: when a proposition is being logged, we don't much care
    /// about the constant terms, and want to display them concisely.
    /// </summary>
    public static void Write(CalculusModule m, TextStream? output, in PcalcTerm pt)
    {
        var f = m.Foundation;
        if (pt.Constant is not null)
        {
            var c = pt.Constant;
            if (pt.Cinder >= 0) { f.WriteTo(output, "const_%d", pt.Cinder); return; }
            if (Wordings.Nonempty(Node.GetText(c))) { f.WriteTo(output, "'%W'", Node.GetText(c)); return; }
            if (m.CoreModulePresent && m.WriteConstantInstance is not null && m.WriteConstantInstance(output, c)) return;
            Node.LogNode(m.Syntax, output, c);
        }
        else if (pt.Function is not null)
        {
            var bp = pt.Function.Bp;
            var fn = BinaryPredicates.GetTermAsFnOfOther(bp, 1 - pt.Function.FromTerm);
            if (fn is null) f.Errors.InternalError("function of non-functional predicate", "services/calculus-module/Chapter 4/Terms.w", 214);
            Schemas.WriteApplied(m, output, fn, new PcalcTermBox(pt.Function.FnOf));
        }
        else if (pt.Variable >= 0)
        {
            var j = pt.Variable;
            if (j < 26) f.WriteTo(output, "%c", (int)PcalcVars[j]); else f.WriteTo(output, "<bad-var=%d>", j);
        }
        else
        {
            f.WriteTo(output, "<bad-term>");
        }
    }
}

public sealed partial class CalculusModule
{
    /// <summary>
    /// For <see cref="Terms.AdjToNounConversion"/>: the constant (an instance or an either/or
    /// property) which an adjectival predicate can also be read as, or null. Supplied by the
    /// core module.
    /// </summary>
    public Func<UnaryPredicate, ParseNode?>? AdjToNounConstant { get; set; }

    /// <summary>The core module's part of <c>Terms::noun_to_adj_conversion</c>.</summary>
    public Func<PcalcTerm, UnaryPredicate?>? NounToAdjConversionHook { get; set; }

    /// <summary>
    /// The core module's writing of a constant which is an object instance: returns true if
    /// it wrote the instance.
    /// </summary>
    public Func<TextStream?, ParseNode, bool>? WriteConstantInstance { get; set; }
}
