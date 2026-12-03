// Ported from Inform 7, assertions module: Chapter 4/Property Knowledge.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Assertions;

public static partial class AssertionsPropertyKnowledge
{
    public static void InitialiseGlobalVariable(CompilerModule cm, NonlocalVariable? q, ParseNode? val) =>
        throw Seam.NotPorted("Assertions__PropertyKnowledge__initialise_global_variable");

    public static void AssertPropertyValueFromPropertySubtreeInfs(CompilerModule cm, Property? prn, InferenceSubject? owner, ParseNode? valSubtree) =>
        throw Seam.NotPorted("Assertions__PropertyKnowledge__assert_property_value_from_property_subtree_infs");

    public static void AssertPropertyList(CompilerModule cm, ParseNode? ownerSubtree, ParseNode? listSubtree) =>
        throw Seam.NotPorted("Assertions__PropertyKnowledge__assert_property_list");

    public static ParseNode? PropertyValueFromPropertySubtree(CompilerModule cm, Property? prn, ParseNode? py) =>
        throw Seam.NotPorted("Assertions__PropertyKnowledge__property_value_from_property_subtree");
}
