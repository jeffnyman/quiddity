// Ported from intest: Chapter 3/The Scheduler.w and Chapter 3/The Hasher.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

using Quiddity.Foundation;

namespace Quiddity.Intest;

/// <summary>A test to be performed, with its results once it has been (upstream's <c>test</c>).</summary>
internal sealed class ScheduledTest(TestCase tc, int allocationId, IntestAction actionType, bool hashing)
{
    public const int NoSlotAsYet = -1;
    public const int DoneAndNoLongerNeedsSlot = -2;

    public TestCase ToBeTested { get; } = tc;
    public int AllocationId { get; } = allocationId;
    public IntestAction ActionType { get; } = actionType;
    public bool Hashing { get; } = hashing;
    public TextStream FullResults { get; } = Str.New();
    public volatile int AllocatedTo = NoSlotAsYet;
    public volatile bool Passed;
}

/// <summary>
/// Queueing tests, then sharing them out among threads, each with a slot and a sandbox
/// of its own, <c>T0</c>, <c>T1</c>, ... in the workspace (upstream's <c>Scheduler::</c>).
/// Quiddity: the main thread waits for its workers to report rather than waking each
/// second to look, and no desktop notification is posted at the end.
/// </summary>
public sealed class Scheduler(IntestModule m)
{
    public const int MaxThreads = 256;

    /// <summary>How many tests a slot is given at a time.</summary>
    private const int Quantum = 16;

    private const int NoThread = 1, WorkingThread = 2, IdleThread = 3;

    private sealed class ThreadSlot
    {
        public volatile int Availability = NoThread;
        public Thread? WorkThread;
        public Pathname Sandbox = null!;
        public int Counter;
    }

    private int useThreads = 1;
    private readonly ThreadSlot[] slots = new ThreadSlot[MaxThreads];
    private readonly List<ScheduledTest> tests = [];
    private bool sandboxesMade;
    private readonly AutoResetEvent progress = new(false);

    private FoundationModule F => m.F;

    public void Start(int threadsAvailable)
    {
        if (useThreads > MaxThreads) F.Errors.InternalError("too high a thread count");
        useThreads = threadsAvailable;
    }

    private void InitialiseSlots()
    {
        for (var s = 0; s < useThreads; s++) slots[s] ??= new ThreadSlot();
        for (var s = 0; s < useThreads; s++)
        {
            slots[s].Counter = s;
            slots[s].Availability = NoThread;
        }
        if (useThreads > 0) WorkArea(0);
    }

    /// <summary>The sandbox of slot <paramref name="s"/>, made (with all the others) when first needed.</summary>
    public Pathname WorkArea(int s)
    {
        if (s < 0 || s >= useThreads) F.Errors.InternalError("thread slot out of range");
        lock (slots)
        {
            if (!sandboxesMade)
            {
                sandboxesMade = true;
                for (var t = 0; t < useThreads; t++)
                {
                    slots[t] ??= new ThreadSlot();
                    var workspace = m.Globals.ToPathname("workspace");
                    var sandbox = Pathnames.Down(workspace, Str.NewFromWideString("T" + t));
                    if (!Pathnames.CreateInFileSystem(F, sandbox))
                    {
                        F.WriteTo(F.StdErr, "unable to create directory <%p>\n", sandbox);
                        F.Errors.Fatal("cannot create workspace for tests to take place in");
                    }
                    else
                    {
                        var eg = Pathnames.Down(sandbox, Str.NewFromWideString("Example.inform"));
                        var source = Pathnames.Down(eg, Str.NewFromWideString("Source"));
                        var build = Pathnames.Down(eg, Str.NewFromWideString("Build"));
                        var index = Pathnames.Down(eg, Str.NewFromWideString("Index"));
                        var details = Pathnames.Down(index, Str.NewFromWideString("Details"));
                        if (!Pathnames.CreateInFileSystem(F, eg) || !Pathnames.CreateInFileSystem(F, source) ||
                            !Pathnames.CreateInFileSystem(F, build) || !Pathnames.CreateInFileSystem(F, index) ||
                            !Pathnames.CreateInFileSystem(F, details))
                        {
                            F.WriteTo(F.StdErr, "unable to create subdirectories of <%p>\n", sandbox);
                            F.Errors.Fatal("cannot create workspace for tests to take place in");
                        }
                        var uuid = Filenames.In(eg, Str.NewFromWideString("uuid.txt"));
                        var to = Streams.OpenToFile(F, uuid, TextEncoding.Utf8);
                        if (to is null) F.Errors.FatalWithFile("unable to write file", uuid);
                        F.WriteTo(to, "00000000-0000-0000-0000-000000000000");
                        Streams.Close(to);
                    }
                    slots[t].Sandbox = sandbox;
                }
            }
        }
        return slots[s].Sandbox;
    }

