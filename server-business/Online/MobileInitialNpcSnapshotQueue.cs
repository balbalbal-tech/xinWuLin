using System.Buffers.Binary;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// NEW, deliberately unconnected first-discovery scheduling. This is not the
// recovered GS region sampler, an AOI replacement, or a source-world activation.
internal sealed record MobileInitialNpcSnapshotScope(
    object Selection, long SelectionEpoch, string WorldEpoch, InstGuid Instance);

// Only an already-created, currently admitted object may produce this ticket.
// A source descriptor / Number attempt is not an object and cannot be queued.
// Never retain a CreatureCreateBody or byte[] here: live state is read on drain.
internal sealed record MobileInitialNpcSnapshotReference(
    object Entry, object Root, object Creation, long Generation,
    object RegionOwner, ObjGuid Guid, InstGuid Instance);

// A fresh authoritative read, never retained by the queue. Visible means the
// existing receiver/map admission has actually succeeded, not merely that a
// configuration contains this UID. A future integration must supply that read.
internal sealed record MobileInitialNpcSnapshotCurrent(
    MobileInitialNpcSnapshotScope Scope, MobileInitialNpcSnapshotReference Object,
    bool Exists, bool Live, bool Dead, bool Visible, bool Known);

internal static class MobileInitialNpcSnapshotIdentity
{
    internal static bool SameScope(MobileInitialNpcSnapshotScope expected, MobileInitialNpcSnapshotScope? current)
        => current is not null && ReferenceEquals(expected.Selection, current.Selection) &&
            expected.SelectionEpoch == current.SelectionEpoch && expected.WorldEpoch == current.WorldEpoch &&
            expected.Instance == current.Instance;

    internal static MobileInitialNpcSnapshotEligibility Inspect(MobileInitialNpcSnapshotScope scope,
        MobileInitialNpcSnapshotReference expected, MobileInitialNpcSnapshotCurrent? current)
    {
        if (current is null || !SameScope(scope, current.Scope) || !current.Exists ||
            !current.Live || current.Dead || !current.Visible) return MobileInitialNpcSnapshotEligibility.Stale;
        var actual = current.Object;
        if (!ReferenceEquals(expected.Entry, actual.Entry) || !ReferenceEquals(expected.Root, actual.Root) ||
            !ReferenceEquals(expected.Creation, actual.Creation) || expected.Generation != actual.Generation ||
            !ReferenceEquals(expected.RegionOwner, actual.RegionOwner) || expected.Guid != actual.Guid ||
            expected.Instance != actual.Instance || actual.Instance != scope.Instance)
            return MobileInitialNpcSnapshotEligibility.Stale;
        return current.Known ? MobileInitialNpcSnapshotEligibility.Known : MobileInitialNpcSnapshotEligibility.Unknown;
    }
}

internal enum MobileInitialNpcSnapshotEligibility { Unknown, Known, Stale }
internal enum MobileInitialNpcSnapshotAdmission { Admitted, NoCredit, Stale, Closed }
internal readonly record struct MobileInitialNpcSnapshotDrain(
    int Examined, int Admitted, int Discarded, bool NoCredit, int Pending);

internal sealed class MobileInitialNpcSnapshotQueue
{
    // A NEW work/serialization budget, not 16 source visits or a latency promise.
    // Exactly one 82 per admitted object, no practice/registered-roster sidecars.
    internal const int MaximumObjectsPerFrame = 16;
    internal const int MaximumFrameBytes = FrameCodec.MaxPayload + 4;
    internal const int MaximumBytesPerFrame = MaximumObjectsPerFrame * MaximumFrameBytes;
    internal const int MaximumReferences = 1800;
    private readonly object gate = new();
    private readonly Queue<MobileInitialNpcSnapshotReference> pending;
    private bool retired;
    private long lastFrame;
    internal MobileInitialNpcSnapshotScope Scope { get; }
    internal int Pending { get { lock (gate) return pending.Count; } }

