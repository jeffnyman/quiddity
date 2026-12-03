// Ported from Inform 7, kinds module: Chapter 4/Neptune Syntax.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;
using Quiddity.Words;

namespace Quiddity.Kinds;

/// <summary>One of the Neptune commands (upstream's <c>kind_command_definition</c>).</summary>
public sealed class KindCommandDefinition(string textOfCommand, int opcodeNumber, int operandType, string? warningIfUsed)
{
    public string TextOfCommand { get; } = textOfCommand;

    /// <summary>One of the <see cref="NeptuneSyntax"/> <c>*Kcc</c> values, or -1 for a withdrawn command.</summary>
    public int OpcodeNumber { get; } = opcodeNumber;

    /// <summary>One of the <see cref="NeptuneSyntax"/> <c>*Kca</c> values.</summary>
    public int OperandType { get; } = operandType;

    public string? WarningIfUsed { get; } = warningIfUsed;
}

/// <summary>A parsed Neptune command (upstream's <c>single_kind_command</c>, held by value).</summary>
public struct SingleKindCommand
{
    public KindCommandDefinition? WhichKindCommand;
    public int BooleanArgument;
    public int NumericArgument;
    public TextStream? TextualArgument;
    public int CcmArgument;
    public WordAssemblage VocabularyArgument;
    public TextStream? ConstructorArgument;
    public KindTemplateDefinition? TemplateArgument;
    public KindMacroDefinition? MacroArgument;
    public TextFilePosition? Origin;
    public KindConstructor? DefinedFor;
    public bool Completed;
}

/// <summary>A set of properties declared in a Neptune file (upstream's <c>additional_property_set</c>).</summary>
public sealed class AdditionalPropertySet : Allocated
{
    public TextStream? OwnerName;
    public List<AdditionalProperty> Properties = [];
}

/// <summary>One of an additional property set (upstream's <c>additional_property</c>).</summary>
public sealed class AdditionalProperty
{
    public bool Attr;
    public TextStream? PropertyName;
    public TextStream? ValueText;
}

/// <summary>Parsing individual commands from Neptune files (upstream's <c>NeptuneSyntax::</c>).</summary>
public static class NeptuneSyntax
{
    /// <summary>Upstream's <c>NOT_APPLICABLE</c>, a third truth value.</summary>
    public const int NotApplicable = 2;

    // Operand types (upstream's *_KCA)
    public const int NoKca = 0;
    public const int BooleanKca = 1;
    public const int CcmKca = 2;
    public const int TextKca = 3;
    public const int VocabularyKca = 4;
    public const int NumericKca = 5;
    public const int ConstructorKca = 6;
    public const int TemplateKca = 7;
    public const int MacroKca = 8;
    public const int SchemaKca = 9;

