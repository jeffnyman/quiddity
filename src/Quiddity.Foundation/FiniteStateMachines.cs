// Ported from inweb, foundation module: Chapter 4/Finite State Machines.w
// Copyright (c) Graham Nelson. Licensed under the Artistic License 2.0.
// Modified for Quiddity; see CHANGES-FROM-UPSTREAM.md.

namespace Quiddity.Foundation;

/// <summary>A scanning machine fed one character at a time (upstream's <c>finite_state_machine</c>).</summary>
public sealed class FiniteStateMachine
{
    public required FsmState StartAt;
    public required FsmState CurrentState;
    public int CyclesAtCurrentState;
    public List<FsmState> States { get; } = [];
    public object? LastParameter;
}

/// <summary>
/// A state of a machine (upstream's <c>fsm_state</c>). Its allocation ID names it in
/// <see cref="FSM.WriteState"/> when it has no mnemonic, so it is created through
/// <see cref="Memory"/>.
/// </summary>
public sealed class FsmState : Allocated
{
    public TextStream Mnemonic = Str.New();
    public FiniteStateMachine? Owner;
    public FsmState? FormedFrom;
    public FsmTransitions Exits = new();
    public FsmTransitions Entries = new();
    public int NoStatesFormedFromThis;
}

/// <summary>A bank of transitions, exits or entries, held in priority order.</summary>
public sealed class FsmTransitions
{
    public int Count;
    public FsmTransition? FirstTrans;
}

/// <summary>
/// A rule for changing state: on character <see cref="On"/>, or any character if
/// that is 0; if <see cref="First"/>, only on the first cycle in the current state.
/// </summary>
public sealed class FsmTransition
{
    public uint On;
    public required FsmState To;
    public bool First;
    public int Event;
    public int Length;
    public object? Parameter;
    public FsmTransition? NextTrans;
}

/// <summary>Simple scanning parsers based on finite state machines.</summary>
public static class FSM
{
    /// <summary>No event has taken place.</summary>
    public const int NoFsmEvent = 0;

    /// <summary>Used internally: the machine cycles again before returning.</summary>
    public const int AgainFsmEvent = 1;

    /// <summary>The first event number free for users of machines (upstream's enumeration continues from here).</summary>
    public const int FirstUserFsmEvent = 2;

    public const int MaxFsmTransitions = 32;

    public static FiniteStateMachine NewMachine(FsmState? start)
    {
        if (start is null) InternalErrorException.Raise("no state for fsm", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 29);
        var fsm = new FiniteStateMachine { StartAt = start!, CurrentState = start! };
        Attach(start!, fsm);
        return fsm;
    }

    public static FsmState NewState(FoundationModule f, TextStream? memo)
    {
        var state = f.Memory.Create<FsmState>();
        state.Mnemonic = Str.Duplicate(memo);
        return state;
    }

    public static FsmState NewStateFrom(FoundationModule f, FsmState? existing)
    {
        if (existing is null) InternalErrorException.Raise("no existing state", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 83);
        var state = NewState(f, null);
        state.FormedFrom = existing;
        state.Mnemonic = Str.New();
        f.WriteTo(state.Mnemonic, "%S-x%d", existing!.Mnemonic, ++existing.NoStatesFormedFromThis);
        return state;
    }

    /// <summary>The current state, or the important state from which an interstitial one was formed.</summary>
    public static FsmState LastNonintermediateState(FiniteStateMachine fsm)
    {
        var state = fsm.CurrentState;
        while (state.FormedFrom is not null) state = state.FormedFrom;
        return state;
    }

    public static void Attach(FsmState state, FiniteStateMachine fsm)
    {
        if (state.Owner is null)
        {
            state.Owner = fsm;
            fsm.States.Add(state);
        }
        else if (state.Owner != fsm)
        {
            InternalErrorException.Raise("state in multiple machines", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 113);
        }
    }

