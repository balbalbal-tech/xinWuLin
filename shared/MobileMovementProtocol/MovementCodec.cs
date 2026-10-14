using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.MobileMovementProtocol;

/// <summary>
/// Direction-specific ordinary mobile movement payloads. No GS scheduling, prediction,
/// coordinate conversion, connection authorization, or ownership acknowledgement is implied.
/// </summary>
public static class MovementCodec
{
    public const int MaximumOrdinaryPayloadBytes = ushort.MaxValue - 4;

    public static MovementMessage Decode(MovementDirection direction, Packet packet, ProtocolLimits? limits = null)
    {
        ValidateDirection(direction);
        ArgumentNullException.ThrowIfNull(packet);
        ArgumentNullException.ThrowIfNull(packet.Payload);
        if (packet.Payload.Length > MaximumOrdinaryPayloadBytes)
            throw new ProtocolException("Payload exceeds the ordinary mobile frame boundary.");
        ValidateOpcodeDirection(packet.Opcode, direction);
        var r = new PacketReader(packet.Payload, limits);
        MovementMessage message = packet.Opcode switch
        {
            47 => new PlayerPathStart(ReadIdentity(r, direction), r.U32(), r.Vec3(), r.Vec3(), ReadPath(r)),
            48 => new PlayerPathSync(ReadIdentity(r, direction), r.U32(), r.Vec3(), r.Vec3(), r.U32()),
            49 => ReadPlayerStop(r, direction),
            50 => new PlayerFlyState(ReadIdentity(r, direction), r.I32(), r.I32()),
            51 => new PlayerTurn(ReadIdentity(r, direction), r.U32(), r.F32()),
            52 => new PlayerManualSync(ReadIdentity(r, direction), r.U32(), ReadTransform(r), r.Bool()),
            53 => new PlayerManualStop(ReadIdentity(r, direction), r.U32(), ReadPosition(r), r.Bool()),
            54 => ReadProof(r),
            56 => new OwnerSpeedSync(r.U32(), r.U32(), r.F32()),
            57 => new OwnerSpeedAck(r.U32(), r.U32()),
            6 => new MovementClockInit(r.U64()),
            7 => new MovementClockReport(r.F32(), r.F32(), r.U64()),
            63 => new ObjectFace(r.Guid(), r.Vec3()),
            64 => new ObjectRelocate(r.Guid(), r.Vec3(), r.Vec3()),
            215 => new UnitPathStart(r.Guid(), r.Vec3(), r.Vec3(), r.Vec3(), ReadPath(r)),
            216 => new UnitPathSync(r.Guid(), r.Vec3(), r.Vec3(), r.U32()),
            217 => new UnitPathStop(r.Guid(), r.Vec3(), r.Vec3()),
            218 => ReadPathChange(r),
            219 => new UnitTurnStart(r.Guid(), r.Vec3(), r.Vec3(), r.Vec3()),
            220 => new UnitTurnSync(r.Guid(), r.Vec3(), r.Vec3()),
            221 => new UnitTurnStop(r.Guid(), r.Vec3(), r.Vec3()),
            _ => throw new ProtocolException("Unsupported movement opcode.")
        };
        r.EnsureEnd();
        return message;
    }

