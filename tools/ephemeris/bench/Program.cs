// Times Ephemeris replaying a thread of commands, as a Skein's Play All replays each
// thread from the start: one story, built for Glulx and for the Z-machine, played with
// the same commands several times over.
//
//   dotnet run -c Release --project tools/ephemeris/bench [-- TURNS [RUNS [glulx|zmachine]]]
//
// Published with -p:PublishAot=true, it times Ephemeris as quiddity-lsp runs it. With
// BENCH_ALLOCATIONS=1 it also samples the types allocated, as the runtime reports them.

using System.Diagnostics;
using System.Diagnostics.Tracing;
using Quiddity;

var turns = args.Length > 0 ? int.Parse(args[0]) : 300;
var runs = args.Length > 1 ? int.Parse(args[1]) : 5;
StoryFormat[] formats = args.Length > 2
    ? [Enum.Parse<StoryFormat>(args[2], ignoreCase: true)]
    : [StoryFormat.Glulx, StoryFormat.ZMachine];

const string Source = """
    "Bench" by Quiddity

    The Lab is a room. "A white room, full of apparatus." The bench is a supporter in the Lab.
    A beaker, a flask and a burner are on the bench. A notebook is in the Lab.
    The Store is north of the Lab. A box is an open container in the Store.
    A lamp, a spanner, a coil and a magnet are in the box.
    The Hall is east of the Store. The clock is scenery in the Hall.
    Every turn: if the player is in the Hall, say "The clock ticks."
    Instead of examining the notebook: say "Notes on [number of things in the Lab] things."
    """;

string[] cycle =
[
    "look", "x bench", "take beaker", "take flask", "i", "put beaker on bench", "north",
    "take all from box", "drop lamp", "east", "x clock", "wait", "west", "south",
    "drop all", "x notebook", "take all", "drop all",
];
var commands = Enumerable.Range(0, turns).Select(i => cycle[i % cycle.Length]).ToArray();

foreach (var format in formats)
{
    var context = new CompilationContext(new CompilationOptions { Format = format });
    var building = Stopwatch.StartNew();
    var built = context.Build(Story.FromSource(Source));
    if (!built.Succeeded) { Console.Error.WriteLine(built.Output); return 1; }
    var buildTime = building.Elapsed.TotalMilliseconds;
    var story = built.StoryFile!;
    var options = new PlayOptions { FixedTime = 1735689600, RandomSeed = 1 };
    var times = new List<double>();
    var printed = 0;
    long allocated = 0;
    for (var run = 0; run < runs; run++)
    {
        var before = GC.GetTotalAllocatedBytes(precise: true);
        var clock = Stopwatch.StartNew();
        var played = await PlaySession.ReplayAsync(story, commands, options);
        times.Add(clock.Elapsed.TotalMilliseconds);
        allocated = GC.GetTotalAllocatedBytes(precise: true) - before;
        printed = played.Count;
    }
    var best = times.Min();
    Console.WriteLine($"{format,-9} built in {buildTime:F0} ms; {turns} turns: first {times[0],7:F0} ms, best {best,7:F0} ms " +
        $"({best / turns:F2} ms a turn), {allocated / 1024 / Math.Max(turns, 1)} KB allocated a turn, {printed} turns played");
}
if (Environment.GetEnvironmentVariable("BENCH_ALLOCATIONS") == "1")
{
    // The types allocated, sampled about every 100 KB, as the runtime reports them
    using var listener = new AllocationListener();
    var context = new CompilationContext(new CompilationOptions { Format = formats[^1] });
    var story = context.Build(Story.FromSource(Source)).StoryFile!;
    await PlaySession.ReplayAsync(story, commands, new PlayOptions { FixedTime = 1735689600, RandomSeed = 1 });
    listener.Counts.Clear();
    for (var run = 0; run < runs; run++)
        await PlaySession.ReplayAsync(story, commands, new PlayOptions { FixedTime = 1735689600, RandomSeed = 1 });
    foreach (var (type, count) in listener.Counts.OrderByDescending(c => c.Value).Take(25))
        Console.WriteLine($"{count,6}  {type}");
}
return 0;

sealed class AllocationListener : EventListener
{
    public readonly System.Collections.Concurrent.ConcurrentDictionary<string, int> Counts = new();

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime")
            EnableEvents(source, EventLevel.Verbose, (EventKeywords)0x1);
    }

    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (e.EventName?.StartsWith("GCAllocationTick") != true || e.Payload is null) return;
        var name = e.Payload[e.PayloadNames!.IndexOf("TypeName")]?.ToString() ?? "?";
        Counts.AddOrUpdate(name, 1, (_, n) => n + 1);
    }
}