    // Commands (upstream's *_KCC)
    public const int ApplyMacroKcc = 1;
    public const int InventSourceTextKcc = 2;
    public const int CanCoincideWithPropertyKcc = 3;
    public const int CanExchangeKcc = 4;
    public const int CompatibleWithKcc = 5;
    public const int CompareFunctionKcc = 6;
    public const int ComparisonSchemaKcc = 7;
    public const int ConstantCompilationMethodKcc = 8;
    public const int DefaultValueKcc = 9;
    public const int DistinguishFunctionKcc = 10;
    public const int DocumentationReferenceKcc = 11;
    public const int UnderstandFunctionKcc = 12;
    public const int ForbidAssertionCreationKcc = 13;
    public const int PrintingRoutineForDebuggingKcc = 14;
    public const int SayFunctionKcc = 15;
    public const int IndexDefaultValueKcc = 16;
    public const int IndexMaximumValueKcc = 17;
    public const int IndexMinimumValueKcc = 18;
    public const int IndexedGreyIfEmptyKcc = 19;
    public const int IndexPriorityKcc = 20;
    public const int ConformsToKcc = 21;
    public const int IsIncompletelyDefinedKcc = 22;
    public const int LoopDomainSchemaKcc = 23;
    public const int ModifyingAdjectiveKcc = 24;
    public const int LongBlockSizeKcc = 25;
    public const int FlexibleLongBlockSizeKcc = 26;
    public const int PluralKcc = 27;
    public const int RecogniseFunctionKcc = 28;
    public const int SingularKcc = 29;
    public const int SpecificationTextKcc = 30;
    public const int ShortBlockSizeKcc = 31;
    public const int TermsKcc = 32;
    public const int InstanceKcc = 33;
    public const int PlusSchemaKcc = 34;
    public const int MinusSchemaKcc = 35;
    public const int TimesSchemaKcc = 36;
    public const int DivideSchemaKcc = 37;
    public const int RemainderSchemaKcc = 38;
    public const int ApproximateSchemaKcc = 39;
    public const int NegateSchemaKcc = 40;
    public const int RootSchemaKcc = 41;
    public const int CuberootSchemaKcc = 42;
    public const int PowerSchemaKcc = 43;
    public const int ArithmeticModulusKcc = 44;
    public const int DimensionlessKcc = 45;
    public const int CreateFunctionKcc = 46;
    public const int CastFunctionKcc = 47;
    public const int CopyFunctionKcc = 48;
    public const int CopyShortBlockFunctionKcc = 49;
    public const int QuickCopyFunctionKcc = 50;
    public const int DestroyFunctionKcc = 51;
    public const int MakeMutableFunctionKcc = 52;
    public const int HashFunctionKcc = 53;
    public const int LongBlockSizeFunctionKcc = 54;
    public const int SerialiseFunctionKcc = 55;
    public const int UnserialiseFunctionKcc = 56;

