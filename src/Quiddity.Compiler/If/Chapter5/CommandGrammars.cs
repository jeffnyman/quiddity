// Ported from Inform 7, if module: Chapter 5/Command Grammars.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.If;

/// <summary>Upstream's <c>command_grammar</c>.</summary>
public sealed class CommandGrammar : Allocated
{
    public int CgIs;
    public ParseNode? WhereCgCreated;
    public DeterminationType CgType = new();
    public CgLine? FirstLine;
    public CgLine? SortedFirstLine;
    public int Slashed;
    public int Determined;
    public Wording Command;
    public Wording[] AliasedCommand = new Wording[32];
    public int NoAliasedCommands;
    public Wording TokenName;
    public InferenceSubject? SubjUnderstood;
    public Kind? KindUnderstood;
    public Property? PrnUnderstood;
    public CgCompilationData CompilationData = new();
}

public sealed partial class IFModule
{
    public const int CgIsCommand = 1; // CG_IS_COMMAND
    public const int CgIsToken = 2; // CG_IS_TOKEN
    public const int CgIsSubject = 3; // CG_IS_SUBJECT
    public const int CgIsValue = 4; // CG_IS_VALUE
    public const int CgIsConsult = 5; // CG_IS_CONSULT
    public const int CgIsPropertyName = 6; // CG_IS_PROPERTY_NAME
    public const int MaxAliasedCommands = 32; // MAX_ALIASED_COMMANDS
    public const int MaxLinesPerGrammar = 32; // MAX_LINES_PER_GRAMMAR

    public CommandGrammar? ConsultationGv; // consultation_gv
}

public static partial class CommandGrammars
{
    public static CommandGrammar? CgNew(CompilerModule cm, int cgIs) =>
        throw Seam.NotPorted("CommandGrammars__cg_new");

    public static void Log(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__log");

    public static Wording GetVerbText(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__get_verb_text");

    public static int CgIsGenuinelyVerbal(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__cg_is_genuinely_verbal");

    public static CommandGrammar? ForCommandVerb(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__for_command_verb");

    public static CommandGrammar? ForCommandVerbCreating(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__for_command_verb_creating");

    public static void AddAlias(CompilerModule cm, CommandGrammar? cg, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__add_alias");

    public static void RemoveCommand(CompilerModule cm, CommandGrammar? cg, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__remove_command");

    public static void RemoveAction(CompilerModule cm, CommandGrammar? cg, ActionName? an) =>
        throw Seam.NotPorted("CommandGrammars__remove_action");

    public static CommandGrammar? NewNamedToken(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__new_named_token");

    public static CommandGrammar? NamedTokenByName(CompilerModule cm, Wording W) =>
        throw Seam.NotPorted("CommandGrammars__named_token_by_name");

    public static void NewTranslatedToken(CompilerModule cm, Wording W, ParseNode? id) =>
        throw Seam.NotPorted("CommandGrammars__new_translated_token");

    public static CommandGrammar? ForSubject(CompilerModule cm, InferenceSubject? subj) =>
        throw Seam.NotPorted("CommandGrammars__for_subject");

    public static CommandGrammar? ForKind(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("CommandGrammars__for_kind");

    public static CommandGrammar? GetParsingGrammar(CompilerModule cm, Kind? K) =>
        throw Seam.NotPorted("CommandGrammars__get_parsing_grammar");

    public static void PrepareConsultationCg(CompilerModule cm) =>
        throw Seam.NotPorted("CommandGrammars__prepare_consultation_cg");

    public static CommandGrammar? GetConsultationCg(CompilerModule cm) =>
        throw Seam.NotPorted("CommandGrammars__get_consultation_cg");

    public static CommandGrammar? ForPrn(CompilerModule cm, Property? prn) =>
        throw Seam.NotPorted("CommandGrammars__for_prn");

    public static int IsEmpty(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__is_empty");

    public static void AddLine(CompilerModule cm, CommandGrammar? cg, CgLine? cgl) =>
        throw Seam.NotPorted("CommandGrammars__add_line");

    public static Kind? GetKindMatched(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__get_kind_matched");

    public static void Prepare(CompilerModule cm) =>
        throw Seam.NotPorted("CommandGrammars__prepare");

    public static ParseNode? Determine(CompilerModule cm, CommandGrammar? cg, int depth) =>
        throw Seam.NotPorted("CommandGrammars__determine");

    public static void SortCommandGrammar(CompilerModule cm, CommandGrammar? cg) =>
        throw Seam.NotPorted("CommandGrammars__sort_command_grammar");
}
