// Ported from Inform 7, knowledge module: Chapter 2/Instances as Adjectives.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Knowledge;

public sealed partial class KnowledgeModule
{
    public AdjectiveMeaningFamily? EnumerativeAmf; // enumerative_amf
}

public static partial class InstanceAdjectives
{
    public static void Start(CompilerModule cm) =>
        throw Seam.NotPorted("InstanceAdjectives__start");

    public static int IsEnumerative(CompilerModule cm, AdjectiveMeaning? am) =>
        throw Seam.NotPorted("InstanceAdjectives__is_enumerative");

    public static void MakeAdjectival(CompilerModule cm, Instance? I, Property? P, Kind? set, Instance? singleton) =>
        throw Seam.NotPorted("InstanceAdjectives__make_adjectival");

    public static int Assert(CompilerModule cm, AdjectiveMeaningFamily? f, AdjectiveMeaning? am, InferenceSubject? infsToAssertOn, int parity) =>
        throw Seam.NotPorted("InstanceAdjectives__assert");
}
