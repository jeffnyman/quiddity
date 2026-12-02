// Ported from Inform 7, inter/pipeline-module: Chapter 5/Make Synoptic Module Stage.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Building;
using Quiddity.Bytecode;
using Quiddity.Foundation;

namespace Quiddity.Pipeline;

/// <summary>
/// An inventory of the packages and text literals in a tree which the synoptic
/// module, and the index, are made from (upstream's <c>tree_inventory</c>). Each
/// array holds package-head nodes (or, for <see cref="TextNodes"/>, constant
/// definitions) in tree order until sorted.
/// </summary>
public sealed class TreeInventory
{
    public required InterTree OfTree { get; init; }
    internal List<TreeInventoryItem> Items { get; } = [];

    public InterNodeArray TextNodes { get; internal set; } = null!;
    public InterNodeArray ResponseNodes { get; internal set; } = null!;
    public InterNodeArray RulebookNodes { get; internal set; } = null!;
    public InterNodeArray RuleNodes { get; internal set; } = null!;
    public InterNodeArray ActivityNodes { get; internal set; } = null!;
    public InterNodeArray ActionNodes { get; internal set; } = null!;
    public InterNodeArray PropertyNodes { get; internal set; } = null!;
    public InterNodeArray RelationNodes { get; internal set; } = null!;
    public InterNodeArray TableNodes { get; internal set; } = null!;
    public InterNodeArray TableColumnNodes { get; internal set; } = null!;
    public InterNodeArray TableColumnUsageNodes { get; internal set; } = null!;
    public InterNodeArray ActionHistoryConditionNodes { get; internal set; } = null!;
    public InterNodeArray PastTenseConditionNodes { get; internal set; } = null!;
    public InterNodeArray UseOptionNodes { get; internal set; } = null!;
    public InterNodeArray VerbNodes { get; internal set; } = null!;
    public InterNodeArray ModalVerbNodes { get; internal set; } = null!;
    public InterNodeArray VerbFormNodes { get; internal set; } = null!;
    public InterNodeArray PrepositionNodes { get; internal set; } = null!;
    public InterNodeArray AdjectiveNodes { get; internal set; } = null!;
    public InterNodeArray DerivedKindNodes { get; internal set; } = null!;
    public InterNodeArray KindNodes { get; internal set; } = null!;
    public InterNodeArray ModuleNodes { get; internal set; } = null!;
    public InterNodeArray InstanceNodes { get; internal set; } = null!;
    public InterNodeArray TestNodes { get; internal set; } = null!;
    public InterNodeArray NamedActionPatternNodes { get; internal set; } = null!;
    public InterNodeArray VariableNodes { get; internal set; } = null!;
    public InterNodeArray EquationNodes { get; internal set; } = null!;
    public InterNodeArray HeadingNodes { get; internal set; } = null!;
    public InterNodeArray MultiplicationRuleNodes { get; internal set; } = null!;

    public InterNodeArray ExtensionNodes { get; internal set; } = null!;
    public InterNodeArray SceneNodes { get; internal set; } = null!;
    public InterNodeArray FileNodes { get; internal set; } = null!;
    public InterNodeArray InternalFileNodes { get; internal set; } = null!;
    public InterNodeArray FigureNodes { get; internal set; } = null!;
    public InterNodeArray SoundNodes { get; internal set; } = null!;
}

/// <summary>A package type to collect, and the array collecting it (upstream's <c>tree_inventory_item</c>).</summary>
internal sealed class TreeInventoryItem
{
    public required InterNodeArray NodeList { get; init; }
    public required InterSymbol RequiredPtype { get; init; }
}

/// <summary>
/// The <c>make-synoptic-module</c> stage, which compiles the <c>/main/synoptic</c>
/// module of resources summarising the whole linked tree, and the inventory it works
/// from (upstream's <c>MakeSynopticModuleStage::</c>).
/// </summary>
public static class MakeSynopticModuleStage
{
    public static void CreatePipelineStage(PipelineModule m)
    {
        ParsingPipelines.NewStage(m, "make-synoptic-module", Run, ParsingPipelines.NoStageArg, false);
    }

