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
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("KnowledgeModule__start");

    public static void End(CompilerModule cm) =>
        throw Seam.NotPorted("KnowledgeModule__end");
}
