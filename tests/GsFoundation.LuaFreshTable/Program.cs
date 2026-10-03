using System.Text.Json;
using Jianxia2.Server.GS.LuaFreshTable;
using Owner = Jianxia2.Server.GS.LuaFreshTable.Recovered_TableOwner;

static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = [];
    static void Check(bool ok, string label) { checks++; if (!ok) throw new Exception(label); }
    static void Throws(Action action, string label) { bool threw = false; try { action(); } catch (InvalidOperationException) { threw = true; } Check(threw, label); }
    static void RangeThrows(Action action, string label) { bool threw = false; try { action(); } catch (ArgumentOutOfRangeException) { threw = true; } Check(threw, label); }
    static void DisposedThrows(Action action, string label) { bool threw = false; try { action(); } catch (ObjectDisposedException) { threw = true; } Check(threw, label); }
    static void Scenario(string name, Action action) { action(); scenarios++; Console.WriteLine("PASS " + name); }
    static New_FreshTableOperation Begin(Owner owner, int request)
    {
        var b = owner.NewBeginFreshAtF8f6e8(request); Check(b.Admission == New_FreshTableAdmission.HeaderPublished && b.Operation is not null, "header actually created"); return b.Operation!;
    }
    static void Main(string[] args)
    {
        string output = args.Single(); Directory.CreateDirectory(output);
        Scenario("explicit empty-root observation imports raw counter without default VM", () => {
            using var a = Owner.NewFromObservedEmptyRoot(0); using var b = Owner.NewFromObservedEmptyRoot(987654321);
            Check(a.RootAt50 is null && b.RootAt50 is null && a.LastSourceAccountedAtB0 == 0 && b.LastSourceAccountedAtB0 == 987654321, "no implicit f0");
            Check(a.NewHeldTables == 0 && a.NewOwnedBackingBytes == 0, "empty managed ownership");
        });
        Scenario("header publication precedes node allocation and original 16 rounds to32", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(240); var op = Begin(owner, 16); var table = op.Table;
            Check(ReferenceEquals(owner.RootAt50, table) && table.NextAt18 is null && ReferenceEquals(table.MarkAt20, table), "actual head/next/mark identity");
            Check(table.ReadKnownInt32(8) == 4 && table.ReadKnownInt32(12) == 0 && table.NodesAt00 is null, "source prefix scalars");
            Check(owner.LastSourceAccountedAtB0 == 280 && owner.NewOwnedBackingBytes == 80 && op.RoundedNodeCount == 32, "prefix accounting and no node backing yet");
            Check(op.OriginalReturn is null && op.ManagedNormalReturn is null, "prefix is not completion");
            Check(!table.FirstFreeAt10.IsKnown && table.FirstFreeAt10.Position is null, "unwritten firstfree is explicitly unknown, not known null");
            for (int i = 0; i < 40; i++)
            {
                var b = table.ObserveHeaderByte(i);
                Check(i is >= 16 and < 24 ? b.Kind == New_TableByteKind.Unknown && b.Value is null : b.Kind != New_TableByteKind.Unknown, "firstfree only unknown after prefix");
            }
            Check(op.NewAdvance(owner) == New_FreshTablePhase.ManagedNormalCompletion, "normal completion");
            Check(ReferenceEquals(op.ManagedNormalReturn, table) && op.OriginalReturn is null, "real managed return, no fake native address");
            Check(owner.LastSourceAccountedAtB0 == 1560 && owner.NewOwnedBackingBytes == 2640 && table.ReadKnownInt32(12) == 32, "source logical versus owned array bytes");
            Check(table.FirstFreeAt10.IsKnown && table.FirstFreeAt10.Position!.Value == table.NodesAt00!.GetPosition(31), "firstfree actual last element identity");
            VerifyNodes(table, 32);
        });
        Scenario("fresh node unknown payload and padding survive CLR zero backing", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(0); var op = Begin(owner, 0); op.NewAdvance(owner);
            VerifyNodes(op.Table, 4);
            var old = op.Table.NodesAt00!.ObserveByte(0, 8); Check(old.Value is null && old.Kind == New_TableByteKind.Unknown, "payload not fabricated nil/zero");
        });
        Scenario("strict rounding boundaries and source counter wrapping", () => {
            int[] requests = [0,1,2,3,4,7,8,15,16,31,32,63,64,127,128,255,256,511,512,1023,1024,4095];
            ulong[] priors = [0,240,987654321,ulong.MaxValue - 39,ulong.MaxValue];
            foreach (var prior in priors) foreach (var request in requests)
            {
                using var owner = Owner.NewFromObservedEmptyRoot(prior); var op = Begin(owner, request); ulong prefix = owner.LastSourceAccountedAtB0;
                int expected = 4; while (expected <= request) expected *= 2;
                Check(op.RoundedNodeCount == expected && prefix == unchecked(prior + 40), "strict rounding/prefix wrapping");
                op.NewAdvance(owner); Check(owner.LastSourceAccountedAtB0 == unchecked(prior + 40UL + 40UL * (ulong)expected), "source64 accounting wraps");
                Check(owner.NewOwnedBackingBytes == 80L * (expected + 1), "budget independent of wrapped source counter");
                vectors.Add(new { request, prior, rounded = expected, prefix, after = owner.LastSourceAccountedAtB0, backingBytes = owner.NewOwnedBackingBytes,
                    nodes = NodeVector(op.Table, Math.Min(expected, 8)) });
            }
        });
        Scenario("negative nontermination and original overflow remain NEW preflight stops", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(55);
            foreach (int request in new[] { int.MinValue, -100, -1, 1073741824, int.MaxValue })
            {
                var r = owner.NewBeginFreshAtF8f6e8(request); Check(r.Operation is null, "no failure presented as table");
                Check(r.Admission == (request < 0 ? New_FreshTableAdmission.NegativeRequestWouldNotTerminateOriginalRounding : New_FreshTableAdmission.RoundedSizeReachesUnimplementedOriginalError), "exact original unsupported domain classification");
                Check(owner.RootAt50 is null && owner.LastSourceAccountedAtB0 == 55 && owner.NewOwnedBackingBytes == 0, "NEW preflight preserves source fragment");
            }
        });
        Scenario("node and table caps are NEW and do not change source counter", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(3, new() { MaximumNodesPerTable = 4, MaximumHeldTables = 1 });
            var tooLarge = owner.NewBeginFreshAtF8f6e8(4); Check(tooLarge.Admission == New_FreshTableAdmission.NodeCountBudgetRejected && owner.LastSourceAccountedAtB0 == 3, "node cap distinct from source overflow");
            var op = Begin(owner, 3); op.NewAdvance(owner); var old = owner.RootAt50; ulong counter = owner.LastSourceAccountedAtB0;
            var tooMany = owner.NewBeginFreshAtF8f6e8(0); Check(tooMany.Admission == New_FreshTableAdmission.HeldTableBudgetRejected && ReferenceEquals(owner.RootAt50, old) && owner.LastSourceAccountedAtB0 == counter, "table cap protects old chain");
        });
        Scenario("post-header node budget fault preserves writes and forbids retry", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(99, new() { MaximumOwnedBackingBytes = 80 }); var op = Begin(owner, 16); var table = op.Table;
            Check(op.NewAdvance(owner) == New_FreshTablePhase.NodeBackingBudgetUnavailable, "real budget blocks node backing");
            Check(op.OriginalReturn is null && op.ManagedNormalReturn is null && owner.LastSourceAccountedAtB0 == 139 && ReferenceEquals(owner.RootAt50, table), "failure retains original earlier writes");
            Check(table.NewOwnedBackingBytes == 80 && table.NodesAt00 is null && !table.FirstFreeAt10.IsKnown && table.FirstFreeAt10.Position is null && table.ObserveHeaderByte(16).Kind == New_TableByteKind.Unknown, "held partial header, no invented firstfree");
            Throws(() => op.NewAdvance(owner), "failed node stage not retried as original success");
            op.NewCancel(owner);
            Check(op.Phase == New_FreshTablePhase.CancelledWithNewRollback && table.NewStorageReleased && table.NewOwnedBackingBytes == 0, "NEW cancel really drops owned header arrays");
            Check(owner.RootAt50 is null && owner.LastSourceAccountedAtB0 == 99 && owner.NewHeldTables == 0 && owner.NewOwnedBackingBytes == 0, "explicit rollback restores imported prior");
            Throws(() => op.NewCancel(owner), "repeat cancel rejected");
            DisposedThrows(() => table.ObserveHeaderByte(8), "stale table handle cannot read released backing");
        });
        Scenario("cancel preserves multiple completed old tables and node storage", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(17, new() { MaximumOwnedBackingBytes = 1000 });
            var first = Begin(owner, 0); first.NewAdvance(owner); var second = Begin(owner, 0); second.NewAdvance(owner);
            var oldHead = owner.RootAt50!; var oldTail = first.Table; var headNodes = second.Table.NodesAt00!; var tailNodes = oldTail.NodesAt00!;
            ulong oldCounter = owner.LastSourceAccountedAtB0; long oldBacking = owner.NewOwnedBackingBytes;
            var pending = Begin(owner, 0); Check(pending.NewAdvance(owner) == New_FreshTablePhase.NodeBackingBudgetUnavailable, "third node budget insufficient after real header");
            Check(ReferenceEquals(pending.Table.NextAt18, oldHead) && ReferenceEquals(oldHead!.NextAt18, oldTail), "source head insertion retains chain");
            pending.NewCancel(owner);
            Check(ReferenceEquals(owner.RootAt50, oldHead) && owner.LastSourceAccountedAtB0 == oldCounter && owner.NewOwnedBackingBytes == oldBacking, "old root counter backing restored");
            Check(!headNodes.NewStorageReleased && !tailNodes.NewStorageReleased && !oldHead.NewStorageReleased && !oldTail.NewStorageReleased, "no old storage freed");
            VerifyNodes(oldHead, 4); VerifyNodes(oldTail, 4);
            Check(ReferenceEquals(second.Table.NodesAt00, headNodes), "same owned array identity remains");
        });
        Scenario("pending ownership excludes foreign and stale operations", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(7); using var foreign = Owner.NewFromObservedEmptyRoot(8); var op = Begin(owner, 0);
            Throws(() => op.NewAdvance(foreign), "foreign advance rejected"); Throws(() => op.NewCancel(foreign), "foreign cancel rejected");
            Check(foreign.RootAt50 is null && foreign.LastSourceAccountedAtB0 == 8 && owner.NewOwnedBackingBytes == 80, "foreign rejection no mutation");
            Check(owner.NewBeginFreshAtF8f6e8(0).Admission == New_FreshTableAdmission.AnotherOperationPending, "one exclusive pending head");
            op.NewCancel(owner); var next = Begin(owner, 0);
            Throws(() => op.NewCancel(owner), "old cancelled operation cannot cancel replacement");
            Check(ReferenceEquals(owner.RootAt50, next.Table), "replacement ownership intact");
            next.NewAdvance(owner); Throws(() => next.NewAdvance(owner), "complete cannot advance again"); Throws(() => next.NewCancel(owner), "complete cannot rollback committed chain");
        });
        Scenario("header-only budget rejection preserves completed chain", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(0, new() { MaximumOwnedBackingBytes = 400 }); var op = Begin(owner, 0); op.NewAdvance(owner);
            var r = owner.NewBeginFreshAtF8f6e8(0); Check(r.Admission == New_FreshTableAdmission.HeaderBackingBudgetRejected && ReferenceEquals(owner.RootAt50, op.Table) && owner.NewOwnedBackingBytes == 400, "header budget no speculative publication");
        });
        Scenario("NEW disposal clears real buffers without pretending source GC/free", () => {
            var owner = Owner.NewFromObservedEmptyRoot(222); var completed = Begin(owner, 16); completed.NewAdvance(owner); var table = completed.Table; var nodes = table.NodesAt00!;
            var pending = Begin(owner, 0); ulong historical = owner.LastSourceAccountedAtB0; owner.Dispose();
            Check(table.NewStorageReleased && nodes.NewStorageReleased && pending.Table.NewStorageReleased && owner.NewOwnedBackingBytes == 0, "all actual owned arrays dropped");
            Check(completed.ManagedNormalReturn is null, "disposed table no longer offered as live normal return");
            Check(owner.LastSourceAccountedAtB0 == historical && owner.NewDisposed && pending.Phase == New_FreshTablePhase.CancelledByNewOwnerDisposal, "NEW disposal retains historical source counter");
            DisposedThrows(() => nodes.ObserveByte(0, 0), "stale node view"); DisposedThrows(() => owner.NewBeginFreshAtF8f6e8(0), "disposed owner rejected");
            owner.Dispose(); Check(owner.NewOwnedBackingBytes == 0, "idempotent NEW disposal");
        });
        Scenario("actual default maximum node backing and next strict boundary", () => {
            using var owner = Owner.NewFromObservedEmptyRoot(240); var op = Begin(owner, 65535); op.NewAdvance(owner);
            var nodes = op.Table.NodesAt00!;
            Check(nodes.Count == 65536 && owner.NewOwnedBackingBytes == 5242960, "real maximum-default backing budget");
            for (int i = 0; i < nodes.Count; i++)
                Check(nodes.ObserveByte(i, 0).Value == 1 && nodes.ObserveByte(i, 16).Value == 1 && nodes.ObserveByte(i, 39).Value == 0 && nodes.ObserveByte(i, 24).Value is null, "every allocated node initialized with unknown payload");
            Check(op.Table.FirstFreeAt10.IsKnown && op.Table.FirstFreeAt10.Position!.Value == nodes.GetPosition(65535), "last actual node position");
            var rejected = owner.NewBeginFreshAtF8f6e8(65536);
            Check(rejected.Admission == New_FreshTableAdmission.NodeCountBudgetRejected && ReferenceEquals(owner.RootAt50, op.Table), "strict next power exceeds NEW cap without mutation");
        });
        Scenario("source call operand edit changes actual owned node count", () => {
            using var original = Owner.NewFromObservedEmptyRoot(240); using var edited = Owner.NewFromObservedEmptyRoot(240);
            var a = Begin(original, 16); var b = Begin(edited, 32); a.NewAdvance(original); b.NewAdvance(edited);
            Check(a.Table.NodesAt00!.Count == 32 && b.Table.NodesAt00!.Count == 64, "explicit edited operand changes created array");
            Check(edited.LastSourceAccountedAtB0 - original.LastSourceAccountedAtB0 == 1280, "edit changes source accounting");
        });
        Scenario("bounded view and configuration validation", () => {
            RangeThrows(() => Owner.NewFromObservedEmptyRoot(0, new() { MaximumNodesPerTable = 3 }), "node lower bound");
            RangeThrows(() => Owner.NewFromObservedEmptyRoot(0, new() { MaximumHeldTables = 4097 }), "table upper bound");
            RangeThrows(() => Owner.NewFromObservedEmptyRoot(0, new() { MaximumOwnedBackingBytes = 79 }), "backing lower bound");
            using var owner = Owner.NewFromObservedEmptyRoot(0); var op = Begin(owner, 0); op.NewAdvance(owner);
            RangeThrows(() => op.Table.ObserveHeaderByte(-1), "negative header offset"); RangeThrows(() => op.Table.ObserveHeaderByte(40), "header end");
            RangeThrows(() => op.Table.NodesAt00!.ObserveByte(-1, 0), "negative node"); RangeThrows(() => op.Table.NodesAt00!.ObserveByte(4, 0), "node end");
            RangeThrows(() => op.Table.NodesAt00!.ObserveByte(0, 40), "node byte end"); RangeThrows(() => op.Table.NodesAt00!.GetPosition(4), "firstfree identity boundary");
        });
        File.WriteAllText(Path.Combine(output, "table-vectors.json"), JsonSerializer.Serialize(vectors, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        File.WriteAllText(Path.Combine(output, "results.json"), JsonSerializer.Serialize(new { scenarios, checks, normalVectors = vectors.Count, originalNativeOrLuaExecuted = false, vmOrRegistryCreated = false, realClrOomForced = false }, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} checks");
    }
    static void VerifyNodes(Recovered_TableAtF8f6e8 table, int count)
    {
        var nodes = table.NodesAt00!; Check(nodes.Count == count && table.ReadKnownInt32(12) == count, "held node count");
        for (int i = 0; i < count; i++) for (int off = 0; off < 40; off++)
        {
            var b = nodes.ObserveByte(i, off);
            if (off is >= 32 and < 40) Check(b.Value == 0 && b.Kind == New_TableByteKind.SourceNullPointer, "node next null");
            else if (off is >= 0 and < 4 or >= 16 and < 20) Check(b.Value == (off is 0 or 16 ? 1 : 0) && b.Kind == New_TableByteKind.SourceScalar, "type words1");
            else Check(b.Value is null && b.Kind == New_TableByteKind.Unknown, "unwritten node payload/padding unknown");
        }
    }
    static object NodeVector(Recovered_TableAtF8f6e8 table, int count)
        => Enumerable.Range(0, count).Select(i => Enumerable.Range(0, 40).Select(off => { var x = table.NodesAt00!.ObserveByte(i, off); return new { value = x.Value, kind = x.Kind.ToString() }; }).ToArray()).ToArray();
}
