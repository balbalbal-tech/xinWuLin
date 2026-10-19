using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.OrdinaryObjects;

/// Concrete NEW headless wire-snapshot adapter. It reuses the official full82
/// decoder and preserves controller/creation identity across refresh. It is not
/// Unity ReadFromCreatePacket side effects, rendering, movement or a live profile.
/// All parser/capacity/retirement rules here are reconstruction choices.
public sealed class New_DecodedOrdinaryRegistry : IExternal_OrdinaryObjectRuntime<New_OrdinaryObject>
{
    private readonly Dictionary<ObjGuid, New_OrdinaryObject> entries = new();
    private readonly bool allowPath;
    private readonly HashSet<ObjGuid> additionalPathGuids;
    private readonly bool remotePlayer;
    private readonly Recovered_OrdinaryObjectReceiver<New_OrdinaryObject> receiver;
    private readonly ObjGuid hero;
    private readonly int capacity;
    public object ScopeIdentity { get; } = new();
    public bool Active { get; private set; } = true;
    public int Count => entries.Count;
    public New_DecodedOrdinaryRegistry(ObjGuid hero, int capacity, bool allowPath = false, bool remotePlayer = false, ObjGuid? additionalPathGuid = null, IReadOnlyCollection<ObjGuid>? additionalPathGuids = null)
    {
        if (hero.TypeId != 11 || capacity < 1) throw new ArgumentOutOfRangeException(nameof(capacity));
        this.additionalPathGuids=additionalPathGuids is null?[]:new(additionalPathGuids);
        if(additionalPathGuid is {} extra)this.additionalPathGuids.Add(extra);
        this.hero = hero; this.capacity = capacity; this.allowPath = allowPath; this.remotePlayer=remotePlayer; receiver = new(this, hero);
    }
    private bool AllowsPath(ObjGuid guid)=>allowPath||additionalPathGuids.Contains(guid);
    public New_OrdinaryObject Receive82(Packet packet) { CheckActive(); return receiver.Receive82(packet); }
    public void Receive83(Packet packet) { CheckActive(); receiver.Receive83(packet); }
    public New_OrdinaryObject? FindController(ObjGuid guid) { CheckActive(); return entries.GetValueOrDefault(guid); }
    public bool ReceiveObjectFace(Packet packet)
    {
        CheckActive();
        var update = MobileWorldCodec.DecodeObjectFace(packet);
        if (update.Guid == hero || update.Guid.ServerId != 0 || update.Guid.Uid == 0 || update.Guid.TypeId != (remotePlayer ? 11 : 10))
            throw new InvalidDataException("ordinary_face_scope");
        if (!entries.TryGetValue(update.Guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyObjectFace(update.Direction); return true;
    }
    public bool ReceivePlayerTurn(Packet packet)
    {
        CheckActive();
        var update = MobileWorldCodec.DecodePlayerTurn(packet);
        if (!remotePlayer || update.Guid == hero || update.Guid.TypeId != 11 || update.Guid.ServerId != 0 || update.Guid.Uid == 0)
            throw new InvalidDataException("remote_turn_scope");
        if (!entries.TryGetValue(update.Guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyPlayerTurn(update.AngleY); return true;
    }
    public bool ReceiveMoveChange(Packet packet)
    {
        CheckActive();
        var update = MobileWorldCodec.DecodeUnitMoveChange(packet);
        if (!allowPath || update.Guid == hero || update.Guid.TypeId != (remotePlayer ? 11 : 10))
            throw new InvalidDataException("ordinary_move_change_scope");
        if (!entries.TryGetValue(update.Guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyMoveChange(update); return true;
    }
    public bool ApplyRename(RenameMessage value)
    {
        CheckActive();
        if (!entries.TryGetValue(value.Guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyRename(value.Name); return true;
    }
    // Bounded NEW health overlay; unknown GUID never creates a controller.
    internal bool ApplyPath(OrdinaryPathPacket packet, bool start)
    {
        CheckActive();if(!AllowsPath(packet.Guid))throw new InvalidOperationException("ordinary_path_disabled");
        if(!entries.TryGetValue(packet.Guid,out var entity))return false;
        RequireCurrent(entity);entity.ApplyPath(packet,start);return true;
    }
    internal bool ApplyTurn(ObjGuid guid, ushort opcode, Vector3f position, Vector3f direction, Vector3f target)
    {
        CheckActive(); if(!allowPath)throw new InvalidOperationException("ordinary_turn_disabled");
        if(!entries.TryGetValue(guid,out var entity))return false;
        RequireCurrent(entity);entity.ApplyTurn(opcode,position,direction,target);return true;
    }
    public bool ApplyMoveSpeed32(ObjGuid guid, int? raw, int? turnRaw = null, int? flagsRaw = null)
    {
        CheckActive();
        if (!entries.TryGetValue(guid, out var entity)) return false;
        RequireCurrent(entity); entity.ApplyMoveSpeed32(raw, turnRaw, flagsRaw); return true;
    }
    internal bool ApplyRemotePlayer32(ObjGuid guid, int? speed, int? turn, int? flags, int? level)
    {
        CheckActive();
        if(!remotePlayer || level is <1 or >2)throw new InvalidOperationException("remote_level_scope_or_domain");
        if(!entries.TryGetValue(guid,out var entity))return false;
        RequireCurrent(entity);
        entity.ApplyMoveSpeed32(speed,turn,flags);
        entity.ApplyRemoteLevel(level);
        return true;
    }
    internal bool ApplyEquipment(EquipmentReloadMessage update)
    {
        CheckActive();
        if(!remotePlayer)throw new InvalidOperationException("remote_equipment_scope");
        if(!entries.TryGetValue(update.Guid,out var entity))return false;
        RequireCurrent(entity);entity.ApplyEquipment(update);return true;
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
    // Called only after the facade matches the current remote197 root. Passing
    // the actual entry and creation prevents a stale GUID from moving its replacement.
    internal bool ApplyRemoteSpellStop(New_OrdinaryObject expected, object creation, Vector3f position, Vector3f direction)
        => ApplyRemoteSpellStagePose(expected, creation, position, direction);
    // Original SpellExhibitionMgr also applies this same real pose/AbortSmoothMove
    // for admitted remote193/194/195. No path or network-position replacement.
    internal bool ApplyRemoteSpellStagePose(New_OrdinaryObject expected, object creation, Vector3f position, Vector3f direction)
    {
        CheckActive();
        if (!remotePlayer || !expected.Alive || !ReferenceEquals(expected.CreationIdentity, creation) ||
            !entries.TryGetValue(expected.Guid, out var current) || !ReferenceEquals(current, expected)) return false;
        RequireCurrent(expected);
        expected.ApplyRemoteSpellStop(position, direction); return true;
    }
    public void AdvanceStopCorrections(float seconds)
    {
        CheckActive();
        if (!float.IsFinite(seconds) || seconds < 0) throw new InvalidDataException("ordinary_stop_delta");
        foreach (var entity in entries.Values) { entity.AdvancePath(seconds); entity.AdvanceStopCorrection(seconds); }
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
        return new(guid, kind, ScopeIdentity, hero, ReadValidated(guid, body), AllowsPath(guid), remotePlayer);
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
    // Locatable.ReName changes the current name, separate from the saved82 bytes.
    public bool HasRename { get; private set; }
    public string? RenamedName { get; private set; }
    internal void ApplyRename(string? name)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        RenamedName = name; HasRename = true;
    }
    private Packet? equipmentOverlay;
    private readonly ObjGuid hero;
    private long? healthOverlay, maximumOverlay;
    private bool? deadOverlay;
    private (Vector3f Position, Vector3f Direction)? relocation;
    public bool HasRelocation => relocation.HasValue;
    // PositionReal is not Locatable.netPosition. Only the render projection
    // consumes this value; the next actual movement/relocate/full82 owns it again.
    internal Vector3f? RemoteSpellStopPosition { get; private set; }
    public Vector3f? StopTarget { get; private set; }
    public bool StopCorrectionActive { get; private set; }
    private float stopSpeed;
    private int? moveSpeedOverlay, turnSpeedOverlay, playerFlagsOverlay, levelOverlay;
    private readonly bool allowPath;
    private readonly bool remotePlayer;
    private OrdinaryPathState? path;
    public bool PathMoving => path is { Running: true } && !Snapshot().Body.Unit.IsDead;
    public bool PathDriven => path is not null;
    public uint? PathCount => path?.Count;
    public float? PathHeadingDegrees { get; private set; }
    // DirectionReal is separate from the Locatable network direction and may be non-unit or zero.
    private Vector3f? presentationDirection;
    public Vector3f? LastUnappliedFaceDirection { get; private set; }
    private bool faceWarningReported;
    public long AppliedHealthMessages { get; private set; }
    public ObjGuid Guid { get; }
    public OrdinaryObjectKind Kind { get; }
    public object ScopeIdentity { get; }
    public object CreationIdentity { get; } = new();
    // Local event identity: preserves a real171 death across a same-Pump172 revival.
    public object DeathIdentity { get; private set; } = new();
    public bool Alive { get; internal set; } = true;
    public int RefreshCount { get; private set; }
    public int ConfigureCount { get; internal set; }
    public int PostInitCount { get; internal set; }
    public int UnloadCount { get; internal set; }
    internal New_OrdinaryObject(ObjGuid guid, OrdinaryObjectKind kind, object scope, ObjGuid hero, byte[] bytes, bool allowPath=false, bool remotePlayer=false)
    { Guid = guid; Kind = kind; ScopeIdentity = scope; this.hero = hero; wire = bytes; this.allowPath=allowPath; this.remotePlayer=remotePlayer; if(allowPath){var initial=MobileWorldCodec.DecodeCreateObject(new(82,wire),hero);path=OrdinaryPathState.From82(initial,remotePlayer);RememberPathHeading(initial.Body.Locatable.Direction);} }
    internal void ReplaceWireSnapshot(byte[] bytes)
    {
        var decoded=MobileWorldCodec.DecodeCreateObject(new(82,bytes),hero);
        var next=allowPath?OrdinaryPathState.From82(decoded,remotePlayer):null;
        // Original remote82 replaces PathMove fields but does not Abort the independent Smooth component.
        // Carry only its captured correction scalars, never old points/cursor/turn target.
        if(remotePlayer && path is { HasSmoothSync: true } old)
        {
            next ??= OrdinaryPathState.Empty(true);
            next.CopySmoothSyncFrom(old);
        }
        HasRename=false;RenamedName=null;RemoteSpellStopPosition=null;
        wire=bytes;path=next;PathHeadingDegrees=null;presentationDirection=null;LastUnappliedFaceDirection=null;equipmentOverlay=null;
        moveSpeedOverlay=turnSpeedOverlay=playerFlagsOverlay=levelOverlay=null;healthOverlay=maximumOverlay=null;deadOverlay=null;
        relocation=remotePlayer&&StopCorrectionActive?(decoded.Body.Locatable.Position,decoded.Body.Locatable.Direction):null;
        if(!remotePlayer){StopTarget=null;StopCorrectionActive=false;} // Existing NEW NPC replacement policy.
        if(allowPath)RememberPathHeading(Snapshot().Body.Locatable.Direction);
        RefreshCount++;
    }
    internal void ApplyPath(OrdinaryPathPacket packet,bool start)
    {
        if(!Alive)throw new InvalidOperationException("ordinary_creation_retired");
        var snapshot=Snapshot();float speed=BitConverter.Int32BitsToSingle(snapshot.Body.Values32[9]);
        if(start)
        {
            var next=new OrdinaryPathState(packet,snapshot.Body.Locatable.Position,snapshot.Body.Locatable.Direction,speed,path,remotePlayer);
            path=next;StopTarget=null;StopCorrectionActive=false;
            relocation=(snapshot.Body.Locatable.Position,snapshot.Body.Locatable.Direction);
            RememberPathHeading(snapshot.Body.Locatable.Direction);
        }
        else {if(path is null)throw new InvalidDataException("ordinary_sync_without_path");path.Sync(packet.Position,packet.Count,snapshot.Body.Locatable.Position,speed);StopTarget=null;StopCorrectionActive=false;}
    }
    internal void ApplyPlayerTurn(float angleY)
    {
        if (!Alive || !remotePlayer) throw new InvalidOperationException("remote_turn_creation");
        // Original51 changes RotationReal only. Net direction, path/cursor and Smooth survive.
        // The next actual path/turn update can overwrite this presentation heading normally.
        float radians = angleY * (MathF.PI / 180f);
        presentationDirection = new(MathF.Sin(radians), 0, MathF.Cos(radians));
        PathHeadingDegrees = angleY;
    }
    internal void ApplyObjectFace(Vector3f direction)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        var current = presentationDirection ?? Snapshot().Body.Locatable.Direction;
        // Original Vector3 != comparison occurs BEFORE dropping input Y.
        float dx=current.X-direction.X, dy=current.Y-direction.Y, dz=current.Z-direction.Z;
        if (dx*dx+dy*dy+dz*dz < .00001f*.00001f) return;
        var horizontal = new Vector3f(direction.X,0,direction.Z);
        // NEW finite support boundary: tiny nonzero LookRotation native normalization is unverified.
        double square=(double)horizontal.X*horizontal.X+(double)horizontal.Z*horizontal.Z;
        if(square!=0 && square<(.00001f*.00001f))
        {
            LastUnappliedFaceDirection=direction;
            if(!faceWarningReported)
            {
                faceWarningReported=true;
                System.Diagnostics.Trace.TraceWarning("ordinary_face_tiny_direction_unsupported: {0}", Guid);
            }
            return; // NEW presentation-only gap: retain prior heading, no transport failure.
        }
        LastUnappliedFaceDirection=null;
        presentationDirection=horizontal;
        PathHeadingDegrees=horizontal.X==0&&horizontal.Z==0 ? 0 : MathF.Atan2(horizontal.X,horizontal.Z)*(180f/MathF.PI);
    }
    internal void ApplyMoveChange(UnitMoveChange update)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        path ??= OrdinaryPathState.Empty(remotePlayer);
        path.Change(update);
    }
    private void RememberPathHeading(Vector3f direction)
    {presentationDirection=new(direction.X,0,direction.Z);if(direction.X!=0||direction.Z!=0)PathHeadingDegrees=MathF.Atan2(direction.X,direction.Z)*(180f/MathF.PI);}
    internal void AdvancePath(float seconds)
    {
        // UnitController updates PathMove only while moving OR turning. A retained
        // completed path must not overwrite a later51/63 presentation direction.
        if(!Alive||path is null||!path.Running)return;var current=Snapshot();if(current.Body.Unit.IsDead)return;
        var transform=path.Advance(seconds,current.Body.Locatable.Position,current.Body.Locatable.Direction,
            BitConverter.Int32BitsToSingle(current.Body.Values32[9]),BitConverter.Int32BitsToSingle(current.Body.Values32[10]));
        RemoteSpellStopPosition=null;relocation=transform;RememberPathHeading(transform.Direction);
    }
    internal void ApplyMoveSpeed32(int? raw, int? turnRaw, int? flagsRaw)
    {
        if (flagsRaw.HasValue && !remotePlayer) throw new InvalidOperationException("remote_flags_scope");
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        if (raw.HasValue) moveSpeedOverlay = raw.Value;
        if (turnRaw.HasValue) turnSpeedOverlay = turnRaw.Value;
        if (flagsRaw.HasValue) playerFlagsOverlay = flagsRaw.Value;
        // Existing217 keeps its captured speed; the next217 reads this snapshot.
    }
    internal void ApplyRemoteLevel(int? level)
    {
        if(!Alive || !remotePlayer || level is <1 or >2)throw new InvalidOperationException("remote_level_owner_or_domain");
        if(level.HasValue)levelOverlay=level.Value;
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
        // Original171 StopMove4Control stops an active path, not a pure turn or Smooth correction.
        if (dead) { DeathIdentity = new(); path?.StopMoveForDeath(); }
        deadOverlay = dead;
    }
    internal void ApplyRemoteSpellStop(Vector3f position, Vector3f direction)
    {
        if (!Alive || !remotePlayer) throw new InvalidOperationException("remote_spell_stop_creation");
        // LocatableController.PositionReal/DirectionReal flatten Y. Keep the
        // current finite horizontal profile; never inject these into netPosition.
        if (!float.IsFinite(position.X) || !float.IsFinite(position.Y) || !float.IsFinite(position.Z) ||
            !float.IsFinite(direction.X) || !float.IsFinite(direction.Y) || !float.IsFinite(direction.Z))
            throw new InvalidDataException("remote_spell_stop_transform");
        RemoteSpellStopPosition = new(position.X, 0, position.Z);
        ApplyObjectFace(direction);
        // SmoothMoveComponent.Abort only changes its mode to None. Its two
        // represented modes are StopCorrectionActive and path's sync scaler.
        // Do not clear the path, cursor, turn target or network transform.
        StopCorrectionActive = false;
        path?.AbortSmoothSync();
    }
    internal void ApplyRelocate(Vector3f position, Vector3f direction)
    {
        if (!Alive) throw new InvalidOperationException("ordinary_creation_retired");
        // Original64 sets real and net transforms, but does not stop PathMove
        // or reset Unit.SmoothMove4Stop. The next active route/correction frame
        // continues from this new position with its existing cursor/target.
        ApplyObjectFace(direction);
        RemoteSpellStopPosition = null; relocation = (position, direction);
    }
    internal void ApplyTurn(ushort opcode, Vector3f position, Vector3f direction, Vector3f target)
    {
        // Source219/220/221 replace Smooth mode, but preserve PathMove.IsMoving and cursor.
        ApplyCorrection(position,direction,preservePath:true);
        path ??= OrdinaryPathState.Empty(remotePlayer);
        path.ApplyTurn(opcode,target);
        RememberPathHeading(Snapshot().Body.Locatable.Direction);
    }
    internal void ApplyStopCorrection(Vector3f target, Vector3f direction) => ApplyCorrection(target,direction,false);
    private void ApplyCorrection(Vector3f target, Vector3f direction, bool preservePath)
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
        presentationDirection = nextDirection;
        if(!preservePath){path=null;PathHeadingDegrees=null;} // 49/217 stop the path; turn packets do not.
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
        RemoteSpellStopPosition = null;
        float distance = Distance(target, current.Position), step = stopSpeed * seconds;
        if (step < distance)
        {
            float ratio = step / distance;
            relocation = (new(current.Position.X + (target.X - current.Position.X) * ratio,
                current.Position.Y + (target.Y - current.Position.Y) * ratio,
                current.Position.Z + (target.Z - current.Position.Z) * ratio), current.Direction);
        }
        else { relocation = (target, current.Direction); StopCorrectionActive = false; }
        // Unit.UpdateSmoothMove4Stop marks moveDirty even on its final frame;
        // UnitController then copies netDirection back to DirectionReal.
        RememberPathHeading(current.Direction);
    }
    internal void ApplyEquipment(EquipmentReloadMessage update)
    {
        if(!Alive||!remotePlayer||update.Guid!=Guid)throw new InvalidOperationException("remote_equipment_owner");
        // Own serialized bytes: callers cannot mutate live state through nested ItemProp lists.
        equipmentOverlay=MobileWorldCodec.EncodeEquipmentReload(update);
    }
    public CreateObjectMessage Snapshot()
    {
        var result = MobileWorldCodec.DecodeCreateObject(new(82, wire), hero);
        if(equipmentOverlay is { } equipment && result.Body is PlayerCreateBody equipped)
            equipped.Player.VisibleEquipment=MobileWorldCodec.DecodeEquipmentReload(equipment).Equipment.ToList();
        if(allowPath)
        {
            var move=path?.SnapshotMove() ?? new UnitMove();
            if(remotePlayer && result.Body is PlayerCreateBody player)
            {
                player.Unit.Move=new UnitMove {IsTurning=move.IsTurning,TargetDirection=move.IsTurning?move.TargetDirection:default};
                player.Player.HasPlayerNavPath=move.IsMoving;
                player.Player.PlayerNavPath=new PlayerPath {TargetPosition=move.TargetPosition, KeepDistance=move.KeepDistance,MovePathIndex=move.MovePathIndex,Points=move.Points};
            }
            else result.Body.Unit.Move=move;
        }
        if (levelOverlay.HasValue) result.Body.Values32[4] = levelOverlay.Value;
        if (moveSpeedOverlay.HasValue) result.Body.Values32[9] = moveSpeedOverlay.Value;
        if (turnSpeedOverlay.HasValue) result.Body.Values32[10] = turnSpeedOverlay.Value;
        if (playerFlagsOverlay.HasValue) result.Body.Values32[22] = playerFlagsOverlay.Value;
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


// Source PathMove/SmoothMove arithmetic with explicit finite horizontal limits.
internal sealed record OrdinaryPathPacket(ObjGuid Guid, Vector3f Position, Vector3f Direction,
    Vector3f Face, Vector3f Target, float KeepDistance, uint Count, Vector3f[] Points)
{
    internal static OrdinaryPathPacket Decode(Packet packet)
    {
        var r = new PacketReader(packet.Payload); var guid=r.Guid(); var pos=r.Vec3(); var dir=r.Vec3();
        CheckVector(pos); CheckVector(dir);
        Vector3f face=default,target=default;float keep=0;uint count;Vector3f[] points=[];
        if(packet.Opcode==215)
        {
            face=r.Vec3();target=r.Vec3();keep=r.F32();count=r.U32();uint n=r.U32();
            if(n is 0 or >256 || (ulong)count+n>uint.MaxValue || !float.IsFinite(keep) || keep<0 || keep>100000)
                throw new InvalidDataException("ordinary_path_shape");
            if(!float.IsFinite(face.X)||!float.IsFinite(face.Y)||!float.IsFinite(face.Z)||Math.Abs(face.X)>100000||Math.Abs(face.Z)>100000||face.Y<2147483648f&&face.Y!=0)
                throw new InvalidDataException("ordinary_path_face");
            CheckVector(target);points=new Vector3f[n];for(int i=0;i<points.Length;i++){points[i]=r.Vec3();CheckVector(points[i]);}
        }
        else if(packet.Opcode==216)count=r.U32();else throw new InvalidDataException("ordinary_path_opcode");
        r.EnsureEnd();return new(guid,pos,dir,face,target,keep,count,points);
    }
    private static void CheckVector(Vector3f p)
    {if(!float.IsFinite(p.X)||!float.IsFinite(p.Y)||!float.IsFinite(p.Z)||p.Y!=0||Math.Abs(p.X)>100000||Math.Abs(p.Z)>100000)throw new InvalidDataException("ordinary_path_vector");}
}

internal sealed class OrdinaryPathState
{
    private readonly System.Numerics.Vector3[] points;
    private System.Numerics.Vector3 face;
    private readonly System.Numerics.Vector3 target;
    private readonly uint start;
    private float keep;
    private uint count;
    private float adjustTime,scale;
    private bool adjusting,turning;
    private readonly bool instantTurn; // NEW fixed remote-player profile policy; not inferred from prototype.
    private System.Numerics.Vector3 turnTarget;
    internal void Change(UnitMoveChange update)
    {
        if (update.Kind == 0) keep = update.KeepDistance;
        else face = V(update.FacePosition);
    }
    internal bool HasSmoothSync => adjusting;
    internal void AbortSmoothSync() => adjusting = false;
    internal void CopySmoothSyncFrom(OrdinaryPathState previous)
    { adjusting=previous.adjusting;adjustTime=previous.adjustTime;scale=previous.scale; }
    internal bool Moving {get;private set;}=true;
    internal bool Running => Moving || turning;
    internal uint Count=>count;
    private static System.Numerics.Vector3 V(Vector3f p)=>new(p.X,p.Y,p.Z);
    internal static Vector3f F(System.Numerics.Vector3 p)=>new(p.X,p.Y,p.Z);
    private static System.Numerics.Vector3 Norm(System.Numerics.Vector3 p)=>p.LengthSquared()<1e-10f?default:System.Numerics.Vector3.Normalize(p);
    internal OrdinaryPathState(OrdinaryPathPacket p,Vector3f position,Vector3f direction,float speed,OrdinaryPathState? previous,bool instantTurn=false)
    {
        this.instantTurn=instantTurn;points=p.Points.Select(V).ToArray();face=V(p.Face);target=V(p.Target);keep=p.KeepDistance;start=count=p.Count;
        if(previous is not null){turning=previous.turning;turnTarget=previous.turnTarget;}
        Sync(p.Position,p.Count,position,speed);
        if(face.Y<2147483648f)StartTurn(face-V(position),V(direction));
    }
    private OrdinaryPathState(UnitMove move,bool instantTurn=false)
    {
        this.instantTurn=instantTurn;points=move.Points.Select(V).ToArray();face=V(move.FacePosition);target=V(move.TargetPosition);keep=move.KeepDistance;
        start=count=move.MovePathIndex;Moving=move.IsMoving;turning=move.IsTurning;turnTarget=V(move.TargetDirection);
    }
    internal void StopMoveForDeath()
    {
        if (Moving) { Moving = false; turning = false; }
    }
    internal static OrdinaryPathState Empty(bool instantTurn) => new(new UnitMove(),instantTurn);
    internal void ApplyTurn(ushort opcode, Vector3f target)
    {
        adjusting=false; // SmoothMove mode becomes StopMove, replacing path correction.
        if(opcode==219){turning=true;turnTarget=V(target);}
        else if(opcode==221)turning=false;
        // 220 preserves both turning and target.
    }
    internal static OrdinaryPathState? From82(CreateObjectMessage snapshot,bool remotePlayer=false)
    {
        var move=snapshot.Body.Unit.Move;
        if(remotePlayer && snapshot.Body is PlayerCreateBody player)
        {
            var nav=player.Player.PlayerNavPath;
            move=new UnitMove {IsTurning=move.IsTurning,TargetDirection=move.TargetDirection,IsMoving=player.Player.HasPlayerNavPath,FacePosition=new(0,float.MaxValue,0),TargetPosition=nav.TargetPosition,KeepDistance=nav.KeepDistance,MovePathIndex=nav.MovePathIndex,Points=nav.Points};
        }
        float speed=BitConverter.Int32BitsToSingle(snapshot.Body.Values32[9]),turn=BitConverter.Int32BitsToSingle(snapshot.Body.Values32[10]);
        if(!float.IsFinite(speed)||speed<0||!float.IsFinite(turn)||turn<0)throw new InvalidDataException("ordinary_path82_speed");
        if(move.IsMoving)
        {
            var w=new PacketWriter();w.Guid(snapshot.Guid);w.Vec3(snapshot.Body.Locatable.Position);w.Vec3(snapshot.Body.Locatable.Direction);
            w.Vec3(move.FacePosition);w.Vec3(move.TargetPosition);w.F32(move.KeepDistance);w.U32(move.MovePathIndex);w.U32((uint)move.Points.Count);
            foreach(var point in move.Points)w.Vec3(point);
            _=OrdinaryPathPacket.Decode(new(215,w.ToArray()));
        }
        var d=move.TargetDirection;
        if(move.IsTurning&&(!float.IsFinite(d.X)||!float.IsFinite(d.Y)||!float.IsFinite(d.Z)||d.Y!=0||Math.Abs(d.X)>100000||Math.Abs(d.Z)>100000))throw new InvalidDataException("ordinary_path82_turn");
        return move.IsMoving||move.IsTurning?new OrdinaryPathState(move,remotePlayer):null;
    }
    internal UnitMove SnapshotMove()
    {
        int offset=Moving?checked((int)(count-start)):points.Length;
        return new UnitMove {IsMoving=Moving,IsTurning=turning,
            FacePosition=Moving?F(face):default,TargetPosition=Moving?F(target):default,KeepDistance=Moving?keep:0,
            MovePathIndex=Moving?count:0,Points=Moving?points.Skip(offset).Select(F).ToList():[],TargetDirection=turning?F(turnTarget):default};
    }
    internal void Sync(Vector3f net,uint incoming,Vector3f self,float speed)
    {
        if(incoming<start||(ulong)incoming-start>=(ulong)points.Length||!float.IsFinite(speed)||speed<=0)
            throw new InvalidDataException("ordinary_path_sync_domain");
        uint next=incoming;var pos=V(self);var point=points[(int)(next-start)];var netDelta=point-V(net);float netDist=netDelta.Length();
        float selfDist=(point-pos).Length();bool last=(ulong)next+1>=(ulong)start+(ulong)points.Length;
        if(!last && !(netDist>.1f && (selfDist<.1f?1:System.Numerics.Vector3.Dot(netDelta/netDist,(point-pos)/selfDist))>.9f))
        {
            var after=points[(int)(next-start+1)];var segment=after-point;float length=segment.Length();
            float dot=length<.1f?-1:System.Numerics.Vector3.Dot(segment/length,Norm(pos-point));
            if(dot>-.1f){selfDist=(after-pos).Length();netDist=length+netDist;next++;}
        }
        float time=last?Math.Clamp(netDist/speed,.3f,1f):1f;
        float factor=Math.Clamp(1+(selfDist-netDist)/(time*speed),.5f,1.5f);
        if(!float.IsFinite(factor))throw new InvalidDataException("ordinary_path_sync_numeric");
        count=next;adjustTime=time;scale=factor;adjusting=true;
    }
    private void StartTurn(System.Numerics.Vector3 delta,System.Numerics.Vector3 direction)
    {
        delta.Y=0;if(delta.LengthSquared()<1e-6f){turning=false;return;}
        if(System.Numerics.Vector3.Cross(delta,turning?turnTarget:direction).LengthSquared()==0 && (!instantTurn || System.Numerics.Vector3.Dot(delta,direction)>=0))return;
        turnTarget=Norm(delta);turning=true;
    }
    private float Turn(float seconds,float turnSpeed,ref System.Numerics.Vector3 direction)
    {
        if(!turning)return seconds;
        if(instantTurn){direction=Norm(turnTarget);turning=false;return seconds;}
        if((direction.X==0&&direction.Z==0)||(turnTarget.X==0&&turnTarget.Z==0)){direction=Norm(turnTarget);turning=false;return seconds;}
        if(turnSpeed<=0)return 0; // zero original turn speed must not snap.
        float angle=(MathF.Atan2(turnTarget.X,turnTarget.Z)-MathF.Atan2(direction.X,direction.Z))%(2*MathF.PI);
        if(angle>MathF.PI)angle-=2*MathF.PI;else if(angle< -MathF.PI)angle+=2*MathF.PI;
        float rate=MathF.PI/180*turnSpeed,time=Math.Abs(angle)/rate;
        if(time<=seconds){direction=Norm(turnTarget);turning=false;return seconds-time;}
        float a=seconds*rate*(angle<0?-1:1),sin=MathF.Sin(a),cos=MathF.Cos(a);
        direction=Norm(new(cos*direction.X+sin*direction.Z,0,-sin*direction.X+cos*direction.Z));return 0;
    }
    internal (Vector3f Position,Vector3f Direction) Advance(float seconds,Vector3f current,Vector3f heading,float speed,float turnSpeed)
    {
        if(!float.IsFinite(speed)||speed<0||!float.IsFinite(turnSpeed)||turnSpeed<0)throw new InvalidDataException("ordinary_path_speed");
        var pos=V(current);var dir=V(heading);
        if(adjusting){if(adjustTime>seconds){adjustTime-=seconds;seconds*=scale;}else{seconds+=adjustTime*scale-adjustTime;adjusting=false;}}
        seconds=Turn(seconds,turnSpeed,ref dir);
        if(!Moving||turning||speed<=.01f)return(F(pos),F(dir));
        bool facing=face.Y<2147483648f;
        while(seconds>0&&(ulong)count<(ulong)start+(ulong)points.Length)
        {
            var next=points[(int)(count-start)];var delta=next-pos;float distance=delta.Length();
            if(delta.LengthSquared()<1e-6f){pos=next;count++;seconds-=distance/speed;continue;}
            if(!facing){StartTurn(delta,dir);seconds=Turn(seconds,turnSpeed,ref dir);if(seconds<=0)break;}
            bool final=keep>0&&(ulong)start+(ulong)points.Length==(ulong)count+1;
            float remaining=final?(target-pos).Length():0;float amount=speed*seconds;var normal=Norm(delta);
            if(amount<distance&&(!final||amount<remaining-keep)){pos+=normal*amount;seconds=0;}
            else {if(final){if(remaining>keep){float move=Math.Min(remaining-keep,Math.Min(distance,amount));pos+=normal*move;seconds-=move/speed;}}else{pos=next;seconds-=distance/speed;}count++;}
        }
        if(facing)dir=Norm(face-pos);
        if((ulong)count>=(ulong)start+(ulong)points.Length)Moving=false;
        return(F(pos),F(dir));
    }
}