    internal MobileInitialNpcSnapshotQueue(MobileInitialNpcSnapshotScope scope,
        IReadOnlyList<MobileInitialNpcSnapshotReference> established, int populationLimit)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(established);
        if (scope.Selection is null || scope.SelectionEpoch < 0 ||
            string.IsNullOrEmpty(scope.WorldEpoch) || scope.Instance.Raw == 0)
            throw new ArgumentException("initial_snapshot_scope");
        int count = established.Count;
        if (populationLimit is < 0 or > MaximumReferences || count > populationLimit || count < 0)
            throw new ArgumentOutOfRangeException(nameof(populationLimit));
        Scope = scope;
        pending = new(count);
        var identities = new HashSet<uint>();
        // Do not enumerate an arbitrary lazy source or read a growing Count.
        for (int index = 0; index < count; index++)
        {
            var item = established[index];
            if (item is null || item.Entry is null || item.Root is null || item.Creation is null ||
                item.RegionOwner is null || item.Generation < 1 || item.Guid.TypeId != 10 ||
                item.Guid.Uid == 0 || item.Instance != scope.Instance || !identities.Add(item.Guid.Uid))
                throw new ArgumentException("initial_snapshot_established_identity");
            pending.Enqueue(item);
        }
    }

    // Call at disconnect/selection retirement. Also checked on every drain so
    // forgetting the eager cleanup can never publish into a replacement scope.
    internal void Retire() { lock (gate) { retired = true; pending.Clear(); } }

    // Call BEFORE 83/Forget/removal, even when the old root still reports Live.
    // An old pending82 must never recreate a forgotten object or a reused UID.
    internal void Forget(object creation)
    {
        ArgumentNullException.ThrowIfNull(creation);
        lock (gate)
        {
            int count = pending.Count;
            for (int i = 0; i < count; i++)
            {
                var item = pending.Dequeue();
                if (!ReferenceEquals(item.Creation, creation)) pending.Enqueue(item);
            }
        }
    }

    // Caller holds the Host gate. readCurrent must read actual membership,
    // root lifetime, generation, scope/epoch, visibility and known state afresh.
    // tryAdmit MUST use InitialNpcSnapshotAdmission.TryAdmit (or equivalent
    // atomic credit contract), including a final inspect inside the send gate.
    internal MobileInitialNpcSnapshotDrain Drain(long acceptedFrame,
        Func<MobileInitialNpcSnapshotScope, bool> scopeIsCurrent,
        Func<MobileInitialNpcSnapshotReference, MobileInitialNpcSnapshotCurrent?> readCurrent,
        Func<MobileInitialNpcSnapshotReference, Func<MobileInitialNpcSnapshotEligibility>, MobileInitialNpcSnapshotAdmission> tryAdmit)
    {
        ArgumentNullException.ThrowIfNull(scopeIsCurrent);
        ArgumentNullException.ThrowIfNull(readCurrent);
        ArgumentNullException.ThrowIfNull(tryAdmit);
        if (acceptedFrame < 1) throw new ArgumentOutOfRangeException(nameof(acceptedFrame));
        lock (gate)
        {
            if (retired || !scopeIsCurrent(Scope))
            { Retire(); return new(0, 0, 0, false, 0); }
            if (acceptedFrame < lastFrame) throw new InvalidOperationException("initial_snapshot_frame_reversed");
            if (acceptedFrame == lastFrame) return new(0, 0, 0, false, pending.Count);
            lastFrame = acceptedFrame;
            int examined = 0, admitted = 0, discarded = 0;
            try
            {
                while (examined < MaximumObjectsPerFrame && pending.TryPeek(out var item))
                {
                    if (!scopeIsCurrent(Scope)) { Retire(); break; }
                    examined++;
                    MobileInitialNpcSnapshotEligibility Inspect() => !retired && scopeIsCurrent(Scope)
                        ? MobileInitialNpcSnapshotIdentity.Inspect(Scope, item, readCurrent(item))
                        : MobileInitialNpcSnapshotEligibility.Stale;
                    if (Inspect() != MobileInitialNpcSnapshotEligibility.Unknown)
                    { pending.Dequeue(); discarded++; continue; }
                    var result = tryAdmit(item, Inspect);
                    if (result == MobileInitialNpcSnapshotAdmission.NoCredit)
                        return new(examined, admitted, discarded, true, pending.Count);
                    if (result == MobileInitialNpcSnapshotAdmission.Closed) { Retire(); break; }
                    pending.Dequeue();
                    if (result == MobileInitialNpcSnapshotAdmission.Admitted) admitted++;
                    else discarded++;
                }
            }
            catch
            {
                // An exception after a successful enqueue has an uncertain
                // callback outcome. Never retain/replay the possibly sent prefix.
                Retire(); throw;
            }
            return new(examined, admitted, discarded, false, pending.Count);
        }
    }
}

