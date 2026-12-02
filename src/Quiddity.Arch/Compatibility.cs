// Ported from Inform 7, arch module: Chapter 2/Compatibility.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Arch;

/// <summary>
/// Any subset of the target VMs, expressed as a default plus exceptions (upstream's
/// <c>compatibility_specification</c>).
/// </summary>
public sealed class CompatibilitySpecification
{
    /// <summary>The text it was parsed from, if any.</summary>
    public TextStream? ParsedFrom;

    public bool DefaultAllows;

    public List<TargetVM> Exceptions { get; } = [];
}

/// <summary>Specifications of compatibility with some VMs but not others, such as "for Glulx only".</summary>
public sealed class Compatibility
{
    private readonly ArchModule arch;

    internal Compatibility(ArchModule arch) => this.arch = arch;

    /// <summary>A specification meaning "works with all VMs".</summary>
    public static CompatibilitySpecification All() => new() { ParsedFrom = null, DefaultAllows = true };

    public static void Reverse(CompatibilitySpecification c) => c.DefaultAllows = !c.DefaultAllows;

    /// <summary>Adds an exception, returning true if it was already there.</summary>
    public static bool AddException(CompatibilitySpecification c, TargetVM vm)
    {
        var alreadyThere = false;
        foreach (var x in c.Exceptions)
            if (vm == x)
                alreadyThere = true;
        if (!alreadyThere) c.Exceptions.Add(vm);
        return alreadyThere;
    }

    public void Write(TextStream? output, CompatibilitySpecification? c)
    {
        var f = arch.Foundation;
        if (c is null)
        {
            f.WriteTo(output, "for none");
            return;
        }
        var x = c.Exceptions.Count;
        if (x == 0)
        {
            f.WriteTo(output, c.DefaultAllows ? "for all" : "for none");
        }
        else
        {
            if (c.DefaultAllows) f.WriteTo(output, "not ");
            f.WriteTo(output, "for ");
            var n = 0;
            foreach (var vm in c.Exceptions)
            {
                n++;
                if (n > 1 && n < x) f.WriteTo(output, ", ");
                if (n > 1 && n == x) f.WriteTo(output, " or ");
                arch.TargetVMs.Write(output, vm);
            }
        }
    }

    /// <summary>
    /// Parses text such as "for Glulx only", as used in extension headings. A
    /// syntactically invalid description returns null, printing no error; an empty
    /// one returns the universally valid specification.
    /// </summary>
    public CompatibilitySpecification? FromText(TextStream? text)
    {
        var c = All();
        c.ParsedFrom = Str.Duplicate(text);
        if (Str.Len(text) == 0) return c;
        Reverse(c); // now c works with nothing
        var errorInSyntax = false;

        var mr = new MatchResults();
        var parse = Str.New();
        arch.Foundation.WriteTo(parse, "%S", text);

        // Remove excess space and/or enclosing brackets and lower in case
        Str.TrimWhiteSpace(parse);
        if (Str.GetFirstChar(parse) == '(' && Str.GetLastChar(parse) == ')')
        {
            Str.DeleteFirstCharacter(parse);
            Str.DeleteLastCharacter(parse);
            Str.TrimWhiteSpace(parse);
        }
        for (var i = 0; i < Str.Len(parse); i++)
            Str.PutAt(parse, i, Characters.ToLower(Str.GetAt(parse, i)));

        // Actually parse the description
        var negated = false;
        if (Regexp.Match(mr, parse, "not (%c+)"))
        {
            Reduce();
            Reverse(c);
            negated = true;
        }
        if (Regexp.Match(mr, parse, "for (%c+)"))
            Reduce();
        if (Regexp.Match(mr, parse, "(%c+) only"))
        {
            Reduce();
            if (negated) errorInSyntax = true; // "not for 32d only"
        }
        if (Str.Eq(parse, Str.Literal("all")))
        {
            if (negated) errorInSyntax = true; // "not for all"
            c.DefaultAllows = true;
        }
        else if (Str.Eq(parse, Str.Literal("none")))
        {
            if (negated) errorInSyntax = true; // "not for none"
            c.DefaultAllows = false;
        }
        else if (!ParseSpecifics(c, parse))
        {
            errorInSyntax = true;
        }

        return errorInSyntax ? null : c;

        void Reduce()
        {
            var e = Str.Duplicate(mr.Exp[0]);
            Str.Clear(parse);
            arch.Foundation.WriteTo(parse, "%S", e);
            Str.TrimWhiteSpace(parse);
        }
    }

    /// <summary>The state kept while parsing the specific part of a description.</summary>
    private sealed class CompatParserState(CompatibilitySpecification c)
    {
        public readonly CompatibilitySpecification C = c;
        public TextStream? CurrentFamily;
        public bool VersionAllowed;
        public bool VersionRequired;
        public bool FamilyUsed;
    }

