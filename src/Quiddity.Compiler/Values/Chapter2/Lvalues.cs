// Ported from Inform 7, values module: Chapter 2/Lvalues.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using KindsOps = Quiddity.Kinds.Kinds;

namespace Quiddity.Compiler.Values;

public static partial class Lvalues
{
    public static ParseNode? NewLOCALVARIABLE(CompilerModule cm, Wording W, LocalVariable? lvar)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.LocalVariableNt);
        Node.SetText(spec, W);
        SpecAnnot.ConstantLocalVariable.Set(spec, lvar);
        if (lvar is null) InternalErrorException.Raise("bad local variable", "inform7/values-module/Chapter 2/Lvalues.w", 67);
        return spec;
    }

    public static ParseNode? NewActualNONLOCALVARIABLE(CompilerModule cm, NonlocalVariable? nlv)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.NonlocalVariableNt);
        SpecAnnot.ConstantNonlocalVariable.Set(spec, nlv);
        Node.SetText(spec, nlv!.Name);
        return spec;
    }

    public static LocalVariable? GetLocalVariableIfAny(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, SpecAnnot.LocalVariableNt))
            return SpecAnnot.ConstantLocalVariable.Get(spec);
        return null;
    }

    public static ParseNode? NewTABLEENTRY(CompilerModule cm, Wording W) =>
        Node.NewWithWords(cm.Syntax, SpecAnnot.TableEntryNt, W);

    public static ParseNode? NewLISTENTRY(CompilerModule cm, ParseNode? owner, ParseNode? index)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.ListEntryNt);
        spec.Down = owner;
        spec.Down!.Next = index;
        return spec;
    }

    public static ParseNode? NewPROPERTYVALUE(CompilerModule cm, ParseNode? prop, ParseNode? owner)
    {
        var spec = Node.New(cm.Syntax, SpecAnnot.PropertyValueNt);
        spec.Down = prop;
        spec.Down!.Next = owner;
        Node.SetText(spec, Wordings.Union(Node.GetText(prop), Node.GetText(owner)));
        return spec;
    }

    public static ParseNode? UnderlyingProperty(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, SpecAnnot.PropertyValueNt))
        {
            if (Rvalues.IsSelfObjectConstant(cm, spec!.Down!.Next) != 0)
                return spec.Down;
            return spec;
        }
        InternalErrorException.Raise("no underlying property", "inform7/values-module/Chapter 2/Lvalues.w", 133);
        return null;
    }

    public static int IsLvalue(CompilerModule cm, ParseNode? spec)
    {
        var metadata = NodeType.GetMetadata(cm.Syntax, Node.GetType(spec));
        if (metadata is not null && metadata.Category == CoreModule.LvalueNcat) return 1;
        return 0;
    }

    public static uint GetStorageForm(CompilerModule cm, ParseNode? spec)
    {
        if (IsLvalue(cm, spec) != 0) return Node.GetType(spec);
        return NodeType.UnknownNt;
    }

    public static int IsActualNONLOCALVARIABLE(CompilerModule cm, ParseNode? spec) =>
        Node.Is(spec, SpecAnnot.NonlocalVariableNt) ? 1 : 0;

    public static NonlocalVariable? GetNonlocalVariableIfAny(CompilerModule cm, ParseNode? spec)
    {
        if (Node.Is(spec, SpecAnnot.NonlocalVariableNt))
            return SpecAnnot.ConstantNonlocalVariable.Get(spec);
        return null;
    }

    public static int IsConstantNONLOCALVARIABLE(CompilerModule cm, ParseNode? spec)
    {
        var nlv = GetNonlocalVariableIfAny(cm, spec);
        if (nlv is not null) return NonlocalVariables.IsConstant(cm, nlv);
        return 0;
    }

    public static int IsGlobalVariable(CompilerModule cm, ParseNode? spec) =>
        GetNonlocalVariableIfAny(cm, spec) is not null ? 1 : 0;

    public static void WriteOutInEnglish(CompilerModule cm, TextStream? OUT, ParseNode? spec)
    {
        var f = cm.Foundation;
        switch (Node.GetType(spec))
        {
            case SpecAnnot.LocalVariableNt: f.WriteTo(OUT, "a temporary named value"); break;
            case SpecAnnot.NonlocalVariableNt:
                if (SpecAnnot.KindOfValue.Get(spec) is not null)
                {
                    KindsTextual.WriteArticled(cm.Kinds, OUT, SpecAnnot.KindOfValue.Get(spec));
                    f.WriteTo(OUT, " that varies");
                }
                else f.WriteTo(OUT, "a non-temporary variable");
                break;
            case SpecAnnot.TableEntryNt: f.WriteTo(OUT, "a table entry"); break;
            case SpecAnnot.ListEntryNt: f.WriteTo(OUT, "a list entry"); break;
            case SpecAnnot.PropertyValueNt:
                if (Node.NoChildren(spec) == 2 &&
                    Rvalues.IsCONSTANTConstruction(cm, spec!.Down, cm.Kinds.ConProperty) != 0)
                {
                    var prn = Rvalues.ToProperty(cm, spec.Down);
                    f.WriteTo(OUT, "a property whose value is ");
                    KindsTextual.WriteArticled(cm.Kinds, OUT, ValueProperties.Kind(cm, prn));
                }
                else f.WriteTo(OUT, "a property belonging to something");
                break;
            default: f.WriteTo(OUT, "a stored value"); break;
        }
    }

    public static Kind? ToKind(CompilerModule cm, ParseNode? spec)
    {
        if (spec is null) InternalErrorException.Raise("Rvalues__to_kind on NULL", "inform7/values-module/Chapter 2/Lvalues.w", 210);
        var km = cm.Kinds;
        switch (Node.GetType(spec))
        {
            case SpecAnnot.LocalVariableNt:
                {
                    var lvar = SpecAnnot.ConstantLocalVariable.Get(spec);
                    if (lvar is null) return km.KValue;
                    return LocalVariables.Kind(cm, lvar);
                }
            case SpecAnnot.NonlocalVariableNt:
                {
                    var nlv = SpecAnnot.ConstantNonlocalVariable.Get(spec);
                    return NonlocalVariables.Kind(cm, nlv);
                }
            case SpecAnnot.TableEntryNt:
                if (Node.NoChildren(spec) > 0)
                {
                    var fts = spec!.Down;
                    var tc = Rvalues.ToTableColumn(cm, fts);
                    return TablesColumns.GetKind(cm, tc);
                }
                return null;
            case SpecAnnot.ListEntryNt:
                if (Node.NoChildren(spec) == 2)
                {
                    var K1 = Specifications.ToKind(cm, spec!.Down);
                    if (KindsOps.UnaryConstructionMaterial(K1) is not null) return KindsOps.UnaryConstructionMaterial(K1);
                    return km.KValue;
                }
                return null;
            case SpecAnnot.PropertyValueNt:
                if (Node.NoChildren(spec) == 2)
                {
                    var prn = Rvalues.ToProperty(cm, spec!.Down);
                    if (prn is not null && Properties.IsEitherOr(cm, prn) == 0) return ValueProperties.Kind(cm, prn);
                    return km.KValue;
                }
                return null;
        }
        return km.KValue;
    }
}
