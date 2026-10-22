using System;
using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Original worlddb char_prototype1449. This adapter is limited to the existing
    // clear-segment predictor; it does not implement Unity AutoWay corner finding.
    // NEW Starter261 reuses the same finite 1m endpoint within its explicit Host2m contact gate.
    private const float MobileNpcKeepDistance = 1f;
    private const float MobileNpcArrivalTolerance = .4f;
    private sealed record MobileNpcApproach(MobileNpcSelection Selection, object Death,
        MobileRepeatedPathState Path, MobilePathOperation? Operation);
    private MobileNpcApproach? _mobileNpcApproach;
    private void CancelMobileNpcApproach() => _mobileNpcApproach = null;

    private bool MobileNpcApproachTargetCurrent(MobileNpcSelection selected, object death) =>
        MobileNpcSelectionCurrent(selected) && selected.Owner.Connection.Connected &&
        ReferenceEquals(selected.Entry.DeathIdentity, death) && !selected.Entry.Snapshot().Body.Unit.IsDead;

    private static double MobileNpcDistance(Vector3f a, Vector3f b)
    {
        double x = (double)a.X - b.X, z = (double)a.Z - b.Z;
        return Math.Sqrt(x * x + z * z);
    }
    private static Vector3f MobileNpcApproachEndpoint(Vector3f hero, Vector3f target)
    {
        double distance = MobileNpcDistance(hero, target);
        if (distance <= MobileNpcKeepDistance) return hero; // Includes exact zero; no normalization.
        double ratio = MobileNpcKeepDistance / distance;
        return new((float)(target.X + (hero.X - target.X) * ratio), 0,
            (float)(target.Z + (hero.Z - target.Z) * ratio));
    }
    private void BeginMobileNpcApproach(MobileNpcSelection selected)
    {
        CancelMobileNpcApproach();
        var death = selected.Entry.DeathIdentity;
        if (!MobileNpcApproachTargetCurrent(selected, death) || selected.Owner.RepeatedPath is not { CanClick: true } path) return;
        var hero = path.Motion.Position;
        var target = selected.Entry.Snapshot().Body.Locatable.Position;
        if (MobileNpcDistance(hero, target) <= MobileNpcKeepDistance)
        {
            // NEW near-click replacement: retire an existing walk via its normal49,
            // then use the same FIFO. Never interact while continuing the old walk.
            if (path.ActiveOperation is not null && !selected.Owner.RequestRepeatedStop()) return;
            _mobileNpcApproach = new(selected, death, path, path.ReachedOperation);
            ProcessMobileNpcApproach();
            return;
        }
        if (!selected.Owner.RequestRepeatedPath(MobileNpcApproachEndpoint(hero, target)))
        { GD.Print("MOBILE_NPC_APPROACH path_rejected guid=" + selected.Entry.Guid); return; }
        if ((path.ActiveOperation ?? path.ReachedOperation) is not { } operation) return;
        _mobileNpcApproach = new(selected, death, path, operation);
        ProcessMobileNpcApproach(); // Float rounding may produce a legitimate zero-length47/49.
    }
    private void ProcessMobileNpcApproach()
    {
        if (_mobileNpcApproach is not { } approach) return;
        var selected = approach.Selection;
        if (!MobileNpcApproachTargetCurrent(selected, approach.Death) ||
            !ReferenceEquals(selected.Owner.RepeatedPath, approach.Path) || approach.Path.IsRetired || selected.Owner.MovementWritesFailed)
        { CancelMobileNpcApproach(); return; }
        if (approach.Path.ActiveOperation is { } active)
        {
            if (!ReferenceEquals(active, approach.Operation)) CancelMobileNpcApproach();
            return;
        }
        if (!ReferenceEquals(approach.Path.ReachedOperation, approach.Operation))
        { CancelMobileNpcApproach(); return; }
        //49 is first queued behind all earlier movement writes. Wait for that
        // actual asynchronous write tail, not elapsed time or a fabricated ACK.
        if (!selected.Owner.MovementWritesCompleted) return;
        CancelMobileNpcApproach(); // One shot even when distance/state or RPC admission rejects.
        var current = selected.Entry.Snapshot().Body.Locatable.Position;
        if (MobileNpcDistance(approach.Path.Motion.Position, current) > MobileNpcKeepDistance + MobileNpcArrivalTolerance) return;
        RequestApproachedNpc(selected);
    }
    private void RequestApproachedNpc(MobileNpcSelection selected)
    {
        if(selected.Owner.IsTaskFlowNpc(selected.Entry))
        { if(selected.Owner.TrySelectTaskFlowNpc(selected.Entry))OpenMobileStarter261(selected); return; }
        if (selected.Entry.Guid == ObjGuid.Create(24849, 10))
        { if(selected.Owner.CanUseRootWeaponSupply)OpenMobileRootWeapons(selected);else if(selected.Owner.CanUseFemaleEquipment)OpenMobileFemaleEquipment(selected);else OpenMobileStarter261(selected); return; }
        bool sent = selected.Owner.TryRequestNpcMain(out _);
        ShowMobileNpcRequestFeedback(selected.Owner);
        GD.Print(sent ? "MOBILE_NPC_SELECTED request=241 uid=24860" : "MOBILE_NPC_SELECTED request_rejected_locally uid=24860");
    }
}