    /// <summary>The complete table of commands (upstream's <c>table_of_kind_commands</c>).</summary>
    public static readonly KindCommandDefinition[] TableOfKindCommands =
    [
        new("can-coincide-with-property", CanCoincideWithPropertyKcc, BooleanKca, null),
        new("can-exchange", CanExchangeKcc, BooleanKca, null),
        new("indexed-grey-if-empty", IndexedGreyIfEmptyKcc, BooleanKca, null),
        new("is-incompletely-defined", IsIncompletelyDefinedKcc, BooleanKca, null),
        new("multiple-block", -1, BooleanKca,
            "'multiple-block: no' can be omitted; 'multiple-block: yes' should now be 'flexible-long-block-size: N' for some typical field count N"),
        new("long-block-size", LongBlockSizeKcc, NumericKca, null),
        new("flexible-long-block-size", FlexibleLongBlockSizeKcc, NumericKca, null),
        new("forbid-assertion-creation", ForbidAssertionCreationKcc, BooleanKca, null),
        new("constant-compilation-method", ConstantCompilationMethodKcc, CcmKca, null),
        new("comparison-routine", CompareFunctionKcc, TextKca, "this command has been renamed 'compare-function'"),
        new("compare-function", CompareFunctionKcc, TextKca, null),
        new("default-value", DefaultValueKcc, TextKca, null),
        new("distinguishing-routine", DistinguishFunctionKcc, TextKca, "this command has been renamed 'distinguish-function'"),
        new("distinguish-function", DistinguishFunctionKcc, TextKca, null),
        new("documentation-reference", DocumentationReferenceKcc, TextKca, null),
        new("parsing-routine", UnderstandFunctionKcc, TextKca, "this command has been renamed 'understand-function'"),
        new("understand-function", UnderstandFunctionKcc, TextKca, null),
        new("printing-routine", SayFunctionKcc, TextKca, "this command has been renamed 'say-function'"),
        new("say-function", SayFunctionKcc, TextKca, null),
        new("printing-routine-for-debugging", -1, TextKca, "this command has been withdrawn"),
        new("index-default-value", IndexDefaultValueKcc, TextKca, null),
        new("index-maximum-value", IndexMaximumValueKcc, TextKca, null),
        new("index-minimum-value", IndexMinimumValueKcc, TextKca, null),
        new("loop-domain-schema", LoopDomainSchemaKcc, TextKca, null),
        new("recognition-routine", RecogniseFunctionKcc, TextKca, "this command has been renamed 'recognise-function'"),
        new("recognise-function", RecogniseFunctionKcc, TextKca, null),
        new("specification-text", SpecificationTextKcc, TextKca, null),
        new("create-function", CreateFunctionKcc, TextKca, null),
        new("cast-function", CastFunctionKcc, TextKca, null),
        new("copy-function", CopyFunctionKcc, TextKca, null),
        new("copy-short-block-function", CopyShortBlockFunctionKcc, TextKca, null),
        new("quick-copy-function", QuickCopyFunctionKcc, TextKca, null),
        new("destroy-function", DestroyFunctionKcc, TextKca, null),
        new("make-mutable-function", MakeMutableFunctionKcc, TextKca, null),
        new("hash-function", HashFunctionKcc, TextKca, null),
        new("long-block-size-function", LongBlockSizeFunctionKcc, TextKca, null),
        new("serialise-function", SerialiseFunctionKcc, TextKca, null),
        new("unserialise-function", UnserialiseFunctionKcc, TextKca, null),
        new("comparison-schema", ComparisonSchemaKcc, SchemaKca, null),
        new("compatible-with", CompatibleWithKcc, ConstructorKca, null),
        new("conforms-to", ConformsToKcc, ConstructorKca, null),
        new("plus-schema", PlusSchemaKcc, SchemaKca, null),
        new("minus-schema", MinusSchemaKcc, SchemaKca, null),
        new("times-schema", TimesSchemaKcc, SchemaKca, null),
        new("divide-schema", DivideSchemaKcc, SchemaKca, null),
        new("remainder-schema", RemainderSchemaKcc, SchemaKca, null),
        new("approximate-schema", ApproximateSchemaKcc, SchemaKca, null),
        new("negate-schema", NegateSchemaKcc, SchemaKca, null),
        new("root-schema", RootSchemaKcc, SchemaKca, null),
        new("cuberoot-schema", CuberootSchemaKcc, SchemaKca, null),
        new("power-schema", PowerSchemaKcc, SchemaKca, null),
        new("arithmetic-modulus", ArithmeticModulusKcc, NumericKca, null),
        new("dimensionless", DimensionlessKcc, BooleanKca, null),
        new("plural", PluralKcc, VocabularyKca, null),
        new("singular", SingularKcc, VocabularyKca, null),
        new("terms", TermsKcc, TextKca, null),
        new("index-priority", IndexPriorityKcc, NumericKca, null),
        new("small-block-size", ShortBlockSizeKcc, NumericKca, "this command has been renamed 'short-block-size'"),
        new("short-block-size", ShortBlockSizeKcc, NumericKca, null),
        new("invent-source-text", InventSourceTextKcc, TemplateKca, null),
        new("instance", InstanceKcc, TextKca, null),
        new("apply-macro", ApplyMacroKcc, MacroKca, null),
    ];

    public static AdditionalPropertySet NewAdditionalPropertySet(KindsModule m, TextStream? ownerName)
    {
        var set = m.Foundation.Memory.Create<AdditionalPropertySet>();
        set.OwnerName = Str.Duplicate(ownerName);
        set.Properties = [];
        return set;
    }

