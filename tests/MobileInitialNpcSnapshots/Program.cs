using System.Buffers.Binary;
using Jianxia2.BusinessHost;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileSourceMovementOrder;
using Jianxia2.Shared;

int passed = 0;
void Test(string name, Action run) { run(); passed++; Console.WriteLine($"PASS {name}"); }
void Require(bool yes, string why) { if (!yes) throw new Exception(why); }
void Throws<T>(Action run) where T : Exception
{ try { run(); } catch (T) { return; } throw new Exception($"Expected {typeof(T).Name}"); }

Test("real82_current_values_not_capture_time_payload", () =>
{
    var f = new Fixture(1); var item = f.Items[0];
    f.Hp = 41; f.Position = new(12.5f, 0, -7.25f); f.Age = 999;
    Require(f.Pump(1).Admitted == 1, "not admitted");
    var frame = f.Wire.Frames.Single();
    var decoded = MobileWorldCodec.DecodeCreateObject(new(82, frame[4..]), f.Hero);
    var body = (CreatureCreateBody)decoded.Body;
    Require(decoded.Guid == item.Guid && body.Values64[3] == 41 && body.Values64[4] == 144 &&
        body.Values32[4] == 9 && body.Locatable.Position == f.Position &&
        body.Locatable.SpawnElapsedMilliseconds == 999 && body.Creature.NameOverride == "无赖", "real codec roundtrip");
    Require(f.Builds == 1 && f.Known.Count == 1 && f.Wire.Written == 0, "admission is not delivery");
    Console.WriteLine($"MEASURE ordinary82_bytes={frame.Length}; max_per_frame={MobileInitialNpcSnapshotQueue.MaximumBytesPerFrame}");
});
Test("361_attempts_partial_creation_only_established_references", () =>
{
    // 361 candidate attempts include 351 dynamic and ten static candidates.
    // Arbitrary failures exercise accounting, NOT recovered placement semantics.
    var f = new Fixture(361, i => i % 7 != 0);
    int actual = f.Items.Count;
    Require(actual == 309 && f.Queue.Pending == actual, "failures were topped up");
    int frames = 0, accepted = 0;
    while (f.Queue.Pending > 0)
    {
        var r = f.Pump(++frames);
        Require(r.Examined <= 16 && r.Admitted <= 16 && f.Wire.Bytes <= 1024 * 1024 && f.Wire.Count <= 64, "unbounded batch");
        accepted += r.Admitted; f.Wire.Flush();
    }
    Require(accepted == actual && f.Builds == actual && frames == 20, "candidate/creation/frame count");
});
Test("351_successes_22_accepted_opportunities_not_latency", () =>
{
    var f = new Fixture(351); int n = 0;
    while (f.Queue.Pending > 0) { f.Pump(++n); f.Wire.Flush(); }
    Require(n == 22 && f.Known.Count == 351, "16 objects per accepted opportunity");
});
Test("frame_dedup_and_backwards_guard", () =>
{
    var f = new Fixture(20); Require(f.Pump(5).Admitted == 16, "frame budget");
    Require(f.Pump(5).Admitted == 0 && f.Builds == 16, "same frame replay");
    Throws<InvalidOperationException>(() => f.Pump(4));
    Require(f.Pump(6).Admitted == 4, "next frame");
});
Test("64_frames_no_build_no_close_then_retry", () =>
{
    var f = new Fixture(1); f.Wire.ControlFrames = 64;
    var blocked = f.Pump(1);
    Require(blocked.NoCredit && f.Builds == 0 && f.Known.Count == 0 && f.Queue.Pending == 1 && !f.Wire.Closed, "backpressure mutated state");
    f.Wire.ControlFrames = 63;
    Require(f.Pump(2).Admitted == 1 && f.Wire.Count == 64, "one shared credit");
});
Test("1MiB_credit_includes_conservative_one_frame_reservation", () =>
{
    int max = MobileInitialNpcSnapshotQueue.MaximumFrameBytes;
    Require(InitialNpcSnapshotAdmission.HasCredit(63, 1024 * 1024 - max, max), "exact byte/frame credit");
    Require(!InitialNpcSnapshotAdmission.HasCredit(64, 0, max), "65th frame");
    Require(!InitialNpcSnapshotAdmission.HasCredit(1, 1024 * 1024 - max + 1, max), "byte boundary+1");
    var f = new Fixture(1); f.Wire.ControlBytes = 1024 * 1024 - max + 1;
    Require(f.Pump(1).NoCredit && f.Builds == 0, "constructing without byte credit");
    f.Wire.ControlBytes--;
    Require(f.Pump(2).Admitted == 1 && f.Wire.Bytes <= 1024 * 1024, "credit retry");
});
Test("failed_enqueue_never_known_or_replayed", () =>
{
    var f = new Fixture(2); f.Wire.Refuse = true;
    Require(f.Pump(1).Admitted == 0 && f.Queue.Pending == 0 && f.Known.Count == 0 && f.Builds == 1, "failed enqueue");
    f.Wire.Refuse = false; Require(f.Pump(2).Admitted == 0, "replayed failed closed session");
});
Test("source_order_real_model_shares64_credit_and_retries_without_close", () =>
{
    var order = new New_MovementSendOrder(); var gate = new object();
    var authority = new New_SendAuthority(new(),new(),new(),new());
    for (int i=0; i<64; i++) Require(order.EnqueueImmediate(i.ToString(),100,42,authority),"control fill");
    var f = new Fixture(1); int built = 0, known = 0;
    byte[] frame = MobileInitialNpcSnapshotPayload.Encode(f.Items[0],new CreatureCreateBody {
        Locatable = new() { InstanceGuidConsumedDiscarded = f.Scope.Instance }, Creature = new() { SpawnId = f.Items[0].Guid.Uid } },f.Hero);
    MobileInitialNpcSnapshotAdmission Offer() => InitialNpcSnapshotAdmission.TryAdmit(gate,
        () => order.Closed, bytes => order.CanReserve(1,bytes), () => MobileInitialNpcSnapshotEligibility.Unknown,
        () => { built++; return frame; }, bytes => order.EnqueueImmediate("snapshot",bytes.Length,82,authority), () => known++);
    Require(Offer() == MobileInitialNpcSnapshotAdmission.NoCredit && built == 0 && !order.Closed, "order capacity probe closed");
    var first = order.TryBeginWrite(_ => true)!; order.CompleteWrite(first,true);
    Require(Offer() == MobileInitialNpcSnapshotAdmission.Admitted && known == 1 && order.ReservedFrames == 64, "order retry");
    Require(Offer() == MobileInitialNpcSnapshotAdmission.NoCredit && built == 1, "65th ordered frame");
});
Test("source_order_real_model_byte_limit_retains_inflight_credit", () =>
{
    var order = new New_MovementSendOrder(); var authority = new New_SendAuthority(new(),new(),new(),new());
    int maximum = MobileInitialNpcSnapshotQueue.MaximumFrameBytes;
    for(int i=0;i<16;i++) Require(order.EnqueueImmediate(i.ToString(),maximum,42,authority),"byte fill");
    Require(order.ReservedBytes == maximum*16 && !order.CanReserve(1,maximum), "ordered bytes");
    var active = order.TryBeginWrite(_ => true)!;
    Require(!order.CanReserve(1,maximum), "inflight credit released early");
    order.CompleteWrite(active,true);
    Require(order.CanReserve(1,maximum) && !order.Closed,"ordered completed credit");
});
Test("live_sampler_known_wins_no_stale82_overwrite", () =>
{
    var f = new Fixture(2); f.Known.Add(f.Items[0].Creation);
    var r = f.Pump(1); Require(r.Discarded == 1 && r.Admitted == 1 && f.Builds == 1, "duplicate create");
});
Test("death_rebuild_recycled_uid_requires_new_root_creation_generation", () =>
{
    var f = new Fixture(2); var first = f.Items[0]; var second = f.Items[1];
    f.Current[first.Guid.Uid] = f.Current[first.Guid.Uid] with { Dead = true };
    var replacement = second with { Entry = new(), Root = new(), Creation = new(), Generation = second.Generation + 1 };
    f.Current[second.Guid.Uid] = f.Current[second.Guid.Uid] with { Object = replacement };
    Require(f.Pump(1).Discarded == 2 && f.Builds == 0, "old generation emitted");
    var fresh = new MobileInitialNpcSnapshotQueue(f.Scope, [replacement], 1);
    Require(f.Pump(2, fresh).Admitted == 1 && f.Known.Contains(replacement.Creation), "fresh generation refused");
});
Test("root_creation_generation_entry_region_and_guid_each_checked", () =>
{
    var f = new Fixture(1); var x = f.Items[0]; var live = f.Current[x.Guid.Uid];
    MobileInitialNpcSnapshotReference[] bad = [x with { Root = new() }, x with { Creation = new() },
        x with { Generation = 2 }, x with { Entry = new() }, x with { RegionOwner = new() },
        x with { Guid = ObjGuid.Create(x.Guid.Uid, 10, 9) }, x with { Instance = InstGuid.Create(1,25,1) }];
    foreach (var other in bad)
        Require(MobileInitialNpcSnapshotIdentity.Inspect(f.Scope, x, live with { Object = other }) == MobileInitialNpcSnapshotEligibility.Stale, "identity alias");
});
Test("world_epoch_selection_epoch_selection_reference_and_instance_checked", () =>
{
    var f = new Fixture(1); var x = f.Items[0]; var live = f.Current[x.Guid.Uid];
    MobileInitialNpcSnapshotScope[] bad = [f.Scope with { WorldEpoch = "other" }, f.Scope with { SelectionEpoch = 2 },
        f.Scope with { Selection = new() }, f.Scope with { Instance = InstGuid.Create(2,8,1) }];
    foreach (var scope in bad)
        Require(MobileInitialNpcSnapshotIdentity.Inspect(f.Scope, x, live with { Scope = scope }) == MobileInitialNpcSnapshotEligibility.Stale, "epoch alias");
});
Test("no_existence_visibility_or_liveness_no_payload", () =>
{
    foreach (int condition in Enumerable.Range(0,3))
    {
        var f = new Fixture(1); var x = f.Items[0]; var live = f.Current[x.Guid.Uid];
        f.Current[x.Guid.Uid] = condition switch { 0 => live with { Exists = false }, 1 => live with { Visible = false }, _ => live with { Live = false } };
        Require(f.Pump(1).Discarded == 1 && f.Builds == 0, "not currently admissible");
    }
});
Test("83_forget_invalidates_even_still_live_root", () =>
{
    var f = new Fixture(2); f.Queue.Forget(f.Items[0].Creation);
    Require(f.Queue.Pending == 1 && f.Pump(1).Admitted == 1 && !f.Known.Contains(f.Items[0].Creation), "ghost82 after Forget");
});
Test("map_switch_and_disconnect_clear_pending", () =>
{
    var f = new Fixture(361); f.ScopeNow = f.Scope with { Instance = InstGuid.Create(1,25,1) };
    Require(f.Pump(1).Pending == 0 && f.Builds == 0, "cross-map data");
    var d = new Fixture(361); d.Queue.Retire();
    Require(d.Queue.Pending == 0 && d.Pump(1).Admitted == 0, "disconnect retained references");
    var e = new Fixture(361); e.Connected = false;
    Require(e.Pump(1).Pending == 0 && e.Builds == 0, "late disconnect check");
    var closed = new Fixture(1); closed.Wire.Closed = true;
    Require(closed.Pump(1).Pending == 0 && closed.Builds == 0, "closed transport retained references");
});
Test("revalidation_after_build_prevents_generation_and_epoch_race", () =>
{
    var f = new Fixture(1); var x = f.Items[0];
    f.AfterBuild = () => f.Current[x.Guid.Uid] = f.Current[x.Guid.Uid] with { Object = x with { Generation = 2 } };
    Require(f.Pump(1).Discarded == 1 && f.Wire.Count == 0 && f.Known.Count == 0, "changed generation queued");
    var e = new Fixture(1); e.AfterBuild = () => e.ScopeNow = e.Scope with { WorldEpoch = "replacement" };
    Require(e.Pump(1).Admitted == 0 && e.Wire.Count == 0 && e.Known.Count == 0, "changed epoch queued");
});
Test("two_peers_independent_known_and_pending", () =>
{
    var a = new Fixture(20); var b = new Fixture(20); a.Wire.ControlFrames = 64;
    Require(a.Pump(1).NoCredit && b.Pump(1).Admitted == 16 && a.Known.Count == 0 && b.Known.Count == 16, "peer isolation");
});
Test("bounded_snapshot_copy_and_duplicate_uid_rejection", () =>
{
    var f = new Fixture(1); var list = f.Items.ToList(); var q = new MobileInitialNpcSnapshotQueue(f.Scope,list,1);
    list.Clear(); Require(q.Pending == 1, "mutable candidate input");
    Throws<ArgumentException>(() => new MobileInitialNpcSnapshotQueue(f.Scope,[f.Items[0],f.Items[0]],2));
    Throws<ArgumentOutOfRangeException>(() => new MobileInitialNpcSnapshotQueue(f.Scope,f.Items,0));
    Throws<ArgumentOutOfRangeException>(() => new MobileInitialNpcSnapshotQueue(f.Scope,[],1801));
    Throws<ArgumentException>(() => new MobileInitialNpcSnapshotQueue(f.Scope,[f.Items[0] with { Instance = InstGuid.Create(1,25,1) }],1));
});
Test("empty_no_source_world_no_payload_or_callbacks", () =>
{
    var f = new Fixture(0); Require(f.Pump(1).Admitted == 0 && f.Builds == 0 && f.Wire.Count == 0, "empty behavior");
});
Test("bad_payload_or_build_exception_fail_closed_without_replay", () =>
{
    var f = new Fixture(1); f.FrameOverride = () => FrameCodec.Encode(83,[]);
    Throws<InvalidDataException>(() => f.Pump(1)); Require(f.Queue.Pending == 0 && f.Known.Count == 0, "bad opcode retained");
    var e = new Fixture(1); e.FrameOverride = () => throw new InvalidOperationException("injected_builder_failure");
    Throws<InvalidOperationException>(() => e.Pump(1)); Require(e.Queue.Pending == 0 && e.Wire.Count == 0, "builder failure retained");
    var g = new Fixture(1); g.ThrowAfterKnown = true;
    Throws<InvalidOperationException>(() => g.Pump(1));
    Require(g.Wire.Count == 1 && g.Queue.Pending == 0 && g.Pump(2).Admitted == 0, "uncertain admitted callback replay");
});
Test("credit_build_enqueue_and_known_hold_same_producer_gate", () =>
{
    var f = new Fixture(1); using var started = new ManualResetEventSlim(); Task? contender = null;
    f.AfterBuild = () =>
    {
        contender = Task.Run(() => { started.Set(); lock (f.Wire.Gate) { f.Wire.ControlFrames++; } });
        Require(started.Wait(TimeSpan.FromSeconds(5)), "contender not started");
        Require(!contender.Wait(50), "producer entered between credit and enqueue");
    };
    Require(f.Pump(1).Admitted == 1, "atomic admission"); contender!.GetAwaiter().GetResult();
    Require(f.Wire.Count == 2 && f.Wire.GateChecks >= 5, "gate assertions");
});
Console.WriteLine($"PASS total={passed}; scope=pure_production_queue_admission_codec; Host_adapter_compile_and_socket_NOT_tested");

