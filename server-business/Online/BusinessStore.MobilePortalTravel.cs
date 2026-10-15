using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
    internal (OnlineState Proposal,Action Publish,string Before) PrepareMobilePortal(uint id,MobileMapDefinition target,MetricPoint arrival)
    {
        if(!target.AllowsPortalTravel||!MobileMetricStorePolicy.PortalBinding(State,id))throw new InvalidOperationException("portal_save_domain");
        var before=PreparedWholeTransition.Fingerprint(State);var next=CloneMetricState();
        var old=next.MobileMetricRecords[id];
        var record=old with{WorldPolicy=target.WorldPolicy,Scene=target.SceneIdentity,PolicySha256=NewMobileMetricProfile.HashFor(target,true),Revision=checked(old.Revision+1),
            XBits=MobileMetricStorePolicy.Bits(arrival.X),ZBits=MobileMetricStorePolicy.Bits(arrival.Z),FacingXBits=MobileMetricStorePolicy.Bits(-1),FacingZBits=MobileMetricStorePolicy.Bits(0)};
        next.MobileMetricRecords[id]=record;var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
        p.Position=MobileMetricStorePolicy.Mirror(arrival,target);p.MovementProfileId=target.WorldPolicy;p.Revision=checked(p.Revision+1);
        a.Map=p.Position.Map;a.X=p.Position.ScriptX;a.Y=p.Position.ScriptY;a.Revision=checked(a.Revision+1);
        var live=State.AdventurePlayers[id];var actor=State.Gameplay.Actors[id];
        void Publish(){live.Position=p.Position;live.MovementProfileId=p.MovementProfileId;live.Revision=p.Revision;
            actor.Map=a.Map;actor.X=a.X;actor.Y=a.Y;actor.Revision=a.Revision;State.MobileMetricRecords[id]=record;}
        return(next,Publish,before);
    }
}
