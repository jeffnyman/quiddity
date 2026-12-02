// Ported from inweb: foundation-test/Sections/Unit Tests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Foundation.Tests;

/// <summary>
/// The unit tests of upstream's <c>foundation-test</c> tool, each writing its
/// results to the foundation's standard output exactly as upstream prints them.
/// </summary>
/// <remarks>
/// Linked lists and LIFO stacks are not ported (the C# port uses
/// <see cref="List{T}"/> and <see cref="Stack{T}"/> in their place), so those two
/// tests exercise the replacements, printing what upstream's versions print.
/// </remarks>
internal sealed class FoundationUnitTests(FoundationModule f)
{
    private TextStream StdOut => f.StdOut;

    /// <summary>Runs the test named by upstream's <c>-test-NAME</c> switch on the given case file.</summary>
    public void Run(string name, byte[] caseFile)
    {
        switch (name)
        {
            case "strings": TestStrings(); break;
            case "regexp": TestRegexp(caseFile); break;
            case "replacement": TestReplacement(caseFile); break;
            case "dictionaries": TestDictionaries(caseFile); break;
            case "lists": TestLinkedLists(); break;
            case "stacks": TestStacks(); break;
            case "semver": TestSemver(); break;
            case "trees": TestTrees(); break;
            case "json": TestJson(caseFile); break;
            default: throw new ArgumentException($"no such foundation test: {name}", nameof(name));
        }
    }

    // ------------------------------------------------------------------------
    // Strings

    private void TestStrings()
    {
        var s = Str.NewFromWideString("Jack and Jill");
        f.Print("Setup: %S\n", s);

        var t = Str.NewFromWideString(" had a great fall");
        f.Print("Plus: %S\n", t);
        Str.Concatenate(s, t);
        f.Print("Concatenation: %S\n", s);

        var bb = Str.NewFromWideString("   banana bread  is fun   ");
        f.Print("Setup statically: <%S>\n", bb);
        Str.TrimWhiteSpace(bb);
        f.Print("Trimmed: <%S>\n", bb);

        Str.Copy(bb, s);
        f.Print("Copied: <%S>\n", bb);

        f.Print("Length: %d\n", Str.Len(bb));

        Str.Put(Str.At(bb, 3), 'Q');
        f.Print("Modified: <%S>\n", bb);

        var a = Str.NewFromWideString("fish");
        var b = Str.NewFromWideString("Fish");

        f.Print("%S eq %S? %d\n", a, b, Str.Eq(a, b));
        f.Print("%S ci-eq %S? %d\n", a, b, Str.EqInsensitive(a, b));
        f.Print("%S ne %S? %d\n", a, b, Str.Ne(a, b));
        f.Print("%S ci-ne %S? %d\n", a, b, Str.NeInsensitive(a, b));
    }

    // ------------------------------------------------------------------------
    // Dictionaries

    private void TestDictionaries(byte[] caseFile)
    {
        var d = Dictionaries.New(2, true);
        Dictionaries.Log(f.Writers, StdOut, d);
        TextFiles.Read(caseFile, false, DictionariesHelper1, null, d);
        Dictionaries.Log(f.Writers, StdOut, d);
        TextFiles.Read(caseFile, false, DictionariesHelper2, null, d);
        Dictionaries.Log(f.Writers, StdOut, d);
    }

