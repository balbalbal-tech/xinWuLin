using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Member = Jianxia2.Server.GS.Actors.Recovered_PlayerChild872e8;
using Kind = Jianxia2.Server.GS.Actors.Recovered_Player872e8ByteKind;
using Point = Jianxia2.Server.GS.Actors.New_Player872e8TestPoint;
static class Program
{
    static int checks, faults;
    static void C(bool value, string message) { checks++; if (!value) throw new Exception("FAIL: " + message); }
    static T R<T>(Action action, string message) where T : Exception
    {
        try { action(); } catch (Exception e) { if (e is T actual) { checks++; return actual; } throw new Exception("FAIL wrong error: " + message, e); }
        throw new Exception("FAIL missing error: " + message);
    }
    static FieldInfo F(string name) => typeof(Recovered_FreshTreeHeader).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!;
    static Recovered_Player872e8Byte[] Oracle(JsonElement contract)
    {
        var bytes = new Recovered_Player872e8Byte[48];
        foreach (var write in contract.GetProperty("writes").EnumerateArray())
        {
            int offset = write.GetProperty("offset").GetInt32(), width = write.GetProperty("width").GetInt32();
            long value = write.GetProperty("value").GetInt64();
            for (int i = 0; i < width; i++) bytes[offset + i] = write.GetProperty("kind").GetString() == "SelfReference"
                ? new(Kind.SelfReference, null, (int)value) : new(Kind.Scalar, unchecked((byte)((ulong)value >> (8 * i))), null);
        }
        return bytes;
    }
    static void Normal(JsonElement contract)
    {
        var oracle = Oracle(contract);
        for (int round = 0; round < 8; round++)
        {
            using var owner = Member.Recovered_ConstructAt4f42e0(); using var other = Member.Recovered_ConstructAt4f42e0();
            var view = owner.BorrowView(); var header = owner.HeldHeaderForTest!;
            C(Member.SourceEntry == contract.GetProperty("sourceEntry").GetInt32() && Member.ReusedRepresentationEntry == contract.GetProperty("reusedRepresentationEntry").GetInt32(), "source entry differs explicitly from representation reuse");
            C(Member.SourcePlayerOffset == contract.GetProperty("sourcePlayerOffset").GetInt32() && owner.NativeSize is null, "source placement with unknown native sizeof");
            C(!ReferenceEquals(header, other.HeldHeaderForTest) && !ReferenceEquals(header.HeaderAt08, other.HeldHeaderForTest!.HeaderAt08), "independent actual header/sentinel ownership");
            C(ReferenceEquals(header.LeftAt18, header.HeaderAt08) && ReferenceEquals(header.RightAt20, header.HeaderAt08), "same actual header self identities");
            for (int i = 0; i < 48; i++) C(view.ObserveRelativeByte(i) == oracle[i] && owner.ObservePlayerRelativeByte(Member.SourcePlayerOffset + i) == oracle[i], "independent source-write oracle at " + i);
            C(oracle.Count(x => x.Kind == Kind.Unknown) == 12 && oracle.Count(x => x.Kind != Kind.Unknown) == 36, "36 represented source-known and12 unknown bytes");
            for (int i = 48; i < 64; i++) C(owner.ObservePlayerRelativeByte(Member.SourcePlayerOffset + i).Kind == Kind.Unknown, "placement gap remains unknown");
            C(owner.ObservePlayerRelativeByte(Member.SourcePlayerOffset - 1).Kind == Kind.Unknown && view.ObserveRelativeByte(int.MaxValue).Kind == Kind.Unknown, "outside proved extent unknown");
            R<ArgumentOutOfRangeException>(() => view.ObserveRelativeByte(-1), "negative relative offset");
            R<ArgumentOutOfRangeException>(() => owner.ObservePlayerRelativeByte(-1), "negative Player offset");
            var writes = owner.CopyConstructionWrites(); var expectedWrites = contract.GetProperty("writes").EnumerateArray().ToArray();
            C(writes.Length == 9, "all nine repeated source writes retained");
            for (int i = 0; i < writes.Length; i++)
            {
                var w = expectedWrites[i];
                C(writes[i] == new Recovered_Player872e8Write(w.GetProperty("site").GetInt32(), w.GetProperty("offset").GetInt32(), w.GetProperty("width").GetInt32(), Enum.Parse<Kind>(w.GetProperty("kind").GetString()!), w.GetProperty("value").GetInt64()), "original nine-write order");
            }
            var calls = owner.CopyConstructionCalls(); CheckCalls(calls, contract.GetProperty("normalCalls"));
            C(calls.All(x => x.Target != Member.ReusedRepresentationEntry), "native call history never invents call to reused managed entry");
            writes[0] = default; calls[0] = default; var copy = owner.CopyByteObservations(); copy[8] = default;
            C(owner.CopyConstructionWrites()[0].Site == 0x4fa023 && owner.CopyConstructionCalls()[0].Site == 0x4f42f3 && owner.ObserveRelativeByte(8).Value == 0, "defensive copied observations and metadata");
            // Deliberate test-only state changes prove reads use the held header, not canned facts.
            F("<DwordAt08>k__BackingField").SetValue(header, 0x12345678);
            C(view.ObserveRelativeByte(8).Value == 0x78 && view.ObserveRelativeByte(11).Value == 0x12, "actual held dword observation");
            F("<DwordAt08>k__BackingField").SetValue(header, 0);
            F("<CountAt28>k__BackingField").SetValue(header, 0x8877665544332211UL);
            C(view.ObserveRelativeByte(40).Value == 0x11 && view.ObserveRelativeByte(47).Value == 0x88, "actual held count observation");
            F("<CountAt28>k__BackingField").SetValue(header, 0UL);
            owner.Dispose(); owner.Dispose();
            C(owner.ObserveLifetime() == new New_Player872e8Lifetime(New_Player872e8Stage.Disposed, false, 1, 1), "one actual root read and one idempotent NEW reference drop");
            C(owner.CopyCleanupSummary() == new New_Player872e8Cleanup(true, 1, 0, true, false), "fresh source read and no source write/free; separate NEW drop");
            CheckCalls(owner.CopyFreshCleanupCalls(), contract.GetProperty("freshCleanupCalls"));
            R<ObjectDisposedException>(() => view.ObserveRelativeByte(8), "retained view invalidated"); R<ObjectDisposedException>(() => owner.BorrowView(), "new view after dispose");
            C(ReferenceEquals(header.LeftAt18, header.HeaderAt08) && header.RootAt10 is null, "immutable old projection was not scrubbed or source-written by NEW drop");
            C(other.ObserveRelativeByte(8).Value == 0, "other owner remains usable");
        }
    }
    static void CheckCalls(Recovered_Player872e8Call[] actual, JsonElement expected)
    {
        var rows = expected.EnumerateArray().ToArray(); C(actual.Length == rows.Length, "call count");
        for (int i = 0; i < rows.Length; i++) C(actual[i] == new Recovered_Player872e8Call(rows[i].GetProperty("site").GetInt32(), rows[i].GetProperty("target").GetInt32()), "exact source call order");
    }
    static void RefusedCleanup()
    {
        foreach (string field in new[] { "<RootAt10>k__BackingField", "<DwordAt08>k__BackingField", "<CountAt28>k__BackingField", "leftAt18", "rightAt20" })
        {
            using var owner = Member.Recovered_ConstructAt4f42e0(); var view = owner.BorrowView(); var header = owner.HeldHeaderForTest!; var f = F(field); var old = f.GetValue(header);
            object? poison = field == "<RootAt10>k__BackingField" ? header.HeaderAt08 : field == "<DwordAt08>k__BackingField" ? 1 : field == "<CountAt28>k__BackingField" ? 1UL : null;
            f.SetValue(header, poison);
            R<InvalidOperationException>(owner.Dispose, "nonfresh real header refusal " + field); faults++;
            C(ReferenceEquals(owner.HeldHeaderForTest, header) && owner.ObserveLifetime() == new New_Player872e8Lifetime(New_Player872e8Stage.CleanupIncomplete, true, 1, 0), "refusal retains actual owned header without drop");
            C(owner.CopyFreshCleanupCalls().Length == 0 && !owner.CopyCleanupSummary().FreshSourcePathCompleted, "refusal is not claimed successful source cleanup");
            R<ObjectDisposedException>(() => view.ObserveRelativeByte(8), "failed cleanup closes retained view");
            // Restore only this deliberately poisoned test precondition. Production does no repair.
            f.SetValue(header, old); owner.Dispose();
            C(owner.ObserveLifetime() == new New_Player872e8Lifetime(New_Player872e8Stage.Disposed, false, 2, 1), "retry reads and drops retained actual header");
        }
    }
    static void ConstructionFailures()
    {
        foreach (var point in new[] { Point.BeforeHeader, Point.AfterHeaderBeforePublication })
        {
            var error = new Exception("injected managed boundary"); Member? captured = null; Recovered_Player872e8View? view = null;
            var actual = R<Exception>(() => Member.New_TestConstruct((m, at) => { if (at == point) { captured = m; view = m.BorrowView(); throw error; } }), "construction failure"); faults++;
            C(ReferenceEquals(error, actual), "single operation exception identity preserved");
            var state = captured!.ObserveLifetime(); C(state.Stage == New_Player872e8Stage.Disposed && !state.HoldsHeader && state.NewReferenceDrops == (point == Point.BeforeHeader ? 0 : 1), "only actual returned header drained");
            C(captured.CopyConstructionCalls().Length == 0 && captured.CopyFreshCleanupCalls().Length == 0, "NEW failed publication never claims recovered native EH calls");
            R<ObjectDisposedException>(() => view!.ObserveRelativeByte(8), "failed owner's retained guard");
        }
        var operation = new Exception("operation with nonfresh cleanup"); Member? failed = null; Recovered_FreshTreeHeader? held = null;
        var aggregate = R<AggregateException>(() => Member.New_TestConstruct((m, at) =>
        {
            if (at != Point.AfterHeaderBeforePublication) return;
            failed = m; held = m.HeldHeaderForTest!; F("<RootAt10>k__BackingField").SetValue(held, held.HeaderAt08); throw operation;
        }), "construction plus actual refused cleanup"); faults++;
        C(ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_Player872e8CleanupException, "operation then explicit owner-retaining cleanup exception");
        var keeper = (New_Player872e8CleanupException)aggregate.InnerExceptions[1];
        R<InvalidOperationException>(keeper.New_RetryCleanup, "retry cannot repair poisoned state");
        C(ReferenceEquals(failed!.HeldHeaderForTest, held) && failed.ObserveLifetime().NewReferenceDrops == 0, "repeated refusal retains same actual resource");
        // Test-only restoration; the retry method itself never changes the precondition.
        F("<RootAt10>k__BackingField").SetValue(held, null); keeper.New_RetryCleanup();
        C(failed.ObserveLifetime() == new New_Player872e8Lifetime(New_Player872e8Stage.Disposed, false, 3, 1), "exception retry performs actual retained cleanup");
        C(failed.CopyCleanupSummary().NewPartialFailureCleanup && failed.CopyFreshCleanupCalls().Length == 0, "retry preserves NEW partial-failure provenance");
    }
    static void Main()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "contract.json")));
        Normal(doc.RootElement); RefusedCleanup(); ConstructionFailures();
        Console.WriteLine($"PASS: {checks} assertions; {faults} managed failure/refusal cases; actual same-header observations and retry; independent +872e8 only");
    }
}
