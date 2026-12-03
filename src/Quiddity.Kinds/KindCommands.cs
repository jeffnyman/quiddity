// Ported from Inform 7, kinds module: Chapter 4/Kind Commands.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Inflections;
using Quiddity.Lexicon;
using Quiddity.Linguistics;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>Applying a command to a kind constructor (upstream's <c>KindCommands::</c>).</summary>
public static class KindCommands
{
    public static void Apply(KindsModule m, SingleKindCommand stc, KindConstructor con)
    {
        if (stc.Completed) return;
        var f = m.Foundation;
        f.LogIf(m.KindCreationsDA, "apply: %s (%d/%d/%S/%S) to %d/%S\n",
            stc.WhichKindCommand!.TextOfCommand,
            stc.BooleanArgument, stc.NumericArgument,
            stc.TextualArgument, stc.ConstructorArgument,
            con.AllocationId, con.ExplicitIdentifier);
        var tcc = stc.WhichKindCommand.OpcodeNumber;

        // Apply kind macros or transcribe kind templates on request
        switch (tcc)
        {
            case NeptuneSyntax.InventSourceTextKcc:
                StarTemplates.Note(m, stc.TemplateArgument, con, stc.Origin);
                return;
            case NeptuneSyntax.ApplyMacroKcc:
                NeptuneMacros.PlayBack(m, stc.MacroArgument, con, stc.Origin);
                return;
        }

        // Most kind commands simply set a field in the constructor structure
        switch (tcc)
        {
            case NeptuneSyntax.CanCoincideWithPropertyKcc: con.CanCoincideWithProperty = stc.BooleanArgument; return;
            case NeptuneSyntax.CanExchangeKcc: con.CanExchange = stc.BooleanArgument; return;
            case NeptuneSyntax.IndexedGreyIfEmptyKcc: con.IndexedGreyIfEmpty = stc.BooleanArgument; return;
            case NeptuneSyntax.IsIncompletelyDefinedKcc: con.IsIncompletelyDefined = stc.BooleanArgument; return;
            case NeptuneSyntax.ForbidAssertionCreationKcc: con.ForbidAssertionCreation = stc.BooleanArgument; return;
            case NeptuneSyntax.DimensionlessKcc: con.Dimensionless = stc.BooleanArgument; return;
            case NeptuneSyntax.IndexPriorityKcc: con.IndexPriority = stc.NumericArgument; return;
            case NeptuneSyntax.ShortBlockSizeKcc: con.ShortBlockSize = stc.NumericArgument; return;
            case NeptuneSyntax.LongBlockSizeKcc: con.LongBlockSize = stc.NumericArgument; return;
            case NeptuneSyntax.FlexibleLongBlockSizeKcc: con.FlexibleLongBlockSize = stc.NumericArgument; return;
            case NeptuneSyntax.ArithmeticModulusKcc: con.ArithmeticModulus = stc.NumericArgument; return;
            case NeptuneSyntax.ConstantCompilationMethodKcc: con.ConstantCompilationMethod = stc.CcmArgument; return;
            case NeptuneSyntax.DefaultValueKcc: con.DefaultValue = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.DistinguishFunctionKcc: con.DistinguishFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.DocumentationReferenceKcc: con.DocumentationReference = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.UnderstandFunctionKcc: con.UnderstandFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.IndexDefaultValueKcc: con.IndexDefaultValue = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.IndexMaximumValueKcc: con.IndexMaximumValue = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.IndexMinimumValueKcc: con.IndexMinimumValue = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.LoopDomainSchemaKcc: con.LoopDomainSchema = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.RecogniseFunctionKcc: con.RecogniseFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.SpecificationTextKcc: con.SpecificationText = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.CreateFunctionKcc: con.CreateFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.CastFunctionKcc: con.CastFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.CopyFunctionKcc: con.CopyFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.CopyShortBlockFunctionKcc: con.CopyShortBlockFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.QuickCopyFunctionKcc: con.QuickCopyFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.DestroyFunctionKcc: con.DestroyFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.MakeMutableFunctionKcc: con.MakeMutableFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.HashFunctionKcc: con.HashFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.LongBlockSizeFunctionKcc: con.LongBlockSizeFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.SerialiseFunctionKcc: con.SerialiseFunction = Str.Duplicate(stc.TextualArgument); return;
            case NeptuneSyntax.UnserialiseFunctionKcc: con.UnserialiseFunction = Str.Duplicate(stc.TextualArgument); return;
        }

        // A few kind commands contribute to linked lists in the constructor structure
        if (tcc == NeptuneSyntax.CompatibleWithKcc)
        {
            if (m.CoreModulePresent && Str.Eq(stc.ConstructorArgument, Str.Literal("SNIPPET_TY")) &&
                m.ParsingFeatureInactive is not null && m.ParsingFeatureInactive()) return;
            var dtcr = new KindConstructorCastingRule
            {
                NextCastingRule = con.FirstCastingRule,
            };
            con.FirstCastingRule = dtcr;
            dtcr.CastFromKindUnparsed = Str.Duplicate(stc.ConstructorArgument);
            dtcr.CastFromKind = null;
            return;
        }
        if (tcc == NeptuneSyntax.ConformsToKcc)
        {
            var dti = new KindConstructorInstanceRule
            {
                NextInstanceRule = con.FirstInstanceRule,
            };
            con.FirstInstanceRule = dti;
            dti.InstanceOfThisUnparsed = Str.Duplicate(stc.ConstructorArgument);
            dti.InstanceOfThis = null;
            return;
        }
        if (tcc == NeptuneSyntax.ComparisonSchemaKcc)
        {
            var dtcs = new KindConstructorComparisonSchema
            {
                NextComparisonSchema = con.FirstComparisonSchema,
            };
            con.FirstComparisonSchema = dtcs;
            dtcs.ComparatorUnparsed = Str.Duplicate(stc.ConstructorArgument);
            dtcs.Comparator = null;
            dtcs.ComparisonSchema = Str.Duplicate(stc.TextualArgument);
            return;
        }
        if (tcc == NeptuneSyntax.InstanceKcc)
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, stc.TextualArgument, " *(%c+?) *= *(%C+) *= *(%C+) *"))
            {
                var kci = new KindConstructorInstance
                {
                    NaturalLanguageName = Str.Duplicate(mr.Exp[0]),
                    Identifier = Str.Duplicate(mr.Exp[1]),
                };
                kci.Value = ParseLiteralNumber(mr.Exp[2], out var bad);
                kci.ValueSpecified = true;
                if (bad)
                {
                    NeptuneFiles.Error(m, stc.TextualArgument,
                        Str.Literal("value after the final '=' is not a valid Inform 6 literal"), stc.Origin);
                    kci.Value = 0;
                    kci.ValueSpecified = false;
                }
                con.Instances.Add(kci);
            }
            else if (Regexp.Match(mr, stc.TextualArgument, " *(%c+?) *= *(%C+) *"))
            {
                var kci = new KindConstructorInstance
                {
                    NaturalLanguageName = Str.Duplicate(mr.Exp[0]),
                    Identifier = Str.Duplicate(mr.Exp[1]),
                    Value = 0,
                    ValueSpecified = false,
                };
                con.Instances.Add(kci);
            }
            else
            {
                NeptuneFiles.Error(m, stc.TextualArgument,
                    Str.Literal("instance not in form NAME = IDENTIFIER = VALUE"), stc.Origin);
            }
            mr.DisposeOf();
            return;
        }

        // And the rest fill in fields in the constructor structure in miscellaneous other ways
        switch (tcc)
        {
            case NeptuneSyntax.TermsKcc:
                ParseConstructorArityText(m, stc, con);
                return;
            case NeptuneSyntax.CompareFunctionKcc:
                if (Str.Len(stc.TextualArgument) > 31)
                    NeptuneFiles.Error(m, stc.TextualArgument, Str.Literal("overlong identifier"), stc.Origin);
                else con.ComparisonRoutine = Str.Duplicate(stc.TextualArgument);
                return;
            case NeptuneSyntax.SayFunctionKcc:
                if (Str.Len(stc.TextualArgument) > 31)
                    NeptuneFiles.Error(m, stc.TextualArgument, Str.Literal("overlong identifier"), stc.Origin);
                else con.PrintIdentifier = Str.Duplicate(stc.TextualArgument);
                return;
            case NeptuneSyntax.PrintingRoutineForDebuggingKcc:
                if (Str.Len(stc.TextualArgument) > 31)
                    NeptuneFiles.Error(m, stc.TextualArgument, Str.Literal("overlong identifier"), stc.Origin);
                else con.ACTIONSIdentifier = Str.Duplicate(stc.TextualArgument);
                return;
            case NeptuneSyntax.SingularKcc:
            case NeptuneSyntax.PluralKcc:
                ApplyName(m, stc, con, tcc);
                return;
            case NeptuneSyntax.PlusSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.PlusOperation); return;
            case NeptuneSyntax.MinusSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.MinusOperation); return;
            case NeptuneSyntax.TimesSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.TimesOperation); return;
            case NeptuneSyntax.DivideSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.DivideOperation); return;
            case NeptuneSyntax.RemainderSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.RemainderOperation); return;
            case NeptuneSyntax.ApproximateSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.ApproximateOperation); return;
            case NeptuneSyntax.NegateSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.NegateOperation); return;
            case NeptuneSyntax.RootSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.RootOperation); return;
            case NeptuneSyntax.CuberootSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.CubeRootOperation); return;
            case NeptuneSyntax.PowerSchemaKcc: ArithmeticSchemaCommand(m, stc, con, KindsDimensions.PowerOperation); return;
        }

        var cmd = Str.New();
        f.WriteTo(cmd, "%s", stc.WhichKindCommand.TextOfCommand);
        NeptuneFiles.Error(m, cmd, Str.Literal("unimplemented kind command"), stc.Origin);
    }

    private static void ApplyName(KindsModule m, SingleKindCommand stc, KindConstructor con, int tcc)
    {
        var array = WordAssemblages.AsArray(stc.VocabularyArgument, out var length);
        if (length == 1)
        {
            Kinds.MarkVocabularyAsKind(m, array[0]!, Kinds.BaseConstruction(m, con));
        }
        else
        {
            for (var i = 0; i < length; i++)
            {
                Vocabulary.SetFlags(array[i]!, KindsModule.KindSlowMC);
                m.Words.Nti.MarkVocabulary(array[i]!, m.Nonterminals.KKind);
            }
            if (con.Group != KindConstructors.ProperConstructorGrp)
            {
                var ve = m.Words.WordAssemblages.Hyphenated(stc.VocabularyArgument);
                if (ve is not null) Kinds.MarkVocabularyAsKind(m, ve, Kinds.BaseConstruction(m, con));
            }
        }
        var id = m.Words.Feeds.Begin();
        for (var i = 0; i < length; i++)
            m.Words.Feeds.FeedCString(Vocabulary.GetExemplar(array[i]!, false).ToString());
        var lw = m.Words.Feeds.End(id);
        object? l = null;
        if (m.CoreModulePresent && m.LanguageOfSyntax is not null) l = m.LanguageOfSyntax();
        if (tcc == NeptuneSyntax.SingularKcc)
        {
            var ro = 0;
            if (con.Group != KindConstructors.ProperConstructorGrp)
                ro = Nouns.AddToLexiconNtopt + Nouns.WithPluralFormsNtopt;
            var nt = Nouns.NewCommonNoun(m.Linguistics, lw, Lcon.NeuterGender, ro, KindsModule.KindSlowMC, con, l);
            con.DtTag = nt;
        }
        else
        {
            Nouns.SetNominativePluralInLanguage(m.Linguistics, con.DtTag!, lw, l);
        }
    }

    /// <summary>Upstream's <c>Parse the constructor arity text</c>, for the <c>terms</c> command.</summary>
    private static void ParseConstructorArityText(KindsModule m, SingleKindCommand stc, KindConstructor con)
    {
        var c = 0;
        var pos = Str.Start(stc.TextualArgument);
        while (true)
        {
            while (Characters.IsSpaceOrTab(Str.Get(pos))) pos = Str.Forward(pos);
            if (Str.Get(pos) == 0) break;
            if (Str.Get(pos) == ',')
            {
                c++;
                pos = Str.Forward(pos);
                continue;
            }
            if (c >= 2)
            {
                c = 1;
                break;
            }
            var wd = Str.New();
            while (!Characters.IsSpaceOrTab(Str.Get(pos)) && Str.Get(pos) != ',' && Str.Get(pos) != 0)
            {
                Streams.PutC(Str.Get(pos), wd);
                pos = Str.Forward(pos);
            }
            if (Str.Len(wd) > 0)
            {
                if (Str.EqWideString(wd, "covariant")) con.Variance[c] = Latticework.Covariant;
                else if (Str.EqWideString(wd, "contravariant")) con.Variance[c] = Latticework.Contravariant;
                else if (Str.EqWideString(wd, "optional")) con.Tupling[c] = KindConstructors.AllowNothingTupling;
                else if (Str.EqWideString(wd, "list")) con.Tupling[c] = KindConstructors.ArbitraryTupling;
                else NeptuneFiles.Error(m, wd, Str.Literal("illegal constructor-arity keyword"), stc.Origin);
            }
        }
        con.ConstructorArity = c + 1;
    }

    private static void ArithmeticSchemaCommand(KindsModule m, SingleKindCommand stc, KindConstructor con, int op)
    {
        var ars = new ArithmeticSchema();
        ars.Operands[0] = null;
        ars.Operands[1] = null;
        ars.OperandsUnparsed[0] = null;
        ars.OperandsUnparsed[1] = null;
        var mr = new MatchResults();
        if (Regexp.Match(mr, stc.TextualArgument, "(%C+), *(%C+): *(%c+)"))
        {
            ars.OperandsUnparsed[0] = Str.Duplicate(mr.Exp[0]);
            ars.OperandsUnparsed[1] = Str.Duplicate(mr.Exp[1]);
            ars.Schema = Str.Duplicate(mr.Exp[2]);
        }
        else
        {
            ars.Schema = Str.Duplicate(stc.TextualArgument);
        }
        mr.DisposeOf();
        con.ArithmeticSchemas[op].Add(ars);
    }

    /// <summary>Parses the value of an enumeration member in an <c>instance</c> command, as an Inform 6 literal.</summary>
    public static int ParseLiteralNumber(TextStream? s, out bool bad)
    {
        bad = false;
        int sign = 1, from = 0, to = Str.Len(s) - 1;
        uint @base = 10;
        if (Str.GetAt(s, from) == '(' && Str.GetAt(s, to) == ')')
        {
            from++;
            to--;
        }
        while (Characters.IsWhitespace(Str.GetAt(s, from))) from++;
        while (Characters.IsWhitespace(Str.GetAt(s, to))) to--;
        if (Str.GetAt(s, from) == '-')
        {
            sign = -1;
            from++;
        }
        else if (Str.GetAt(s, from) == '$')
        {
            from++;
            @base = 16;
            if (Str.GetAt(s, from) == '$')
            {
                from++;
                @base = 2;
            }
        }
        long n = 0;
        var len = Str.Len(s);
        for (var index = 0; index < len; index++)
        {
            if (index < from) continue;
            if (index > to) continue;
            var c = Str.GetAt(s, index);
            uint d = 0;
            if (c >= 'a' && c <= 'z') d = c - 'a' + 10;
            else if (c >= 'A' && c <= 'Z') d = c - 'A' + 10;
            else if (c >= '0' && c <= '9') d = c - '0';
            else
            {
                bad = true;
                break;
            }
            if (d > @base)
            {
                bad = true;
                break;
            }
            n = unchecked((long)@base * n + (long)d);
            if (index > 34)
            {
                bad = true;
                break;
            }
        }
        if (!bad)
        {
            n = unchecked(sign * n);
            return unchecked((int)n);
        }
        return -1;
    }
}