    /// <summary>Parses one command of a Neptune file.</summary>
    public static SingleKindCommand ParseCommand(KindsModule m, TextStream wholeCommand, TextFilePosition? tfp)
    {
        // Initialise the STC to a blank command
        var stc = new SingleKindCommand
        {
            WhichKindCommand = null,
            BooleanArgument = NotApplicable,
            NumericArgument = 0,
            TextualArgument = Str.New(),
            CcmArgument = -1,
            VocabularyArgument = WordAssemblages.Lit0(),
            ConstructorArgument = Str.New(),
            MacroArgument = null,
            TemplateArgument = null,
            Completed = false,
            Origin = tfp,
            DefinedFor = m.ConstructorDescribed,
        };

        if (Str.Eq(wholeCommand, Str.Literal("}")))
        {
            if (StarTemplates.Recording(m)) StarTemplates.End(m, wholeCommand, tfp);
            else if (NeptuneMacros.Recording(m)) NeptuneMacros.End(m, tfp);
            else
            {
                m.ConstructorDescribed = null;
                m.AdditionalPropertySetDescribed = null;
            }
            stc.Completed = true;
        }
        else if (StarTemplates.Recording(m))
        {
            StarTemplates.RecordLine(m, wholeCommand, tfp);
            stc.Completed = true;
        }
        else if (Str.GetLastChar(wholeCommand) == '{')
        {
            if (m.ConstructorDescribed is not null || m.AdditionalPropertySetDescribed is not null)
            {
                NeptuneFiles.Error(m, wholeCommand, Str.Literal("previous declaration not closed with '}'"), tfp);
                m.ConstructorDescribed = null;
                m.AdditionalPropertySetDescribed = null;
            }
            var mr = new MatchResults();
            if (Regexp.Match(mr, wholeCommand, "properties of (%c+) {"))
            {
                m.AdditionalPropertySetDescribed = NewAdditionalPropertySet(m, mr.Exp[0]);
            }
            else if (Regexp.Match(mr, wholeCommand, "invention (%C+) {"))
            {
                StarTemplates.Begin(m, mr.Exp[0], tfp);
            }
            else if (Regexp.Match(mr, wholeCommand, "macro (#%C+) {"))
            {
                NeptuneMacros.Begin(m, mr.Exp[0], tfp);
            }
            else if (Regexp.Match(mr, wholeCommand, "(%C+) (%C+) (%C+) {"))
            {
                var shouldKnow = NotApplicable;
                if (Str.Eq(mr.Exp[0], Str.Literal("new"))) shouldKnow = 0;
                else if (Str.Eq(mr.Exp[0], Str.Literal("builtin"))) shouldKnow = 1;
                if (shouldKnow == NotApplicable)
                    NeptuneFiles.Error(m, wholeCommand, Str.Literal("declaration must begin 'new' or 'builtin'"), tfp);
                else
                {
                    var group = -1;
                    if (Str.Eq(mr.Exp[1], Str.Literal("punctuation"))) group = KindConstructors.PunctuationGrp;
                    else if (Str.Eq(mr.Exp[1], Str.Literal("protocol"))) group = KindConstructors.ProtocolGrp;
                    else if (Str.Eq(mr.Exp[1], Str.Literal("base"))) group = KindConstructors.BaseConstructorGrp;
                    else if (Str.Eq(mr.Exp[1], Str.Literal("constructor"))) group = KindConstructors.ProperConstructorGrp;
                    if (group < 0)
                        NeptuneFiles.Error(m, wholeCommand,
                            Str.Literal("must declare 'variable', 'protocol', 'base' or 'constructor', or 'property'"), tfp);
                    else
                    {
                        var name = mr.Exp[2];
                        // Create a new constructor
                        var doKnow = FamiliarKinds.IsKnown(m, name);
                        if (!doKnow && shouldKnow == 1)
                            NeptuneFiles.Error(m, wholeCommand, Str.Literal("kind command describes kind with no known name"), tfp);
                        if (doKnow && shouldKnow == 0)
                            NeptuneFiles.Error(m, wholeCommand, Str.Literal("kind command describes already-known kind"), tfp);
                        m.ConstructorDescribed = KindConstructors.New(m, Kinds.GetConstruct(m.KValue), name, null, group);
                        if (m.NewBaseKindsCallback is not null &&
                            m.ConstructorDescribed != m.ConKindVariable && m.ConstructorDescribed != m.ConIntermediate)
                            m.NewBaseKindsCallback(Kinds.BaseConstruction(m, m.ConstructorDescribed), null, name,
                                Wordings.EmptyWording);
                    }
                }
            }
            else
            {
                NeptuneFiles.Error(m, wholeCommand, Str.Literal("malformed declaration line"), tfp);
            }
            mr.DisposeOf();
            stc.Completed = true;
        }
        else if (Str.GetLastChar(wholeCommand) == ':')
        {
            NeptuneFiles.Error(m, wholeCommand, Str.Literal("trailing colon was unexpected"), tfp);
            stc.Completed = true;
        }
        else
        {
            var command = Str.New();
            var argument = Str.New();
            // Parse line into command and argument, divided by a colon
            var mr = new MatchResults();
            if (Regexp.Match(mr, wholeCommand, " *(%c+?) *: *(%c+?) *"))
            {
                Str.Copy(command, mr.Exp[0]);
                Str.Copy(argument, mr.Exp[1]);
                mr.DisposeOf();
            }
            else
            {
                NeptuneFiles.Error(m, wholeCommand, Str.Literal("kind command without argument"), tfp);
            }
            mr.DisposeOf();
            if (m.AdditionalPropertySetDescribed is not null) HandleAdditionalProperty(m, wholeCommand, command, argument, tfp, ref stc);
            else
            {
                if (!HandleKindConstructorSetting(m, command, argument, tfp, ref stc)) return stc;
            }
        }
        return stc;
    }

