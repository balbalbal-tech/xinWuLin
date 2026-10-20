using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal (OnlineState Proposal,Action Publish,string Before) PrepareMobilePortal(uint id,MobileMapDefinition target,MetricPoint arrival,long now)
    {
        if(!target.AllowsPortalTravel||!MobileMetricStorePolicy.PortalBinding(State,id))throw new InvalidOperationException("portal_save_domain");
        var before=PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();
        // End the exact persisted root before changing its map binding. The portal
        // already owns the whole-save boundary: a separate cancellation commit
        // here would either nest that transaction or survive a failed transfer.
        bool endedCast=false;
        if(next.MobileTumoCasts?.GetValueOrDefault(id)?.Casts.LastOrDefault() is{Status:"pending"} root)
        {
            long endTime=Math.Max(now,root.AcceptedMs);
            endTime=Math.Max(endTime,root.RootImpact?.ResolvedMs??0);
            endTime=Math.Max(endTime,root.FollowupImpact?.ResolvedMs??0);
            endTime=Math.Max(endTime,MobileBladeRootCombatPolicy.Impacts(root).Select(i=>i.ResolvedMs).DefaultIfEmpty(0).Max());
            endTime=Math.Max(endTime,root.OrdinaryMissile?.ActivatedMs??0);
            endTime=Math.Max(endTime,root.OrdinaryMissile?.RetiredMs??0);
            MobileTumoDemoPolicy.StageEnd(next,id,root.Sequence,endTime,true,"accepted_portal_departure");
            endedCast=true;
        }
        var old=next.MobileMetricRecords[id];
        var record=old with{WorldPolicy=target.WorldPolicy,Scene=target.SceneIdentity,PolicySha256=NewMobileMetricProfile.HashFor(target,true),Revision=checked(old.Revision+1),
            XBits=MobileMetricStorePolicy.Bits(arrival.X),ZBits=MobileMetricStorePolicy.Bits(arrival.Z),FacingXBits=MobileMetricStorePolicy.Bits(-1),FacingZBits=MobileMetricStorePolicy.Bits(0)};
        next.MobileMetricRecords[id]=record;var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        p.Position=MobileMetricStorePolicy.Mirror(arrival,target);p.MovementProfileId=target.WorldPolicy;p.Revision=checked(p.Revision+1);
        a.Map=p.Position.Map;a.X=p.Position.ScriptX;a.Y=p.Position.ScriptY;a.Revision=checked(a.Revision+1);
        var live=State.AdventurePlayers[id];var actor=State.Gameplay.Actors[id];
        void Publish(){live.Position=p.Position;live.MovementProfileId=p.MovementProfileId;live.Revision=p.Revision;
            actor.Map=a.Map;actor.X=a.X;actor.Y=a.Y;actor.Revision=a.Revision;State.MobileMetricRecords[id]=record;
            // Publish exactly the proposal persisted with the destination map;
            // retain impact/missile receipts, mana and cooldowns without replay.
            if(endedCast)State.MobileTumoCasts=next.MobileTumoCasts;}
        return(next,Publish,before);
    }
}