    private void StartWorkOnSlot(int s)
    {
        if (slots[s].Availability != NoThread) F.Errors.InternalError("tried to start second thread in same slot");
        slots[s].Availability = WorkingThread;
        // a very big stack, as upstream's, since the tools run within it
        var thread = new Thread(() => PerformWork(s), 0x8000000) { IsBackground = true };
        slots[s].WorkThread = thread;
        thread.Start();
    }

    private void StopWorkOnSlot(int s)
    {
        slots[s].WorkThread?.Join();
        slots[s].WorkThread = null;
        slots[s].Availability = NoThread;
    }

    private void StopWorkOnIdleSlots()
    {
        for (var s = 0; s < useThreads; s++)
            if (slots[s].Availability == IdleThread)
                StopWorkOnSlot(s);
    }

    private void StopWorkOnAllSlots()
    {
        for (var s = 0; s < useThreads; s++)
            if (slots[s].Availability != NoThread)
                StopWorkOnSlot(s);
    }

    /// <summary>Queues a test, to be performed by <see cref="Test"/>.</summary>
    public void Schedule(TestCase tc, IntestAction testAction, bool hashing) =>
        tests.Add(new ScheduledTest(tc, tests.Count, testAction, hashing));

    /// <summary>Performs the queued tests, reporting on them as they complete, and then on them all.</summary>
    public void Test(TextStream output)
    {
        if (tests.Count == 0) return;
        InitialiseSlots();
        var timeAtStart = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // Allocate and run the tests
        bool lineComplete = true;
        var currentWildcard = Actions.AllWildcard;
        var nextToReport = 0;
        var nextTestToAllocate = 0;
        var numberStillToAllocate = tests.Count;
        var failure = (Exception?)null;
        try
        {
            while (nextToReport < tests.Count)
            {
                Streams.Flush(output);
                StopWorkOnIdleSlots();

                // Allocate next few tests: give each free slot up to Quantum-many
                var freeSlotList = new List<int>();
                for (var s = 0; s < useThreads; s++)
                    if (slots[s].Availability == NoThread) freeSlotList.Add(s);
                var givenOver = new int[freeSlotList.Count];
                if (freeSlotList.Count > 0 && numberStillToAllocate > 0)
                {
                    var c = 0;
                    while (nextTestToAllocate < tests.Count)
                    {
                        var s = freeSlotList[c % freeSlotList.Count];
                        if (givenOver[c % freeSlotList.Count] >= Quantum) break;
                        tests[nextTestToAllocate].AllocatedTo = s;
                        givenOver[c % freeSlotList.Count]++;
                        numberStillToAllocate--;
                        c++;
                        nextTestToAllocate++;
                    }
                    for (c = 0; c < freeSlotList.Count; c++)
                        if (givenOver[c] > 0)
                            StartWorkOnSlot(freeSlotList[c]);
                }

                // Gather up recent reports
                var gathered = false;
                while (nextToReport < tests.Count &&
                    tests[nextToReport].AllocatedTo == ScheduledTest.DoneAndNoLongerNeedsSlot)
                {
                    gathered = true;
                    var t = tests[nextToReport];
                    var w = Actions.WhichWildcard(t.ToBeTested);
                    if (w != currentWildcard)
                    {
                        currentWildcard = w;
                        if (!lineComplete)
                        {
                            lineComplete = true;
                            F.WriteTo(output, "\n");
                        }
                        F.WriteTo(output, "%p -> %s: ", m.HomeProject, Actions.NameOfWildcard(w));
                        lineComplete = false;
                    }
                    if (t.Passed)
                    {
                        lineComplete = false;
                        F.WriteTo(output, "%c%d%c ", (int)t.ToBeTested.LeftBracket, t.AllocationId + 1,
                            (int)t.ToBeTested.RightBracket);
                    }
                    else
                    {
                        if (!lineComplete)
                        {
                            lineComplete = true;
                            F.WriteTo(output, "\n");
                        }
                        F.WriteTo(output, "%S", t.FullResults);
                    }
                    nextToReport++;
                }
                Streams.Flush(output);
                if (failure is null) failure = TakeFailure();
                if (failure is not null) break;
                if (!gathered && nextToReport < tests.Count) progress.WaitOne(TimeSpan.FromMilliseconds(250));
            }
            if (!lineComplete)
            {
                lineComplete = true;
                F.WriteTo(output, "\n");
            }
        }
        finally
        {
            StopWorkOnAllSlots();
        }
        failure ??= TakeFailure();
        if (failure is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failure).Throw();
        var duration = DateTimeOffset.UtcNow.ToUnixTimeSeconds() - timeAtStart;

        // Write results banner
        int successes = 0, failures = 0;
        foreach (var t in tests)
        {
            if (t.Passed) successes++;
            else failures++;
        }
        var n = useThreads;
        if (n > successes + failures) n = successes + failures;
        var bottomLine = Str.New();
        switch (successes + failures)
        {
            case 1:
                F.WriteTo(bottomLine, successes == 0 ? "Failed" : "Succeeded");
                break;
            case 2:
                if (successes == 0) F.WriteTo(bottomLine, "Both tests failed");
                else if (failures == 0) F.WriteTo(bottomLine, "Both tests succeeded");
                else F.WriteTo(bottomLine, "%d test succeeded but %d failed", successes, failures);
                break;
            default:
                if (successes == 0) F.WriteTo(bottomLine, "All %d tests failed", failures);
                else if (failures == 0) F.WriteTo(bottomLine, "All %d tests succeeded", successes);
                else
                    F.WriteTo(bottomLine, "%d test%s succeeded but %d failed", successes, successes == 1 ? "" : "s", failures);
                break;
        }
        F.WriteTo(output, "  %S (time taken %d:%02d", bottomLine, (int)duration / 60, (int)duration % 60);
        if (n > 1) F.WriteTo(output, ", %d simultaneous thread%s", n, n == 1 ? "" : "s");
        F.WriteTo(output, ")\n");
        if (failures > 0)
        {
            // Recite our failures
            F.WriteTo(output, "Failed:");
            var f = 0;
            foreach (var t in tests)
                if (!t.Passed)
                    F.WriteTo(output, " %d=%S", ++f, t.ToBeTested.TestCaseName);
            F.WriteTo(output, "\n");
        }
    }

