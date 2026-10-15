using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

/// Concrete NEW headless wire-snapshot adapter. It reuses the official full82
/// decoder and preserves controller/creation identity across refresh. It is not
/// Unity ReadFromCreatePacket side effects, rendering, movement or a live profile.
/// All parser/capacity/retirement rules here are reconstruction choices.
public sealed class New_DecodedOrdinaryRegistry : IExternal_OrdinaryObjectRuntime<New_OrdinaryObject>
{
    private readonly Dictionary<ObjGuid, New_OrdinaryObject> entries = new();
    private readonly Recovered_OrdinaryObjectReceiver<New_OrdinaryObject> receiver;
    private readonly ObjGuid hero;
    private readonly int capacity;
    public object ScopeIdentity { get; } = new();
    public bool Active { get; private set; } = true;
    public int Count => entries.Count;
    public New_DecodedOrdinaryRegistry(ObjGuid hero, int capacity)
    {
        if (hero.TypeId != 11 || capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        this.hero = hero; this.capacity = capacity; receiver = new(this, hero);
    }
    public New_OrdinaryObject Receive82(Packet packet) { CheckActive(); return receiver.Receive82(packet); }
    public void Receive83(Packet packet) { CheckActive(); receiver.Receive83(packet); }
    public New_OrdinaryObject? FindController(ObjGuid guid) { CheckActive(); return entries.GetValueOrDefault(guid); }
    // Bounded NEW health overlay; unknown GUID never creates a controller.
    public bool ApplyMoveSpeed32(ObjGuid guid, int? raw)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyMoveSpeed32(raw); return true;
    }
    public bool ApplyHealth64(ObjGuid guid, long? health, long? maximum)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity);
        entity.ApplyHealth64(health, maximum);
        return true;
    }
    public bool ApplyDead(ObjGuid guid, bool dead)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyDead(dead); return true;
    }
    public bool ApplyRelocate(ObjGuid guid, Vector3f position, Vector3f direction)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyRelocate(position, direction); return true;
    }
    public bool ApplyStopCorrection(ObjGuid guid, Vector3f position, Vector3f direction)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyStopCorrection(position, direction); return true;
    }
    public void AdvanceStopCorrections(float seconds)
    {
        CheckActive();
        if (!float.IsFinite(seconds) || seconds < 0) throw new InvalidDataException("ordinary_stop_delta");
        foreach (var entity in entries.Values) entity.AdvanceStopCorrection(seconds);
    }
    public void Retire()
    {
        if (!Active) return;
        Active = false;
        foreach (var entity in entries.Values) entity.Alive = false;
        entries.Clear();
    }
    private void CheckActive() { if (!Active) throw new InvalidOperationException("Ordinary registry scope is retired."); }
    private byte[] ReadValidated(ObjGuid guid, PacketReader body)
    {
        var writer = new PacketWriter(); writer.Guid(guid); writer.Raw(body.Raw(body.Remaining));
        byte[] bytes = writer.ToArray();
        _ = MobileWorldCodec.DecodeCreateObject(new(82, bytes), hero);
        return bytes;
    }
    public New_OrdinaryObject CreateAndLoad(ObjGuid guid, OrdinaryObjectKind kind, PacketReader body)
    {
        CheckActive();
        if (entries.Count >= capacity) throw new InvalidOperationException("NEW ordinary registry capacity exhausted.");
        return new(guid, kind, ScopeIdentity, hero, ReadValidated(guid, body));
    }
    public void ReadFromCreatePacket(New_OrdinaryObject existing, PacketReader body)
    {
        RequireCurrent(existing);
        byte[] next = ReadValidated(existing.Guid, body); // NEW transactional wire decode.
        existing.ReplaceWireSnapshot(next);
    }
    public void Register(New_OrdinaryObject entity)
    {
        CheckActive();
        if (!ReferenceEquals(entity.ScopeIdentity, ScopeIdentity) || !entity.Alive || entries.Count >= capacity)
            throw new InvalidOperationException("Cannot register outside live bounded scope.");
        entries.Add(entity.Guid, entity);
    }
    private void RequireCurrent(New_OrdinaryObject entity)
    {
        CheckActive();
        if (!ReferenceEquals(entity.ScopeIdentity, ScopeIdentity) || !entries.TryGetValue(entity.Guid, out var current) || !ReferenceEquals(current, entity))
            throw new InvalidOperationException("Stale ordinary object identity.");
    }
    public void Configure(New_OrdinaryObject entity) { RequireCurrent(entity); entity.ConfigureCount++; }
    public void PostInit(New_OrdinaryObject entity) { RequireCurrent(entity); entity.PostInitCount++; }
    public void Unregister(New_OrdinaryObject entity) { RequireCurrent(entity); entries.Remove(entity.Guid); }
    public bool HasLiveGameObject(New_OrdinaryObject entity) => entity.Alive;
    public void UnloadAssetBundle(New_OrdinaryObject entity) { entity.UnloadCount++; }
    public void DestroyImmediate(New_OrdinaryObject entity) { entity.Alive = false; }
}

