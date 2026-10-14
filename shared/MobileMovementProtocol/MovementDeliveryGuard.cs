using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.MobileMovementProtocol;

public enum MovementObjectKind { Locatable, Unit, Player }
public enum MovementDeliveryProfile { SourceConsumerCompatibility, FirstNavigationObserverOnly }
public readonly record struct InstalledPathWindow(uint FirstIndex, uint PointCount)
{
    // The source advances a uint index and evaluates 1 + index. Keep the exclusive
    // end inside uint so the highest delivered index is at most uint.MaxValue - 1.
    public bool IsConsumerSafe => PointCount > 0 && PointCount <= int.MaxValue &&
        (ulong)FirstIndex + PointCount <= uint.MaxValue;
    public bool Contains(uint index) => IsConsumerSafe && index >= FirstIndex &&
        (ulong)index - FirstIndex < PointCount;
}
public sealed record ClientDispatchContext(ObjGuid ObjectGuid, ObjGuid HeroGuid,
    MovementObjectKind Kind, bool ObjectExists, bool HasRemotePlayerComponent,
    InstalledPathWindow? InstalledPath = null);
public sealed record DispatchDecision(bool IsAccepted, string Code, string Detail);

/// <summary>
/// Non-mutating consumer safety assessment. It does not establish an AOI recipient,
/// acknowledge client input, validate GS timing, or turn relocation into correction.
/// Call after successful S2C Decode. No packet is sent by this class.
/// </summary>
public static class MovementDeliveryGuard
{
    public static DispatchDecision Assess(MovementMessage message, ClientDispatchContext context,
        MovementDeliveryProfile profile = MovementDeliveryProfile.FirstNavigationObserverOnly)
    {
        ArgumentNullException.ThrowIfNull(message); ArgumentNullException.ThrowIfNull(context);
        if (profile is not MovementDeliveryProfile.SourceConsumerCompatibility and not MovementDeliveryProfile.FirstNavigationObserverOnly)
            throw new ArgumentOutOfRangeException(nameof(profile));
        if (context.Kind is not MovementObjectKind.Locatable and not MovementObjectKind.Unit and not MovementObjectKind.Player)
            return Reject("invalid-object-kind", "A resolved object kind must be a supported enum value.");
        ObjGuid? target = GetObjectGuid(message);
        if (!target.HasValue)
            return Reject("not-object-delivery", "This assessment applies only to object-targeted S2C movement messages.");
        if (!context.ObjectExists)
            return Reject("object-missing", "The original consumer looks up an existing object; movement does not create one.");
        if (target.Value != context.ObjectGuid)
            return Reject("identity-mismatch", "The complete 64-bit object GUID must match the resolved object.");
        bool owner = context.ObjectGuid == context.HeroGuid;
        bool playerMessage = message is PlayerPathStart or PlayerPathSync or PlayerPathStop or
            PlayerFlyState or PlayerTurn or PlayerManualSync or PlayerManualStop;
        if (playerMessage && context.Kind != MovementObjectKind.Player)
            return Reject("player-required", "A Creature/Unit cannot stand in for a real player consumer.");
        bool unitMessage = message is UnitPathStart or UnitPathSync or UnitPathStop or UnitPathChange or
            UnitTurnStart or UnitTurnSync or UnitTurnStop;
        if (unitMessage && context.Kind == MovementObjectKind.Locatable)
            return Reject("unit-required", "The source handler requires a Unit component.");
        if (message is PlayerFlyState or PlayerManualSync or PlayerManualStop)
        {
            if (owner || !context.HasRemotePlayerComponent)
                return Reject("remote-player-required", "The source configures RemotePlayer only on non-Hero players.");
        }
        if (profile == MovementDeliveryProfile.FirstNavigationObserverOnly)
        {
            if (message is not PlayerPathStart and not PlayerPathSync and not PlayerPathStop)
                return Reject("outside-first-navigation-slice", "This profile is limited to observer 47/48/49.");
            if (context.ObjectGuid.TypeId != 11)
                return Reject("real-player-guid-required", "The initial real-player slice requires mobile TYPE_PLAYER (TID 11), not a Creature or AutoPlayer substitute.");
            if (owner)
                return Reject("owner-path-echo-excluded", "Explicit adapter choice: path echoes can replace or stop Hero's local path.");
        }
        switch (message)
        {
            case PlayerPathStart m when m.Path.RemainingPoints.Count == 0:
            case UnitPathStart { Path.RemainingPoints.Count: 0 }:
                return Reject("empty-path", "StartMove4Net indexes the installed path; zero points are unsafe for this consumer.");
            case PlayerPathStart m when !SafeStart(m.Path):
            case UnitPathStart unitStart when !SafeStart(unitStart.Path):
                return Reject("path-index-overflow", "The consumer's global uint path range must not reach or wrap uint.MaxValue.");
            case PlayerPathSync m when !HasIndex(context, m.CurrentPathIndex):
                return Reject("path-index-unavailable", "48 requires the server/observer path window, not an unrelated client index.");
            case UnitPathSync m when !HasIndex(context, m.CurrentPathIndex):
                return Reject("path-index-unavailable", "216 requires a valid index in the existing path window.");
        }
        return new DispatchDecision(true, "consumer-compatible", owner
            ? "The consumer exists; this does not prove an owner acknowledgement or race-free reconciliation contract."
            : "Compatible object consumer and required path context are present; send timing and AOI remain external.");
    }

    private static bool SafeStart(PlayerNavPath path) =>
        new InstalledPathWindow(path.CurrentPathIndex, (uint)path.RemainingPoints.Count).IsConsumerSafe;
    private static bool HasIndex(ClientDispatchContext c, uint index) => c.InstalledPath is { } p && p.Contains(index);
    private static DispatchDecision Reject(string code, string detail) => new(false, code, detail);
    private static ObjGuid? GetObjectGuid(MovementMessage message) => message switch
    {
        PlayerPathStart m => m.ObjectGuid, PlayerPathSync m => m.ObjectGuid, PlayerPathStop m => m.ObjectGuid,
        PlayerFlyState m => m.ObjectGuid, PlayerTurn m => m.ObjectGuid, PlayerManualSync m => m.ObjectGuid,
        PlayerManualStop m => m.ObjectGuid, ObjectFace m => m.ObjectGuid, ObjectRelocate m => m.ObjectGuid,
        UnitPathStart m => m.ObjectGuid, UnitPathSync m => m.ObjectGuid, UnitPathStop m => m.ObjectGuid,
        UnitPathChange m => m.ObjectGuid, UnitTurnStart m => m.ObjectGuid, UnitTurnSync m => m.ObjectGuid,
        UnitTurnStop m => m.ObjectGuid, _ => null
    };
}
