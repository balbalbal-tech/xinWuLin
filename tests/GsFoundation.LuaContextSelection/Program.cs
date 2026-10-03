using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.LuaContextSelection;
using Fragment = Jianxia2.Server.GS.LuaContextSelection.Recovered_ContextSelectionFragment;
using Word = Jianxia2.Server.GS.LuaContextSelection.New_ObservedContextWord;
using Selector = Jianxia2.Server.GS.LuaContextSelection.Recovered_ContextSelection;

static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = [];
    static void Check(bool value, string message) { checks++; if (!value) throw new Exception(message); }
    static void Scenario(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    static void Main(string[] args)
    {
        string output = args.Single(); Directory.CreateDirectory(output);
        Scenario("negative request reads no receiver, count, current or output", () => {
            foreach (int n in new[] { int.MinValue, -100, -1 })
            {
                var result = Selector.Recovered_SelectAtF86ce1(null, n, Word.NewFromObservation(null));
                Check(result.OriginalReturn == -1 && !result.CountRead && !result.SelectionRead && !result.OldOutputWritten && !result.SelectionWritten, "negative null early return");
                var f = Fragment.NewFromObservedWords(null, null); var dest = Word.NewFromObservation(55);
                var before = dest.Observe(); result = Selector.Recovered_SelectAtF86ce1(f, n, dest);
                Check(result.OriginalReturn == -1 && dest.Observe() == before && f.CountAtD4.Observe().Value is null && f.SelectionAtD8.Observe().Value is null, "negative unknown unchanged");
            }
        });
        Scenario("NEW unavailable is not original negative return", () => {
            foreach (int n in new[] { 0, 1, int.MaxValue })
            {
                var dest = Word.NewFromObservation(55); var r = Selector.Recovered_SelectAtF86ce1(null, n, dest);
                Check(r.OriginalReturn is null && r.Outcome == Recovered_SelectionOutcome.NewMissingReceiverBeforeCountRead && r.NewStoppedBeforeInstruction == 0xf86cfa, "null receiver point");
                var f = Fragment.NewFromObservedWords(null, 999); r = Selector.Recovered_SelectAtF86ce1(f, n, dest);
                Check(r.OriginalReturn is null && r.Outcome == Recovered_SelectionOutcome.NewUnobservedCountBeforeRead && !r.CountRead, "unobserved count");
                Check(dest.Observe().Value == 55 && f.SelectionAtD8.Observe().Value == 999, "unavailable preserved all locations");
            }
        });
        Scenario("signed count bounds, no current read for rejected request", () => {
            foreach (int count in new[] { int.MinValue, -1, 0, 1, int.MaxValue })
            foreach (int n in new[] { 0, 1, int.MaxValue })
            {
                var f = Fragment.NewFromObservedWords(count, null); var dest = Word.NewFromObservation(11);
                var r = Selector.Recovered_SelectAtF86ce1(f, n, dest);
                if (count <= n) Check(r.OriginalReturn == -1 && r.CountRead && !r.SelectionRead && !r.SelectionWritten, "signed bound");
                else Check(r.OriginalReturn is null && r.Outcome == Recovered_SelectionOutcome.NewUnobservedSelectionBeforeRead, "valid requires current only for output");
                Check(dest.Observe().Value == 11 && f.SelectionAtD8.Observe().Value is null, "all rejected unchanged");
            }
        });
        Scenario("null output overwrites unknown current without reading it", () => {
            var f = Fragment.NewFromObservedWords(5, null); var r = Selector.Recovered_SelectAtF86ce1(f, 4);
            Check(r.OriginalReturn == 0 && r.CountRead && !r.SelectionRead && !r.OldOutputWritten && r.SelectionWritten, "no extra current precondition");
            Check(f.SelectionAtD8.Observe() == new New_WordObservation(4, New_WordEvidence.SourceRequestedSelectionStoreAtF86d2a), "current becomes observed source write");
            Check(f.CountAtD4.Observe() == new New_WordObservation(5, New_WordEvidence.ExplicitPriorObservation), "count preservation");
        });
        Scenario("knownness stop precedes all external writes", () => {
            var f = Fragment.NewFromObservedWords(5, null); var d = Word.NewFromObservation(47);
            foreach (var dest in new[] { d, f.CountAtD4, f.SelectionAtD8 })
            {
                var oldD4 = f.CountAtD4.Observe(); var oldD8 = f.SelectionAtD8.Observe(); var oldDest = dest.Observe();
                var r = Selector.Recovered_SelectAtF86ce1(f, 1, dest);
                Check(r.NewStoppedBeforeInstruction == 0xf86d17 && r.OriginalReturn is null && r.CountRead && !r.SelectionRead, "current stop point");
                Check(f.CountAtD4.Observe() == oldD4 && f.SelectionAtD8.Observe() == oldD8 && dest.Observe() == oldDest, "no partial output fabricated");
            }
        });
        Scenario("ordinary save then restore mutates same held words", () => {
            var f = Fragment.NewFromObservedWords(3, 0); var c = f.CountAtD4; var s = f.SelectionAtD8; var saved = Word.NewFromObservation(null);
            var first = Selector.Recovered_SelectAtF86ce1(f, 2, saved);
            Check(first.OriginalReturn == 0 && saved.Observe().Value == 0 && first.OldSelectionStoreValue == 0 && f.SelectionAtD8.Observe().Value == 2, "save old state");
            var second = Selector.Recovered_SelectAtF86ce1(f, saved.Observe().Value!.Value);
            Check(second.OriginalReturn == 0 && f.SelectionAtD8.Observe().Value == 0 && saved.Observe().Value == 0, "restore exact held state");
            Check(ReferenceEquals(c, f.CountAtD4) && ReferenceEquals(s, f.SelectionAtD8) && !ReferenceEquals(c, s), "owned identities stable");
        });
        Scenario("output alias to count changes count without rechecking bound", () => {
            var f = Fragment.NewFromObservedWords(9, -17); var r = Selector.Recovered_SelectAtF86ce1(f, 8, f.CountAtD4);
            Check(r.OriginalReturn == 0 && r.OldSelectionStoreValue == -17 && f.CountAtD4.Observe().Value == -17 && f.SelectionAtD8.Observe().Value == 8, "count alias source order");
            Check(f.CountAtD4.Observe().Evidence == New_WordEvidence.SourceOldSelectionStoreAtF86d21, "count alias provenance");
            var next = Selector.Recovered_SelectAtF86ce1(f, 0); Check(next.OriginalReturn == -1 && f.SelectionAtD8.Observe().Value == 8, "later call observes changed count");
        });
        Scenario("output alias to current distinguishes history from final slot", () => {
            var f = Fragment.NewFromObservedWords(9, int.MinValue); var r = Selector.Recovered_SelectAtF86ce1(f, 8, f.SelectionAtD8);
            Check(r.OriginalReturn == 0 && r.OldSelectionStoreValue == int.MinValue && r.OldOutputWritten && r.SelectionWritten, "two stores and first value");
            Check(f.SelectionAtD8.Observe() == new New_WordObservation(8, New_WordEvidence.SourceRequestedSelectionStoreAtF86d2a), "later store wins same slot");
        });
        Scenario("import is scalar ownership, not shared backing or runtime token", () => {
            int count = 3, current = 1; var a = Fragment.NewFromObservedWords(count, current); var b = Fragment.NewFromObservedWords(count, current);
            count = 7; current = 8; var r = Selector.Recovered_SelectAtF86ce1(a, 2);
            Check(r.OriginalReturn == 0 && a.CountAtD4.Observe().Value == 3 && b.SelectionAtD8.Observe().Value == 1, "copies independent");
            Check(!ReferenceEquals(a.CountAtD4, b.CountAtD4) && !ReferenceEquals(a.SelectionAtD8, b.SelectionAtD8), "no hidden shared globals");
            Check(count == 7 && current == 8, "caller values unchanged");
            var rejected = Selector.Recovered_SelectAtF86ce1(a, 3); Check(rejected.OriginalReturn == -1 && a.SelectionAtD8.Observe().Value == 2, "repeat reject retains previous write");
        });
        Scenario("explicit output can target another owned scalar", () => {
            var a = Fragment.NewFromObservedWords(5, 93); var b = Fragment.NewFromObservedWords(7, 4);
            var r = Selector.Recovered_SelectAtF86ce1(a, 2, b.SelectionAtD8);
            Check(r.OriginalReturn == 0 && a.SelectionAtD8.Observe().Value == 2 && b.SelectionAtD8.Observe().Value == 93 && b.CountAtD4.Observe().Value == 7, "explicit cross fragment output only");
        });
        Scenario("signed edge Cartesian cases and all whole-word aliases", () => {
            int[] edges = [int.MinValue, int.MinValue + 1, -65536, -1, 0, 1, 2, 65535, int.MaxValue - 1, int.MaxValue];
            foreach (int count in edges) foreach (int current in edges) foreach (int index in edges) for (int mode = 0; mode < 4; mode++)
                CompareByteOracle(count, current, index, mode, false);
        });
        Scenario("deterministic bit-pattern differential and preservation", () => {
            uint state = 0x361af947;
            int Next() { state = unchecked(state * 1664525 + 1013904223); return unchecked((int)state); }
            for (int i = 0; i < 12000; i++)
            {
                int count = Next(), current = Next(), index = Next();
                for (int mode = 0; mode < 4; mode++) CompareByteOracle(count, current, index, mode, i < 100);
            }
        });
        Scenario("known and unknown branch matrix for independent static oracle", () => {
            int?[] observations = [null, int.MinValue, -1, 0, 1, 2, int.MaxValue];
            foreach (bool receiverPresent in new[] { false, true }) foreach (int? count in observations) foreach (int? current in observations)
            foreach (int index in new[] { int.MinValue, -1, 0, 1, int.MaxValue }) for (int mode = 0; mode < 4; mode++)
            {
                if (!receiverPresent && mode >= 2) continue;
                var f = receiverPresent ? Fragment.NewFromObservedWords(count, current) : null;
                var external = Word.NewFromObservation(-87654321);
                var dest = mode switch { 0 => null, 1 => external, 2 => f!.CountAtD4, _ => f!.SelectionAtD8 };
                var result = Selector.Recovered_SelectAtF86ce1(f, index, dest);
                vectors.Add(new { receiverPresent, count, current, index, mode, afterCount = f?.CountAtD4.Observe().Value,
                    afterCurrent = f?.SelectionAtD8.Observe().Value, afterExternal = external.Observe().Value,
                    result = ResultJson(result) });
                Check(result.OriginalReturn is null ? result.NewStoppedBeforeInstruction is not null : result.NewStoppedBeforeInstruction is null, "source return versus unavailable consistent");
            }
        });
        Scenario("operation allocates no managed object in steady normal path", () => {
            var f = Fragment.NewFromObservedWords(2, 0); var dest = Word.NewFromObservation(null);
            for (int i = 0; i < 1000; i++) Selector.Recovered_SelectAtF86ce1(f, i & 1, dest);
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 10000; i++) Selector.Recovered_SelectAtF86ce1(f, i & 1, dest);
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Check(allocated == 0, "leaf operation has no managed allocation; constructors and CLR setup excluded");
        });
        File.WriteAllText(Path.Combine(output, "selection-vectors.json"), JsonSerializer.Serialize(vectors, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        File.WriteAllText(Path.Combine(output, "results.json"), JsonSerializer.Serialize(new { scenarios, checks, originalVmExecuted = false, registryCreated = false, vectorCount = vectors.Count }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} checks / {vectors.Count} differential vectors");
    }

    static object ResultJson(Recovered_SelectionResult r) => new { outcome = r.Outcome.ToString(), r.OriginalReturn, r.CountRead, r.SelectionRead, r.OldOutputWritten, r.SelectionWritten, r.OldSelectionStoreValue, r.NewStoppedBeforeInstruction };

    static void CompareByteOracle(int count, int current, int index, int mode, bool export)
    {
        // Independent little-endian storage oracle. Outside sentinel bytes survive every run.
        byte[] bytes = Enumerable.Range(0, 0xf0).Select(i => unchecked((byte)(i * 17 + 23))).ToArray();
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(0xd4), count);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(0xd8), current);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(0xe8), -87654321);
        var before = (byte[])bytes.Clone();
        int outputOffset = mode switch { 0 => -1, 1 => 0xe8, 2 => 0xd4, _ => 0xd8 };
        int expectedReturn = -1; bool oldWritten = false;
        if (index >= 0 && BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xd4)) > index)
        {
            if (outputOffset >= 0) { BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(outputOffset), BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xd8))); oldWritten = true; }
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(0xd8), index); expectedReturn = 0;
        }
        var f = Fragment.NewFromObservedWords(count, current); var external = Word.NewFromObservation(-87654321);
        var dest = mode switch { 0 => null, 1 => external, 2 => f.CountAtD4, _ => f.SelectionAtD8 };
        var r = Selector.Recovered_SelectAtF86ce1(f, index, dest);
        Check(r.OriginalReturn == expectedReturn, "oracle return");
        Check(f.CountAtD4.Observe().Value == BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xd4)), "oracle count");
        Check(f.SelectionAtD8.Observe().Value == BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xd8)), "oracle current");
        Check(external.Observe().Value == BinaryPrimitives.ReadInt32LittleEndian(bytes.AsSpan(0xe8)), "oracle external");
        Check(r.OldOutputWritten == oldWritten && r.SelectionWritten == (expectedReturn == 0), "oracle write history");
        Check(r.OldSelectionStoreValue == (oldWritten ? current : null), "oracle first store value");
        Check(r.CountRead == (index >= 0) && r.SelectionRead == oldWritten, "oracle read footprint");
        var actual = (byte[])before.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(actual.AsSpan(0xd4), f.CountAtD4.Observe().Value!.Value);
        BinaryPrimitives.WriteInt32LittleEndian(actual.AsSpan(0xd8), f.SelectionAtD8.Observe().Value!.Value);
        BinaryPrimitives.WriteInt32LittleEndian(actual.AsSpan(0xe8), external.Observe().Value!.Value);
        Check(actual.AsSpan().SequenceEqual(bytes), "byte oracle and held words agree, including surrounding sentinels");
        if (export) vectors.Add(new { receiverPresent = true, count = (int?)count, current = (int?)current, index, mode,
            afterCount = f.CountAtD4.Observe().Value, afterCurrent = f.SelectionAtD8.Observe().Value, afterExternal = external.Observe().Value, result = ResultJson(r) });
    }
}
