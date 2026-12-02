// Ported from Inform 7, inter/bytecode-module: Chapter 1/Bytecode Module.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Bytecode;

/// <summary>
/// The state of the bytecode module for one run (upstream's globals in the bytecode
/// module: the single warehouse, the annotation forms, the constructs, and the
/// transmigration count), created after the <see cref="FoundationModule"/> it uses.
/// Constructing it does what upstream's <c>BytecodeModule::start</c> does.
/// </summary>
/// <remarks>
/// Every Inter tree, warehouse, symbols table and package belongs to one module, so
/// that functions given a node, symbol or tree can reach this state; functions which
/// upstream gives no such argument take the module explicitly.
/// </remarks>
public sealed class BytecodeModule
{
    /// <summary>
    /// Starts the module. The debugging-log aspects are numbered from
    /// <paramref name="firstDebugAspect"/> in the order upstream declares them
    /// (<c>INTER_FILE_READ_DA</c>, <c>INTER_MEMORY_DA</c>, <c>INTER_BINARY_DA</c>,
    /// <c>INTER_SYMBOLS_DA</c>, <c>INTER_CONNECTORS_DA</c>,
    /// <c>CONSTANT_DEPTH_CALCULATION_DA</c>): 6 in the <c>inter</c> tool, 20 in
    /// <c>inform7</c>.
    /// </summary>
    public BytecodeModule(FoundationModule foundation, int firstDebugAspect = 6)
    {
        Foundation = foundation;
        InterFileReadDA = firstDebugAspect;
        InterMemoryDA = firstDebugAspect + 1;
        InterBinaryDA = firstDebugAspect + 2;
        InterSymbolsDA = firstDebugAspect + 3;
        InterConnectorsDA = firstDebugAspect + 4;
        ConstantDepthCalculationDA = firstDebugAspect + 5;

        // Upstream names its memory reasons here; Quiddity keeps no memory report.

        var writers = foundation.Writers;
        writers.RegisterWriter('t', (stream, _, data) => TextualInter.Writer(stream, (InterTree?)data));
        writers.RegisterWriter('F', (stream, _, data) => InterInstruction.InstructionWriter(stream, (InterTreeNode?)data));

        var log = foundation.DebuggingLog;
        log.DeclareAspect(InterMemoryDA, "inter memory usage", false, false);
        log.DeclareAspect(InterFileReadDA, "intermediate file reading", false, false);
        log.DeclareAspect(InterBinaryDA, "inter binary", false, false);
        log.DeclareAspect(InterSymbolsDA, "inter symbols", false, false);
        log.DeclareAspect(InterConnectorsDA, "inter connectors", false, false);
        log.DeclareAspect(ConstantDepthCalculationDA, "constant depth calculation", false, false);

        writers.RegisterLogger('3', (stream, data) => InterSymbol.Log(stream, (InterSymbol?)data));
        writers.RegisterLogger('4', (stream, data) => InterSymbolsTable.Log(stream, (InterSymbolsTable?)data));
        writers.RegisterLogger('5', (stream, data) => InterBookmark.Log(stream, (InterBookmark?)data));
        writers.RegisterLogger('6', (stream, data) => InterPackage.Log(stream, (InterPackage?)data));

        InterInstruction.CreateLanguage(this);
        // Upstream's InterTypes::initialise_constructors fills a table which never
        // changes, so here it is a static table: see InterTypes.
    }

    public FoundationModule Foundation { get; }

    public int InterFileReadDA { get; }
    public int InterMemoryDA { get; }
    public int InterBinaryDA { get; }
    public int InterSymbolsDA { get; }
    public int InterConnectorsDA { get; }
    public int ConstantDepthCalculationDA { get; }

    /// <summary>
    /// Hook: true when the core module is present, in which case upstream also writes
    /// Inter errors to the debugging log (<c>#ifdef CORE_MODULE</c> in
    /// <c>InterErrors::issue</c>).
    /// </summary>
    public bool CoreModulePresent { get; set; }

    /// <summary>The building module, once started (it attaches itself here).</summary>
    public Quiddity.Building.BuildingModule? Building { get; internal set; }

    // ------------------------------------------------------------------------
    // Upstream's globals

    /// <summary>Upstream's <c>the_only_warehouse</c>, created along with the first tree.</summary>
    internal InterWarehouse? TheOnlyWarehouse;

    /// <summary>Upstream's <c>iafs_registered</c> and friends: see <see cref="SymbolAnnotation"/>.</summary>
    internal readonly InterAnnotationForm?[] IafsRegistered = new InterAnnotationForm?[SymbolAnnotation.MaxIafs];
    internal bool IafsRegisteredInitialised;
    internal InterAnnotationForm? InvalidIaf;

    /// <summary>Upstream's <c>inter_construct_by_ID</c>: see <see cref="InterInstruction"/>.</summary>
    internal readonly InterConstruct?[] InterConstructById = new InterConstruct?[InterInstruction.MaxInterConstructs];
    internal bool InterConstructByIdReady;

    /// <summary>Upstream's <c>current_transmigration_count</c>.</summary>
    internal int CurrentTransmigrationCount = 1;

    // ------------------------------------------------------------------------
    // Logging, as upstream's LOG and LOGIF macros

    internal void Log(string format, params ReadOnlySpan<object?> args) => Foundation.Log(format, args);

    internal void LogIf(int aspect, string format, params ReadOnlySpan<object?> args) => Foundation.LogIf(aspect, format, args);
}
