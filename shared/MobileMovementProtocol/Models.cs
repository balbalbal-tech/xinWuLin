using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.MobileMovementProtocol;

public enum MovementDirection { ClientToServer, ServerToClient }

/// <summary>Remaining points start at CurrentPathIndex, not at absolute index zero.</summary>
public sealed record PlayerNavPath(Vector3f Target, float KeepDistance, uint CurrentPathIndex,
    IReadOnlyList<Vector3f> RemainingPoints);

public sealed record NetworkTransformData(Vector3f PositionS, Vector3f Position,
    Vector3f RotationEuler, float Speed, float SpeedY, int State, int SubState,
    bool EnterStateInner, bool IsSwimming, IReadOnlyList<Vector3f> Path);

public readonly record struct NetworkPositionData(Vector3f PositionS, Vector3f Position, float AngleYDegrees);
public readonly record struct MovementProofFragment(Vector3f Position, Vector3f Direction, float CostTimeSeconds);

public abstract record MovementMessage;
// Nullable Guid denotes the direction-specific identity prefix, not an optional wire field.
public sealed record PlayerPathStart(ObjGuid? ObjectGuid, uint SpeedSyncInst, Vector3f Position,
    Vector3f Direction, PlayerNavPath Path) : MovementMessage;
public sealed record PlayerPathSync(ObjGuid? ObjectGuid, uint SpeedSyncInst, Vector3f Position,
    Vector3f Direction, uint CurrentPathIndex) : MovementMessage;
// KeepServerMoving is present only C2S; S2C must use null.
public sealed record PlayerPathStop(ObjGuid? ObjectGuid, uint SpeedSyncInst, Vector3f Position,
    Vector3f Direction, bool? KeepServerMoving) : MovementMessage;
public sealed record PlayerFlyState(ObjGuid? ObjectGuid, int State, int SubState) : MovementMessage;
public sealed record PlayerTurn(ObjGuid? ObjectGuid, uint SpeedSyncInst, float AngleYDegrees) : MovementMessage;
public sealed record PlayerManualSync(ObjGuid? ObjectGuid, uint SpeedSyncInst,
    NetworkTransformData Transform, bool EnterStateOuter) : MovementMessage;
public sealed record PlayerManualStop(ObjGuid? ObjectGuid, uint SpeedSyncInst,
    NetworkPositionData Position, bool EnterStateOuter) : MovementMessage;
public sealed record MovementProof(float TotalCostTimeSeconds, float RealMoveSpeed,
    uint SpeedSyncInst, IReadOnlyList<MovementProofFragment> Fragments) : MovementMessage;
public sealed record OwnerSpeedSync(uint SpeedSyncInst, uint AckKey, float RealMoveSpeed) : MovementMessage;
public sealed record OwnerSpeedAck(uint SpeedSyncInst, uint AckKey) : MovementMessage;
public sealed record MovementClockInit(ulong ServerSystemTimeMilliseconds) : MovementMessage;
public sealed record MovementClockReport(float FrameDeltaSeconds, float SurplusSeconds,
    ulong AdjustedServerTimeMilliseconds) : MovementMessage;
public sealed record ObjectFace(ObjGuid ObjectGuid, Vector3f Direction) : MovementMessage;
public sealed record ObjectRelocate(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction) : MovementMessage;
public sealed record UnitPathStart(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction,
    Vector3f FacePosition, PlayerNavPath Path) : MovementMessage;
public sealed record UnitPathSync(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction,
    uint CurrentPathIndex) : MovementMessage;
public sealed record UnitPathStop(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction) : MovementMessage;
public abstract record UnitPathChange(ObjGuid ObjectGuid) : MovementMessage;
public sealed record UnitKeepDistanceChange(ObjGuid ObjectGuid, float KeepDistance) : UnitPathChange(ObjectGuid);
public sealed record UnitFacePositionChange(ObjGuid ObjectGuid, Vector3f FacePosition) : UnitPathChange(ObjectGuid);
public sealed record UnitTurnStart(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction,
    Vector3f TargetDirection) : MovementMessage;
public sealed record UnitTurnSync(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction) : MovementMessage;
public sealed record UnitTurnStop(ObjGuid ObjectGuid, Vector3f Position, Vector3f Direction) : MovementMessage;
