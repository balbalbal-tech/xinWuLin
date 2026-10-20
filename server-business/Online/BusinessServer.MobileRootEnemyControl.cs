using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private sealed record RootEnemyControlOwner(Peer Peer,MobileSelection Scope,MobilePlayerSenderLease Lease,
        MobileOrdinaryMapEntry Npc,object Creation);
    private RootEnemyControlOwner? _rootEnemyControlOwner;
    private readonly MobileDamoControlWindow _rootEnemyControlWindow=new();
    private void RetireRootEnemyControl(RootEnemyControlOwner owner)
    {
        if(!ReferenceEquals(_rootEnemyControlOwner,owner))return;
        _rootEnemyControlWindow.Retire(owner.Creation);_rootEnemyControlOwner=null;
    }
    // Shared query with return-home: control is not a second movement owner.
    private bool IsRootEnemyControlPaused(MobileOrdinaryMapEntry npc)
    {
        if(_rootEnemyControlOwner is not{} held)return false;
        if(!_rootEnemyControlWindow.IsActive(held.Creation,_mobileAcceptedFrames)||held.Peer.IsClosing||
            !RootEnemyOwner(held.Peer,out var scope)||!ReferenceEquals(scope,held.Scope)||
            !ReferenceEquals(scope.PlayerConnection,held.Lease)||MobilePlayerIsDead(held.Peer)||
            !ReferenceEquals(KnownTumoTarget(scope,28732),held.Npc)||
            !ReferenceEquals(held.Npc.CreationIdentity,held.Creation))
        {RetireRootEnemyControl(held);return false;}
        var state=held.Npc.Creature.Capture();
        if(!state.Live||state.IsDead||state.ResourceState.Hp<=0||!ReferenceEquals(state.CreationIdentity,held.Creation))
        {RetireRootEnemyControl(held);return false;}
        return ReferenceEquals(npc,held.Npc)&&ReferenceEquals(npc.CreationIdentity,held.Creation);
    }
    private void ApplyRootEnemyControl(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root,int ordinal,MobileBladeRootImpactWitness hit)
    {
        // Called only after successful durable damage and actual same-life HP publication.
        if(cast.Definition.Followup is not {SourceSkillId:172,Level:1}||!MobileDamoControlContract.Eligible(root.SourceSkillId,ordinal,cast.Target.Subject.SourceNpcId,hit.Damage,hit.HpAfter)||
            !RootEnemyOwner(peer,out var current)||!ReferenceEquals(current,scope)||scope.PlayerConnection is not{} lease||
            !ReferenceEquals(KnownTumoTarget(scope,28732),cast.Target)||!ReferenceEquals(cast.Target.CreationIdentity,cast.TargetCreation))return;
        if(IsRootEnemyControlPaused(cast.Target))return; // Nonrefreshing, including another player's hit.
        if(!_rootEnemyControlWindow.TryStart(cast.TargetCreation,_mobileAcceptedFrames))return;
        _rootEnemyControlOwner=new(peer,scope,lease,cast.Target,cast.TargetCreation);
        try
        {
            PauseRootEnemyReturnHome(cast.Target); // Stop before the next Core movement step.
            if(_mobileRootEnemyEngagement is{} held&&ReferenceEquals(held.Npc,cast.Target)&&ReferenceEquals(held.NpcCreation,cast.TargetCreation))
                StopRootEnemyChase(held,held.ChasePlans>held.StoppedPlan);
        }
        catch{EnterMobileGlobalRecovery();throw;}
    }
}