    public static bool Run(PipelineStep step)
    {
        var I = step.Ephemera.Tree!;
        var m = step.Pipeline.Module;
        var inv = TakeInventoryCached(m, I);

        SynopticHierarchy.Establish(m.Building, I);
        KitHierarchy.Establish(I);

        SynopticText.Compile(I, step, inv);
        SynopticActions.Compile(I, step, inv);
        SynopticActivities.Compile(I, step, inv);
        SynopticChronology.Compile(I, step, inv);
        SynopticExtensions.Compile(I, step, inv);
        SynopticInstances.Compile(I, step, inv);
        SynopticDialogue.Compile(I, step, inv);
        SynopticKinds.Compile(I, step, inv);
        SynopticMultimedia.Compile(I, step, inv);
        SynopticProperties.Compile(I, step, inv);
        SynopticRelations.Compile(I, step, inv);
        SynopticResponses.Compile(I, step, inv);
        SynopticRules.Compile(I, step, inv);
        SynopticScenes.Compile(I, step, inv);
        SynopticTables.Compile(I, step, inv);
        SynopticUseOptions.Compile(I, step, inv);
        SynopticVerbs.Compile(I, step, inv);
        SynopticTests.Compile(I, step, inv);

        Wiring.ConnectPlugsToSockets(I);
        return true;
    }

    public static TreeInventory NewInventory(InterTree I)
    {
        var inv = new TreeInventory { OfTree = I };
        inv.TextNodes = InterNodeList.NewArray();

        inv.ResponseNodes = Needs(inv, "_response");
        inv.RulebookNodes = Needs(inv, "_rulebook");
        inv.RuleNodes = Needs(inv, "_rule");
        inv.ActivityNodes = Needs(inv, "_activity");
        inv.ActionNodes = Needs(inv, "_action");
        inv.PropertyNodes = Needs(inv, "_property");
        inv.RelationNodes = Needs(inv, "_relation");
        inv.TableNodes = Needs(inv, "_table");
        inv.TableColumnNodes = Needs(inv, "_table_column");
        inv.TableColumnUsageNodes = Needs(inv, "_table_column_usage");
        inv.ActionHistoryConditionNodes = Needs(inv, "_action_history_condition");
        inv.PastTenseConditionNodes = Needs(inv, "_past_condition");
        inv.UseOptionNodes = Needs(inv, "_use_option");
        inv.VerbNodes = Needs(inv, "_verb");
        inv.ModalVerbNodes = Needs(inv, "_modal_verb");
        inv.VerbFormNodes = Needs(inv, "_verb_form");
        inv.PrepositionNodes = Needs(inv, "_preposition");
        inv.AdjectiveNodes = Needs(inv, "_adjective");
        inv.DerivedKindNodes = Needs(inv, "_derived_kind");
        inv.KindNodes = Needs(inv, "_kind");
        inv.ModuleNodes = Needs(inv, "_module");
        inv.InstanceNodes = Needs(inv, "_instance");
        inv.TestNodes = Needs(inv, "_test");
        inv.NamedActionPatternNodes = Needs(inv, "_named_action_pattern");
        inv.VariableNodes = Needs(inv, "_variable");
        inv.EquationNodes = Needs(inv, "_equation");
        inv.HeadingNodes = Needs(inv, "_heading");
        inv.MultiplicationRuleNodes = Needs(inv, "_multiplication_rule");

        inv.ExtensionNodes = InterNodeList.NewArray();
        inv.SceneNodes = InterNodeList.NewArray();
        inv.FileNodes = InterNodeList.NewArray();
        inv.InternalFileNodes = InterNodeList.NewArray();
        inv.FigureNodes = InterNodeList.NewArray();
        inv.SoundNodes = InterNodeList.NewArray();
        return inv;
    }

    private static InterNodeArray Needs(TreeInventory inv, string pt)
    {
        var item = new TreeInventoryItem
        {
            NodeList = InterNodeList.NewArray(),
            RequiredPtype = LargeScale.PackageType(inv.OfTree, Str.Literal(pt)),
        };
        inv.Items.Add(item);
        return item.NodeList;
    }