public sealed class New_OrdinaryObject
{
    private byte[] wire;
    private readonly ObjGuid hero;
    private long? healthOverlay, maximumOverlay;
    private bool? deadOverlay;
    private (Vector3f Position, Vector3f Direction)? relocation;
    public bool HasRelocation => relocation.HasValue;
    public Vector3f? StopTarget { get; private set; }
    public bool StopCorrectionActive { get; private set; }
    private float stopSpeed;
    private int? moveSpeedOverlay;
    public long AppliedHealthMessages { get; private set; }
    public ObjGuid Guid { get; }
    public OrdinaryObjectKind Kind { get; }
    public object ScopeIdentity { get; }
    public object CreationIdentity { get; } = new();
    public bool Alive { get; internal set; } = true;
    public int RefreshCount { get; private set; }
    public int ConfigureCount { get; internal set; }
    public int PostInitCount { get; internal set; }
    public int UnloadCount { get; internal set; }
    internal New_OrdinaryObject(ObjGuid guid, OrdinaryObjectKind kind, object scope, ObjGuid hero, byte[] bytes)
    { Guid = guid; Kind = kind; ScopeIdentity = scope; this.hero = hero; wire = bytes; }
    internal void ReplaceWireSnapshot(byte[] bytes)
    { wire = bytes; moveSpeedOverlay = null; healthOverlay = maximumOverlay = null; deadOverlay = null; relocation = null; StopTarget = null; StopCorrectionActive = false; RefreshCount++; }
    internal void ApplyMoveSpeed32(int? raw)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        if (raw.HasValue) moveSpeedOverlay = raw.Value;
        // Existing217 keeps its captured speed; the next217 reads this snapshot.
    }
    internal void ApplyHealth64(long? health, long? maximum)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        if (health.HasValue) healthOverlay = health.Value;
        if (maximum.HasValue) maximumOverlay = maximum.Value;
        AppliedHealthMessages++;
    }
    internal void ApplyDead(bool dead)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        deadOverlay = dead;
    }
    internal void ApplyRelocate(Vector3f position, Vector3f direction)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        relocation = (position, direction);
        // NEW presentation replacement rule: explicit64 supersedes pending217.
        StopTarget = null; StopCorrectionActive = false;
    }
    internal void ApplyStopCorrection(Vector3f target, Vector3f direction)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        var current = Snapshot();
        var position = current.Body.Locatable.Position;
        float speed = BitConverter.Int32BitsToSingle(current.Body.Values32[9]);
        float distance = Distance(target, position);
        if (!float.IsFinite(speed) || speed < 0 || !float.IsFinite(distance) || !float.IsFinite(distance / .3f))
            throw new InvalidDataException("ordinary_stop_speed_or_distance");
        var nextDirection = current.Body.Locatable.Direction;
        // Original float literal2.1474836E+09f is exactly2147483648 (bits4F000000).
        if (direction.Y < 2147483648f)
        {
            float length = Distance(direction, default);
            if (!float.IsFinite(length) || length <= .00001f) throw new InvalidDataException("ordinary_stop_direction_length");
            nextDirection = new(direction.X / length, 0, direction.Z / length);
        }
        if (speed * .3f < distance) speed = distance / .3f;
        relocation = (position, nextDirection);
        StopTarget = target; stopSpeed = speed; StopCorrectionActive = true;
    }
    private static float Distance(Vector3f a, Vector3f b)
    {
        float x = a.X - b.X, y = a.Y - b.Y, z = a.Z - b.Z;
        return MathF.Sqrt(x * x + y * y + z * z);
    }
    internal void AdvanceStopCorrection(float seconds)
    {
        if (!Alive || !StopCorrectionActive || StopTarget is not { } target || relocation is not { } current) return;
        float distance = Distance(target, current.Position), step = stopSpeed * seconds;
        if (step < distance)
        {
            float ratio = step / distance;
            relocation = (new(current.Position.X + (target.X - current.Position.X) * ratio,
                current.Position.Y + (target.Y - current.Position.Y) * ratio,
                current.Position.Z + (target.Z - current.Position.Z) * ratio), current.Direction);
        }
        else { relocation = (target, current.Direction); StopCorrectionActive = false; }
    }
    public CreateObjectMessage Snapshot()
    {
        var result = MobileWorldCodec.DecodeCreateObject(new(82, wire), hero);
        if (moveSpeedOverlay.HasValue) result.Body.Values32[9] = moveSpeedOverlay.Value;
        if (healthOverlay.HasValue) result.Body.Values64[3] = healthOverlay.Value;
        if (maximumOverlay.HasValue) result.Body.Values64[4] = maximumOverlay.Value;
        if (deadOverlay.HasValue) result.Body.Unit.IsDead = deadOverlay.Value;
        if (relocation is { } transform)
        {
            result.Body.Locatable.Position = transform.Position;
            result.Body.Locatable.Direction = transform.Direction;
        }
        // Canonical ordinary admission already requires stationary movement.
        // Death never changes HP, position, owner or creation identity.
        return result;
    }
}