internal static class InitialNpcSnapshotAdmission
{
    internal static bool HasCredit(int queuedFrames, long queuedBytes, int maximumBytes)
        => queuedFrames is >= 0 and < 64 && queuedBytes >= 0 && maximumBytes > 0 &&
            maximumBytes <= MobileInitialNpcSnapshotQueue.MaximumFrameBytes && queuedBytes <= 1024 * 1024 - maximumBytes;

    // Holding the existing producer/send gate IS the reservation: no producer
    // may consume this credit between CanReserve and Enqueue. No second queue,
    // retained payloads, unlocked capacity check, or close-on-full probe.
    internal static MobileInitialNpcSnapshotAdmission TryAdmit(object sendGate,
        Func<bool> isClosed, Func<int, bool> canReserve,
        Func<MobileInitialNpcSnapshotEligibility> inspect, Func<byte[]> buildCurrent,
        Func<byte[], bool> enqueue, Action markKnown)
    {
        lock (sendGate)
        {
            if (isClosed()) return MobileInitialNpcSnapshotAdmission.Closed;
            if (inspect() != MobileInitialNpcSnapshotEligibility.Unknown)
                return MobileInitialNpcSnapshotAdmission.Stale;
            // Reserve the finite wire maximum BEFORE constructing even one body.
            if (!canReserve(MobileInitialNpcSnapshotQueue.MaximumFrameBytes))
                return MobileInitialNpcSnapshotAdmission.NoCredit;
            var frame = buildCurrent();
            if (frame is null || frame.Length is < 4 or > MobileInitialNpcSnapshotQueue.MaximumFrameBytes ||
                BinaryPrimitives.ReadUInt16LittleEndian(frame) != frame.Length ||
                BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)) != 82)
                throw new InvalidDataException("initial_snapshot_one_complete82_required");
            if (isClosed()) return MobileInitialNpcSnapshotAdmission.Closed;
            if (inspect() != MobileInitialNpcSnapshotEligibility.Unknown)
                return MobileInitialNpcSnapshotAdmission.Stale;
            if (!enqueue(frame)) return MobileInitialNpcSnapshotAdmission.Closed;
            // This means queue-admitted only. It does not claim socket-written
            // or client-received. Never mark known before the true bool result.
            markKnown();
            return MobileInitialNpcSnapshotAdmission.Admitted;
        }
    }
}

internal static class MobileInitialNpcSnapshotPayload
{
    internal static byte[] Encode(MobileInitialNpcSnapshotReference item, CreatureCreateBody current, ObjGuid hero)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(current);
        if (item.Guid.TypeId != 10 || item.Guid.Uid == 0 || current.Creature.SpawnId != item.Guid.Uid ||
            current.Locatable.InstanceGuidConsumedDiscarded != item.Instance || current.Unit.IsDead)
            throw new InvalidDataException("initial_snapshot_current_body_identity");
        var packet = MobileWorldCodec.EncodeCreateObject(new(item.Guid, current), hero);
        return FrameCodec.Encode(packet.Opcode, packet.Payload);
    }
}
