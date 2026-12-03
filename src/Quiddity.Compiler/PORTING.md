# Porting the Compiler Group

`src/Quiddity.Compiler` was first generated as a skeleton by `tools/compiler-skeleton.cs` from the modular C oracle (`oracle/inform7`): every upstream structure is a class, every global a field of its module's state class, every constant a `const` there, and every function a static method whose body throws `Seam.NotPorted`. Sections are ported by replacing those bodies; the signatures stay as generated, so that other sections can rely on them.

The Status column counts the stubs left in each file. Recompute it with `dotnet run tools/compiler-skeleton.cs -- status`.

## Sections

| Module | Section | C# file | Functions | Nonterminals | Status |
|---|---|---|---|---|---|
| core | `inform7/core-module/Chapter 1/Core Module.w` | `Core/Chapter1/CoreModule.cs` | 3 | 0 | stub (3 left) |
| core | `inform7/core-module/Chapter 1/What To Compile.w` | `Core/Chapter1/WhatToCompile.cs` | 52 | 0 | stub (52 left) |
| core | `inform7/core-module/Chapter 1/How To Compile.w` | `Core/Chapter1/HowToCompile.cs` | 11 | 0 | stub (11 left) |
| core | `inform7/core-module/Chapter 1/Core Preform.w` | `Core/Chapter1/CorePreform.cs` | 6 | 0 | stub (6 left) |
| core | `inform7/core-module/Chapter 1/Compilation Settings.w` | `Core/Chapter1/CompilationSettings.cs` | 3 | 1 | stub (4 left) |
| core | `inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w` | `Core/Chapter1/InformOnlyNodesAndAnnotations.cs` | 115 | 0 | stub (115 left) |
| core | `inform7/core-module/Chapter 1/Internal Test Cases.w` | `Core/Chapter1/InternalTestCases.cs` | 15 | 0 | stub (15 left) |
| core | `inform7/core-module/Chapter 2/Using Problems.w` | `Core/Chapter2/UsingProblems.cs` | 9 | 0 | stub (9 left) |
| core | `inform7/core-module/Chapter 2/Calculus Problems.w` | `Core/Chapter2/CalculusProblems.cs` | 1 | 0 | stub (1 left) |
| core | `inform7/core-module/Chapter 2/Kinds Problems.w` | `Core/Chapter2/KindsProblems.cs` | 1 | 0 | stub (1 left) |
| core | `inform7/core-module/Chapter 3/Plugin Calls.w` | `Core/Chapter3/PluginCalls.cs` | 53 | 1 | stub (54 left) |
| assertions | `inform7/assertions-module/Chapter 1/Assertions Module.w` | `Assertions/Chapter1/AssertionsModule.cs` | 2 | 0 | stub (2 left) |
| assertions | `inform7/assertions-module/Chapter 2/Booting Verbs.w` | `Assertions/Chapter2/BootingVerbs.cs` | 1 | 2 | stub (3 left) |
| assertions | `inform7/assertions-module/Chapter 2/Passes through Major Nodes.w` | `Assertions/Chapter2/PassesThroughMajorNodes.cs` | 8 | 0 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 2/Classifying Sentences.w` | `Assertions/Chapter2/ClassifyingSentences.cs` | 4 | 4 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 3/Debugging Log Requests.w` | `Assertions/Chapter3/DebuggingLogRequests.cs` | 5 | 3 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 3/Translation Requests.w` | `Assertions/Chapter3/TranslationRequests.cs` | 8 | 9 | stub (17 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Use Option Requests.w` | `Assertions/Chapter3/NewUseOptionRequests.cs` | 6 | 3 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 3/Test Requests.w` | `Assertions/Chapter3/TestRequests.cs` | 1 | 5 | stub (6 left) |
| assertions | `inform7/assertions-module/Chapter 3/Rule Placement Requests.w` | `Assertions/Chapter3/RulePlacementRequests.cs` | 8 | 12 | stub (20 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Literal Pattern Requests.w` | `Assertions/Chapter3/NewLiteralPatternRequests.cs` | 5 | 15 | stub (20 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Relation Requests.w` | `Assertions/Chapter3/NewRelationRequests.cs` | 5 | 9 | stub (14 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Verb Requests.w` | `Assertions/Chapter3/NewVerbRequests.cs` | 3 | 10 | stub (13 left) |
| assertions | `inform7/assertions-module/Chapter 3/Intervention Requests.w` | `Assertions/Chapter3/InterventionRequests.cs` | 4 | 2 | stub (6 left) |
| assertions | `inform7/assertions-module/Chapter 3/Licence Declaration Requests.w` | `Assertions/Chapter3/LicenceDeclarationRequests.cs` | 7 | 3 | stub (10 left) |
| assertions | `inform7/assertions-module/Chapter 4/Name Resolution.w` | `Assertions/Chapter4/NameResolution.cs` | 15 | 0 | stub (15 left) |
| assertions | `inform7/assertions-module/Chapter 4/Refine Parse Tree.w` | `Assertions/Chapter4/RefineParseTree.cs` | 14 | 1 | stub (15 left) |
| assertions | `inform7/assertions-module/Chapter 4/The Creator.w` | `Assertions/Chapter4/TheCreator.cs` | 10 | 9 | stub (19 left) |
| assertions | `inform7/assertions-module/Chapter 4/Assertions.w` | `Assertions/Chapter4/Assertions.cs` | 10 | 1 | stub (11 left) |
| assertions | `inform7/assertions-module/Chapter 4/Assemblies.w` | `Assertions/Chapter4/Assemblies.cs` | 9 | 0 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 5/Imperative Definitions.w` | `Assertions/Chapter5/ImperativeDefinitions.cs` | 11 | 1 | stub (12 left) |
| assertions | `inform7/assertions-module/Chapter 5/Imperative Definition Families.w` | `Assertions/Chapter5/ImperativeDefinitionFamilies.cs` | 13 | 0 | stub (13 left) |
| assertions | `inform7/assertions-module/Chapter 5/Adjectival Definition Family.w` | `Assertions/Chapter5/AdjectivalDefinitionFamily.cs` | 8 | 5 | stub (13 left) |
| assertions | `inform7/assertions-module/Chapter 5/To Phrase Family.w` | `Assertions/Chapter5/ToPhraseFamily.cs` | 27 | 3 | stub (30 left) |
| assertions | `inform7/assertions-module/Chapter 5/Phrase Type Data.w` | `Assertions/Chapter5/PhraseTypeData.cs` | 47 | 0 | stub (47 left) |
| assertions | `inform7/assertions-module/Chapter 5/Parsing Type Data.w` | `Assertions/Chapter5/ParsingTypeData.cs` | 6 | 9 | stub (15 left) |
| assertions | `inform7/assertions-module/Chapter 5/Phrase Options.w` | `Assertions/Chapter5/PhraseOptions.cs` | 7 | 7 | stub (14 left) |
| assertions | `inform7/assertions-module/Chapter 5/Rule Family.w` | `Assertions/Chapter5/RuleFamily.cs` | 15 | 13 | stub (28 left) |
| assertions | `inform7/assertions-module/Chapter 5/Runtime Context Data.w` | `Assertions/Chapter5/RuntimeContextData.cs` | 6 | 6 | stub (12 left) |
| assertions | `inform7/assertions-module/Chapter 6/Rule Bookings.w` | `Assertions/Chapter6/RuleBookings.cs` | 9 | 0 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 6/Booking Lists.w` | `Assertions/Chapter6/BookingLists.cs` | 9 | 0 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 6/Focus and Outcome.w` | `Assertions/Chapter6/FocusAndOutcome.cs` | 12 | 8 | stub (20 left) |
| assertions | `inform7/assertions-module/Chapter 7/Table Columns.w` | `Assertions/Chapter7/TableColumns.cs` | 12 | 3 | stub (15 left) |
| assertions | `inform7/assertions-module/Chapter 7/Tables.w` | `Assertions/Chapter7/Tables.cs` | 20 | 8 | stub (28 left) |
| assertions | `inform7/assertions-module/Chapter 7/Equations.w` | `Assertions/Chapter7/Equations.cs` | 44 | 10 | stub (54 left) |
| assertions | `inform7/assertions-module/Chapter 8/The Universal Relation.w` | `Assertions/Chapter8/TheUniversalRelation.cs` | 6 | 0 | stub (6 left) |
| assertions | `inform7/assertions-module/Chapter 8/Explicit Relations.w` | `Assertions/Chapter8/ExplicitRelations.cs` | 17 | 0 | stub (17 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjective Ambiguity.w` | `Assertions/Chapter8/AdjectiveAmbiguity.cs` | 11 | 0 | stub (11 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjective Meanings.w` | `Assertions/Chapter8/AdjectiveMeanings.cs` | 18 | 0 | stub (18 left) |
| values | `inform7/values-module/Chapter 1/Values Module.w` | `Values/Chapter1/ValuesModule.cs` | 2 | 0 | stub (2 left) |
| values | `inform7/values-module/Chapter 1/Meaning Codes.w` | `Values/Chapter1/MeaningCodes.cs` | 5 | 0 | stub (5 left) |
| values | `inform7/values-module/Chapter 2/Specifications.w` | `Values/Chapter2/Specifications.cs` | 24 | 0 | stub (24 left) |
| values | `inform7/values-module/Chapter 2/Rvalues.w` | `Values/Chapter2/Rvalues.cs` | 63 | 0 | stub (63 left) |
| values | `inform7/values-module/Chapter 2/Descriptions.w` | `Values/Chapter2/Descriptions.cs` | 30 | 0 | stub (30 left) |
| values | `inform7/values-module/Chapter 3/Literal Patterns.w` | `Values/Chapter3/LiteralPatterns.cs` | 36 | 2 | stub (38 left) |
| values | `inform7/values-module/Chapter 3/Literal Real Numbers.w` | `Values/Chapter3/LiteralRealNumbers.cs` | 6 | 2 | stub (8 left) |
| values | `inform7/values-module/Chapter 3/Unicode Literals.w` | `Values/Chapter3/UnicodeLiterals.cs` | 10 | 2 | stub (12 left) |
| values | `inform7/values-module/Chapter 3/Transcoding Text.w` | `Values/Chapter3/TranscodingText.cs` | 9 | 0 | stub (9 left) |
| values | `inform7/values-module/Chapter 4/Constants and Descriptions.w` | `Values/Chapter4/ConstantsAndDescriptions.cs` | 7 | 32 | stub (39 left) |
| values | `inform7/values-module/Chapter 4/Invocation Lists.w` | `Values/Chapter4/InvocationLists.cs` | 10 | 0 | stub (10 left) |
| values | `inform7/values-module/Chapter 5/Dash.w` | `Values/Chapter5/Dash.cs` | 34 | 10 | stub (44 left) |
| knowledge | `inform7/knowledge-module/Chapter 1/Knowledge Module.w` | `Knowledge/Chapter1/KnowledgeModule.cs` | 2 | 0 | stub (2 left) |
| knowledge | `inform7/knowledge-module/Chapter 1/Assert Propositions.w` | `Knowledge/Chapter1/AssertPropositions.cs` | 10 | 0 | stub (10 left) |
| knowledge | `inform7/knowledge-module/Chapter 2/Instances.w` | `Knowledge/Chapter2/Instances.cs` | 26 | 0 | stub (26 left) |
| knowledge | `inform7/knowledge-module/Chapter 2/Ordering Instances.w` | `Knowledge/Chapter2/OrderingInstances.cs` | 3 | 0 | stub (3 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Measurements.w` | `Knowledge/Chapter3/Measurements.cs` | 10 | 1 | stub (11 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Inference Subjects.w` | `Knowledge/Chapter4/InferenceSubjects.cs` | 35 | 0 | stub (35 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Kind Subjects.w` | `Knowledge/Chapter4/KindSubjects.cs` | 16 | 0 | stub (16 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Property Permissions.w` | `Knowledge/Chapter4/PropertyPermissions.cs` | 7 | 0 | stub (7 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/Inferences.w` | `Knowledge/Chapter5/Inferences.cs` | 20 | 0 | stub (20 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/The Model World.w` | `Knowledge/Chapter5/TheModelWorld.cs` | 6 | 0 | stub (6 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/The Naming Thicket.w` | `Knowledge/Chapter5/TheNamingThicket.cs` | 16 | 1 | stub (17 left) |
| imperative | `inform7/imperative-module/Chapter 1/Imperative Module.w` | `Imperative/Chapter1/ImperativeModule.cs` | 2 | 0 | stub (2 left) |
| imperative | `inform7/imperative-module/Chapter 2/Compile Values.w` | `Imperative/Chapter2/CompileValues.cs` | 15 | 0 | stub (15 left) |
| imperative | `inform7/imperative-module/Chapter 2/Compile Lvalues.w` | `Imperative/Chapter2/CompileLvalues.cs` | 5 | 0 | stub (5 left) |
| imperative | `inform7/imperative-module/Chapter 2/Compile Conditions.w` | `Imperative/Chapter2/CompileConditions.cs` | 4 | 0 | stub (4 left) |
| imperative | `inform7/imperative-module/Chapter 2/Matching Action Patterns.w` | `Imperative/Chapter2/MatchingActionPatterns.cs` | 5 | 0 | stub (5 left) |
| imperative | `inform7/imperative-module/Chapter 2/Matching Going Action Patterns.w` | `Imperative/Chapter2/MatchingGoingActionPatterns.cs` | 2 | 0 | stub (2 left) |
| imperative | `inform7/imperative-module/Chapter 3/Stack Frames.w` | `Imperative/Chapter3/StackFrames.cs` | 29 | 0 | stub (29 left) |
| imperative | `inform7/imperative-module/Chapter 3/Local Variable Slates.w` | `Imperative/Chapter3/LocalVariableSlates.cs` | 21 | 0 | stub (21 left) |
| imperative | `inform7/imperative-module/Chapter 3/Code Blocks.w` | `Imperative/Chapter3/CodeBlocks.cs` | 19 | 0 | stub (19 left) |
| imperative | `inform7/imperative-module/Chapter 3/Jump Labels.w` | `Imperative/Chapter3/JumpLabels.cs` | 7 | 0 | stub (7 left) |
| imperative | `inform7/imperative-module/Chapter 4/Compile Loops.w` | `Imperative/Chapter4/CompileLoops.cs` | 4 | 0 | stub (4 left) |
| imperative | `inform7/imperative-module/Chapter 4/Deciding to Defer.w` | `Imperative/Chapter4/DecidingToDefer.cs` | 22 | 0 | stub (22 left) |
| imperative | `inform7/imperative-module/Chapter 4/Compile Deferred Propositions.w` | `Imperative/Chapter4/CompileDeferredPropositions.cs` | 4 | 0 | stub (4 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Blocks and Lines.w` | `Imperative/Chapter5/CompileBlocksAndLines.cs` | 9 | 0 | stub (9 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Invocations Inline.w` | `Imperative/Chapter5/CompileInvocationsInline.cs` | 12 | 2 | stub (14 left) |
| runtime | `inform7/runtime-module/Chapter 1/Runtime Module.w` | `Runtime/Chapter1/RuntimeModule.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 2/Hierarchy.w` | `Runtime/Chapter2/Hierarchy.cs` | 29 | 0 | stub (29 left) |
| runtime | `inform7/runtime-module/Chapter 2/Noun Identifiers.w` | `Runtime/Chapter2/NounIdentifiers.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 2/Emit.w` | `Runtime/Chapter2/Emit.cs` | 37 | 0 | stub (37 left) |
| runtime | `inform7/runtime-module/Chapter 2/The Heap.w` | `Runtime/Chapter2/TheHeap.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 2/Instance Counting.w` | `Runtime/Chapter2/InstanceCounting.cs` | 12 | 0 | stub (12 left) |
| runtime | `inform7/runtime-module/Chapter 2/Kind Declarations.w` | `Runtime/Chapter2/KindDeclarations.cs` | 7 | 0 | stub (7 left) |
| runtime | `inform7/runtime-module/Chapter 4/Text Substitutions.w` | `Runtime/Chapter4/TextSubstitutions.cs` | 12 | 0 | stub (12 left) |
| runtime | `inform7/runtime-module/Chapter 5/Adjectives.w` | `Runtime/Chapter5/Adjectives.cs` | 17 | 0 | stub (17 left) |
| runtime | `inform7/runtime-module/Chapter 5/Conjugations.w` | `Runtime/Chapter5/Conjugations.cs` | 21 | 0 | stub (21 left) |
| runtime | `inform7/runtime-module/Chapter 5/Instances.w` | `Runtime/Chapter5/Instances.cs` | 12 | 1 | stub (13 left) |
| runtime | `inform7/runtime-module/Chapter 5/Tables.w` | `Runtime/Chapter5/Tables.cs` | 13 | 0 | stub (13 left) |
| runtime | `inform7/runtime-module/Chapter 5/Literal Patterns.w` | `Runtime/Chapter5/LiteralPatterns.cs` | 15 | 0 | stub (15 left) |
| runtime | `inform7/runtime-module/Chapter 5/Kind Constructors.w` | `Runtime/Chapter5/KindConstructors.cs` | 64 | 1 | stub (65 left) |
| runtime | `inform7/runtime-module/Chapter 7/Noun Filter Tokens.w` | `Runtime/Chapter7/NounFilterTokens.cs` | 7 | 0 | stub (7 left) |
| if | `inform7/if-module/Chapter 1/IF Module.w` | `If/Chapter1/IFModule.cs` | 3 | 0 | stub (3 left) |
| if | `inform7/if-module/Chapter 2/Bibliographic Data.w` | `If/Chapter2/BibliographicData.cs` | 13 | 3 | stub (16 left) |
| if | `inform7/if-module/Chapter 2/Release Instructions.w` | `If/Chapter2/ReleaseInstructions.cs` | 9 | 3 | stub (12 left) |
| if | `inform7/if-module/Chapter 2/The Blurb File.w` | `If/Chapter2/TheBlurbFile.cs` | 4 | 0 | stub (4 left) |
| if | `inform7/if-module/Chapter 3/Spatial Model.w` | `If/Chapter3/SpatialModel.cs` | 35 | 5 | stub (40 left) |
| if | `inform7/if-module/Chapter 3/Backdrops.w` | `If/Chapter3/Backdrops.cs` | 15 | 3 | stub (18 left) |
| if | `inform7/if-module/Chapter 3/Regions.w` | `If/Chapter3/Regions.cs` | 15 | 2 | stub (17 left) |
| if | `inform7/if-module/Chapter 3/The Map.w` | `If/Chapter3/TheMap.cs` | 33 | 4 | stub (37 left) |
| if | `inform7/if-module/Chapter 3/Map Connection Relations.w` | `If/Chapter3/MapConnectionRelations.cs` | 10 | 3 | stub (13 left) |
| if | `inform7/if-module/Chapter 3/Timed Rules.w` | `If/Chapter3/TimedRules.cs` | 9 | 1 | stub (10 left) |
| if | `inform7/if-module/Chapter 3/Scenes.w` | `If/Chapter3/Scenes.cs` | 27 | 10 | stub (37 left) |
| if | `inform7/if-module/Chapter 3/Mapping Hint Requests.w` | `If/Chapter3/MappingHintRequests.cs` | 12 | 11 | stub (23 left) |
| if | `inform7/if-module/Chapter 4/Actions Plugin.w` | `If/Chapter4/ActionsPlugin.cs` | 10 | 18 | stub (28 left) |
| if | `inform7/if-module/Chapter 4/Actions-Only Nodes and Annotations.w` | `If/Chapter4/ActionsOnlyNodesAndAnnotations.cs` | 11 | 0 | stub (11 left) |
| if | `inform7/if-module/Chapter 4/Action Name Lists.w` | `If/Chapter4/ActionNameLists.cs` | 52 | 11 | stub (63 left) |
| if | `inform7/if-module/Chapter 4/Action Pattern Clauses.w` | `If/Chapter4/ActionPatternClauses.cs` | 30 | 0 | stub (30 left) |
| if | `inform7/if-module/Chapter 4/Parse Action Patterns.w` | `If/Chapter4/ParseActionPatterns.cs` | 9 | 20 | stub (29 left) |
| if | `inform7/if-module/Chapter 4/Explicit Actions.w` | `If/Chapter4/ExplicitActions.cs` | 4 | 0 | stub (4 left) |
| if | `inform7/if-module/Chapter 4/Going.w` | `If/Chapter4/Going.cs` | 17 | 2 | stub (19 left) |
| if | `inform7/if-module/Chapter 5/Parsing Plugin.w` | `If/Chapter5/ParsingPlugin.cs` | 12 | 1 | stub (13 left) |
| if | `inform7/if-module/Chapter 5/Understand Sentences.w` | `If/Chapter5/UnderstandSentences.cs` | 17 | 17 | stub (34 left) |
| if | `inform7/if-module/Chapter 5/Command Grammars.w` | `If/Chapter5/CommandGrammars.cs` | 24 | 0 | stub (24 left) |
| if | `inform7/if-module/Chapter 5/Command Grammar Lines.w` | `If/Chapter5/CommandGrammarLines.cs` | 16 | 1 | stub (17 left) |
| if | `inform7/if-module/Chapter 5/Command Grammar Tokens.w` | `If/Chapter5/CommandGrammarTokens.cs` | 18 | 4 | stub (22 left) |
| if | `inform7/if-module/Chapter 5/Determination Types.w` | `If/Chapter5/DeterminationTypes.cs` | 8 | 0 | stub (8 left) |
| if | `inform7/if-module/Chapter 5/Property Visibility.w` | `If/Chapter5/PropertyVisibility.cs` | 7 | 0 | stub (7 left) |
| if | `inform7/if-module/Chapter 5/Test Scripts.w` | `If/Chapter5/TestScripts.cs` | 4 | 0 | stub (4 left) |
| if | `inform7/if-module/Chapter 6/Dialogue.w` | `If/Chapter6/Dialogue.cs` | 16 | 2 | stub (18 left) |
| if | `inform7/if-module/Chapter 6/Dialogue Beats.w` | `If/Chapter6/DialogueBeats.cs` | 17 | 3 | stub (20 left) |
| if | `inform7/if-module/Chapter 6/Dialogue Lines.w` | `If/Chapter6/DialogueLines.cs` | 5 | 3 | stub (8 left) |
| if | `inform7/if-module/Chapter 6/Dialogue Choices.w` | `If/Chapter6/DialogueChoices.cs` | 7 | 2 | stub (9 left) |
| if | `inform7/if-module/Chapter 6/Dialogue Nodes.w` | `If/Chapter6/DialogueNodes.cs` | 9 | 0 | stub (9 left) |
| if | `inform7/if-module/Chapter 6/Performance Styles.w` | `If/Chapter6/PerformanceStyles.cs` | 13 | 2 | stub (15 left) |
| multimedia | `inform7/multimedia-module/Chapter 1/Multimedia Module.w` | `Multimedia/Chapter1/MultimediaModule.cs` | 2 | 0 | stub (2 left) |
| multimedia | `inform7/multimedia-module/Chapter 2/External Files.w` | `Multimedia/Chapter2/ExternalFiles.cs` | 8 | 7 | stub (15 left) |
| main | `inform7/Chapter 1/Main.w` | `Main/Chapter1/Main.cs` | 10 | 0 | stub (10 left) |
| runtime | `inform7/runtime-module/Chapter 5/Relations.w` | `Runtime/Chapter5/Relations.cs` | 32 | 0 | stub (32 left) |
| runtime | `inform7/runtime-module/Chapter 3/Completion Module.w` | `Runtime/Chapter3/CompletionModule.cs` | 6 | 0 | stub (6 left) |
| core | `inform7/core-module/Chapter 1/Gitignoring.w` | `Core/Chapter1/Gitignoring.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 3/Use Options.w` | `Runtime/Chapter3/UseOptions.cs` | 9 | 0 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 3/Use Option Requests.w` | `Assertions/Chapter3/UseOptionRequests.cs` | 5 | 4 | stub (9 left) |
| assertions | `inform7/assertions-module/Chapter 4/Implications.w` | `Assertions/Chapter4/Implications.cs` | 4 | 0 | stub (4 left) |
| imperative | `inform7/imperative-module/Chapter 3/Compile Imperative Definitions.w` | `Imperative/Chapter3/CompileImperativeDefinitions.cs` | 16 | 0 | stub (16 left) |
| assertions | `inform7/assertions-module/Chapter 6/Rules.w` | `Assertions/Chapter6/Rules.cs` | 32 | 2 | stub (34 left) |
| runtime | `inform7/runtime-module/Chapter 5/Rules.w` | `Runtime/Chapter5/Rules.cs` | 20 | 0 | stub (20 left) |
| runtime | `inform7/runtime-module/Chapter 5/Rulebooks.w` | `Runtime/Chapter5/Rulebooks.cs` | 20 | 1 | stub (21 left) |
| assertions | `inform7/assertions-module/Chapter 6/Rulebooks.w` | `Assertions/Chapter6/Rulebooks.cs` | 30 | 8 | stub (38 left) |
| runtime | `inform7/runtime-module/Chapter 5/Activities.w` | `Runtime/Chapter5/Activities.cs` | 8 | 0 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 6/Activities.w` | `Assertions/Chapter6/Activities.cs` | 7 | 6 | stub (13 left) |
| assertions | `inform7/assertions-module/Chapter 6/Shared Variables.w` | `Assertions/Chapter6/SharedVariables.cs` | 19 | 0 | stub (19 left) |
| runtime | `inform7/runtime-module/Chapter 5/Table Columns.w` | `Runtime/Chapter5/TableColumns.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 5/Equations.w` | `Runtime/Chapter5/Equations.cs` | 4 | 0 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjective Meaning Domains.w` | `Assertions/Chapter8/AdjectiveMeaningDomains.cs` | 17 | 0 | stub (17 left) |
| values | `inform7/values-module/Chapter 3/Literal Lists.w` | `Values/Chapter3/LiteralLists.cs` | 9 | 3 | stub (12 left) |
| values | `inform7/values-module/Chapter 4/Invocations.w` | `Values/Chapter4/Invocations.cs` | 30 | 0 | stub (30 left) |
| runtime | `inform7/runtime-module/Chapter 5/Variables.w` | `Runtime/Chapter5/Variables.cs` | 26 | 1 | stub (27 left) |
| knowledge | `inform7/knowledge-module/Chapter 2/Nonlocal Variables.w` | `Knowledge/Chapter2/NonlocalVariables.cs` | 24 | 1 | stub (25 left) |
| runtime | `inform7/runtime-module/Chapter 5/Properties.w` | `Runtime/Chapter5/Properties.cs` | 25 | 0 | stub (25 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Properties.w` | `Knowledge/Chapter3/Properties.cs` | 21 | 8 | stub (29 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Either-Or Properties.w` | `Knowledge/Chapter3/EitherOrProperties.cs` | 10 | 0 | stub (10 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Valued Properties.w` | `Knowledge/Chapter3/ValuedProperties.cs` | 14 | 0 | stub (14 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Setting Property Relation.w` | `Knowledge/Chapter3/SettingPropertyRelation.cs` | 11 | 1 | stub (12 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Comparative Relations.w` | `Knowledge/Chapter3/ComparativeRelations.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 6/Property Permissions.w` | `Runtime/Chapter6/PropertyPermissions.cs` | 9 | 0 | stub (9 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Conditions of Subjects.w` | `Knowledge/Chapter4/ConditionsOfSubjects.cs` | 3 | 0 | stub (3 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/Property Inferences.w` | `Knowledge/Chapter5/PropertyInferences.cs` | 19 | 0 | stub (19 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/Relation Inferences.w` | `Knowledge/Chapter5/RelationInferences.cs` | 8 | 0 | stub (8 left) |
| imperative | `inform7/imperative-module/Chapter 2/Compile Rvalues.w` | `Imperative/Chapter2/CompileRvalues.cs` | 6 | 0 | stub (6 left) |
| imperative | `inform7/imperative-module/Chapter 3/Local Parking.w` | `Imperative/Chapter3/LocalParking.cs` | 7 | 0 | stub (7 left) |
| imperative | `inform7/imperative-module/Chapter 3/Functions.w` | `Imperative/Chapter3/Functions.cs` | 10 | 0 | stub (10 left) |
| imperative | `inform7/imperative-module/Chapter 3/Phrase Requests.w` | `Imperative/Chapter3/PhraseRequests.cs` | 7 | 0 | stub (7 left) |
| imperative | `inform7/imperative-module/Chapter 3/Closures.w` | `Imperative/Chapter3/Closures.cs` | 4 | 0 | stub (4 left) |
| imperative | `inform7/imperative-module/Chapter 4/Compile Schemas.w` | `Imperative/Chapter4/CompileSchemas.cs` | 10 | 0 | stub (10 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Invocations.w` | `Imperative/Chapter5/CompileInvocations.cs` | 3 | 0 | stub (3 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Arithmetic.w` | `Imperative/Chapter5/CompileArithmetic.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 2/Compilation Units.w` | `Runtime/Chapter2/CompilationUnits.cs` | 10 | 0 | stub (10 left) |
| runtime | `inform7/runtime-module/Chapter 2/Emit Arrays.w` | `Runtime/Chapter2/EmitArrays.cs` | 23 | 0 | stub (23 left) |
| runtime | `inform7/runtime-module/Chapter 2/Short Names.w` | `Runtime/Chapter2/ShortNames.cs` | 4 | 0 | stub (4 left) |
| runtime | `inform7/runtime-module/Chapter 2/General Parsing Routines.w` | `Runtime/Chapter2/GeneralParsingRoutines.cs` | 8 | 0 | stub (8 left) |
| runtime | `inform7/runtime-module/Chapter 4/Responses.w` | `Runtime/Chapter4/Responses.cs` | 12 | 0 | stub (12 left) |
| runtime | `inform7/runtime-module/Chapter 4/Box Quotations.w` | `Runtime/Chapter4/BoxQuotations.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 4/Group Together.w` | `Runtime/Chapter4/GroupTogether.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 4/Looping Over Scope.w` | `Runtime/Chapter4/LoopingOverScope.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 5/Chronology.w` | `Runtime/Chapter5/Chronology.cs` | 7 | 0 | stub (7 left) |
| if | `inform7/if-module/Chapter 4/Action Patterns.w` | `If/Chapter4/ActionPatterns.cs` | 14 | 0 | stub (14 left) |
| runtime | `inform7/runtime-module/Chapter 5/Door Instances.w` | `Runtime/Chapter5/DoorInstances.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 5/Dialogue Beat Instances.w` | `Runtime/Chapter5/DialogueBeatInstances.cs` | 13 | 0 | stub (13 left) |
| runtime | `inform7/runtime-module/Chapter 5/Dialogue Line Instances.w` | `Runtime/Chapter5/DialogueLineInstances.cs` | 12 | 1 | stub (13 left) |
| runtime | `inform7/runtime-module/Chapter 5/Dialogue Choice Instances.w` | `Runtime/Chapter5/DialogueChoiceInstances.cs` | 8 | 0 | stub (8 left) |
| runtime | `inform7/runtime-module/Chapter 5/Kind IDs.w` | `Runtime/Chapter5/KindIDs.cs` | 12 | 0 | stub (12 left) |
| runtime | `inform7/runtime-module/Chapter 5/Actions.w` | `Runtime/Chapter5/Actions.cs` | 15 | 0 | stub (15 left) |
| runtime | `inform7/runtime-module/Chapter 5/Named Action Patterns.w` | `Runtime/Chapter5/NamedActionPatterns.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 5/Test Scripts.w` | `Runtime/Chapter5/TestScripts.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 7/Command Grammars.w` | `Runtime/Chapter7/CommandGrammars.cs` | 18 | 0 | stub (18 left) |
| runtime | `inform7/runtime-module/Chapter 7/Command Grammar Lines.w` | `Runtime/Chapter7/CommandGrammarLines.cs` | 16 | 0 | stub (16 left) |
| runtime | `inform7/runtime-module/Chapter 7/Name Properties.w` | `Runtime/Chapter7/NameProperties.cs` | 5 | 0 | stub (5 left) |
| if | `inform7/if-module/Chapter 3/Spatial Inferences.w` | `If/Chapter3/SpatialInferences.cs` | 16 | 0 | stub (16 left) |
| if | `inform7/if-module/Chapter 4/Action Name Names.w` | `If/Chapter4/ActionNameNames.cs` | 11 | 4 | stub (15 left) |
| if | `inform7/if-module/Chapter 4/Action Semantics.w` | `If/Chapter4/ActionSemantics.cs` | 19 | 0 | stub (19 left) |
| if | `inform7/if-module/Chapter 4/Actions.w` | `If/Chapter4/Actions.cs` | 9 | 0 | stub (9 left) |
| if | `inform7/if-module/Chapter 4/Named Action Patterns.w` | `If/Chapter4/NamedActionPatterns.cs` | 5 | 1 | stub (6 left) |
| if | `inform7/if-module/Chapter 4/Rules Predicated on Actions.w` | `If/Chapter4/RulesPredicatedOnActions.cs` | 15 | 0 | stub (15 left) |
| multimedia | `inform7/multimedia-module/Chapter 2/Figures.w` | `Multimedia/Chapter2/Figures.cs` | 14 | 6 | stub (20 left) |
| multimedia | `inform7/multimedia-module/Chapter 2/Sound Effects.w` | `Multimedia/Chapter2/SoundEffects.cs` | 11 | 5 | stub (16 left) |
| multimedia | `inform7/multimedia-module/Chapter 2/Internal Files.w` | `Multimedia/Chapter2/InternalFiles.cs` | 7 | 0 | stub (7 left) |
| core | `inform7/core-module/Chapter 1/Progress Percentages.w` | `Core/Chapter1/ProgressPercentages.cs` | 5 | 0 | stub (5 left) |
| core | `inform7/core-module/Chapter 2/Supplementary Quotes.w` | `Core/Chapter2/SupplementaryQuotes.cs` | 24 | 0 | stub (24 left) |
| core | `inform7/core-module/Chapter 2/Supplementary Issues.w` | `Core/Chapter2/SupplementaryIssues.cs` | 21 | 0 | stub (21 left) |
| core | `inform7/core-module/Chapter 2/Problems With Source Text.w` | `Core/Chapter2/ProblemsWithSourceText.cs` | 5 | 0 | stub (5 left) |
| assertions | `inform7/assertions-module/Chapter 2/Anaphoric References.w` | `Assertions/Chapter2/AnaphoricReferences.cs` | 8 | 0 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 2/Property Sentences.w` | `Assertions/Chapter2/PropertySentences.cs` | 1 | 7 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 2/Imperative Subtrees.w` | `Assertions/Chapter2/ImperativeSubtrees.cs` | 13 | 1 | stub (14 left) |
| assertions | `inform7/assertions-module/Chapter 3/Pluralisation Requests.w` | `Assertions/Chapter3/PluralisationRequests.cs` | 1 | 1 | stub (2 left) |
| assertions | `inform7/assertions-module/Chapter 3/Define by Table Requests.w` | `Assertions/Chapter3/DefineByTableRequests.cs` | 2 | 4 | stub (6 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Activity Requests.w` | `Assertions/Chapter3/NewActivityRequests.cs` | 1 | 1 | stub (2 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Property Requests.w` | `Assertions/Chapter3/NewPropertyRequests.cs` | 4 | 6 | stub (10 left) |
| assertions | `inform7/assertions-module/Chapter 3/New Adjective Requests.w` | `Assertions/Chapter3/NewAdjectiveRequests.cs` | 1 | 3 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 4/New Property Assertions.w` | `Assertions/Chapter4/NewPropertyAssertions.cs` | 2 | 0 | stub (2 left) |
| assertions | `inform7/assertions-module/Chapter 4/Property Knowledge.w` | `Assertions/Chapter4/PropertyKnowledge.cs` | 4 | 0 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 4/Relation Knowledge.w` | `Assertions/Chapter4/RelationKnowledge.cs` | 3 | 0 | stub (3 left) |
| assertions | `inform7/assertions-module/Chapter 8/Kind Predicates Revisited.w` | `Assertions/Chapter8/KindPredicatesRevisited.cs` | 4 | 0 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 8/The Adjectival Predicates.w` | `Assertions/Chapter8/TheAdjectivalPredicates.cs` | 14 | 0 | stub (14 left) |
| assertions | `inform7/assertions-module/Chapter 8/The Creation Predicates.w` | `Assertions/Chapter8/TheCreationPredicates.cs` | 21 | 0 | stub (21 left) |
| assertions | `inform7/assertions-module/Chapter 8/The Equality Relation Revisited.w` | `Assertions/Chapter8/TheEqualityRelationRevisited.cs` | 8 | 0 | stub (8 left) |
| assertions | `inform7/assertions-module/Chapter 8/Quasinumeric Relations.w` | `Assertions/Chapter8/QuasinumericRelations.cs` | 7 | 0 | stub (7 left) |
| assertions | `inform7/assertions-module/Chapter 8/Listed-In Relations.w` | `Assertions/Chapter8/ListedInRelations.cs` | 7 | 0 | stub (7 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjectives by Phrase.w` | `Assertions/Chapter8/AdjectivesByPhrase.cs` | 4 | 0 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjectives by Condition.w` | `Assertions/Chapter8/AdjectivesByCondition.cs` | 2 | 0 | stub (2 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjectives by Inter Function.w` | `Assertions/Chapter8/AdjectivesByInterFunction.cs` | 3 | 1 | stub (4 left) |
| assertions | `inform7/assertions-module/Chapter 8/Adjectives by Inter Condition.w` | `Assertions/Chapter8/AdjectivesByInterCondition.cs` | 2 | 1 | stub (3 left) |
| assertions | `inform7/assertions-module/Chapter 8/Calculus Utilities.w` | `Assertions/Chapter8/CalculusUtilities.cs` | 17 | 0 | stub (17 left) |
| values | `inform7/values-module/Chapter 2/Lvalues.w` | `Values/Chapter2/Lvalues.cs` | 15 | 0 | stub (15 left) |
| values | `inform7/values-module/Chapter 2/Conditions.w` | `Values/Chapter2/Conditions.cs` | 11 | 0 | stub (11 left) |
| values | `inform7/values-module/Chapter 3/Times of Day.w` | `Values/Chapter3/TimesOfDay.cs` | 5 | 6 | stub (11 left) |
| values | `inform7/values-module/Chapter 4/Enter the S-Parser.w` | `Values/Chapter4/EnterTheSParser.cs` | 3 | 11 | stub (14 left) |
| values | `inform7/values-module/Chapter 4/Type Expressions and Values.w` | `Values/Chapter4/TypeExpressionsAndValues.cs` | 3 | 22 | stub (25 left) |
| values | `inform7/values-module/Chapter 4/Verbal and Relative Clauses.w` | `Values/Chapter4/VerbalAndRelativeClauses.cs` | 7 | 12 | stub (19 left) |
| values | `inform7/values-module/Chapter 4/Conditions and Phrases.w` | `Values/Chapter4/ConditionsAndPhrases.cs` | 3 | 15 | stub (18 left) |
| values | `inform7/values-module/Chapter 4/Parse Invocations.w` | `Values/Chapter4/ParseInvocations.cs` | 4 | 0 | stub (4 left) |
| knowledge | `inform7/knowledge-module/Chapter 2/Instances as Adjectives.w` | `Knowledge/Chapter2/InstancesAsAdjectives.cs` | 4 | 0 | stub (4 left) |
| knowledge | `inform7/knowledge-module/Chapter 2/Preform for Instances.w` | `Knowledge/Chapter2/PreformForInstances.cs` | 1 | 6 | stub (7 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Either-Or Property Adjectives.w` | `Knowledge/Chapter3/EitherOrPropertyAdjectives.cs` | 6 | 0 | stub (6 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/The Provision Relation.w` | `Knowledge/Chapter3/TheProvisionRelation.cs` | 6 | 0 | stub (6 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Same Property Relation.w` | `Knowledge/Chapter3/SamePropertyRelation.cs` | 5 | 1 | stub (6 left) |
| knowledge | `inform7/knowledge-module/Chapter 3/Measurement Adjectives.w` | `Knowledge/Chapter3/MeasurementAdjectives.cs` | 4 | 2 | stub (6 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Variable Subjects.w` | `Knowledge/Chapter4/VariableSubjects.cs` | 11 | 0 | stub (11 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Instance Subjects.w` | `Knowledge/Chapter4/InstanceSubjects.cs` | 8 | 0 | stub (8 left) |
| knowledge | `inform7/knowledge-module/Chapter 4/Relation Subjects.w` | `Knowledge/Chapter4/RelationSubjects.cs` | 10 | 0 | stub (10 left) |
| knowledge | `inform7/knowledge-module/Chapter 5/Indefinite Appearance.w` | `Knowledge/Chapter5/IndefiniteAppearance.cs` | 2 | 0 | stub (2 left) |
| imperative | `inform7/imperative-module/Chapter 3/Local Variables.w` | `Imperative/Chapter3/LocalVariables.cs` | 36 | 3 | stub (39 left) |
| imperative | `inform7/imperative-module/Chapter 3/Temporary Variables.w` | `Imperative/Chapter3/TemporaryVariables.cs` | 8 | 0 | stub (8 left) |
| imperative | `inform7/imperative-module/Chapter 4/Compile Atoms.w` | `Imperative/Chapter4/CompileAtoms.cs` | 3 | 0 | stub (3 left) |
| imperative | `inform7/imperative-module/Chapter 4/Compile Propositions.w` | `Imperative/Chapter4/CompilePropositions.cs` | 12 | 0 | stub (12 left) |
| imperative | `inform7/imperative-module/Chapter 4/Cinders and Deferrals.w` | `Imperative/Chapter4/CindersAndDeferrals.cs` | 9 | 0 | stub (9 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Invocations As Calls.w` | `Imperative/Chapter5/CompileInvocationsAsCalls.cs` | 3 | 0 | stub (3 left) |
| imperative | `inform7/imperative-module/Chapter 5/Compile Solutions to Equations.w` | `Imperative/Chapter5/CompileSolutionsToEquations.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 2/Emit Code.w` | `Runtime/Chapter2/EmitCode.cs` | 34 | 0 | stub (34 left) |
| runtime | `inform7/runtime-module/Chapter 2/Interventions.w` | `Runtime/Chapter2/Interventions.cs` | 3 | 0 | stub (3 left) |
| runtime | `inform7/runtime-module/Chapter 2/Shared Variables.w` | `Runtime/Chapter2/SharedVariables.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 2/Default Values.w` | `Runtime/Chapter2/DefaultValues.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 2/Equality Schemas.w` | `Runtime/Chapter2/EqualitySchemas.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 2/Showme Command.w` | `Runtime/Chapter2/ShowmeCommand.cs` | 9 | 0 | stub (9 left) |
| runtime | `inform7/runtime-module/Chapter 2/Here, Nowhere and Everywhere.w` | `Runtime/Chapter2/HereNowhereAndEverywhere.cs` | 3 | 0 | stub (3 left) |
| runtime | `inform7/runtime-module/Chapter 2/Index Extensions.w` | `Runtime/Chapter2/IndexExtensions.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 3/Generic Module.w` | `Runtime/Chapter3/GenericModule.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 4/Enclosures.w` | `Runtime/Chapter4/Enclosures.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 4/List Literals.w` | `Runtime/Chapter4/ListLiterals.cs` | 9 | 0 | stub (9 left) |
| runtime | `inform7/runtime-module/Chapter 4/Text Literals.w` | `Runtime/Chapter4/TextLiterals.cs` | 9 | 0 | stub (9 left) |
| runtime | `inform7/runtime-module/Chapter 4/Relation Literals.w` | `Runtime/Chapter4/RelationLiterals.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 4/Stored Action Literals.w` | `Runtime/Chapter4/StoredActionLiterals.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 4/Version Number Literals.w` | `Runtime/Chapter4/VersionNumberLiterals.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 5/Backdrop Instances.w` | `Runtime/Chapter5/BackdropInstances.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 5/Region Instances.w` | `Runtime/Chapter5/RegionInstances.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 5/Scene Instances.w` | `Runtime/Chapter5/SceneInstances.cs` | 7 | 0 | stub (7 left) |
| runtime | `inform7/runtime-module/Chapter 5/Multimedia.w` | `Runtime/Chapter5/Multimedia.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 6/Bibliographic Data.w` | `Runtime/Chapter6/BibliographicData.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 6/The Player.w` | `Runtime/Chapter6/ThePlayer.cs` | 4 | 0 | stub (4 left) |
| runtime | `inform7/runtime-module/Chapter 6/The Map.w` | `Runtime/Chapter6/TheMap.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 6/Property Values.w` | `Runtime/Chapter6/PropertyValues.cs` | 6 | 0 | stub (6 left) |
| runtime | `inform7/runtime-module/Chapter 6/Action Bitmap Property.w` | `Runtime/Chapter6/ActionBitmapProperty.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 6/Phrasebook Index.w` | `Runtime/Chapter6/PhrasebookIndex.cs` | 6 | 2 | stub (8 left) |
| runtime | `inform7/runtime-module/Chapter 6/Mapping Hints.w` | `Runtime/Chapter6/MappingHints.cs` | 2 | 0 | stub (2 left) |
| runtime | `inform7/runtime-module/Chapter 6/Inferences.w` | `Runtime/Chapter6/Inferences.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 7/Command Grammar Tokens.w` | `Runtime/Chapter7/CommandGrammarTokens.cs` | 1 | 0 | stub (1 left) |
| runtime | `inform7/runtime-module/Chapter 7/Kind GPRs.w` | `Runtime/Chapter7/KindGPRs.cs` | 5 | 0 | stub (5 left) |
| runtime | `inform7/runtime-module/Chapter 7/Parse Name Properties.w` | `Runtime/Chapter7/ParseNameProperties.cs` | 16 | 0 | stub (16 left) |
| if | `inform7/if-module/Chapter 2/The iFiction Record.w` | `If/Chapter2/TheIFictionRecord.cs` | 2 | 0 | stub (2 left) |
| if | `inform7/if-module/Chapter 3/Everywhere, Nowhere and Here.w` | `If/Chapter3/EverywhereNowhereAndHere.cs` | 16 | 0 | stub (16 left) |
| if | `inform7/if-module/Chapter 3/Spatial Relations.w` | `If/Chapter3/SpatialRelations.cs` | 5 | 0 | stub (5 left) |
| if | `inform7/if-module/Chapter 3/Persons.w` | `If/Chapter3/Persons.cs` | 2 | 0 | stub (2 left) |
| if | `inform7/if-module/Chapter 3/The Player.w` | `If/Chapter3/ThePlayer.cs` | 10 | 3 | stub (13 left) |
| if | `inform7/if-module/Chapter 3/Devices.w` | `If/Chapter3/Devices.cs` | 3 | 1 | stub (4 left) |
| if | `inform7/if-module/Chapter 3/The Score.w` | `If/Chapter3/TheScore.cs` | 5 | 2 | stub (7 left) |
| if | `inform7/if-module/Chapter 4/Action Kinds.w` | `If/Chapter4/ActionKinds.cs` | 10 | 0 | stub (10 left) |
| if | `inform7/if-module/Chapter 4/Action Conditions.w` | `If/Chapter4/ActionConditions.cs` | 6 | 0 | stub (6 left) |
| if | `inform7/if-module/Chapter 4/Action Variables.w` | `If/Chapter4/ActionVariables.cs` | 3 | 2 | stub (5 left) |
| if | `inform7/if-module/Chapter 4/Parse Clauses.w` | `If/Chapter4/ParseClauses.cs` | 4 | 5 | stub (9 left) |
| if | `inform7/if-module/Chapter 6/Dialogue Relations.w` | `If/Chapter6/DialogueRelations.cs` | 5 | 0 | stub (5 left) |
| multimedia | `inform7/multimedia-module/Chapter 2/Resource Finder.w` | `Multimedia/Chapter2/ResourceFinder.cs` | 3 | 0 | stub (3 left) |
| values | `inform7/values-module/Chapter 3/Parsing Literals.w` | `Values/Chapter3/ParsingLiterals.cs` | 0 | 6 | stub (6 left) |
| values | `inform7/values-module/Chapter 3/Literal Version Numbers.w` | `Values/Chapter3/LiteralVersionNumbers.cs` | 0 | 1 | stub (1 left) |

## Callbacks

Upstream's `*_CALLBACK` definitions in the compiler group: each names the compiler function which a lower module calls. In Quiddity each is a hook on the lower module, which the compiler installs.

| Callback | Upstream function | C# method |
|---|---|---|
| `ADAPTIVE_NUMBER_LINGUISTICS_CALLBACK` | `Naming__adaptive_number` | `Naming.AdaptiveNumber` |
| `ADAPTIVE_PERSON_LINGUISTICS_CALLBACK` | `Naming__adaptive_person` | `Naming.AdaptivePerson` |
| `ADJECTIVE_COMPILATION_LINGUISTICS_CALLBACK` | `RTAdjectives__initialise_compilation_data` | `RTAdjectives.InitialiseCompilationData` |
| `ADJECTIVE_MEANING_LINGUISTICS_CALLBACK` | `AdjectiveAmbiguity__new_set` | `AdjectiveAmbiguity.NewSet` |
| `ADJECTIVE_NAME_VETTING_LINGUISTICS_CALLBACK` | `AdjectivalDefinitionFamily__vet_name` | `AdjectivalDefinitionFamily.VetName` |
| `ALLOW_OF_LINGUISTICS_CALLBACK` | `Classifying__allow_of` | `Classifying.AllowOf` |
| `AMBIGUITY_JOIN_SYNTAX_CALLBACK` | `Dash__ambiguity_join` | `Dash.AmbiguityJoin` |
| `ANNOTATION_COPY_SYNTAX_CALLBACK` | `CoreSyntax__copy_annotations` | `CoreSyntax.CopyAnnotations` |
| `ANNOTATION_PERMISSIONS_SYNTAX_CALLBACK` | `CoreSyntax__grant_annotation_permissions` | `CoreSyntax.GrantAnnotationPermissions` |
| `BINARY_PREDICATE_CREATED_CALCULUS_CALLBACK` | `RelationRequests__register_name` | `RelationRequests.RegisterName` |
| `DETECT_NOTHING_CALCULUS_CALLBACK` | `Rvalues__is_nothing_object_constant` | `Rvalues.IsNothingObjectConstant` |
| `DETERMINE_SCALE_FACTOR_KINDS_CALLBACK` | `LiteralPatterns__scale_factor` | `LiteralPatterns.ScaleFactor` |
| `EM_ALLOW_BLANK_TEST_LEXICON_CALLBACK` | `MeaningCodes__allow_blank` | `MeaningCodes.AllowBlank` |
| `EM_CASE_SENSITIVITY_TEST_LEXICON_CALLBACK` | `MeaningCodes__case_sensitivity` | `MeaningCodes.CaseSensitivity` |
| `EM_IGNORE_DEFINITE_ARTICLE_TEST_LEXICON_CALLBACK` | `MeaningCodes__ignore_definite_article` | `MeaningCodes.IgnoreDefiniteArticle` |
| `ENDING_MESSAGE_PROBLEMS_CALLBACK` | `TextSubstitutions__append_text_substitution_proviso` | `TextSubstitutions.AppendTextSubstitutionProviso` |
| `END_PROBLEM_FILE_PROBLEMS_CALLBACK` | `UsingProblems__end_problems_report` | `UsingProblems.EndProblemsReport` |
| `FIRST_PROBLEMS_CALLBACK` | `UsingProblems__html_outcome_failed` | `UsingProblems.HtmlOutcomeFailed` |
| `FORMAT_CONSOLE_PROBLEMS_CALLBACK` | `UsingProblems__console_format` | `UsingProblems.ConsoleFormat` |
| `HIERARCHY_ALLOWS_SOMETIMES_MATCH_KINDS_CALLBACK` | `KindSubjects__allow_sometimes` | `KindSubjects.AllowSometimes` |
| `HIERARCHY_GET_SUPER_KINDS_CALLBACK` | `KindSubjects__super` | `KindSubjects.Super` |
| `HIERARCHY_MOVE_KINDS_CALLBACK` | `KindSubjects__move_within` | `KindSubjects.MoveWithin` |
| `HIERARCHY_VETO_MOVE_KINDS_CALLBACK` | `KindSubjects__set_subkind_notify` | `KindSubjects.SetSubkindNotify` |
| `INFORMATIONAL_ADDENDA_PROBLEMS_CALLBACK` | `UsingProblems__final_report` | `UsingProblems.FinalReport` |
| `IS_SENTENCE_NODE_SYNTAX_CALLBACK` | `CoreSyntax__second_level` | `CoreSyntax.SecondLevel` |
| `LOG_UNENUMERATED_NODE_TYPES_SYNTAX_CALLBACK` | `MeaningCodes__log_meaning_code` | `MeaningCodes.LogMeaningCode` |
| `MORE_NODE_METADATA_SETUP_SYNTAX_CALLBACK` | `CoreSyntax__create_node_types` | `CoreSyntax.CreateNodeTypes` |
| `MORE_PREFORM_OPTIMISER_WORDS_CALLBACK` | `CorePreform__set_core_internal_requirements` | `CorePreform.SetCoreInternalRequirements` |
| `NEW_BASE_KINDS_CALLBACK` | `KindSubjects__new_base_kind_notify` | `KindSubjects.NewBaseKindNotify` |
| `NEW_NONSTRUCTURAL_SENTENCE_SYNTAX_CALLBACK` | `MajorNodes__extra_sentence` | `MajorNodes.ExtraSentence` |
| `NOTIFY_NATURAL_LANGUAGE_KINDS_CALLBACK` | `Assertions__Creator__stock_nl_kind` | `AssertionsCreator.StockNlKind` |
| `NOUN_COMPILATION_LINGUISTICS_CALLBACK` | `NounIdentifiers__initialise_noun_compilation` | `NounIdentifiers.InitialiseNounCompilation` |
| `NOUN_DISAMBIGUATION_LINGUISTICS_CALLBACK` | `NameResolution__choose_highest_scoring_noun` | `NameResolution.ChooseHighestScoringNoun` |
| `PARENTAGE_EXCEPTIONS_SYNTAX_CALLBACK` | `CoreSyntax__parentage_exceptions` | `CoreSyntax.ParentageExceptions` |
| `PARENTAGE_PERMISSIONS_SYNTAX_CALLBACK` | `CoreSyntax__grant_parentage_permissions` | `CoreSyntax.GrantParentagePermissions` |
| `PATH_INDEX_CALLBACK` | `Task__index_path` | `Task.IndexPath` |
| `PREFORM_ERROR_INFLECTIONS_CALLBACK` | `CorePreform__inflections_problem` | `CorePreform.InflectionsProblem` |
| `PREFORM_ERROR_WORDS_CALLBACK` | `CorePreform__preform_error` | `CorePreform.PreformError` |
| `PROBLEM_CALCULUS_CALLBACK` | `CalculusProblems__issue_problem` | `CalculusProblems.IssueProblem` |
| `PROBLEM_KINDS_CALLBACK` | `KindsProblems__kinds_problem_handler` | `KindsProblems.KindsProblemHandler` |
| `PROBLEM_LEXICON_CALLBACK` | `MeaningCodes__linguistics_problem_handler` | `MeaningCodes.LinguisticsProblemHandler` |
| `PRODUCE_NOTHING_VALUE_CALCULUS_CALLBACK` | `Specifications__nothing` | `Specifications.Nothing` |
| `REGISTER_NOUN_KINDS_CALLBACK` | `RTKindDeclarations__register` | `RTKindDeclarations.Register` |
| `START_PROBLEM_FILE_PROBLEMS_CALLBACK` | `UsingProblems__start_problems_report` | `UsingProblems.StartProblemsReport` |
| `TRACING_LINGUISTICS_CALLBACK` | `MajorNodes__trace_parsing` | `MajorNodes.TraceParsing` |
| `UNKNOWN_PREFORM_RESULT_SYNTAX_CALLBACK` | `Specifications__new_UNKNOWN` | `Specifications.NewUNKNOWN` |
| `VC_COMPILATION_INFLECTIONS_CALLBACK` | `RTVerbs__initialise_vc` | `RTVerbs.InitialiseVc` |
| `VERB_COMPILATION_LINGUISTICS_CALLBACK` | `RTVerbs__initialise_verb` | `RTVerbs.InitialiseVerb` |
| `VERB_FORM_COMPILATION_LINGUISTICS_CALLBACK` | `RTVerbs__initialise_verb_form` | `RTVerbs.InitialiseVerbForm` |

## Macros

Upstream's macros which take arguments, or whose value is not a number, are not generated; they are ported by hand where they are used.

- `inform7/core-module/Chapter 1/How To Compile.w`: `BENCH`
- `inform7/core-module/Chapter 1/Inform-Only Nodes and Annotations.w`: `IMMUTABLE_NODE`
- `inform7/core-module/Chapter 2/Using Problems.w`: `PROBLEMS_HTML_EMITTER`
- `inform7/core-module/Chapter 3/Plugin Calls.w`: `PLUGINS_CALL`, `PLUGINS_CALLV`
- `inform7/assertions-module/Chapter 4/Name Resolution.w`: `LOOP_OVER_NOUNS_UNDER`, `LOOP_OVER_NT_SEARCH_LIST`
- `inform7/assertions-module/Chapter 4/Assertions.w`: `NAME_DESCRIPTION_CLASH_NOTE`
- `inform7/assertions-module/Chapter 5/Rule Family.w`: `RFD_FEATURE_DATA`, `CREATE_RFD_FEATURE_DATA`
- `inform7/assertions-module/Chapter 5/Runtime Context Data.w`: `RCD_FEATURE_DATA`, `CREATE_RCD_FEATURE_DATA`
- `inform7/assertions-module/Chapter 6/Booking Lists.w`: `LOOP_OVER_BOOKINGS`, `LOOP_OVER_BOOKINGS_WITH_PREV`
- `inform7/assertions-module/Chapter 7/Tables.w`: `TABLE_NAMES_MATCH`, `TABLE_NUMBERS_MATCH`
- `inform7/assertions-module/Chapter 8/The Universal Relation.w`: `VERB_MEANING_UNIVERSAL_CALCULUS_RELATION`
- `inform7/values-module/Chapter 2/Specifications.w`: `VALUE_TO_KIND_FUNCTION`, `RVALUE_TO_KIND_FUNCTION`, `NP_IS_DESCRIPTIVE`, `NP_TO_PROPOSITION`
- `inform7/values-module/Chapter 2/Rvalues.w`: `CONV_FROM`, `CONV_TO`, `COMPARE_CONSTANTS_USING`, `KCOMPARE_CONSTANTS_USING`, `KKCOMPARE_CONSTANTS_USING`, `KCOMPARE_CONSTANTS`, `VALUE_TO_RELATION_FUNCTION`
- `inform7/values-module/Chapter 2/Descriptions.w`: `LOOP_THROUGH_ADJECTIVE_LIST`
- `inform7/values-module/Chapter 3/Literal Patterns.w`: `LITERAL_FORMS_LOOP`, `ISSUING_LP_PROBLEM`
- `inform7/values-module/Chapter 4/Invocation Lists.w`: `LOOP_THROUGH_INVOCATION_LIST`
- `inform7/values-module/Chapter 5/Dash.w`: `DASH_MODE_ENTER`, `DASH_MODE_CREATE`, `DASH_MODE_EXIT`, `TEST_DASH_MODE`, `LOG_DASH`, `SWITCH_CONTEXT_AND_RECURSE`, `BEGIN_DASH_MODE`, `END_DASH_MODE`, `THIS_IS_A_GROSSER_THAN_GROSS_PROBLEM`, `THIS_IS_A_GROSS_PROBLEM`, `THIS_IS_AN_ORDINARY_PROBLEM`, `LOG_DASH_LEFT`, `THIS_IS_AN_INTERESTING_PROBLEM`
- `inform7/knowledge-module/Chapter 1/Knowledge Module.w`: `TERM_DOMAIN_CALCULUS_TYPE`, `TERM_DOMAIN_WORDING_FUNCTION`, `TERM_DOMAIN_TO_KIND_FUNCTION`, `TERM_DOMAIN_FROM_KIND_FUNCTION`
- `inform7/knowledge-module/Chapter 1/Assert Propositions.w`: `PROTECTED_MODEL_PROCEDURE`
- `inform7/knowledge-module/Chapter 2/Instances.w`: `LOOP_OVER_INSTANCES`
- `inform7/knowledge-module/Chapter 2/Ordering Instances.w`: `NEXT_IN_INSTANCE_ORDERING`, `LOOP_THROUGH_INSTANCE_ORDERING`, `FIRST_IN_INSTANCE_ORDERING`
- `inform7/knowledge-module/Chapter 4/Inference Subjects.w`: `ATTACH_FEATURE_DATA_TO_SUBJECT`, `FEATURE_DATA_ON_SUBJECT`, `FEATURE_DATA_ON_INSTANCE`
- `inform7/knowledge-module/Chapter 4/Property Permissions.w`: `LOOP_OVER_PERMISSIONS_FOR_PROPERTY`, `LOOP_OVER_PERMISSIONS_FOR_INFS`, `PP_FEATURE_DATA`, `CREATE_PP_FEATURE_DATA`
- `inform7/knowledge-module/Chapter 5/Inferences.w`: `POSITIVE_KNOWLEDGE_LOOP`, `KNOWLEDGE_LOOP`
- `inform7/imperative-module/Chapter 2/Matching Action Patterns.w`: `CPMC_NEEDED`, `CPMC_RANGE`
- `inform7/imperative-module/Chapter 3/Stack Frames.w`: `KIND_VARIABLE_FROM_CONTEXT`
- `inform7/imperative-module/Chapter 3/Local Variable Slates.w`: `LOOP_OVER_LOCALS`, `LOOP_OVER_LOCALS_IN_FRAME`
- `inform7/runtime-module/Chapter 2/Hierarchy.w`: `H_BEGIN`, `H_BEGIN_AP`, `H_PKG`, `H_C_T`, `H_C_G`, `H_C_S`, `H_C_P`, `H_C_U`, `H_C_I`, `H_F_T`, `H_F_G`, `H_F_S`, `H_F_P`, `H_F_U`, `H_D_T`, `H_BEGIN_DECLARATIONS`, `H_END`, `H_CURRENT`, `H_END_DECLARATIONS`
- `inform7/runtime-module/Chapter 2/Instance Counting.w`: `COUNTING_DATA`, `INSTANCE_COUNT`
- `inform7/runtime-module/Chapter 5/Kind Constructors.w`: `RETURN_INAME_IN`, `RETURN_AVAILABLE_INAME_IN`, `PASS_KC_FUNCTION`
- `inform7/if-module/Chapter 2/Release Instructions.w`: `zbyte`
- `inform7/if-module/Chapter 3/Spatial Model.w`: `SPATIAL_DATA`
- `inform7/if-module/Chapter 3/Backdrops.w`: `BACKDROPS_DATA`
- `inform7/if-module/Chapter 3/Regions.w`: `REGIONS_DATA`
- `inform7/if-module/Chapter 3/The Map.w`: `MAP_DATA`, `MAP_EXIT`
- `inform7/if-module/Chapter 3/Scenes.w`: `SCENES_DATA`, `scenes_data`
- `inform7/if-module/Chapter 4/Action Name Lists.w`: `LOOP_THROUGH_ANL`, `LOOP_THROUGH_ANL_CLAUSES`
- `inform7/if-module/Chapter 4/Action Pattern Clauses.w`: `LOOP_OVER_AP_CLAUSES`
- `inform7/if-module/Chapter 5/Parsing Plugin.w`: `PARSING_DATA`, `PARSING_DATA_FOR_SUBJ`
- `inform7/if-module/Chapter 5/Command Grammar Lines.w`: `LOOP_THROUGH_UNSORTED_CG_LINES`, `LOOP_THROUGH_SORTED_CG_LINES`, `LOOP_THROUGH_CG_TOKENS`
- `inform7/if-module/Chapter 5/Command Grammar Tokens.w`: `GRAMMAR_PUNCTUATION_MARKS`
- `inform7/if-module/Chapter 6/Performance Styles.w`: `PERFORMANCE_STYLES_DATA`, `performance_styles_data`
- `inform7/Chapter 1/Main.w`: `PROGRAM_NAME`

## Renamed

Names which the generator changed to avoid clashes with existing types, namespaces or members.

- class CompilationSettings (core): -> CoreCompilationSettings
- class Assertions (assertions): -> AssertionsAssertions
- method BibliographicData__bibliographic_data: BibliographicData -> BibliographicDataFn
- class ReleaseInstructions (if): -> IfReleaseInstructions
- class Main (main): -> MainMain
- class Functions (imperative): -> ImperativeFunctions
- class ActionSemantics (if): -> IfActionSemantics
- class Problems (core): -> CoreProblems
- class StandardProblems (core): -> CoreStandardProblems

## Structures Used by Value

These compiler structures are held by value somewhere upstream (as a field, global or parameter). In C# they are classes, so a copy must be made explicitly wherever upstream copies one.

- `I7_local_variable` (`I7LocalVariable`)
- `action_compilation_data` (`ActionCompilationData`)
- `action_naming_data` (`ActionNamingData`)
- `action_pattern` (`ActionPattern`)
- `action_semantics` (`ActionSemantics`)
- `activity_compilation_data` (`ActivityCompilationData`)
- `adjective_domain_data` (`AdjectiveDomainData`)
- `adjective_task_data` (`AdjectiveTaskData`)
- `anl_item` (`AnlItem`)
- `anl_parsing_data` (`AnlParsingData`)
- `assemblies_data` (`AssembliesData`)
- `block_stack` (`BlockStack`)
- `booking_commentary` (`BookingCommentary`)
- `bp_compilation_data` (`BpCompilationData`)
- `cg_compilation_data` (`CgCompilationData`)
- `cg_line_compilation_data` (`CgLineCompilationData`)
- `compilation_settings` (`CompilationSettings`)
- `csi_state` (`CsiState`)
- `determination_type` (`DeterminationType`)
- `determination_type_term` (`DeterminationTypeTerm`)
- `dialogue_beat_compilation_data` (`DialogueBeatCompilationData`)
- `dialogue_choice_compilation_data` (`DialogueChoiceCompilationData`)
- `dialogue_line_compilation_data` (`DialogueLineCompilationData`)
- `equation_compilation_data` (`EquationCompilationData`)
- `focus` (`Focus`)
- `function_under_compilation` (`FunctionUnderCompilation`)
- `gpr_kit` (`GprKit`)
- `heading_compilation_data` (`HeadingCompilationData`)
- `heap_allocation` (`HeapAllocation`)
- `id_compilation_data` (`IdCompilationData`)
- `id_options_data` (`IdOptionsData`)
- `id_runtime_context_data` (`IdRuntimeContextData`)
- `id_type_data` (`IdTypeData`)
- `id_type_token` (`IdTypeToken`)
- `inline_details` (`InlineDetails`)
- `instance_compilation_data` (`InstanceCompilationData`)
- `kind_constructor_compilation_data` (`KindConstructorCompilationData`)
- `literal_pattern_compilation_data` (`LiteralPatternCompilationData`)
- `literal_pattern_element` (`LiteralPatternElement`)
- `literal_pattern_token` (`LiteralPatternToken`)
- `locals_slate` (`LocalsSlate`)
- `lp_specification` (`LpSpecification`)
- `matrix_entry` (`MatrixEntry`)
- `measurement_compilation_data` (`MeasurementCompilationData`)
- `nap_compilation_data` (`NapCompilationData`)
- `nonlocal_variable_emission` (`NonlocalVariableEmission`)
- `nro_compilation_data` (`NroCompilationData`)
- `operand_emission_data` (`OperandEmissionData`)
- `outcomes` (`Outcomes`)
- `parsing_compilation_data` (`ParsingCompilationData`)
- `pass_state` (`PassState`)
- `phrase_block` (`PhraseBlock`)
- `possession_marker` (`PossessionMarker`)
- `property_compilation_data` (`PropertyCompilationData`)
- `property_permission_compilation_data` (`PropertyPermissionCompilationData`)
- `relation_request_term` (`RelationRequestTerm`)
- `rule_compilation_data` (`RuleCompilationData`)
- `rule_response` (`RuleResponse`)
- `rulebook_compilation_data` (`RulebookCompilationData`)
- `rulebook_match` (`RulebookMatch`)
- `say_details` (`SayDetails`)
- `scene_end` (`SceneEnd`)
- `stack_frame` (`StackFrame`)
- `table_column_compilation_data` (`TableColumnCompilationData`)
- `table_column_usage` (`TableColumnUsage`)
- `table_column_usage_compilation_data` (`TableColumnUsageCompilationData`)
- `table_compilation_data` (`TableCompilationData`)
- `test_scenario_compilation_data` (`TestScenarioCompilationData`)
- `tokens_packet` (`TokensPacket`)
- `understanding_reference` (`UnderstandingReference`)
- `unicode_point` (`UnicodePoint`)
- `use_option_compilation_data` (`UseOptionCompilationData`)
- `variable_compilation_data` (`VariableCompilationData`)
