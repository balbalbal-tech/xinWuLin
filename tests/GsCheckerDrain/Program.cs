using System.Buffers.Binary;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.IndexedAttributeHelpers;
using System.Text.Json;

// TEST-ONLY objects/recording adapters. They are not owner/NPC pool, attribute
// getter, slot/caller, relation, builder, sender or transport recovery.
internal static partial class Program
{
    internal const int Slot = 0xa0, Pairs = 0x1a8, Count = 0x1bc, Cache = 0xa8;
    internal static int Checks, Cases, OracleCases, NewPolicyCases;
    internal sealed class TestNpc { }
    internal sealed class InjectedFailure : Exception { }

    private static int Main()
    {
        try
        {
            TestNormalMatrix();
            TestEntryGates();
            TestSlotReread();
            TestSignedCountBranches();
            TestNormalReturnOutcomes();
            TestExceptionsAndNewGuards();
            TestIndexedCapacityAndRevisit();
            RunIndependentOracle();
            Console.WriteLine(JsonSerializer.Serialize(new {
                result = "PASS", cases = Cases, assertions = Checks, oracleCases = OracleCases, newPolicyCases = NewPolicyCases,
                scope = "Isolated managed scheduler and test-only adapters; no original GS execution, Host, socket or client integration."
            }));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"FAIL after {Cases} cases / {Checks} checks: {ex}");
            return 1;
        }
    }

    private static partial void RunIndependentOracle();

    internal static void Assert(bool value, string message)
    {
        Checks++;
        if (!value) throw new Exception(message);
    }
    internal static void Equal<T>(T expected, T actual, string message)
        => Assert(EqualityComparer<T>.Default.Equals(expected, actual), $"{message}: expected {expected}, actual {actual}");
    internal static void EqualBytes(ReadOnlySpan<byte> expected, ReadOnlySpan<byte> actual, string message)
        => Assert(expected.SequenceEqual(actual), message);
    internal static byte[] State(int slot, int rawCount)
    {
        byte[] state = Enumerable.Range(0, 448).Select(i => unchecked((byte)(i * 29 + 17))).ToArray();
        PutSlot(state, slot);
        state[Count] = (byte)rawCount;
        return state;
    }
    internal static int GetSlot(ReadOnlySpan<byte> state) => BinaryPrimitives.ReadInt32LittleEndian(state[Slot..]);
    internal static void PutSlot(Span<byte> state, int slot) => BinaryPrimitives.WriteInt32LittleEndian(state[Slot..], slot);
    internal static void Throws<T>(Action body, string message) where T : Exception
    {
        bool thrown = false;
        try { body(); }
        catch (T) { thrown = true; }
        Assert(thrown, message);
    }
    internal static Recovered_CheckerDrain<TestNpc> Scheduler(
        ReadCheckerOwnerLink? link = null, ResolveCheckerNpc<TestNpc>? resolve = null,
        ExecuteCheckerSlot<TestNpc>? execute = null, DispatchChecker34<TestNpc>? dispatch = null,
        ReportCheckerExcessPending? report = null)
        => new(link ?? (_ => 0), resolve ?? (_ => new TestNpc()), execute ?? ((_, _, _) => { }),
            dispatch ?? ((_, _, _, _) => { }), report ?? (_ => { }));

    private static void TestNormalMatrix()
    {
        for (int oldSlot = 0; oldSlot < 10; oldSlot++)
        for (int count = 0; count <= 5; count++)
        {
            Cases++;
            byte[] state = State(oldSlot, count), before = state.ToArray();
            int next = oldSlot == 9 ? 0 : oldSlot + 1;
            var npc = new TestNpc();
            var events = new List<string>();
            var scheduler = Scheduler(
                link: view => { EqualBytes(before, view, "link sees unmodified checker"); events.Add("link"); return 0; },
                resolve: view => { EqualBytes(before, view, "resolve sees unmodified checker"); events.Add("resolve"); return npc; },
                execute: (selected, seenNpc, view) => {
                    Equal(oldSlot, selected, "execute old slot argument");
                    Equal(oldSlot, GetSlot(view), "execute observes old slot storage");
                    Assert(ReferenceEquals(npc, seenNpc), "same NPC at slot");
                    events.Add("execute");
                    if (selected == 7) { Equal(7, GetSlot(view), "direct 88 precedes advance"); events.Add("direct88"); }
                    events.Add("slot-return");
                },
                dispatch: (seenNpc, n, route, active) => {
                    Assert(ReferenceEquals(npc, seenNpc), "same NPC at drain");
                    Equal(next, GetSlot(state), "drain sees committed NEW slot");
                    Equal(count, n, "builder count"); Equal((byte)count, state[Count], "count still active at builder");
                    Equal(next == 1 ? CheckerDrainRoute.Aoi : CheckerDrainRoute.Self, route, "route from next slot");
                    EqualBytes(before.AsSpan(Pairs, 4 * count), active, "borrowed active prefix in original order");
                    ReadOnlySpan<byte> backing = state.AsSpan(Pairs, 4 * count);
                    Assert(active.Overlaps(backing, out int offset) && offset == 0, "builder receives borrowed original storage, not pair snapshot");
                    events.Add("dispatch34"); events.Add("dispatch-return");
                }, report: _ => throw new Exception("normal count must not report excess"));
            Equal(CheckerTickOutcome.Completed, scheduler.Recovered_RunOnce(state), "completed outcome");
            var expectedEvents = new List<string> { "link", "resolve", "execute" };
            if (oldSlot == 7) expectedEvents.Add("direct88");
            expectedEvents.Add("slot-return");
            if (count > 0) { expectedEvents.Add("dispatch34"); expectedEvents.Add("dispatch-return"); }
            Equal(string.Join(',', expectedEvents), string.Join(',', events), "boundary event order");
            byte[] expected = before.ToArray(); PutSlot(expected, next); expected[Count] = 0;
            EqualBytes(expected, state, "only slot/count changed, cache/pairs/unwritten bytes preserved");
        }
    }

    private static void TestEntryGates()
    {
        foreach (int slot in new[] { -1, 0, 7, 8, 9, 10, int.MinValue, int.MaxValue })
        foreach (int count in new[] { 0, 5, 6, 127, 128, 255 })
        foreach (bool negativeLink in new[] { true, false })
        {
            Cases++;
            byte[] state = State(slot, count), before = state.ToArray();
            var events = new List<string>();
            var scheduler = Scheduler(
                link: _ => { events.Add("link"); return negativeLink ? -1 : 0; },
                resolve: _ => { events.Add("resolve"); return null; },
                execute: (_, _, _) => throw new Exception("entry gate executed slot"),
                dispatch: (_, _, _, _) => throw new Exception("entry gate dispatched"),
                report: _ => throw new Exception("entry gate diagnosed"));
            Equal(negativeLink ? CheckerTickOutcome.NegativeLink : CheckerTickOutcome.MissingNpc,
                scheduler.Recovered_RunOnce(state), "gate reason");
            Equal(negativeLink ? "link" : "link,resolve", string.Join(',', events), "ordered gate reads");
            EqualBytes(before, state, "early return preserves ALL bytes, even abnormal slot/count");
        }
        foreach (int link in new[] { int.MinValue, -123, -1, 0, 1, int.MaxValue })
        {
            Cases++;
            bool resolved = false;
            var scheduler = Scheduler(link: _ => link, resolve: _ => { resolved = true; return null; });
            scheduler.Recovered_RunOnce(State(0, 3));
            Equal(link >= 0, resolved, "signed link gate");
        }
    }

    private static void TestSlotReread()
    {
        foreach ((int oldSlot, int changedSlot) in new[] { (4, 0), (0, 9), (9, 2), (7, 0) })
        {
            Cases++;
            byte[] state = State(oldSlot, 2);
            int expectedNext = changedSlot == 9 ? 0 : changedSlot + 1;
            var scheduler = Scheduler(execute: (selected, _, view) => {
                Equal(oldSlot, selected, "selection precedes slot callback mutation");
                PutSlot(view, changedSlot);
            }, dispatch: (_, _, route, _) => {
                Equal(expectedNext, GetSlot(state), "reread returned slot before increment");
                Equal(expectedNext == 1 ? CheckerDrainRoute.Aoi : CheckerDrainRoute.Self, route, "route uses reread");
            });
            scheduler.Recovered_RunOnce(state);
            Equal(expectedNext, GetSlot(state), "final reread progression");
        }
    }

    private static void TestSignedCountBranches()
    {
        // Covers every byte interpretation; this is scheduling branch behavior,
        // NOT proof that upstream native callers are safe on damaged counts.
        for (int raw = 0; raw <= 255; raw++)
        {
            Cases++;
            byte[] state = State(9, raw), before = state.ToArray();
            int dispatches = 0, reports = 0, signed = unchecked((sbyte)raw);
            var scheduler = Scheduler(dispatch: (_, count, _, active) => {
                dispatches++; Equal(signed, count, "signed count passed to builder"); Equal(4 * count, active.Length, "active byte extent");
            }, report: n => { reports++; Equal(signed, n, "signed diagnostic count"); Equal(0, GetSlot(state), "logger after advance"); Equal((byte)raw, state[Count], "logger before clear"); });
            scheduler.Recovered_RunOnce(state);
            Equal(signed is >= 1 and <= 5 ? 1 : 0, dispatches, "signed range dispatch");
            Equal(signed > 5 ? 1 : 0, reports, "signed excessive count diagnostic");
            byte[] expected = before.ToArray(); PutSlot(expected, 0); expected[Count] = 0;
            EqualBytes(expected, state, "signed branch clears count only after normal returns");
        }
        // Deliberately out-of-normal-domain alias injection: proves exact reread
        // site after dispatch, not an endorsed concurrent/alias mutation API.
        foreach (int afterDispatch in new[] { 0, 5, 6, 128 })
        {
            Cases++;
            byte[] state = State(1, 2); int reports = 0;
            Scheduler(dispatch: (_, _, _, _) => state[Count] = (byte)afterDispatch,
                report: n => { reports++; Equal(afterDispatch, n, "post-builder count is reread"); })
                .Recovered_RunOnce(state);
            Equal(afterDispatch == 6 ? 1 : 0, reports, "post-builder diagnostic uses current signed count");
            Equal((byte)0, state[Count], "post-builder logical clear");
        }
    }

    private static void TestNormalReturnOutcomes()
    {
        // Sender results/filters exist ONLY inside a test adapter. The production
        // scheduler has no bool/result/ACK input and cannot condition its clear on it.
        foreach (string adapterOutcome in new[] { "sender0", "sender1", "sender-1", "sender37", "not-player", "owner-missing", "owner-index-zero" })
        {
            Cases++;
            byte[] state = State(1, 3), before = state.ToArray(); int calls = 0;
            Scheduler(dispatch: (_, _, _, _) => { calls++; SimulatedAdapterReturn(adapterOutcome); }).Recovered_RunOnce(state);
            Equal(1, calls, "one normal boundary call regardless adapter outcome");
            byte[] expected = before.ToArray(); PutSlot(expected, 2); expected[Count] = 0;
            EqualBytes(expected, state, "normal return clears without rollback or delivery bool");
        }
    }
    private static int SimulatedAdapterReturn(string name) => name switch {
        "sender1" => 1, "sender-1" => -1, "sender37" => 37, _ => 0
    };

    private static void TestExceptionsAndNewGuards()
    {
        foreach (string stage in new[] { "link", "resolve", "slot", "dispatch", "logger" })
        {
            Cases++;
            byte[] state = State(3, stage == "logger" ? 6 : 2), before = state.ToArray();
            var scheduler = Scheduler(
                link: _ => stage == "link" ? throw new InjectedFailure() : 0,
                resolve: _ => stage == "resolve" ? throw new InjectedFailure() : new TestNpc(),
                execute: (_, _, view) => {
                    view[Cache] = 0xef;
                    if (stage == "slot") throw new InjectedFailure();
                },
                dispatch: (_, _, _, _) => { if (stage == "dispatch") throw new InjectedFailure(); },
                report: _ => { if (stage == "logger") throw new InjectedFailure(); });
            Throws<InjectedFailure>(() => scheduler.Recovered_RunOnce(state), "boundary exception propagates");
            byte[] expected = before.ToArray();
            if (stage is "slot" or "dispatch" or "logger") expected[Cache] = 0xef;
            if (stage is "dispatch" or "logger") PutSlot(expected, 4);
            EqualBytes(expected, state, "no finally clear/rollback/retry after injected exception");
        }
        foreach (int length in new[] { 0, 447, 449 })
        {
            Cases++;
            byte[] state = new byte[length]; int calls = 0;
            var scheduler = Scheduler(link: _ => { calls++; return 0; });
            Throws<ArgumentException>(() => scheduler.Recovered_RunOnce(state), "NEW exact view guard");
            Equal(0, calls, "view guard before adapters");
        }
        foreach (int corruptSlot in new[] { -1, 10, int.MinValue, int.MaxValue })
        foreach (bool mutateInSlot in new[] { false, true })
        {
            Cases++;
            byte[] state = State(mutateInSlot ? 2 : corruptSlot, 3), before = state.ToArray();
            int resolves = 0, executes = 0;
            var scheduler = Scheduler(resolve: _ => { resolves++; return new TestNpc(); }, execute: (_, _, view) => {
                executes++; PutSlot(view, corruptSlot); view[Cache] = 0x7e;
            }, dispatch: (_, _, _, _) => throw new Exception("NEW corrupt slot dispatched"));
            Throws<InvalidOperationException>(() => scheduler.Recovered_RunOnce(state), "NEW invalid slot guard");
            Equal(1, resolves, "NEW slot guard after source gates");
            Equal(mutateInSlot ? 1 : 0, executes, "guard timing");
            byte[] expected = before.ToArray(); if (mutateInSlot) { PutSlot(expected, corruptSlot); expected[Cache] = 0x7e; }
            EqualBytes(expected, state, "guard does not rollback slot executor or clear pending");
        }
        ReadCheckerOwnerLink link = _ => 0; ResolveCheckerNpc<TestNpc> resolve = _ => new TestNpc();
        ExecuteCheckerSlot<TestNpc> execute = (_, _, _) => { }; DispatchChecker34<TestNpc> dispatch = (_, _, _, _) => { };
        ReportCheckerExcessPending report = _ => { };
        for (int i = 0; i < 5; i++)
        {
            Cases++;
            Throws<ArgumentNullException>(() => new Recovered_CheckerDrain<TestNpc>(i == 0 ? null! : link,
                i == 1 ? null! : resolve, i == 2 ? null! : execute, i == 3 ? null! : dispatch, i == 4 ? null! : report), "NEW null boundary guard");
        }
    }

    private static void TestIndexedCapacityAndRevisit()
    {
        Cases++;
        byte[] state = State(9, 0);
        state.AsSpan(0x168, 20).Clear();
        var checkedIndices = new List<int>();
        var emittedCounts = new List<int>();
        int slotVisits = 0, helperRejects = 0;
        var scheduler = Scheduler(execute: (slot, _, view) => {
            if (slot != 9) return; // TEST adapter for this isolated capacity scenario.
            slotVisits++;
            // Test-only minimal indexed caller composition. This does not claim
            // to recover source getter/re-read/owner/caller machinery.
            for (int i = 0; i < 10; i++)
            {
                checkedIndices.Add(i);
                uint value = (uint)(1000 + i);
                int cached = BinaryPrimitives.ReadInt16LittleEndian(view[(0x168 + 2 * i)..]);
                if (cached == value) continue;
                if (Recovered_IndexedAttributeHelpers.Recovered_Append5330c8DefaultGlobals(0x72 + i, value, view) == 0)
                { helperRejects++; return; }
            }
        }, dispatch: (_, count, route, active) => {
            emittedCounts.Add(count); Equal(0, GetSlot(state), "indexed slot9 drain after wrap");
            Equal(CheckerDrainRoute.Self, route, "indexed slot9 always self on wrap");
            for (int i = 0; i < count; i++)
            {
                int index = BinaryPrimitives.ReadUInt16LittleEndian(active[(4 * i)..]) - 0x72;
                Equal((ushort)(1000 + index), BinaryPrimitives.ReadUInt16LittleEndian(active[(4 * i + 2)..]), "actual helper emitted pair");
                Equal((ushort)(1000 + index), BinaryPrimitives.ReadUInt16LittleEndian(state.AsSpan(0x168 + 2 * index)), "cache updated before builder");
            }
            SimulatedAdapterReturn("sender0");
        });
        scheduler.Recovered_RunOnce(state);
        Equal("0,1,2,3,4,5", string.Join(',', checkedIndices), "first visit stops on sixth capacity rejection");
        Equal(1, helperRejects, "one capacity early return"); Equal((byte)0, state[Count], "successful prefix drained");
        Equal((ushort)0, BinaryPrimitives.ReadUInt16LittleEndian(state.AsSpan(0x168 + 10)), "rejected sixth cache remains old");
        checkedIndices.Clear();
        for (int i = 0; i < 10; i++) scheduler.Recovered_RunOnce(state);
        Equal("0,1,2,3,4,5,6,7,8,9", string.Join(',', checkedIndices), "revisit starts at first item, no cursor");
        Equal("5,5", string.Join(',', emittedCounts), "two independently drained successful prefixes");
        Equal(2, slotVisits, "two real helper-composition slot visits");
        checkedIndices.Clear();
        for (int i = 0; i < 10; i++) scheduler.Recovered_RunOnce(state);
        Equal("0,1,2,3,4,5,6,7,8,9", string.Join(',', checkedIndices), "next revisit checks all cached values");
        Equal(2, emittedCounts.Count, "sender0 did not rollback cache or cause invented resend");
        Equal(3, slotVisits, "third visit no changes");
    }
}
