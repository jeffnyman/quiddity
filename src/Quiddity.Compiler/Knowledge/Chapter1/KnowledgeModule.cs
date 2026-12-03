// Ported from Inform 7, knowledge module: Chapter 1/Knowledge Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public const int ActivityCreationsDa = 44; // ACTIVITY_CREATIONS_DA
    public const int InferencesDa = 45; // INFERENCES_DA
    public const int ObjectCompilationDa = 46; // OBJECT_COMPILATION_DA
    public const int PropertyCreationsDa = 47; // PROPERTY_CREATIONS_DA
    public const int PropertyProvisionDa = 48; // PROPERTY_PROVISION_DA
    public const int PropertyTranslationsDa = 49; // PROPERTY_TRANSLATIONS_DA
    public const int RuleAttachmentsDa = 50; // RULE_ATTACHMENTS_DA
    public const int RulebookCompilationDa = 51; // RULEBOOK_COMPILATION_DA
    public const int InstanceCountingMreason = 17; // INSTANCE_COUNTING_MREASON
    public const int CompilationSizeMreason = 18; // COMPILATION_SIZE_MREASON
    public const int ObjectCompilationMreason = 19; // OBJECT_COMPILATION_MREASON
}

public sealed partial class KnowledgeModule
{
    public static void Start(CompilerModule cm)
    {
        PropertyInferences.Start(cm);
        RelationInferences.Start(cm);
        InstanceAdjectives.Start(cm);
        EitherOrPropertyAdjectives.Start(cm);
        MeasurementAdjectives.Start(cm);
        SameAsRelations.Start(cm);
        SettingPropertyRelations.Start(cm);
        ComparativeRelations.Start(cm);
        ProvisionRelation.Start(cm);
        AssertionsModule.Logger<Booking>(cm, 'b', RuleBookings.Log);
        AssertionsModule.Logger<Inference>(cm, 'I', Inferences.Log);
        AssertionsModule.Logger<InferenceSubject>(cm, 'j', InferenceSubjects.Log);
        AssertionsModule.Logger<Rulebook>(cm, 'K', Rulebooks.Log);
        AssertionsModule.Logger<InferenceFamily>(cm, 'n', Inferences.LogFamily);
        AssertionsModule.Logger<Property>(cm, 'Y', Properties.Log);
        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(ActivityCreationsDa, "activity creations", false, false);
        log.DeclareAspect(InferencesDa, "inferences", false, true);
        log.DeclareAspect(ObjectCompilationDa, "object compilation", false, false);
        log.DeclareAspect(PropertyCreationsDa, "property creations", false, false);
        log.DeclareAspect(PropertyProvisionDa, "property provision", false, false);
        log.DeclareAspect(PropertyTranslationsDa, "property translations", false, false);
        log.DeclareAspect(RuleAttachmentsDa, "rule attachments", false, false);
        log.DeclareAspect(RulebookCompilationDa, "rulebook compilation", false, false);
        // Upstream names three memory reasons here; Quiddity keeps no memory report.
    }

    public static void End(CompilerModule cm)
    {
    }


}
