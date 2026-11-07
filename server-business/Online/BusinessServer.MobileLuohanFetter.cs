using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Internal test seam only. No option, environment variable or client request can set this.
    internal Func<byte[]>? SourcePrimaryFetterEntropyForTest;
    internal Func<byte[]>? LuohanFetterEntropyForTest {get;set;}
    private sealed record LuohanFetterOwner(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease,
        MobileOrdinaryMapEntry Npc,object Creation);
    private LuohanFetterOwner? _luohanFetterOwner;
    private readonly MobileLuohanFetterWindow _luohanFetterWindow=new();
    private void RetireLuohanFetter(LuohanFetterOwner owner)
    {
        if(!ReferenceEquals(_luohanFetterOwner,owner))return;
        _luohanFetterWindow.Retire(owner.Creation);_luohanFetterOwner=null;
    }
    // Separate from Damo's dispatch pause and Lieyang's speed owner: attacks remain legal.
    private bool IsRootEnemyFettered(MobileOrdinaryMapEntry npc)
    {
        if(_luohanFetterOwner is not{} held)return false;
        if(!_luohanFetterWindow.IsActive(held.Creation,_mobileAcceptedFrames)||held.Peer.IsClosing||
            !RootEnemyOwner(held.Peer,out var scope)||!ReferenceEquals(scope,held.Scope)||
            !ReferenceEquals(scope.PlayerConnection,held.Lease)||MobilePlayerIsDead(held.Peer)||
            !ReferenceEquals(KnownTumoTarget(scope,28732),held.Npc)||!held.Npc.Creature.RootEnemyChaseEnabled||
            !ReferenceEquals(held.Npc.CreationIdentity,held.Creation))
        {RetireLuohanFetter(held);return false;}
        var state=held.Npc.Creature.Capture();
        if(!state.Live||state.IsDead||state.ResourceState.Hp<=0||!ReferenceEquals(state.CreationIdentity,held.Creation))
        {RetireLuohanFetter(held);return false;}
        return ReferenceEquals(npc,held.Npc)&&ReferenceEquals(npc.CreationIdentity,held.Creation);
    }
    private void ApplyRootEnemyFetter(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root,int ordinal,MobileBladeRootImpactWitness hit)
    {
        if(cast.LuohanFetterProcessed)return;
        if(ordinal!=1)return;
        cast.LuohanFetterProcessed=true; // One process cast cannot reapply after expiry.
        // Existing caller is after durable impact, same-life HP apply and hurt publication.
        // Legacy casts have no plan. Cold loading may preserve a new plan, but never recreates the live cast/window.
        bool sourcePrimary=root.SourcePrimaryFetterPlan is not null;
        if((root.LuohanFetterPlan is not{Version:2}&&!sourcePrimary)||!peer.BladeRootEnemyChaseAccepted||!cast.Target.Creature.RootEnemyChaseEnabled||
            !(sourcePrimary?MobileSourcePrimaryFetterContract.Eligible(root.SourceSkillId,root.SkillLevel,ordinal,cast.Target.Subject.SourceNpcId,hit.Damage,hit.HpAfter):MobileLuohanFetterContract.Eligible(root.SourceSkillId,root.SkillLevel,ordinal,cast.Target.Subject.SourceNpcId,hit.Damage,hit.HpAfter)))return;
        MobileLuohanFetterStorePolicy.ValidateCast(root,scope.Character);
        int draw=sourcePrimary?root.SourcePrimaryFetterPlan!.Roll:root.LuohanFetterPlan!.Roll!.Value;
        int probability=sourcePrimary?MobileSourcePrimaryFetterContract.Probability(root.SourceSkillId!.Value):25;
        if(draw>=probability||
            !RootEnemyOwner(peer,out var current)||!ReferenceEquals(current,scope)||scope.PlayerConnection is not{} lease||
            !ReferenceEquals(KnownTumoTarget(scope,28732),cast.Target)||!ReferenceEquals(cast.Target.CreationIdentity,cast.TargetCreation))return;
        if(IsRootEnemyFettered(cast.Target)||!_luohanFetterWindow.TryStart(cast.TargetCreation,_mobileAcceptedFrames))return;
        _luohanFetterOwner=new(peer,scope,lease,cast.Target,cast.TargetCreation);
        try
        {
            PauseRootEnemyReturnHome(cast.Target);
            if(_mobileRootEnemyEngagement is{} held&&ReferenceEquals(held.Npc,cast.Target)&&ReferenceEquals(held.NpcCreation,cast.TargetCreation))
                StopRootEnemyChase(held,held.ChasePlans>held.StoppedPlan);
            else
            {
                var creature=cast.Target.Creature;
                var stop=creature.StopRootEnemyChase(cast.TargetCreation,creature.Capture().Revision);
                if(stop is not null)PublishMobileRootEnemyChaseWalk(stop);
            }
        }
        catch{RetireLuohanFetter(_luohanFetterOwner!);EnterMobileGlobalRecovery();throw;}
    }
}
