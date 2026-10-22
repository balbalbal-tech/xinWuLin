namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW local UX only. These states describe the existing predictor, not server
// transfer acknowledgments, original client behavior, or persistent travel intent.
public enum MobilePortalWalkStatus { Ready, Walking, Arrived, Cancelled, Interrupted, Rejected, Unavailable, Unsupported }

public sealed record MobilePortalWalkView(MobilePortalWalkStatus Status, MobilePathOperation? Operation = null)
{
    public bool CanStart => Status is not (MobilePortalWalkStatus.Walking or MobilePortalWalkStatus.Unavailable or MobilePortalWalkStatus.Unsupported);
    public string ActionText => Status switch
    {
        MobilePortalWalkStatus.Walking => "正在步行至本图门户",
        MobilePortalWalkStatus.Unavailable => "当前状态不可步行",
        MobilePortalWalkStatus.Unsupported => "门户步行暂不可用",
        MobilePortalWalkStatus.Ready => "步行至本图门户",
        _ => "重新步行至本图门户"
    };
    public string Description => "门户步行状态（NEW）：" + (Status switch
    {
        MobilePortalWalkStatus.Ready => "尚未开始。只有明确点击才会寻路。",
        MobilePortalWalkStatus.Unsupported => "此会话暂不支持自动步行至门户。",
        MobilePortalWalkStatus.Walking => "本次门户路线进行中（本机预测）；可取消，或关闭说明后点击地面改向。",
        MobilePortalWalkStatus.Arrived => "本机已走到门户；转图仍由服务器校验，不代表转图成功，也不会自动继续。",
        MobilePortalWalkStatus.Cancelled => "本次门户步行已取消。需要继续时请明确重试。",
        MobilePortalWalkStatus.Interrupted => "本次门户路线已停止或被新移动替换；不会自动恢复，也不会取消新路线。",
        MobilePortalWalkStatus.Rejected => "未开始：路线或状态不可用。可重试；不会直线穿越或瞬移。",
        _ => "当前角色或地图状态不可用；不会提交移动。"
    });
}

/// <summary>
/// Observes one exact existing operation. Cancellation requires the operation
/// the user saw, as well as the live facade/map/path identities. No callbacks,
/// route advancement, transfer packets, retry timer or automatic continuation.
/// All calls remain synchronous on the existing movement-owning UI thread.
/// </summary>
public sealed class MobilePortalWalkControl
{
    private sealed record Attempt(MobileBootstrapClient Owner, MobileMapPresentation Map,
        MobileRepeatedPathState Path, MobilePathOperation Operation);
    private Attempt? _attempt;
    private MobileBootstrapClient? _rejectedOwner;
    private MobileMapPresentation? _rejectedMap;
    private bool _cancelled;

    private static bool Current(MobileBootstrapClient? owner, MobileMapPresentation map) =>
        owner is { MovementWritesFailed: false, RepeatedPath: { IsRetired: false, CanClick: true } } &&
        owner.ReadMapTravelGuide() is { CrossMapNegotiated: true, Portal: not null } guide && guide.Map == map;

    public MobilePortalWalkView Read(MobileBootstrapClient? owner, MobileMapPresentation map)
    {
        if (!Current(owner, map)) return new(MobilePortalWalkStatus.Unavailable);
        if (!owner!.MultiCornerPathAccepted) return new(MobilePortalWalkStatus.Unsupported);
        var attempt = _attempt;
        bool same = attempt is not null && ReferenceEquals(owner, attempt.Owner) && map == attempt.Map &&
            ReferenceEquals(owner!.RepeatedPath, attempt.Path);
        if (same && ReferenceEquals(attempt!.Path.ActiveOperation, attempt.Operation))
            return new(MobilePortalWalkStatus.Walking, attempt.Operation);
        if (ReferenceEquals(owner, _rejectedOwner) && map == _rejectedMap)
            return new(MobilePortalWalkStatus.Rejected);
        if (!same) return new(MobilePortalWalkStatus.Ready);
        if (_cancelled) return new(MobilePortalWalkStatus.Cancelled);
        return new(ReferenceEquals(attempt!.Path.ReachedOperation, attempt.Operation)
            ? MobilePortalWalkStatus.Arrived : MobilePortalWalkStatus.Interrupted);
    }

    public bool TryStart(MobileBootstrapClient owner, MobileMapPresentation map)
    {
        // A repeated start event while this exact route still owns movement is
        // idempotent. It must not replace the operation or queue another47.
        var status = Read(owner, map).Status;
        if (status == MobilePortalWalkStatus.Walking) return true;
        if (status == MobilePortalWalkStatus.Unsupported) return false;
        if (!Current(owner, map) || !owner.RequestWalkToCurrentPortal(map))
        { _rejectedOwner = owner; _rejectedMap = map; return false; }
        var path = owner.RepeatedPath!;
        // RequestWalkToCurrentPortal synchronously installs this operation;
        // zero-length routes synchronously complete and expose ReachedOperation.
        var operation = path.ActiveOperation ?? path.ReachedOperation;
        if (operation is null) return false;
        _attempt = new(owner, map, path, operation); _cancelled = false;
        _rejectedOwner = null; _rejectedMap = null;
        return true;
    }

    public bool TryCancel(MobileBootstrapClient owner, MobileMapPresentation map, MobilePathOperation expectedOperation)
    {
        var current = Read(owner, map);
        if (current.Status != MobilePortalWalkStatus.Walking ||
            !ReferenceEquals(current.Operation, expectedOperation)) return false;
        // No await or user callback between the exact ownership check and the
        // existing stop transaction. A replacement ground/NPC route is untouched.
        if (!owner.RequestRepeatedStop()) return false;
        _cancelled = true; return true;
    }
}