    private static void AddPrimitive(FsmState? from, FsmTransitions bank, uint c, FsmState? to, int ev,
        bool firstCycleOnly, object? parameter, int len)
    {
        // Attach states to the machine.
        if (to is null) InternalErrorException.Raise("no state for transition", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 184);
        if (from is null) InternalErrorException.Raise("no state for transition", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 185);
        if (from!.Owner is not null) Attach(to!, from.Owner);
        else if (to!.Owner is not null) Attach(from, to.Owner);
        else InternalErrorException.Raise("transition from loose state", "inweb/foundation-module/Chapter 4/Finite State Machines.w", 188);

        // Replace any existing transition with these criteria.
        for (var trans = bank.FirstTrans; trans is not null; trans = trans.NextTrans)
        {
            if (trans.On == c && trans.First == firstCycleOnly)
            {
                trans.Event = ev;
                trans.To = to!;
                trans.Parameter = parameter;
                return;
            }
        }

        var nt = new FsmTransition
        {
            On = c,
            To = to!,
            Event = ev,
            Length = len,
            First = firstCycleOnly,
            Parameter = parameter,
        };

        // Place the new transition as late as it can be: just before the first existing
        // "any character" transition which would gazump it, or else at the end.
        FsmTransition? prevTrans = null;
        for (var trans = bank.FirstTrans; trans is not null; prevTrans = trans, trans = trans.NextTrans)
            if (trans.On == 0 && (trans.First ? 1 : 0) <= (firstCycleOnly ? 1 : 0))
            {
                nt.NextTrans = trans;
                break;
            }
        if (prevTrans is null) bank.FirstTrans = nt;
        else prevTrans.NextTrans = nt;
        bank.Count++;
    }

    /// <summary>The state to which an existing transition on exactly these criteria leads, if any.</summary>
    public static FsmState? FindNext(FsmState from, uint c, bool firstCycleOnly)
    {
        for (var trans = from.Exits.FirstTrans; trans is not null; trans = trans.NextTrans)
        {
            if (firstCycleOnly == trans.First)
            {
                var testC = trans.On;
                if (testC == c) return trans.To;
                if (testC == 0) return null;
            }
        }
        return null;
    }

    public static void AddTransition(FsmState from, uint c, FsmState to) =>
        AddPrimitive(from, from.Exits, c, to, NoFsmEvent, false, null, 0);

    public static void AddEntryTransition(FsmState from, uint c, FsmState to) =>
        AddPrimitive(from, from.Entries, c, to, NoFsmEvent, false, null, 0);

    public static void AddEntryTransitionWithEvent(FsmState from, uint c, FsmState to, int ev) =>
        AddPrimitive(from, from.Entries, c, to, ev, false, null, 0);

    public static void AddTransitionWithEvent(FsmState from, uint c, FsmState to, int ev) =>
        AddPrimitive(from, from.Exits, c, to, ev, false, null, 0);

    public static void AddGeneralTransition(FsmState from, uint c, FsmState to, int ev, bool firstCycleOnly,
        object? par, int len) =>
        AddPrimitive(from, from.Exits, c, to, ev, firstCycleOnly, par, len);

    public static void AddTransitionSpellingOut(FoundationModule f, FsmState from, TextStream? text, FsmState to) =>
        AddTransitionSpellingOutWithEvents(f, from, text, to, NoFsmEvent, NoFsmEvent);

    public static void AddTransitionSpellingOutWithEvents(FoundationModule f, FsmState from, TextStream? text,
        FsmState to, int fallbackEvent, int ev) =>
        AddTransitionSpellingOutWithEventsAndParameter(f, from, text, to, fallbackEvent, ev, null);

    /// <summary>
    /// Adds a transition made only when the characters of <paramref name="text"/> are
    /// scanned in order, creating interstitial states where necessary.
    /// </summary>
    public static void AddTransitionSpellingOutWithEventsAndParameter(FoundationModule f, FsmState from,
        TextStream? text, FsmState to, int fallbackEvent, int ev, object? parameter)
    {
        var at = from;
        for (var i = 0; i < Str.Len(text); i++)
        {
            var firstCycleOnly = i != 0;
            var next = to;
            if (i + 1 < Str.Len(text))
            {
                var found = FindNext(at, Str.GetAt(text, i), firstCycleOnly);
                if (found is null)
                {
                    found = NewStateFrom(f, from);
                    AddGeneralTransition(found, 0, from, fallbackEvent, firstCycleOnly, null, 0);
                }
                next = found;
                AddGeneralTransition(at, Str.GetAt(text, i), next, NoFsmEvent, firstCycleOnly, null, 0);
            }
            else
            {
                AddGeneralTransition(at, Str.GetAt(text, i), next, ev, firstCycleOnly, parameter, Str.Len(text));
            }
            at = next;
        }
    }

    public static void ResetMachine(FiniteStateMachine fsm)
    {
        fsm.CurrentState = fsm.StartAt;
        fsm.CyclesAtCurrentState = 0;
    }

