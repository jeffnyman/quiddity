// Ported from Inform 7, imperative module: Chapter 3/Phrase Requests.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Compiler.Imperative;

/// <summary>Upstream's <c>to_phrase_request</c>.</summary>
public sealed class ToPhraseRequest : Allocated
{
    public IdBody? CompileFrom;
    public Kind? ReqKind;
    public Kind?[] KvInterpretation = new Kind?[27];
    public InterName? ReqIname;
    public InterName? MdIname;
}

public static partial class PhraseRequests
{
    public static InterName? SimpleRequest(CompilerModule cm, IdBody? idb, Kind? reqKind) =>
        throw Seam.NotPorted("PhraseRequests__simple_request");

    public static InterName? ComplexRequest(CompilerModule cm, IdBody? idb, Kind? reqKind, KindVariableDeclaration? kvd, Wording W) =>
        throw Seam.NotPorted("PhraseRequests__complex_request");

    public static ToPhraseRequest? RequestInner(CompilerModule cm, IdBody? idb, Kind? K, KindVariableDeclaration? kvd, Wording W) =>
        throw Seam.NotPorted("PhraseRequests__request_inner");

    public static Kind? KindOfRequest(CompilerModule cm, ToPhraseRequest? req) =>
        throw Seam.NotPorted("PhraseRequests__kind_of_request");

    public static Kind?[]? KindVariablesForRequest(CompilerModule cm, ToPhraseRequest? req) =>
        throw Seam.NotPorted("PhraseRequests__kind_variables_for_request");

    public static void CompilationAgent(CompilerModule cm, CompilationSubtask? task) =>
        throw Seam.NotPorted("PhraseRequests__compilation_agent");

    public static void InvokeToBegin(CompilerModule cm) =>
        throw Seam.NotPorted("PhraseRequests__invoke_to_begin");
}
