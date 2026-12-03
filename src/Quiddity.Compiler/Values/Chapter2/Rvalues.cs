// Ported from Inform 7, values module: Chapter 2/Rvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Values;

public static partial class Rvalues
{
    public static int IsRvalue(CompilerModule cm, ParseNode? pn) =>
        throw Seam.NotPorted("Rvalues__is_rvalue");

    public static ParseNode? FromActivity(CompilerModule cm, Activity? val) =>
        throw Seam.NotPorted("Rvalues__from_activity");

    public static ParseNode? FromBinaryPredicate(CompilerModule cm, BinaryPredicate? val) =>
        throw Seam.NotPorted("Rvalues__from_binary_predicate");

    public static ParseNode? FromConstantPhrase(CompilerModule cm, ConstantPhrase? val) =>
        throw Seam.NotPorted("Rvalues__from_constant_phrase");

    public static ParseNode? FromEquation(CompilerModule cm, Equation? val) =>
        throw Seam.NotPorted("Rvalues__from_equation");

    public static ParseNode? FromNamedRulebookOutcome(CompilerModule cm, NamedRulebookOutcome? val) =>
        throw Seam.NotPorted("Rvalues__from_named_rulebook_outcome");

    public static ParseNode? FromProperty(CompilerModule cm, Property? val) =>
        throw Seam.NotPorted("Rvalues__from_property");

    public static ParseNode? FromRule(CompilerModule cm, Rule? val) =>
        throw Seam.NotPorted("Rvalues__from_rule");

    public static ParseNode? FromRulebook(CompilerModule cm, Rulebook? val) =>
        throw Seam.NotPorted("Rvalues__from_rulebook");

    public static ParseNode? FromTable(CompilerModule cm, Table? val) =>
        throw Seam.NotPorted("Rvalues__from_table");

    public static ParseNode? FromTableColumn(CompilerModule cm, TableColumn? val) =>
        throw Seam.NotPorted("Rvalues__from_table_column");

    public static ParseNode? FromUseOption(CompilerModule cm, UseOption? val) =>
        throw Seam.NotPorted("Rvalues__from_use_option");

    public static ParseNode? FromVerbForm(CompilerModule cm, VerbForm? val) =>
        throw Seam.NotPorted("Rvalues__from_verb_form");

    public static Activity? ToActivity(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_activity");

    public static BinaryPredicate? ToBinaryPredicate(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_binary_predicate");

    public static ConstantPhrase? ToConstantPhrase(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_constant_phrase");

    public static Equation? ToEquation(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_equation");

    public static NamedRulebookOutcome? ToNamedRulebookOutcome(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_named_rulebook_outcome");

    public static Property? ToProperty(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_property");

    public static Rule? ToRule(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_rule");

    public static int ToResponseMarker(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_response_marker");

    public static Rulebook? ToRulebook(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_rulebook");

    public static Table? ToTable(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_table");

    public static TableColumn? ToTableColumn(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_table_column");

    public static UseOption? ToUseOption(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_use_option");

    public static VerbForm? ToVerbForm(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_verb_form");

    public static ParseNode? FromInstance(CompilerModule cm, Instance? I) =>
        throw Seam.NotPorted("Rvalues__from_instance");

    public static Instance? ToInstance(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_instance");

    public static int IsObject(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__is_object");

    public static Instance? ToObjectInstance(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_object_instance");

    public static ParseNode? NewSelfObjectConstant(CompilerModule cm) =>
        throw Seam.NotPorted("Rvalues__new_self_object_constant");

    public static ParseNode? NewNothingObjectConstant(CompilerModule cm) =>
        throw Seam.NotPorted("Rvalues__new_nothing_object_constant");

    public static int IsNothingObjectConstant(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__is_nothing_object_constant");

    public static int IsSelfObjectConstant(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__is_self_object_constant");

    public static ParseNode? FromEncodedNotation(CompilerModule cm, Kind? K, int encodedValue, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_encoded_notation");

    public static int ToEncodedNotation(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_encoded_notation");

    public static ParseNode? FromInt(CompilerModule cm, int n, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_int");

    public static int ToInt(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_int");

    public static ParseNode? FromIEEE754(CompilerModule cm, uint n, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_IEEE_754");

    public static uint ToIEEE754(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_IEEE_754");

    public static ParseNode? FromBoolean(CompilerModule cm, int flag, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_boolean");

    public static int ToBoolean(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_boolean");

    public static ParseNode? FromUnicode(CompilerModule cm, int codePoint, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_Unicode");

    public static int ToUnicodePoint(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_Unicode_point");

    public static ParseNode? FromVersion(CompilerModule cm, SemanticVersionNumber V, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_version");

    public static SemanticVersionNumber ToVersion(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_version");

    public static ParseNode? FromTime(CompilerModule cm, int minutesSinceMidnight, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_time");

    public static ParseNode? FromTimePeriod(CompilerModule cm, int minutes, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_time_period");

    public static int ToTime(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_time");

    public static int ToTimePeriod(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_time_period");

    public static ParseNode? FromWordingOfList(CompilerModule cm, Kind? K, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_wording_of_list");

    public static ParseNode? FromWording(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_wording");

    public static ParseNode? FromUnescapedWording(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("Rvalues__from_unescaped_wording");

    public static ParseNode? FromIname(CompilerModule cm, InterName? I) =>
        throw Seam.NotPorted("Rvalues__from_iname");

    public static ParseNode? FromPair(CompilerModule cm, ParseNode? X, ParseNode? Y) =>
        throw Seam.NotPorted("Rvalues__from_pair");

    public static void ToPair(CompilerModule cm, ParseNode? pair, ref ParseNode? X, ref ParseNode? Y) =>
        throw Seam.NotPorted("Rvalues__to_pair");

    public static ParseNode? ConstantDescription(CompilerModule cm, PcalcProp? prop, Wording W) =>
        throw Seam.NotPorted("Rvalues__constant_description");

    public static void SetConstantDescriptionProposition(CompilerModule cm, ParseNode? spec, PcalcProp? prop) =>
        throw Seam.NotPorted("Rvalues__set_constant_description_proposition");

    public static int IsCONSTANTConstruction(CompilerModule cm, ParseNode? spec, KindConstructor? con) =>
        throw Seam.NotPorted("Rvalues__is_CONSTANT_construction");

    public static int IsCONSTANTOfKind(CompilerModule cm, ParseNode? spec, Kind? K) =>
        throw Seam.NotPorted("Rvalues__is_CONSTANT_of_kind");

    public static int CompareCONSTANT(CompilerModule cm, ParseNode? spec1, ParseNode? spec2) =>
        throw Seam.NotPorted("Rvalues__compare_CONSTANT");

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__write_out_in_English");

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec) =>
        throw Seam.NotPorted("Rvalues__to_kind");
}