    private Exception? workFailure;

    private Exception? TakeFailure() => Interlocked.Exchange(ref workFailure, null);

    /// <summary>A work thread: performs the tests allocated to its slot, then marks the slot idle.</summary>
    private void PerformWork(int s)
    {
        try
        {
            foreach (var t in tests)
                if (t.AllocatedTo == s)
                {
                    var result = m.Tester.Test(t.FullResults, t.ToBeTested, t.AllocationId + 1, s, t.ActionType,
                        null, t.Hashing);
                    t.Passed = result;
                    t.AllocatedTo = ScheduledTest.DoneAndNoLongerNeedsSlot;
                    progress.Set();
                }
        }
        catch (Exception e)
        {
            Interlocked.CompareExchange(ref workFailure, e, null);
        }
        finally
        {
            slots[s].Availability = IdleThread;
            progress.Set();
        }
    }
}

/// <summary>
/// MD5 hashes of output known to be correct, so that a test can end early when its
/// output is unchanged (upstream's <c>Hasher::</c>), kept between runs in the file given
/// by the global variable <c>hash_cache</c>, if there is one.
/// </summary>
public static class Hasher
{
    public static void AssignToCase(TestCase tc, TextStream? hash) => tc.KnownHash = Str.Duplicate(hash);

    /// <summary>Whether the case has this hash: two blanks don't make a match.</summary>
    public static bool CompareHashes(TestCase tc, TextStream? hash)
    {
        var known = tc.KnownHash;
        if (Str.Len(known) == 0 || Str.Len(hash) == 0) return false;
        return Str.Eq(known, hash);
    }

    internal static void ReadHashes(IntestModule m, IntestInstructions args)
    {
        var h = m.Globals.ToFilename("hash_cache");
        if (h is null) return;
        TextFiles.Read(m.F, h, false, null, false, (lineText, tfp, state) =>
        {
            var mr = new MatchResults();
            if (Regexp.Match(mr, lineText, "(%c*?) = (%C+)%c*"))
            {
                var tc = m.RecipeFiles.FindCase(state, mr.Exp[0]);
                if (tc is not null) AssignToCase(tc, mr.Exp[1]);
            }
        }, null, args);
    }

    internal static void WriteHashes(IntestModule m, IntestInstructions args)
    {
        var h = m.Globals.ToFilename("hash_cache");
        if (h is null) return;
        var to = Streams.OpenToFile(m.F, h, TextEncoding.Utf8);
        if (to is null) m.F.Errors.FatalWithFile("unable to write file", h);
        foreach (var source in args.SearchPath)
            foreach (var tc in source.Contents)
                if (Str.Len(tc.KnownHash) > 0)
                    m.F.WriteTo(to, "%S = %S\n", tc.TestCaseName, tc.KnownHash);
        Streams.Close(to);
    }
}