    private static void HandleAdditionalProperty(KindsModule m, TextStream wholeCommand, TextStream command,
        TextStream argument, TextFilePosition? tfp, ref SingleKindCommand stc)
    {
        var attr = NotApplicable;
        if (Str.Eq(command, Str.Literal("attribute"))) attr = 1;
        if (Str.Eq(command, Str.Literal("property"))) attr = 0;
        if (attr == NotApplicable)
        {
            NeptuneFiles.Error(m, wholeCommand, Str.Literal("only 'attribute' and 'property' commands are allowed here"), tfp);
        }
        else
        {
            var ap = new AdditionalProperty { Attr = attr == 1 };
            var mr = new MatchResults();
            if (Regexp.Match(mr, argument, "(%C+?) *= *(%c+)"))
            {
                if (ap.Attr)
                    NeptuneFiles.Error(m, wholeCommand, Str.Literal("only 'property' commands can use '='"), tfp);
                ap.PropertyName = Str.Duplicate(mr.Exp[0]);
                ap.ValueText = Str.Duplicate(mr.Exp[1]);
            }
            else
            {
                ap.PropertyName = Str.Duplicate(argument);
                ap.ValueText = ap.Attr ? Str.Literal("1") : Str.Literal("0");
            }
            if (Str.GetFirstChar(ap.PropertyName) == '~')
            {
                if (ap.Attr)
                {
                    Str.DeleteFirstCharacter(ap.PropertyName);
                    ap.ValueText = Str.Literal("0");
                }
                else
                {
                    NeptuneFiles.Error(m, wholeCommand, Str.Literal("only 'attribute' commands can use '~'"), tfp);
                }
            }
            mr.DisposeOf();
            m.AdditionalPropertySetDescribed!.Properties.Add(ap);
        }
        stc.Completed = true;
    }