    private void DictionariesHelper1(TextStream text, TextFilePosition tfp, Dict d)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, " *")) return;
        if (Regexp.Match(mr, text, "%'(%c*?)%' %'(%c*)%'"))
        {
            if (Dictionaries.Find(d, mr.Exp[0]) is null)
            {
                f.Print("Creating new entry <%S>\n", mr.Exp[0]);
                Dictionaries.CreateText(d, mr.Exp[0]);
                if (Dictionaries.Find(d, mr.Exp[0]) is null) f.Print("Didn't create\n");
            }
            Str.Copy(Dictionaries.GetText(d, mr.Exp[0]), mr.Exp[1]);
            if (!Str.Eq(mr.Exp[1], Dictionaries.GetText(d, mr.Exp[0])))
                f.Print("FAIL: can't read back entry once written\n");
            return;
        }
        throw new InvalidDataException($"test case won't parse at line {tfp.LineCount}");
    }

    private void DictionariesHelper2(TextStream text, TextFilePosition tfp, Dict d)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, " *")) return;
        if (Regexp.Match(mr, text, "%'(%c*?)%' %'(%c*)%'"))
        {
            if (Dictionaries.Find(d, mr.Exp[0]) is null)
            {
                f.Print("Missing %S\n", mr.Exp[0]);
            }
            else
            {
                Dictionaries.Destroy(d, mr.Exp[0]);
                if (Dictionaries.Find(d, mr.Exp[0]) is not null) f.Print("Didn't destroy\n");
            }
            return;
        }
        throw new InvalidDataException($"test case won't parse at line {tfp.LineCount}");
    }

    // ------------------------------------------------------------------------
    // Regular expressions

    private void TestRegexp(byte[] caseFile) =>
        TextFiles.Read(caseFile, false, RegexpHelper, null, 0);

    private void RegexpHelper(TextStream text, TextFilePosition tfp, int state)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, " *")) return;
        if (Regexp.Match(mr, text, "%'(%c*?)%' %'(%c*)%'"))
        {
            var pattern = mr.Exp[1]!.ToString();
            var mr2 = new MatchResults();
            f.Print("Text <%S> pattern <%w>: ", mr.Exp[0], pattern);
            if (Regexp.Match(mr2, mr.Exp[0], pattern))
            {
                f.Print("Match");
                for (var i = 0; i < mr2.NoMatchedTexts; i++) f.Print(" %d=<%S>", i, mr2.Exp[i]);
                f.Print("\n");
            }
            else
            {
                f.Print("No match\n");
            }
            return;
        }
        throw new InvalidDataException($"test case won't parse at line {tfp.LineCount}");
    }

    // ------------------------------------------------------------------------
    // Replacements

    private void TestReplacement(byte[] caseFile) =>
        TextFiles.Read(caseFile, false, ReplacementHelper, null, 0);

    private void ReplacementHelper(TextStream text, TextFilePosition tfp, int state)
    {
        var mr = new MatchResults();
        if (Regexp.Match(mr, text, " *")) return;
        if (Regexp.Match(mr, text, "%'(%c*?)%' %'(%c*?)%' %'(%c*)%'"))
        {
            var pattern = mr.Exp[1]!.ToString();
            var replacement = mr.Exp[2]!.ToString();
            f.Print("Text <%S> pattern <%w> replacement <%w>: ", mr.Exp[0], pattern, replacement);
            var rc = Regexp.Replace(mr.Exp[0], pattern, replacement, Regexp.RepRepeating);
            f.Print("%S (%d replacement%s)\n", mr.Exp[0], rc, rc == 1 ? "" : "s");
            return;
        }
        throw new InvalidDataException($"test case won't parse at line {tfp.LineCount}");
    }

    // ------------------------------------------------------------------------
    // Linked lists, here List<T>

    private void TestLinkedLists()
    {
        var testList = new List<TextStream>();
        f.Print("List (which should be empty) contains:\n");
        foreach (var text in testList) f.Print("%S\n", text);
        for (var i = 1; i < 17; i++)
        {
            var t = Streams.NewInMemory();
            f.WriteTo(t, "S%d", i);
            testList.Add(Str.Duplicate(t));
        }
        f.Print("List contains:\n");
        foreach (var text in testList) f.Print("%S\n", text);
        f.Print("And has length %d\n", testList.Count);
        f.Print("First is: %S\n", testList.Count > 0 ? testList[0] : null);
        f.Print("Last is: %S\n", testList.Count > 0 ? testList[^1] : null);
    }

    // ------------------------------------------------------------------------
    // LIFO stacks, here Stack<T>

    private void TestStacks()
    {
        var testStack = new Stack<TextStream>();
        void Report()
        {
            f.Print("Top of stack is: %S\n", testStack.Count > 0 ? testStack.Peek() : null);
            if (testStack.Count == 0) f.Print("Stack is empty\n");
        }
        Report();
        testStack.Push(Str.Literal("Mercury"));
        Report();
        testStack.Push(Str.Literal("Venus"));
        Report();
        testStack.Pop();
        Report();
        testStack.Push(Str.Literal("Earth"));
        Report();
        testStack.Pop();
        Report();
        testStack.Pop();
        Report();
    }

    // ------------------------------------------------------------------------
    // Semantic versions

    private void TestRange(TextStream output, TextStream text)
    {
        var v = VersionNumbers.FromText(text);
        var r = VersionNumberRanges.CompatibilityRange(v);
        f.WriteTo(output, "Compatibility range of %v  =  ", v);
        VersionNumberRanges.WriteRange(output, r);
        f.WriteTo(output, "\n");
        r = VersionNumberRanges.AtLeastRange(v);
        f.WriteTo(output, "At-least range of %v  =  ", v);
        VersionNumberRanges.WriteRange(output, r);
        f.WriteTo(output, "\n");
        r = VersionNumberRanges.AtMostRange(v);
        f.WriteTo(output, "At-most range of %v  =  ", v);
        VersionNumberRanges.WriteRange(output, r);
        f.WriteTo(output, "\n");
    }

    private static SemverRange RangeOf(SemanticVersionNumber v, int kind) => kind switch
    {
        0 => VersionNumberRanges.CompatibilityRange(v),
        > 0 => VersionNumberRanges.AtLeastRange(v),
        _ => VersionNumberRanges.AtMostRange(v),
    };

    private void TestIntersect(TextStream output, TextStream text1, int r1, TextStream text2, int r2)
    {
        var range1 = RangeOf(VersionNumbers.FromText(text1), r1);
        var range2 = RangeOf(VersionNumbers.FromText(text2), r2);
        VersionNumberRanges.WriteRange(output, range1);
        f.WriteTo(output, " intersect ");
        VersionNumberRanges.WriteRange(output, range2);
        f.WriteTo(output, " = ");
        var changed = VersionNumberRanges.IntersectRange(range1, range2);
        VersionNumberRanges.WriteRange(output, range1);
        if (changed) f.WriteTo(output, " -- changed");
        f.WriteTo(output, "\n");
    }

    private void TestReadWrite(TextStream output, TextStream text)
    {
        var v = VersionNumbers.FromText(text);
        f.WriteTo(output, "'%S'   -->   %v\n", text, v);
    }

    private void TestPrecedence(TextStream output, TextStream text1, TextStream text2)
    {
        var v1 = VersionNumbers.FromText(text1);
        var v2 = VersionNumbers.FromText(text2);
        var gt = VersionNumbers.Gt(v1, v2);
        var eq = VersionNumbers.Eq(v1, v2);
        var lt = VersionNumbers.Lt(v1, v2);
        if (lt) f.WriteTo(output, "%v  <  %v", v1, v2);
        if (eq) f.WriteTo(output, "%v  =  %v", v1, v2);
        if (gt) f.WriteTo(output, "%v  >  %v", v1, v2);
        f.WriteTo(output, "\n");
    }

    private void TestSemver()
    {
        static TextStream I(string s) => Str.Literal(s);
        foreach (var v in new[]
        {
            "1", "1.2", "1.2.3", "71.0.45672", "1.2.3.4", "9/861022", "9/86102", "9/8610223",
            "9/861022.2", "9/861022/2", "1.2.3-alpha.0.x45.1789", "1+lobster", "1.2+lobster",
            "1.2.3+lobster", "1.2.3-beta.2+shellfish",
        })
            TestReadWrite(StdOut, I(v));

        f.Print("\n");
        TestPrecedence(StdOut, I("3"), I("5"));
        TestPrecedence(StdOut, I("3"), I("3"));
        TestPrecedence(StdOut, I("3"), I("3.0"));
        TestPrecedence(StdOut, I("3"), I("3.0.0"));
        TestPrecedence(StdOut, I("3.1.41"), I("3.1.5"));
        TestPrecedence(StdOut, I("3.1.41"), I("3.2.5"));
        TestPrecedence(StdOut, I("3.1.41"), I("3.1.41+arm64"));
        TestPrecedence(StdOut, I("3.1.41"), I("3.1.41-pre.0.1"));
        TestPrecedence(StdOut, I("3.1.41-alpha.72"), I("3.1.41-alpha.8"));
        TestPrecedence(StdOut, I("3.1.41-alpha.72a"), I("3.1.41-alpha.8a"));
        TestPrecedence(StdOut, I("3.1.41-alpha.72"), I("3.1.41-beta.72"));
        TestPrecedence(StdOut, I("3.1.41-alpha.72"), I("3.1.41-alpha.72.zeta"));
        TestPrecedence(StdOut, I("1.2.3+lobster.54"), I("1.2.3+lobster.100"));

        f.Print("\n");
        TestRange(StdOut, I("6.4.2-kappa.17"));

        f.Print("\n");
        TestIntersect(StdOut, I("6.4.2-kappa.17"), 0, I("3.5.5"), 0);
        TestIntersect(StdOut, I("6.4.2-kappa.17"), 0, I("6.9.1"), 0);
        TestIntersect(StdOut, I("6.9.1"), 0, I("6.4.2-kappa.17"), 0);
        TestIntersect(StdOut, I("6.4.2"), 1, I("3.5.5"), 1);
        TestIntersect(StdOut, I("6.4.2"), 1, I("3.5.5"), -1);
        TestIntersect(StdOut, I("6.4.2"), -1, I("3.5.5"), 1);
        TestIntersect(StdOut, I("6.4.2"), -1, I("3.5.5"), -1);
    }

    // ------------------------------------------------------------------------
    // JSON

    private Dict? knownJsonReqs;

    private void TestJson(byte[] caseFile)
    {
        knownJsonReqs = Dictionaries.New(32, false);
        var json = Streams.NewInMemory();
        TextFiles.Read(caseFile, false, JsonHelper, null, json);
    }

    private void JsonHelper(TextStream text, TextFilePosition tfp, TextStream json)
    {
        if (!Str.Eq(text, Str.Literal("----")))
        {
            f.WriteTo(json, "%S\n", text);
            return;
        }
        var mr = new MatchResults();
        if (Regexp.Match(mr, json, " *<(%C+)> *= *(%c+)"))
        {
            var rname = mr.Exp[0];
            var rtext = mr.Exp[1];
            f.WriteTo(StdOut, "JSON requirement <%S> set to:\n%S----\n", rname, rtext);
            var req = Json.DecodePrintingErrors(f, rtext, knownJsonReqs, tfp);
            if (req is not null)
            {
                Dictionaries.Create(knownJsonReqs, rname).Value = req;
                Json.EncodeReq(StdOut, req);
            }
        }
        else if (Regexp.Match(mr, json, " *(%c+?) against *(%c+)"))
        {
            var rtext = mr.Exp[0];
            var material = mr.Exp[1];
            f.WriteTo(StdOut, "JSON verification test on:\n%S-- to match --\n%S\n----\n", material, rtext);
            var req = Json.DecodePrintingErrors(f, rtext, knownJsonReqs, tfp);
            if (req is not null)
            {
                var value = Json.Decode(material, tfp);
                if (value.JsonType == JsonType.Error)
                {
                    f.WriteTo(StdOut, "JSON error: %S", value.IfError);
                }
                else
                {
                    var errs = new List<TextStream>();
                    if (Json.Validate(value, req, errs))
                    {
                        f.WriteTo(StdOut, "Verifies");
                    }
                    else
                    {
                        var c = 0;
                        foreach (var err in errs)
                        {
                            if (c++ > 0) f.WriteTo(StdOut, "\n");
                            f.WriteTo(StdOut, "%S", err);
                        }
                    }
                }
            }
        }
        else
        {
            f.WriteTo(StdOut, "JSON test on:\n%S----\n", json);
            var value = Json.Decode(json, tfp);
            if (value.JsonType == JsonType.Error) f.WriteTo(StdOut, "JSON error: %S", value.IfError);
            else Json.Encode(StdOut, value);
        }
        f.WriteTo(StdOut, "\n--------\n");
        Str.Clear(json);
    }

    // ------------------------------------------------------------------------
    // Trees

    private sealed class Prince
    {
        public required TextStream BoysName { get; init; }
    }

    private sealed class Princess
    {
        public required TextStream GirlsName { get; init; }
    }

    private TreeNodeType? m;
    private TreeNodeType? fe;

    private void TestTrees()
    {
        var tt = Trees.NewType(Str.Literal("royal family"), Verifier);
        var royalty = Trees.New(tt);
        m = Trees.NewNodeType(Str.Literal("male"), typeof(Prince), PrinceVerifier);
        fe = Trees.NewNodeType(Str.Literal("female"), typeof(Princess), PrincessVerifier);

        var charlesI = new Prince { BoysName = Str.Literal("Charles I of England") };
        var mary = new Princess { GirlsName = Str.Literal("Mary, Princess Royal") };
        var charlesII = new Prince { BoysName = Str.Literal("Charles II of England") };
        var jamesII = new Prince { BoysName = Str.Literal("James II of England") };

        var charlesIN = Trees.NewNode(royalty, m, charlesI);
        var charlesIIN = Trees.NewNode(royalty, m, charlesII);
        var jamesIIN = Trees.NewNode(royalty, m, jamesII);
        var maryN = Trees.NewNode(royalty, fe, mary);

        ShowTree(StdOut, royalty);
        Trees.MakeRoot(royalty, charlesIN);
        ShowTree(StdOut, royalty);
        Trees.MakeChild(charlesIIN, charlesIN);
        ShowTree(StdOut, royalty);
        Trees.MakeEldestChild(maryN, charlesIN);
        Trees.MakeChild(jamesIIN, charlesIN);
        ShowTree(StdOut, royalty);
    }

    private bool Verifier(TreeNode n)
    {
        if (n.Type == m) f.Print("(Root is M)\n");
        if (n.Type == fe) f.Print("(Root is F)\n");
        return n.Type == m;
    }

    private bool PrinceVerifier(TreeNode n)
    {
        for (var c = n.Child; c is not null; c = c.Next)
            f.Print(c.Type == m ? "(Prince's child is M)\n" : "(Prince's child is F)\n");
        f.Print("(verified)\n");
        return true;
    }

    private bool PrincessVerifier(TreeNode n)
    {
        for (var c = n.Child; c is not null; c = c.Next)
            f.Print(c.Type == m ? "(Princess's child is M)\n" : "(Princess's child is F)\n");
        f.Print("(verified)\n");
        return true;
    }

    private void ShowTree(TextStream output, HeterogeneousTree t)
    {
        f.WriteTo(output, "%S\n", t.Type.Name);
        Streams.Indent(output);
        Trees.TraverseFrom(t.Root, Visit, output, 0);
        Streams.Outdent(output);
        f.WriteTo(output, "Done\n");
    }

    private bool Visit(TreeNode n, TextStream output, int level)
    {
        for (var i = 0; i < level; i++) f.WriteTo(output, "  ");
        switch (n.Content)
        {
            case Prince p when n.Type == m: f.WriteTo(output, "Male: %S\n", p.BoysName); break;
            case Princess p when n.Type == fe: f.WriteTo(output, "Female: %S\n", p.GirlsName); break;
            default: f.WriteTo(output, "Unknown node\n"); break;
        }
        return true;
    }
}