sealed class FakeWire
{
    internal readonly object Gate = new();
    internal readonly List<byte[]> Frames = [];
    internal int ControlFrames, ControlBytes, Written, GateChecks;
    internal bool Closed, Refuse;
    internal int Count => ControlFrames + Frames.Count;
    internal long Bytes => ControlBytes + Frames.Sum(x => (long)x.Length);
    internal void RequireGate() { if (!Monitor.IsEntered(Gate)) throw new Exception("send gate missing"); GateChecks++; }
    internal bool CanReserve(int max) { RequireGate(); return InitialNpcSnapshotAdmission.HasCredit(Count, Bytes, max); }
    internal bool Enqueue(byte[] frame)
    {
        RequireGate(); if (Refuse || Closed) return false;
        if (Count >= 64 || Bytes + frame.Length > 1024 * 1024) throw new Exception("real shared credit exceeded");
        Frames.Add(frame); return true;
    }
    internal void Flush() { lock (Gate) { Written += Frames.Count; Frames.Clear(); } }
}

sealed class Fixture
{
    internal readonly ObjGuid Hero = ObjGuid.Create(1, 4);
    internal readonly MobileInitialNpcSnapshotScope Scope = new(new(), 1, "world-A", InstGuid.Create(1,8,1));
    internal MobileInitialNpcSnapshotScope ScopeNow;
    internal readonly List<MobileInitialNpcSnapshotReference> Items = [];
    internal readonly Dictionary<uint,MobileInitialNpcSnapshotCurrent> Current = [];
    internal readonly HashSet<object> Known = new(ReferenceEqualityComparer.Instance);
    internal readonly FakeWire Wire = new();
    internal readonly MobileInitialNpcSnapshotQueue Queue;
    internal int Builds, Hp = 144;
    internal uint Age;
    internal Vector3f Position = new(34.1f, 0, 52.3f);
    internal bool Connected = true, ThrowAfterKnown;
    internal Action? AfterBuild;
    internal Func<byte[]>? FrameOverride;

