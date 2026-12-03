// Ported from Inform 7, runtime module: Chapter 1/Runtime Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Runtime;

public sealed partial class RuntimeModule
{
    public const int EmitArrayMreason = 22; // EMIT_ARRAY_MREASON
    public const int PartitionMreason = 23; // PARTITION_MREASON
    public const int RelationConstructionMreason = 24; // RELATION_CONSTRUCTION_MREASON
    public const int HierarchyDa = 64; // HIERARCHY_DA
    public const int UseOptionsDa = 65; // USE_OPTIONS_DA
}

public sealed partial class RuntimeModule
{
    public static void Start(CompilerModule cm)
    {
        // Upstream names three memory reasons here; Quiddity keeps no memory report.
        var log = cm.Foundation.DebuggingLog;
        log.DeclareAspect(HierarchyDa, "inter hierarchy", false, false);
        log.DeclareAspect(UseOptionsDa, "use options", false, false);
    }

    public static void End(CompilerModule cm)
    {
    }


}