    /// <summary>
    /// Feeds one character to the machine, returning the event it causes (or
    /// <see cref="NoFsmEvent"/>); <paramref name="len"/> receives the length of the
    /// spelling-out which caused it.
    /// </summary>
    public static int CycleMachine(FiniteStateMachine fsm, uint c, ref int len) => Cycle(fsm, c, ref len, true);

    public static int CycleMachine(FiniteStateMachine fsm, uint c)
    {
        var unused = 0;
        return Cycle(fsm, c, ref unused, false);
    }

    private static int Cycle(FiniteStateMachine fsm, uint c, ref int len, bool wantLength)
    {
    Repeat:
        var bank = fsm.CurrentState.Exits;
        for (var trans = bank.FirstTrans; trans is not null; trans = trans.NextTrans)
        {
            var testC = trans.On;
            if (testC == 0 || testC == c)
                if (fsm.CyclesAtCurrentState == 0 || !trans.First)
                {
                    // Make this transition.
                    var ev = trans.Event;
                    var length = trans.Length;
                    var newState = trans.To;
                    if (newState == fsm.CurrentState)
                    {
                        fsm.CyclesAtCurrentState++;
                    }
                    else
                    {
                        fsm.CurrentState = newState;
                        fsm.CyclesAtCurrentState = 0;

                        // Consider entry transitions.
                        for (var entry = newState.Entries.FirstTrans; entry is not null; entry = entry.NextTrans)
                        {
                            var entryC = entry.On;
                            if (entryC == 0 || entryC == c)
                            {
                                var entryState = entry.To;
                                if (entryState != fsm.CurrentState)
                                {
                                    fsm.CurrentState = entryState;
                                    fsm.CyclesAtCurrentState = 0;
                                }
                                var latestEvent = entry.Event;
                                if (latestEvent != NoFsmEvent) ev = latestEvent;
                                break;
                            }
                        }
                    }
                    if (ev == AgainFsmEvent) goto Repeat;
                    fsm.LastParameter = trans.Parameter;
                    if (wantLength) len = length;
                    return ev;
                }
        }
        fsm.CyclesAtCurrentState++;
        return NoFsmEvent;
    }

    public static object? GetLastParameter(FiniteStateMachine? fsm) => fsm?.LastParameter;

    /// <summary>Prints a fairly human-readable form of the machine.</summary>
    public static void WriteFsm(FoundationModule f, TextStream? output, FiniteStateMachine fsm)
    {
        foreach (var state in fsm.States)
        {
            WriteState(f, output, state); f.WriteTo(output, "\n");
            Streams.Indent(output);
            var bank = state.Entries;
            if (bank.Count > 0)
            {
                f.WriteTo(output, "on entry:\n");
                Streams.Indent(output);
                WriteTransitions(f, output, state, bank);
                Streams.Outdent(output);
            }
            bank = state.Exits;
            if (bank.Count > 0)
            {
                WriteTransitions(f, output, state, bank);
            }
            Streams.Outdent(output);
        }
    }

    private static void WriteTransitions(FoundationModule f, TextStream? output, FsmState state, FsmTransitions bank)
    {
        FsmTransition? lastTrans = null;
        for (var trans = bank.FirstTrans; trans is not null; trans = trans.NextTrans)
        {
            if (trans.First) f.WriteTo(output, "first time only: ");
            switch (trans.On)
            {
                case 0: f.WriteTo(output, lastTrans is null ? "always" : "else"); break;
                case ' ': f.WriteTo(output, "on space"); break;
                case '\t': f.WriteTo(output, "on tab"); break;
                case '\n': f.WriteTo(output, "on newline"); break;
                default: f.WriteTo(output, "on '%c'", trans.On); break;
            }
            if (trans.To != state)
            {
                f.WriteTo(output, " -> "); WriteState(f, output, trans.To);
            }
            else
            {
                f.WriteTo(output, " stay");
            }
            if (trans.Event != NoFsmEvent)
            {
                if (trans.Event == AgainFsmEvent) f.WriteTo(output, " and cycle");
                else f.WriteTo(output, " and event %d", trans.Event);
            }
            f.WriteTo(output, "\n");
            lastTrans = trans;
        }
        if (lastTrans is null) f.WriteTo(output, "always stay\n");
        else if (lastTrans.On != 0 || lastTrans.First) f.WriteTo(output, "else stay\n");
    }

    public static void WriteState(FoundationModule f, TextStream? output, FsmState state)
    {
        if (Str.Len(state.Mnemonic) > 0) f.WriteTo(output, "[%S]", state.Mnemonic);
        else f.WriteTo(output, "[S%d]", state.AllocationId);
    }
}