    /// <summary>
    /// Parses the specific part of a description, such as "z-machine versions 5 or 8",
    /// changing <paramref name="c"/> accordingly; returns true if there were no syntax errors.
    /// </summary>
    public bool ParseSpecifics(CompatibilitySpecification c, TextStream text)
    {
        var okay = true;
        var mr = new MatchResults();
        var cps = new CompatParserState(c);

        // Reduce the text to a sequence of tokens
        while (Regexp.Match(mr, text, "(%C+) (%c+)"))
        {
            var comma = false;
            var first = mr.Exp[0];
            if (Str.GetLastChar(first) == ',')
            {
                comma = true;
                Str.DeleteLastCharacter(first);
                Str.TrimWhiteSpace(first);
            }
            var with = ParseDebugging(mr.Exp[1]!);
            okay = okay && ParseToken(cps, first, with);
            if (comma) okay = okay && ParseToken(cps, Str.Literal("or"), with);
            Str.Clear(text);
            Str.Copy(text, mr.Exp[1]);
        }
        if (Str.Len(text) > 0)
            okay = okay && ParseToken(cps, text, null);
        okay = okay && ParseToken(cps, null, null);
        return okay;
    }

    /// <summary>
    /// True if the text begins "with debugging", false if "without debugging", trimming
    /// that away; otherwise null (upstream's <c>NOT_APPLICABLE</c>), leaving it unaltered.
    /// </summary>
    public static bool? ParseDebugging(TextStream t)
    {
        bool? with = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, t, "with debugging,* *(%c*)"))
        {
            var rest = Str.Duplicate(mr.Exp[0]);
            Str.Clear(t);
            Str.Copy(t, rest);
            with = true;
        }
        else if (Regexp.Match(mr, t, "without debugging,* *(%c*)"))
        {
            var rest = Str.Duplicate(mr.Exp[0]);
            Str.Clear(t);
            Str.Copy(t, rest);
            with = false;
        }
        return with;
    }

    private bool ParseToken(CompatParserState cps, TextStream? token, bool? with)
    {
        var vms = arch.TargetVMs.All;
        if (Str.Len(token) == 0)
        {
            // Construe the token as the end-marker
            if (!cps.FamilyUsed && Str.Len(cps.CurrentFamily) > 0)
                foreach (var vm in vms)
                    if (TargetVMs.CompatibleWith(vm, cps.CurrentFamily))
                        AddException(cps.C, vm);
            return true;
        }

        if (cps.VersionAllowed)
        {
            var v = VersionNumbers.FromText(token);
            if (VersionNumbers.IsNull(v))
            {
                if (cps.VersionRequired) return false;
            }
            else
            {
                if (Str.Len(cps.CurrentFamily) == 0) return false;
                // Construe token as a version number
                cps.FamilyUsed = true;
                var seen = false;
                foreach (var vm in vms)
                    if (TargetVMs.CompatibleWith(vm, cps.CurrentFamily))
                    {
                        seen = true;
                        if (VersionNumbers.Eq(vm.Version, v) &&
                            (with is null || TargetVMs.DebugEnabled(vm) == with))
                            AddException(cps.C, vm);
                    }
                cps.VersionRequired = false;
                return seen;
            }
        }

        if (Str.EqInsensitive(token, Str.Literal("or")))
            return with is null;
        if (Str.EqInsensitive(token, Str.Literal("version")) || Str.EqInsensitive(token, Str.Literal("versions")))
        {
            if (with is not null) return false;
            cps.VersionRequired = true;
            cps.VersionAllowed = true;
            return true;
        }

        cps.VersionRequired = false;
        cps.VersionAllowed = false;

        bool? bits = null;
        if (Str.EqInsensitive(token, Str.Literal("16-bit"))) bits = true;
        if (Str.EqInsensitive(token, Str.Literal("z-machine"))) bits = true;
        if (Str.EqInsensitive(token, Str.Literal("32-bit"))) bits = false;
        if (Str.EqInsensitive(token, Str.Literal("glulx"))) bits = false;
        if (bits is not null)
        {
            // Construe token as a bit count
            foreach (var vm in vms)
                if (TargetVMs.Is16Bit(vm) == bits)
                    if (with is null || TargetVMs.DebugEnabled(vm) == with)
                        AddException(cps.C, vm);
            cps.CurrentFamily = null;
            cps.FamilyUsed = false;
            return true;
        }

        if (with is not null)
        {
            // Construe token as a family name subject to debugging
            var seen = false;
            foreach (var vm in vms)
                if (TargetVMs.CompatibleWith(vm, token))
                {
                    seen = true;
                    if (TargetVMs.DebugEnabled(vm) == with)
                        AddException(cps.C, vm);
                }
            cps.CurrentFamily = null;
            cps.FamilyUsed = false;
            return seen;
        }

        // Construe token as a family name
        foreach (var vm in vms)
            if (TargetVMs.CompatibleWith(vm, token))
            {
                cps.CurrentFamily = TargetVMs.Family(vm);
                return true;
            }
        return false;
    }

    public static bool Test(CompatibilitySpecification? c, TargetVM vm)
    {
        if (c is null) return false;
        var decision = c.DefaultAllows;
        foreach (var x in c.Exceptions)
            if (vm == x)
                decision = !decision;
        return decision;
    }

    public static bool TestUniversal(CompatibilitySpecification? c) =>
        c is not null && c.Exceptions.Count == 0 && c.DefaultAllows;

    /// <summary>Whether at least one VM of the given architecture is compatible.</summary>
    public bool TestArchitecture(CompatibilitySpecification? c, InterArchitecture? a)
    {
        foreach (var vm in arch.TargetVMs.All)
            if (Test(c, vm) && TargetVMs.HasArchitecture(vm, a))
                return true;
        return false;
    }
}
