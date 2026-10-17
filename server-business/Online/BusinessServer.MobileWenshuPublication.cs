using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private void PublishMobileWenshuImpacts(Peer peer,PracticeCastContext context,MobileWenshuMissileKey missile,
        long frame,int priorImpacts,IReadOnlyList<MobilePracticeImpactReceipt> impacts,int rootSkill)
    {
        if(impacts.Count==0)return;
        if(!MobileMissileCapability(peer,rootSkill)||peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
            !ReferenceEquals(context.Scope,scope)||!ReferenceEquals(context.Lease,lease)||!ReferenceEquals(ValidateMobilePlayerSender(lease),peer)||impacts.Count>(rootSkill is 38 or 41?9:29))
            throw new InvalidOperationException("mobile_wenshu_impact_publication_owner");
        var items=new List<OrdinaryCombatMissileImpact>();
        foreach(var impact in impacts)
        {
            var target=_mobileOrdinaryMaps?.FindSource(impact.TargetBefore.TargetUid)??throw new InvalidOperationException("mobile_wenshu_impact_target_missing");
            var snap=target.Creature.Capture();
            if(!scope.OrdinaryEntries.Contains(target)||!scope.Knows(snap.Guid.Uid,target.CreationIdentity)||
                PracticeCreation(target.CreationIdentity)!=impact.TargetBefore.CreationGeneration||!snap.Live||snap.ResourceState.Hp!=impact.HpAfter)
                throw new InvalidOperationException("mobile_wenshu_impact_target_changed");
            items.Add(new(missile.AllocationGeneration,frame,checked(priorImpacts+items.Count+1L),snap.Guid.Uid,
                impact.TargetBefore.CreationGeneration,impact.Damage,impact.HpAfter,impact.Trace.Outcome=="hit"?2:1));
        }
        var view=MobilePracticeView(peer);
        var authorization=new OrdinaryCombatMissileImpactBatch(context.Serial,context.Instance,view.Generation,view.MovementSession,MobileMissileDisplay(rootSkill),items);
        Send(peer,OrdinaryCombatOp.Changed,view with{MissileImpacts=authorization});
        foreach(var item in items)
            SendMobile(peer,MobileWorldCodec.EncodeUnitHurt(new(ObjGuid.Create(item.TargetUid,10),scope.Hero,item.AttackResult,item.Damage,item.FinalHp,MobileMissileDisplay(rootSkill))));
    }
}
