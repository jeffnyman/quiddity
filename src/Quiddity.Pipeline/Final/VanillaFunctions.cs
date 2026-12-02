// Ported from Inform 7, inter/final-module: Chapter 2/Vanilla Functions.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Final;

/// <summary>
/// What Vanilla knows about a function (upstream's <c>vanilla_function</c>). It is
/// stored as the translation data of the function's name symbol.
/// </summary>
public sealed class VanillaFunction : Allocated
{
    public TextStream Identifier { get; set; } = null!;

    /// <summary>The I7 phrase syntax, empty for functions from kits.</summary>
    public TextStream PhraseSyntax { get; set; } = null!;

    /// <summary>The names of the local variables.</summary>
    public List<TextStream> Locals { get; } = [];
    public InterTreeNode? FunctionBody { get; set; }
    public bool TakesVariableArguments { get; set; }
    public int MaxArity { get; set; }
    public int FormalArity { get; set; }
}

/// <summary>How Vanilla declares functions (upstream's <c>VanillaFunctions::</c>).</summary>
public static class VanillaFunctions
{
    /// <summary>Creates a <see cref="VanillaFunction"/> for each function, and predeclares it.</summary>
    public static void PredeclareFunctions(CodeGeneration gen) =>
        InterTree.Traverse(gen.From, PredeclareThis, gen, null, (int)InterInstruction.PackageIst);

    public static void PredeclareThis(InterTree I, InterTreeNode P, object? state)
    {
        var gen = (CodeGeneration)state!;
        var fnS = PackageInstruction.NameSymbol(PackageInstruction.AtThisHead(P));
        if (PackageInstruction.IsFunction(fnS))
        {
            var vf = New(gen, fnS!);
            Generators.PredeclareFunction(gen, vf);
        }
    }

    /// <summary>
    /// A synopsis of the phrase syntax usable in an identifier: for "To award (N -
    /// number) points to (P - person)", <c>award_X_points_to_X</c>.
    /// </summary>
    public static void SyntaxSynopsis(TextStream? OUT, VanillaFunction vf)
    {
        var md = vf.PhraseSyntax;
        var bracketed = false;
        for (var i = 3; i < Str.Len(md); i++)
        {
            var c = Str.GetAt(md, i);
            if (bracketed)
            {
                if (c == ')') bracketed = false;
            }
            else if (c == '(')
            {
                Streams.PutC('X', OUT);
                bracketed = true;
            }
            else if (Characters.IsAlpha(c))
            {
                Streams.PutC(c, OUT);
            }
            else
            {
                Streams.PutC('_', OUT);
            }
        }
    }

    public static int FormalArity(VanillaFunction vf)
    {
        var A = 0;
        for (var i = 0; i < Str.Len(vf.PhraseSyntax); i++)
            if (Str.GetAt(vf.PhraseSyntax, i) == '(')
                A++;
        return A;
    }

    public static VanillaFunction New(CodeGeneration gen, InterSymbol fnS)
    {
        var P = InterPackage.Container(fnS.DefinitionNode);
        var PP = InterPackage.Parent(P);
        var i7Syntax = PP is not null ? Metadata.OptionalTextual(PP, Str.Literal("^phrase_syntax")) : null;
        // Created through the registry: the C generator numbers functions by allocation ID
        // and loops over all of them, as upstream does.
        var vf = gen.Module.Foundation.Memory.Create<VanillaFunction>();
        vf.TakesVariableArguments = false;
        vf.Identifier = Str.Duplicate(InterSymbol.Trans(fnS));
        vf.PhraseSyntax = Str.Duplicate(i7Syntax);
        var codeBlock = PackageInstruction.Which(fnS);
        vf.FunctionBody = InterPackage.Head(codeBlock);
        fnS.TranslationData = vf;
        SeekLocals(gen, vf.FunctionBody, vf);
        vf.MaxArity = vf.Locals.Count;
        vf.FormalArity = FormalArity(vf);
        if (Str.EqInsensitive(vf.Identifier, Str.Literal("random")))
        {
            gen.DefinesRandom = true;
            vf.MaxArity = 1;
        }
        return vf;
    }

    /// <summary>
    /// Finds the local variable declarations in a function body. The identifier, not
    /// the translation, is tested for <c>_vararg_count</c>, since generators may mangle
    /// the translation.
    /// </summary>
    public static void SeekLocals(CodeGeneration gen, InterTreeNode? P, VanillaFunction vf)
    {
        if (Inode.Is(P, InterInstruction.LocalIst))
        {
            var localS = LocalInstruction.Variable(P);
            vf.Locals.Add(InterSymbol.Trans(localS)!);
            if (Str.EqWideString(InterSymbol.Identifier(localS), "_vararg_count"))
                vf.TakesVariableArguments = true;
        }
        foreach (var F in InterTree.Children(P)) SeekLocals(gen, F, vf);
    }

    public static void DeclareFunction(CodeGeneration gen, InterSymbol fnS)
    {
        var vf = Retrieve(gen, fnS);
        Generators.DeclareFunction(gen, vf);
    }

    /// <summary>
    /// The Vanilla data of a function symbol. As upstream's <c>RETRIEVE_POINTER</c>, it
    /// is an internal error if there is none: the symbol's translation data is then the
    /// null general pointer, whose type code is -1.
    /// </summary>
    private static VanillaFunction Retrieve(CodeGeneration gen, InterSymbol fnS)
    {
        if (fnS.TranslationData is VanillaFunction vf) return vf;
        var f = gen.Module.Foundation;
        f.Log("Wanted ID code %d, found %d\n", gen.Module.VanillaFunctionClassId, -1);
        f.WriteTo(f.StdErr, "Wanted ID code %d, found %d\n", gen.Module.VanillaFunctionClassId, -1);
        return InternalErrorException.Raise<VanillaFunction>("attempt to retrieve wrong pointer type as vanilla_function");
    }

    public static void InvokeFunction(CodeGeneration gen, InterSymbol fnS, InterTreeNode P, bool voidContext)
    {
        var D = fnS.DefinitionNode;
        if (Inode.Is(D, InterInstruction.ConstantIst) &&
            ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (InterValuePairs.IsSymbolic(val))
            {
                var S = InterValuePairs.ToSymbolAt(val, D!);
                if (S is not null) fnS = S;
            }
        }
        var vf = Retrieve(gen, fnS);
        Generators.InvokeFunction(gen, P, vf, voidContext);
    }
}