    internal Fixture(int attempts, Func<int,bool>? created = null)
    {
        ScopeNow = Scope;
        for (int i = 0; i < attempts; i++)
        {
            if (created is not null && !created(i)) continue;
            var x = new MobileInitialNpcSnapshotReference(new(), new(), new(), 1, new(), ObjGuid.Create((uint)i+100,10),Scope.Instance);
            Items.Add(x); Current.Add(x.Guid.Uid,new(Scope,x,true,true,false,true,false));
        }
        Queue = new(Scope,Items,attempts);
    }
    internal bool ScopeIsCurrent(MobileInitialNpcSnapshotScope scope) => Connected && MobileInitialNpcSnapshotIdentity.SameScope(scope,ScopeNow);
    internal MobileInitialNpcSnapshotCurrent? ReadCurrent(MobileInitialNpcSnapshotReference x)
    {
        if (!ScopeIsCurrent(Scope)) return null;
        var current = Current.GetValueOrDefault(x.Guid.Uid);
        return current is null ? null : current with { Known = Known.Contains(current.Object.Creation) };
    }
    internal MobileInitialNpcSnapshotDrain Pump(long frame, MobileInitialNpcSnapshotQueue? queue = null) =>
        (queue ?? Queue).Drain(frame,ScopeIsCurrent,ReadCurrent,(x, revalidate) => InitialNpcSnapshotAdmission.TryAdmit(Wire.Gate,
            () => { Wire.RequireGate(); return Wire.Closed || !Connected; }, Wire.CanReserve,
            () => { Wire.RequireGate(); return revalidate(); }, () => Build(x), Wire.Enqueue,
            () => { Wire.RequireGate(); Known.Add(x.Creation); if (ThrowAfterKnown) throw new InvalidOperationException("injected_after_admitted"); }));
    private byte[] Build(MobileInitialNpcSnapshotReference x)
    {
        Wire.RequireGate(); Builds++;
        if (FrameOverride is not null) return FrameOverride();
        var body = new CreatureCreateBody
        {
            Locatable = new() { InstanceGuidConsumedDiscarded = x.Instance, Position = Position, Direction = new(0,0,1), ModelId = 4058, SpawnElapsedMilliseconds = Age, LifeTimeMilliseconds = -1 },
            Unit = new() { CharPrototypeId = 1183 }, Creature = new() { SpawnId = x.Guid.Uid, NameOverride = "无赖" }
        };
        body.Values32[4] = 9; body.Values64[3] = Hp; body.Values64[4] = 144;
        var bytes = MobileInitialNpcSnapshotPayload.Encode(x,body,Hero); AfterBuild?.Invoke(); return bytes;
    }
}
