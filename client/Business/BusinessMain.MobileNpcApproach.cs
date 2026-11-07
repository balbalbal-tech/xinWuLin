using System;
using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // Original worlddb char_prototype1449. This adapter is limited to the existing
    // clear-segment predictor; it does not implement Unity AutoWay corner finding.
    // Legacy approaches retain the finite 1m goal. TaskFlow reserves space inside
    // its unchanged final business contact gate; the Host2m check is only an outer gate.
    private const float MobileNpcKeepDistance = 1f;
    // NEW finite TaskFlow approach reserve, inside the unchanged 1m business contact gate.
    // This is only a navigation goal, never an authority proof or radius relaxation.
    private static float MobileTaskApproachDistance(int version, bool sourceWorld, bool taskNpc) =>
        version == MobileTaskFlowContract.Version && !sourceWorld && taskNpc ? .5f : MobileNpcKeepDistance;
    private static float MobileNpcDistanceFor(MobileNpcSelection selected) =>
        MobileTaskApproachDistance(selected.Owner.AcceptedTaskFlowVersion, selected.Owner.EnableSourceWorld,
            selected.Owner.IsTaskFlowNpc(selected.Entry));
    private const float MobileNpcArrivalTolerance = .4f;
    private sealed record MobileNpcApproach(MobileNpcSelection Selection, object Death,
        MobileRepeatedPathState Path, MobilePathOperation? Operation, bool OwnerMotion=false, object? OwnerGoal=null, ulong OwnerStartedAt=0);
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
        => MobileNpcEndpointAtDistance(hero, target, MobileNpcKeepDistance);
    private static Vector3f MobileNpcEndpointAtDistance(Vector3f hero, Vector3f target, float keepDistance)
    {
        double distance = MobileNpcDistance(hero, target);
        if (distance <= keepDistance) return hero; // Includes exact zero; no normalization.
        double ratio = keepDistance / distance;
        return new((float)(target.X + (hero.X - target.X) * ratio), 0,
            (float)(target.Z + (hero.Z - target.Z) * ratio));
    }
    private void BeginMobileNpcApproach(MobileNpcSelection selected)
    {
        CancelMobileNpcApproach();
        var death = selected.Entry.DeathIdentity;
        if (!MobileNpcApproachTargetCurrent(selected, death)) return;
        if (selected.Owner.RepeatedPath is not { CanClick: true } path)
        {
            if (MobileFixedNpcTargetCurrent(selected.Owner,selected.Entry))
                _ui.SetAdventureNotice("已选中固定NPC；当前无法自动靠近，交互尚未接入。", prominent:true);
            return;
        }
        var hero = path.Motion.Position;
        var target = selected.Entry.Snapshot().Body.Locatable.Position;
        if (path.SourceOwnerMotionEnabled)
        {
            if (MobileNpcDistance(hero,target) <= MobileNpcKeepDistance)
            {
                // Stop even if prediction already cleared ActiveOperation: the
                // current owner command may still be awaiting its authority ACK.
                if (!path.SourceOwnerGoalEnded && !selected.Owner.RequestRepeatedStop()) return;
                // A discarded pending goal is not a completed goal. Re-clicking
                // from its authoritative endpoint needs its own zero-length command.
                if (path.SourceOwnerGoalEnded && !path.SourceOwnerGoalSettled && !selected.Owner.RequestRepeatedPath(hero)) return;
            }
            else if (!selected.Owner.RequestRepeatedPath(MobileNpcApproachEndpoint(hero,target))) return;
            _mobileNpcApproach = new(selected,death,path,null,true,path.SourceOwnerGoalIdentity,Time.GetTicksMsec());
            ProcessMobileNpcApproach();
            return;
        }
        float keepDistance = MobileNpcDistanceFor(selected);
        if (MobileNpcDistance(hero, target) <= keepDistance)
        {
            // NEW near-click replacement: retire an existing walk via its normal49,
            // then use the same FIFO. Never interact while continuing the old walk.
            if (path.ActiveOperation is not null && !selected.Owner.RequestRepeatedStop()) return;
            _mobileNpcApproach = new(selected, death, path, path.ReachedOperation);
            ProcessMobileNpcApproach();
            return;
        }
        if (!selected.Owner.RequestRepeatedPath(MobileNpcEndpointAtDistance(hero, target, keepDistance)))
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
        if (approach.OwnerMotion)
        {
            if (!approach.Path.SourceOwnerMotionEnabled || !ReferenceEquals(approach.Path.SourceOwnerGoalIdentity,approach.OwnerGoal))
            { CancelMobileNpcApproach(); return; }
            // NEW bounded callback lifetime only. Never stop a newer goal or fail
            // the session when an authority terminal has not arrived.
            if (unchecked(Time.GetTicksMsec()-approach.OwnerStartedAt) >= 30000UL)
            {
                CancelMobileNpcApproach();
                if (MobileFixedNpcTargetCurrent(selected.Owner,selected.Entry))
                    _ui.SetAdventureNotice("靠近等待超时，请重新点选；未发送交互请求。", prominent:true);
                return;
            }
            if (!approach.Path.SourceOwnerGoalEnded) return;
            if (!approach.Path.SourceOwnerGoalSettled)
            {
                CancelMobileNpcApproach();
                if (MobileFixedNpcTargetCurrent(selected.Owner,selected.Entry))
                    _ui.SetAdventureNotice("本次靠近未获得对应的权威完成，请重新点选；未发送交互请求。", prominent:true);
                return;
            }
        }
        else
        {
            if (approach.Path.ActiveOperation is { } active)
            {
                if (!ReferenceEquals(active, approach.Operation)) CancelMobileNpcApproach();
                return;
            }
            if (!ReferenceEquals(approach.Path.ReachedOperation, approach.Operation))
            { CancelMobileNpcApproach(); return; }
        }
        // Legacy49 or scoped owner2974 is queued behind prior movement writes.
        // Owner mode additionally required its matching terminal above; a writer
        // completion or local predicted ReachedOperation is never that authority ACK.
        if (!selected.Owner.MovementWritesCompleted) return;
        CancelMobileNpcApproach(); // One shot even when distance/state or RPC admission rejects.
        var current = selected.Entry.Snapshot().Body.Locatable.Position;
        if (MobileNpcDistance(approach.Path.Motion.Position, current) > MobileNpcDistanceFor(selected) + MobileNpcArrivalTolerance) return;
        RequestApproachedNpc(selected);
    }
    private void RequestApproachedNpc(MobileNpcSelection selected)
    {
        // Never let dynamic source display records enter legacy task/dialogue routes.
        if (SourceNpcPresentation.BlocksLegacyInteraction(selected.Scope.FindSourcePresentation(selected.Entry.Guid))) return;
        if (!MobileNpcSelectionCurrent(selected)) return;
        if (selected.Scope.FindSourcePresentation(selected.Entry.Guid) is SourceFixedPresentation)
        {
            // The NEW exact-source task capability is checked before readonly
            // preview. It never aliases this root to a fixture UID or no-target RPC.
            if(selected.Owner.IsFixedTaskNpc(selected.Entry)&&selected.Owner.TrySelectTaskFlowNpc(selected.Entry))
            { OpenMobileStarter261(selected); return; }
            // Missing or refused negotiation leaves the old readonly path intact.
            if (MobileFixedNpcTargetCurrent(selected.Owner,selected.Entry))
            {
                if(selected.Owner.TryOpenFixedShopPreview(selected.Entry)||selected.Owner.TryOpenFixedTextPreview(selected.Entry))
                    _ui.SetAdventureNotice("正在读取 GS 来源只读预览；任务、回调和交易未启用。",prominent:true);
                else _ui.SetAdventureNotice("已靠近固定NPC；当前没有已协商的只读预览能力，未发送旧对话请求。", prominent:true);
            }
            return;
        }
        if(selected.Owner.IsTaskFlowNpc(selected.Entry))
        { if(selected.Owner.TrySelectTaskFlowNpc(selected.Entry))OpenMobileStarter261(selected); return; }
        if (selected.Entry.Guid == ObjGuid.Create(24849, 10))
        { if(selected.Owner.CanUseRootWeaponSupply)OpenMobileRootWeapons(selected);else if(selected.Owner.CanUseFemaleEquipment)OpenMobileFemaleEquipment(selected);else OpenMobileStarter261(selected); return; }
        bool sent = selected.Owner.TryRequestNpcMain(out _);
        ShowMobileNpcRequestFeedback(selected.Owner);
        GD.Print(sent ? "MOBILE_NPC_SELECTED request=241 uid=24860" : "MOBILE_NPC_SELECTED request_rejected_locally uid=24860");
    }
}