    /// <summary>Upstream's <c>Handle as a kind constructor setting</c>; false where upstream returns from the parse at once.</summary>
    private static bool HandleKindConstructorSetting(KindsModule m, TextStream command, TextStream argument,
        TextFilePosition? tfp, ref SingleKindCommand stc)
    {
        // Identify the command being used
        foreach (var kcd in TableOfKindCommands)
            if (Str.EqWideString(command, kcd.TextOfCommand))
                stc.WhichKindCommand = kcd;
        if (stc.WhichKindCommand is null)
        {
            NeptuneFiles.Error(m, command, Str.Literal("no such kind command"), tfp);
            stc.Completed = true;
            return false;
        }
        if (stc.WhichKindCommand.OpcodeNumber == -1)
        {
            var err = Str.New();
            m.Foundation.WriteTo(err, "%s: %s", stc.WhichKindCommand.TextOfCommand, stc.WhichKindCommand.WarningIfUsed);
            NeptuneFiles.Error(m, command, err, tfp);
            stc.Completed = true;
            return false;
        }
        if (stc.WhichKindCommand.WarningIfUsed is not null)
        {
            var err = Str.New();
            m.Foundation.WriteTo(err, "%s: %s", stc.WhichKindCommand.TextOfCommand, stc.WhichKindCommand.WarningIfUsed);
            NeptuneFiles.Warning(m, command, err, tfp);
        }

        switch (stc.WhichKindCommand.OperandType)
        {
            case BooleanKca:
                if (Str.EqWideString(argument, "yes")) stc.BooleanArgument = 1;
                else if (Str.EqWideString(argument, "no")) stc.BooleanArgument = 0;
                else NeptuneFiles.Error(m, command, Str.Literal("boolean kind command takes yes/no argument"), tfp);
                break;
            case CcmKca:
                if (Str.EqWideString(argument, "none")) stc.CcmArgument = KindConstructors.NoneCcm;
                else if (Str.EqWideString(argument, "literal")) stc.CcmArgument = KindConstructors.LiteralCcm;
                else if (Str.EqWideString(argument, "quantitative")) stc.CcmArgument = KindConstructors.NamedConstantCcm;
                else if (Str.EqWideString(argument, "special")) stc.CcmArgument = KindConstructors.SpecialCcm;
                else
                {
                    NeptuneFiles.Error(m, command, Str.Literal("kind command with unknown constant-compilation-method"), tfp);
                    stc.Completed = true;
                    return false;
                }
                break;
            case ConstructorKca:
                stc.ConstructorArgument = Str.Duplicate(argument);
                break;
            case MacroKca:
                stc.MacroArgument = NeptuneMacros.ParseName(m, argument);
                if (stc.MacroArgument is null)
                {
                    NeptuneFiles.Error(m, command, Str.Literal("unknown template name in kind command"), tfp);
                    stc.Completed = true;
                    return false;
                }
                break;
            case NumericKca:
                stc.NumericArgument = Str.Atoi(argument, 0);
                break;
            case TemplateKca:
                stc.TemplateArgument = StarTemplates.ParseName(m, argument);
                if (stc.TemplateArgument is null)
                {
                    NeptuneFiles.Error(m, command, Str.Literal("unknown template name in kind command"), tfp);
                    stc.Completed = true;
                    return false;
                }
                break;
            case TextKca:
                Str.Copy(stc.TextualArgument, argument);
                break;
            case SchemaKca:
                {
                    var mr = new MatchResults();
                    if (Regexp.Match(mr, argument, "(%c*?)>>>(%c+)"))
                    {
                        Str.Copy(stc.ConstructorArgument, mr.Exp[0]);
                        Str.Copy(stc.TextualArgument, mr.Exp[1]);
                    }
                    else
                    {
                        Str.Copy(stc.TextualArgument, argument);
                    }
                    mr.DisposeOf();
                    break;
                }
            case VocabularyKca:
                {
                    stc.VocabularyArgument = WordAssemblages.Lit0();
                    var id = m.Words.Feeds.Begin();
                    m.Words.Feeds.FeedText(argument);
                    var w = m.Words.Feeds.End(id);
                    if (Wordings.Length(w) >= 30)
                    {
                        NeptuneFiles.Error(m, command, Str.Literal("too many words in kind command"), tfp);
                        stc.Completed = true;
                        return false;
                    }
                    else
                        stc.VocabularyArgument = m.Words.WordAssemblages.FromWording(w);
                    break;
                }
        }
        return true;
    }
}
