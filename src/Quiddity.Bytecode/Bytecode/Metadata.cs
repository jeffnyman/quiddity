// Ported from Inform 7, inter/bytecode-module: Chapter 3/Metadata.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>Metadata attached to packages as constants with keys beginning <c>^</c> (upstream's <c>Metadata::</c>).</summary>
public static class Metadata
{
    public static bool ValidKey(TextStream? key) => Str.GetAt(key, 0) == '^';

    public static InterTreeNode? ValueNode(InterPackage? pack, TextStream? key)
    {
        var md = InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), key);
        return md?.DefinitionNode;
    }

    public static bool Exists(InterPackage? pack, TextStream? key) => ValueNode(pack, key) is not null;

    public static uint ReadNumeric(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsNumber(val)) Err("not numeric", pack, key);
            return InterValuePairs.ToNumber(val);
        }
        Err("not defined", pack, key);
        return 0;
    }

    public static uint ReadOptionalNumeric(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsNumber(val)) Err("not numeric", pack, key);
            return InterValuePairs.ToNumber(val);
        }
        return 0;
    }

    public static InterSymbol? RequiredSymbol(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsSymbolic(val)) Err("not symbolic", pack, key);
            return InterValuePairs.ToSymbolIn(val, pack);
        }
        Err("required symbolic metadata not supplied", pack, key);
        return null;
    }

    public static InterSymbol? OptionalSymbol(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsSymbolic(val)) Err("not symbolic", pack, key);
            return InterValuePairs.ToSymbolIn(val, pack);
        }
        return null;
    }

    public static TextStream? RequiredTextual(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsText(val)) Err("not textual", pack, key);
            return InterValuePairs.ToText(InterPackage.Tree(pack)!, val);
        }
        Err("required textual metadata not supplied", pack, key);
        return null;
    }

    public static TextStream? OptionalTextual(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatNone)
        {
            var val = ConstantInstruction.Constant(D);
            if (!InterValuePairs.IsText(val)) Err("not textual", pack, key);
            return InterValuePairs.ToText(InterPackage.Tree(pack)!, val);
        }
        return null;
    }

    public static InterTreeNode? OptionalList(InterPackage? pack, TextStream? key)
    {
        var D = ValueNode(pack, key);
        if (D is not null && ConstantInstruction.ListFormat(D) == ConstantInstruction.ConstListFormatWords) return D;
        return null;
    }

    public static void Err(string err, InterPackage? pack, TextStream? key)
    {
        if (pack is not null)
        {
            var f = pack.Module.Foundation;
            f.WriteTo(f.StdErr, "Error on metadata '%S' in package '", key);
            InterPackage.WriteUrl(f.StdErr, pack);
            f.WriteTo(f.StdErr, "': %s\n", err);
        }
        InternalErrorException.Raise(err, "inter/bytecode-module/Chapter 3/Metadata.w", 135);
    }
}