    /// <summary>Takes a fresh inventory of the tree (upstream's <c>MakeSynopticModuleStage::take_inventory</c>).</summary>
    public static TreeInventory TakeInventory(InterTree I)
    {
        var inv = NewInventory(I);
        InterTree.Traverse(I, Visitor, inv, null, 0);
        for (int i = 0; i < InterNodeList.ArrayLen(inv.ModuleNodes); i++)
        {
            var pack = PackageInstruction.AtThisHead(inv.ModuleNodes.List[i].Node);
            if (InterSymbolsTable.SymbolFromName(InterPackage.Scope(pack), Str.Literal("extension_id")) is not null)
                InterNodeList.ArrayAdd(inv.ExtensionNodes, inv.ModuleNodes.List[i].Node);
        }
        for (int i = 0; i < InterNodeList.ArrayLen(inv.InstanceNodes); i++)
        {
            var node = inv.InstanceNodes.List[i].Node;
            var pack = PackageInstruction.AtThisHead(node);
            if (Metadata.Exists(pack, Str.Literal("^is_scene"))) InterNodeList.ArrayAdd(inv.SceneNodes, node);
            if (Metadata.Exists(pack, Str.Literal("^is_file"))) InterNodeList.ArrayAdd(inv.FileNodes, node);
            if (Metadata.Exists(pack, Str.Literal("^is_internal_file"))) InterNodeList.ArrayAdd(inv.InternalFileNodes, node);
            if (Metadata.Exists(pack, Str.Literal("^is_figure"))) InterNodeList.ArrayAdd(inv.FigureNodes, node);
            if (Metadata.Exists(pack, Str.Literal("^is_sound"))) InterNodeList.ArrayAdd(inv.SoundNodes, node);
        }
        return inv;
    }

    private static void Visitor(InterTree I, InterTreeNode P, object? state)
    {
        var inv = (TreeInventory)state!;
        if (Inode.Is(P, InterInstruction.ConstantIst))
        {
            var conS = InterSymbolsTable.SymbolFromIdAtNode(P, ConstantInstruction.DefnConstIfld);
            var type = InterTypes.OfSymbol(conS);
            if (InterTypes.TypeName(type) == InterTypes.TypeName(LargeScale.TextLiteralType(I)))
                InterNodeList.ArrayAdd(inv.TextNodes, P);
        }
        if (Inode.Is(P, InterInstruction.PackageIst))
        {
            var pack = PackageInstruction.AtThisHead(P);
            var ptype = InterPackage.Type(pack);
            foreach (var item in inv.Items)
                if (ptype == item.RequiredPtype)
                {
                    InterNodeList.ArrayAdd(item.NodeList, P);
                    break;
                }
        }
    }

    /// <summary>
    /// Upstream's <c>MakeSynopticModuleStage::take_inventory_cached</c>: the inventory
    /// is taken once for a given tree, and then reused.
    /// </summary>
    public static TreeInventory TakeInventoryCached(PipelineModule m, InterTree I)
    {
        var S = m.SynopticState;
        if (S.CacheIsFor == I) return S.CachedInventory!;
        S.CacheIsFor = I;
        S.CachedInventory = TakeInventory(I);
        return S.CachedInventory;
    }

    /// <summary>
    /// Sorts by the category of the containing module, highest first, and then by
    /// order of addition (upstream's <c>MakeSynopticModuleStage::module_order</c>).
    /// </summary>
    public static int ModuleOrder(InaEntry E1, InaEntry E2)
    {
        var mod1 = ModuleContaining(E1.Node);
        var mod2 = ModuleContaining(E2.Node);
        var C1 = Metadata.ReadOptionalNumeric(mod1, Str.Literal("^category"));
        var C2 = Metadata.ReadOptionalNumeric(mod2, Str.Literal("^category"));
        int d = unchecked((int)C2 - (int)C1);
        if (d != 0) return d;
        return E1.SortKey - E2.SortKey;
    }

    /// <summary>
    /// As <see cref="ModuleOrder"/>, but by the category of the immediately containing
    /// package (upstream's <c>MakeSynopticModuleStage::category_order</c>).
    /// </summary>
    public static int CategoryOrder(InaEntry E1, InaEntry E2)
    {
        var mod1 = InterPackage.Container(E1.Node);
        var mod2 = InterPackage.Container(E2.Node);
        var C1 = Metadata.ReadOptionalNumeric(mod1, Str.Literal("^category"));
        var C2 = Metadata.ReadOptionalNumeric(mod2, Str.Literal("^category"));
        int d = unchecked((int)C2 - (int)C1);
        if (d != 0) return d;
        return E1.SortKey - E2.SortKey;
    }

    /// <summary>The <c>_module</c> package containing a node, or null.</summary>
    public static InterPackage? ModuleContaining(InterTreeNode? P)
    {
        var pack = InterPackage.Container(P);
        var I = InterPackage.Tree(pack);
        while (pack is not null)
        {
            var ptype = InterPackage.Type(pack);
            if (ptype == LargeScale.PackageType(I!, Str.Literal("_module"))) return pack;
            pack = InterPackage.Parent(pack);
        }
        return null;
    }
}
