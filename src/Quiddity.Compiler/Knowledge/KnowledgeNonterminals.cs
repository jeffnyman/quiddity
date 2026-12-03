// Ported from Inform 7, knowledge module: the registration of its nonterminals.
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

/// <summary>
/// The nonterminals the knowledge module defines, registered with the words module as
/// upstream registers them (in the order of <c>Inweb_InC_register_nonterminals</c>).
/// The compositors (<c>XC</c>) and internal definitions (<c>XR</c>) are in the files of
/// the sections defining them.
/// </summary>
public sealed partial class KnowledgeNonterminals
{
    /// <summary>The compilation the nonterminals belong to, once it exists.</summary>
    public CompilerModule? Module { get; set; }

    /// <summary><c>&lt;comparative-property-construction&gt;</c></summary>
    public Nonterminal ComparativePropertyConstruction { get; private set; } = null!;

    /// <summary><c>&lt;notable-naming-properties&gt;</c></summary>
    public Nonterminal NotableNamingProperties { get; private set; } = null!;

    /// <summary><c>&lt;notable-variables&gt;</c></summary>
    public Nonterminal NotableVariables { get; private set; } = null!;

    /// <summary><c>&lt;notable-properties&gt;</c></summary>
    public Nonterminal NotableProperties { get; private set; } = null!;

    /// <summary><c>&lt;property-name-construction&gt;</c></summary>
    public Nonterminal PropertyNameConstruction { get; private set; } = null!;

    /// <summary><c>&lt;property-name&gt;</c></summary>
    public Nonterminal PropertyName { get; private set; } = null!;

    /// <summary><c>&lt;either-or-property-name&gt;</c></summary>
    public Nonterminal EitherOrPropertyName { get; private set; } = null!;

    /// <summary><c>&lt;value-property-name&gt;</c></summary>
    public Nonterminal ValuePropertyName { get; private set; } = null!;

    /// <summary><c>&lt;property-name-v&gt;</c></summary>
    public Nonterminal PropertyNameV { get; private set; } = null!;

    /// <summary><c>&lt;name-looking-like-property-test&gt;</c></summary>
    public Nonterminal NameLookingLikePropertyTest { get; private set; } = null!;

    /// <summary><c>&lt;ambiguous-property-name&gt;</c></summary>
    public Nonterminal AmbiguousPropertyName { get; private set; } = null!;

    /// <summary><c>&lt;relation-property-name&gt;</c></summary>
    public Nonterminal RelationPropertyName { get; private set; } = null!;

    /// <summary><c>&lt;s-object-instance&gt;</c></summary>
    public Nonterminal SObjectInstance { get; private set; } = null!;

    /// <summary><c>&lt;s-non-object-instance&gt;</c></summary>
    public Nonterminal SNonObjectInstance { get; private set; } = null!;

    /// <summary><c>&lt;s-instance&gt;</c></summary>
    public Nonterminal SInstance { get; private set; } = null!;

    /// <summary><c>&lt;instance-of-object&gt;</c></summary>
    public Nonterminal InstanceOfObject { get; private set; } = null!;

    /// <summary><c>&lt;instance-of-non-object&gt;</c></summary>
    public Nonterminal InstanceOfNonObject { get; private set; } = null!;

    /// <summary><c>&lt;instance&gt;</c></summary>
    public Nonterminal Instance { get; private set; } = null!;

    /// <summary><c>&lt;same-property-as-construction&gt;</c></summary>
    public Nonterminal SamePropertyAsConstruction { get; private set; } = null!;

    /// <summary><c>&lt;measurement-adjective-definition&gt;</c></summary>
    public Nonterminal MeasurementAdjectiveDefinition { get; private set; } = null!;

    /// <summary><c>&lt;measurement-range&gt;</c></summary>
    public Nonterminal MeasurementRange { get; private set; } = null!;

    /// <summary>Registers the nonterminals, in upstream's order.</summary>
    public void Register(Nonterminals nts)
    {
        const int Inf = LengthExtremes.InfiniteWordCount;
        ComparativePropertyConstruction = nts.RegisterNonterminal("<comparative-property-construction>", ComparativePropertyConstructionC);
        NotableNamingProperties = nts.RegisterNonterminal("<notable-naming-properties>", NotableNamingPropertiesC);
        NotableVariables = nts.RegisterNonterminal("<notable-variables>", NotableVariablesC);
        NotableProperties = nts.RegisterNonterminal("<notable-properties>", NotablePropertiesC);
        PropertyNameConstruction = nts.RegisterNonterminal("<property-name-construction>", PropertyNameConstructionC);
        PropertyName = nts.InternalNonterminal("<property-name>", PropertyNameR, 1, Inf);
        EitherOrPropertyName = nts.InternalNonterminal("<either-or-property-name>", EitherOrPropertyNameR, 1, Inf);
        ValuePropertyName = nts.InternalNonterminal("<value-property-name>", ValuePropertyNameR, 1, Inf);
        PropertyNameV = nts.InternalNonterminal("<property-name-v>", PropertyNameVR, 1, Inf, voracious: true);
        NameLookingLikePropertyTest = nts.RegisterNonterminal("<name-looking-like-property-test>", NameLookingLikePropertyTestC);
        AmbiguousPropertyName = nts.InternalNonterminal("<ambiguous-property-name>", AmbiguousPropertyNameR, 1, Inf, voracious: true);
        RelationPropertyName = nts.RegisterNonterminal("<relation-property-name>", RelationPropertyNameC);
        SObjectInstance = nts.InternalNonterminal("<s-object-instance>", SObjectInstanceR, 1, Inf);
        SNonObjectInstance = nts.InternalNonterminal("<s-non-object-instance>", SNonObjectInstanceR, 1, Inf);
        SInstance = nts.RegisterNonterminal("<s-instance>", SInstanceC);
        InstanceOfObject = nts.InternalNonterminal("<instance-of-object>", InstanceOfObjectR, 1, Inf);
        InstanceOfNonObject = nts.InternalNonterminal("<instance-of-non-object>", InstanceOfNonObjectR, 1, Inf);
        Instance = nts.RegisterNonterminal("<instance>", InstanceC);
        SamePropertyAsConstruction = nts.RegisterNonterminal("<same-property-as-construction>", SamePropertyAsConstructionC);
        MeasurementAdjectiveDefinition = nts.RegisterNonterminal("<measurement-adjective-definition>", MeasurementAdjectiveDefinitionC);
        MeasurementRange = nts.RegisterNonterminal("<measurement-range>", MeasurementRangeC);
    }
}