    public static Packet Encode(MovementDirection direction, MovementMessage message, ProtocolLimits? limits = null)
    {
        ValidateDirection(direction);
        ArgumentNullException.ThrowIfNull(message);
        ushort opcode = message switch
        {
            PlayerPathStart => 47, PlayerPathSync => 48, PlayerPathStop => 49,
            PlayerFlyState => 50, PlayerTurn => 51, PlayerManualSync => 52,
            PlayerManualStop => 53, MovementProof => 54, OwnerSpeedSync => 56,
            OwnerSpeedAck => 57, MovementClockInit => 6, MovementClockReport => 7,
            ObjectFace => 63, ObjectRelocate => 64, UnitPathStart => 215,
            UnitPathSync => 216, UnitPathStop => 217, UnitPathChange => 218,
            UnitTurnStart => 219, UnitTurnSync => 220, UnitTurnStop => 221,
            _ => throw new ProtocolException("Unsupported movement message type.")
        };
        ValidateOpcodeDirection(opcode, direction);
        var w = new PacketWriter(limits);
        switch (message)
        {
            case PlayerPathStart m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst);
                w.Vec3(m.Position); w.Vec3(m.Direction); WritePath(w, m.Path); break;
            case PlayerPathSync m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst);
                w.Vec3(m.Position); w.Vec3(m.Direction); w.U32(m.CurrentPathIndex); break;
            case PlayerPathStop m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst);
                w.Vec3(m.Position); w.Vec3(m.Direction);
                if (direction == MovementDirection.ClientToServer)
                {
                    if (!m.KeepServerMoving.HasValue) throw new ProtocolException("C2S49 requires keepServerMoving.");
                    w.Bool(m.KeepServerMoving.Value);
                }
                else if (m.KeepServerMoving.HasValue)
                    throw new ProtocolException("S2C49 has no consumed keepServerMoving field.");
                break;
            case PlayerFlyState m:
                WriteIdentity(w, direction, m.ObjectGuid); w.I32(m.State); w.I32(m.SubState); break;
            case PlayerTurn m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst); w.F32(m.AngleYDegrees); break;
            case PlayerManualSync m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst);
                WriteTransform(w, m.Transform); w.Bool(m.EnterStateOuter); break;
            case PlayerManualStop m:
                WriteIdentity(w, direction, m.ObjectGuid); w.U32(m.SpeedSyncInst);
                WritePosition(w, m.Position); w.Bool(m.EnterStateOuter); break;
            case MovementProof m:
                ArgumentNullException.ThrowIfNull(m.Fragments);
                w.CheckCount(m.Fragments.Count); CheckWriteCount(m.Fragments.Count, 28, 12);
                w.F32(m.TotalCostTimeSeconds); w.F32(m.RealMoveSpeed); w.U32(m.SpeedSyncInst);
                foreach (var f in m.Fragments) { w.Vec3(f.Position); w.Vec3(f.Direction); w.F32(f.CostTimeSeconds); }
                break;
            case OwnerSpeedSync m: w.U32(m.SpeedSyncInst); w.U32(m.AckKey); w.F32(m.RealMoveSpeed); break;
            case OwnerSpeedAck m: w.U32(m.SpeedSyncInst); w.U32(m.AckKey); break;
            case MovementClockInit m: w.U64(m.ServerSystemTimeMilliseconds); break;
            case MovementClockReport m: w.F32(m.FrameDeltaSeconds); w.F32(m.SurplusSeconds); w.U64(m.AdjustedServerTimeMilliseconds); break;
            case ObjectFace m: w.Guid(m.ObjectGuid); w.Vec3(m.Direction); break;
            case ObjectRelocate m: WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); break;
            case UnitPathStart m:
                WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); w.Vec3(m.FacePosition); WritePath(w, m.Path); break;
            case UnitPathSync m:
                WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); w.U32(m.CurrentPathIndex); break;
            case UnitPathStop m: WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); break;
            case UnitKeepDistanceChange m: w.Guid(m.ObjectGuid); w.I32(0); w.F32(m.KeepDistance); break;
            case UnitFacePositionChange m: w.Guid(m.ObjectGuid); w.I32(1); w.Vec3(m.FacePosition); break;
            case UnitTurnStart m: WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); w.Vec3(m.TargetDirection); break;
            case UnitTurnSync m: WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); break;
            case UnitTurnStop m: WriteTriplet(w, m.ObjectGuid, m.Position, m.Direction); break;
            default: throw new ProtocolException("Unsupported movement message subtype.");
        }
        byte[] payload = w.ToArray();
        if (payload.Length > MaximumOrdinaryPayloadBytes)
            throw new ProtocolException("Payload exceeds the ordinary mobile frame boundary.");
        return new Packet(opcode, payload);
    }

    private static PlayerPathStop ReadPlayerStop(PacketReader r, MovementDirection direction)
    {
        var identity = ReadIdentity(r, direction); uint epoch = r.U32(); var position = r.Vec3(); var facing = r.Vec3();
        bool? keep = direction == MovementDirection.ClientToServer ? r.Bool() : null;
        return new PlayerPathStop(identity, epoch, position, facing, keep);
    }
    private static ObjGuid? ReadIdentity(PacketReader r, MovementDirection direction) =>
        direction == MovementDirection.ServerToClient ? r.Guid() : null;
    private static void WriteIdentity(PacketWriter w, MovementDirection direction, ObjGuid? guid)
    {
        if ((direction == MovementDirection.ServerToClient) != guid.HasValue)
            throw new ProtocolException("Object GUID presence must match the movement direction.");
        if (guid.HasValue) w.Guid(guid.Value);
    }
    private static PlayerNavPath ReadPath(PacketReader r)
    {
        var target = r.Vec3(); float keep = r.F32(); uint index = r.U32(); uint count = r.U32();
        return new PlayerNavPath(target, keep, index, ReadPoints(r, count));
    }
    private static void WritePath(PacketWriter w, PlayerNavPath path)
    {
        ArgumentNullException.ThrowIfNull(path); ArgumentNullException.ThrowIfNull(path.RemainingPoints);
        w.CheckCount(path.RemainingPoints.Count); CheckWriteCount(path.RemainingPoints.Count, 12, 24);
        w.Vec3(path.Target); w.F32(path.KeepDistance); w.U32(path.CurrentPathIndex);
        w.U32((uint)path.RemainingPoints.Count); foreach (var p in path.RemainingPoints) w.Vec3(p);
    }
    private static NetworkTransformData ReadTransform(PacketReader r)
    {
        var ps = r.Vec3(); var p = r.Vec3(); var rotation = r.Vec3();
        float speed = r.F32(), speedY = r.F32(); int state = r.I32(), substate = r.I32();
        bool enter = r.Bool(), swimming = r.Bool(); int count = r.I32();
        if (count < 0) throw new ProtocolException("Negative NetworkTransform path count.");
        return new NetworkTransformData(ps, p, rotation, speed, speedY, state, substate,
            enter, swimming, ReadPoints(r, (uint)count));
    }
    private static void WriteTransform(PacketWriter w, NetworkTransformData transform)
    {
        ArgumentNullException.ThrowIfNull(transform); ArgumentNullException.ThrowIfNull(transform.Path);
        w.CheckCount(transform.Path.Count); CheckWriteCount(transform.Path.Count, 12, 58);
        w.Vec3(transform.PositionS); w.Vec3(transform.Position); w.Vec3(transform.RotationEuler);
        w.F32(transform.Speed); w.F32(transform.SpeedY); w.I32(transform.State); w.I32(transform.SubState);
        w.Bool(transform.EnterStateInner); w.Bool(transform.IsSwimming); w.I32(transform.Path.Count);
        foreach (var p in transform.Path) w.Vec3(p);
    }
    private static NetworkPositionData ReadPosition(PacketReader r) => new(r.Vec3(), r.Vec3(), r.F32());
    private static void WritePosition(PacketWriter w, NetworkPositionData p)
    { w.Vec3(p.PositionS); w.Vec3(p.Position); w.F32(p.AngleYDegrees); }
    private static MovementProof ReadProof(PacketReader r)
    {
        float total = r.F32(), speed = r.F32(); uint epoch = r.U32();
        if (r.Remaining % 28 != 0) throw new ProtocolException("Movement proof has a partial 28-byte fragment.");
        var fragments = new MovementProofFragment[r.Count((uint)(r.Remaining / 28), 28)];
        for (int i = 0; i < fragments.Length; i++) fragments[i] = new(r.Vec3(), r.Vec3(), r.F32());
        return new MovementProof(total, speed, epoch, fragments);
    }
    private static Vector3f[] ReadPoints(PacketReader r, uint count)
    {
        if (count > (uint)(r.Remaining / 12)) throw new ProtocolException("Path count exceeds the remaining payload.");
        var points = new Vector3f[r.Count(count, 12)];
        for (int i = 0; i < points.Length; i++) points[i] = r.Vec3();
        return points;
    }
    private static UnitPathChange ReadPathChange(PacketReader r)
    {
        var guid = r.Guid(); return r.I32() switch
        {
            0 => new UnitKeepDistanceChange(guid, r.F32()),
            1 => new UnitFacePositionChange(guid, r.Vec3()),
            _ => throw new ProtocolException("Unknown unit path-change discriminant.")
        };
    }
    private static void WriteTriplet(PacketWriter w, ObjGuid guid, Vector3f position, Vector3f direction)
    { w.Guid(guid); w.Vec3(position); w.Vec3(direction); }
    private static void CheckWriteCount(int count, int elementBytes, int fixedBytes)
    {
        if (count < 0 || count > (MaximumOrdinaryPayloadBytes - fixedBytes) / elementBytes)
            throw new ProtocolException("Collection cannot fit an ordinary mobile payload.");
    }
    private static void ValidateDirection(MovementDirection direction)
    {
        if (direction is not MovementDirection.ClientToServer and not MovementDirection.ServerToClient)
            throw new ArgumentOutOfRangeException(nameof(direction));
    }
    private static void ValidateOpcodeDirection(ushort opcode, MovementDirection direction)
    {
        bool both = opcode is >= 47 and <= 53;
        bool c2s = opcode is 7 or 54 or 57;
        bool s2c = opcode is 6 or 56 or 63 or 64 or >= 215 and <= 221;
        if (!both && !(direction == MovementDirection.ClientToServer ? c2s : s2c))
            throw new ProtocolException("Opcode is not in the closed movement schema for this direction.");
    }
}
