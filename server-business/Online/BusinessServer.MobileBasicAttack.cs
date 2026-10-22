using System.Text.Json;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private bool MobileCombatBasicAttackEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatBasicAttack==true;
    private bool MobileBasicFor(Peer peer)=>MobileCombatBasicAttackEnabled&&peer.CombatBasicAttackAccepted;
    private sealed record MobileBasicContext(PracticeCastContext Owner,MobileSpellStage Stage,long MissileIdentity,bool CastPublished);
    private readonly Dictionary<uint,MobileBasicContext> _mobileBasicCasts=[];
    private long _mobileBasicMissileIdentity;
    private readonly Dictionary<long,(object Scope,string Status)> _mobileBasicAvailability=[];
    private void RememberMobileBasicAvailability(Peer peer)
    {if(MobileBasicFor(peer)&&peer.MobileWorld is {Ready:true,SpeedReady:true} scope)_mobileBasicAvailability[peer.Id]=(scope,MobileBasicView(peer).Status);}
    private void PublishMobileBasicAvailability()
    {
        foreach(var peer in _peers.Values.ToArray())
        {
            if(peer.IsClosing||!MobileBasicFor(peer)||peer.MobileWorld is not {Ready:true,SpeedReady:true} scope)continue;
            string status=MobileBasicView(peer).Status;
            if(!_mobileBasicAvailability.TryGetValue(peer.Id,out var held)||!ReferenceEquals(held.Scope,scope)||held.Status!=status)
            {_mobileBasicAvailability[peer.Id]=(scope,status);PracticeChanged(peer);}
        }
    }
    private string? MobileBasicAdmission(Peer peer,bool mutation)
    {
        if(!MobileBasicFor(peer)||peer.Character is not uint id||!_store.State.AdventurePlayers.TryGetValue(id,out var player))return "basic_owner_required";
        var denied=MobileManualGrowthAdmission(peer,new(id,player.CharacterGeneration,peer.Account!,peer.Id),mutation);
        if(denied is not null)return denied;
        try{MobileBasicAttackPolicy.RequireOwner(_store.State,id,player.CharacterGeneration);}
        catch(InvalidDataException){return "basic_owner_domain";}
        if(_store.State.MobileMetricRecords[id].BasicAttack is {} history&&MobileBasicAttackPolicy.RequireDomain(history)!=MobileGsNpcHealthDomain)return "basic_health_history_domain_mismatch_fresh_profile_required";
        if(_store.State.NpcLifecycleDomain!=MobileGsNpcLifecycleDomain||_store.State.MobileMetricRecords[id].BasicAttack is {} lifeHistory&&lifeHistory.NpcLifecycleDomain!=MobileGsNpcLifecycleDomain)return "basic_lifecycle_history_domain_mismatch_fresh_profile_required";
        if(!mutation)return null; // Still requires the actual ready scope/lease; permits cancellation after death/movement.
        if(peer.MobileWorld?.Instance.MapId!=8)return "basic_map8_required";
        if(MobilePlayerIsDead(peer))return "basic_dead";
        if(MobileEquipmentExchangePolicy.CurrentWeapon(_store.State,id) is not null)return "basic_weapon_equipped";
        if(_store.State.MobileMetricRecords[id].PracticeSkill?.Casts.LastOrDefault() is {Status:"pending"})return "basic_skill_pending";
        return null;
    }
    private OrdinaryBasicAttackState MobileBasicView(Peer peer)
    {
        uint id=peer.Character!.Value;var m=_store.State.MobileMetricRecords[id];var v=m.BasicAttack;var last=v?.Casts.LastOrDefault();
        string status=last is {Status:"pending"}?"pending":MobilePlayerIsDead(peer)?"dead":
            _store.State.AdventurePlayers[id].AppearanceId!=1011?"appearance_unsupported":
            MobileEquipmentExchangePolicy.CurrentWeapon(_store.State,id) is not null?"weapon_equipped":
            m.PracticeSkill?.Casts.LastOrDefault() is {Status:"pending"}?"skill_pending":
            (v?.Casts.Count??0)>=MobileBasicAttackPolicy.MaximumCasts||MobileBasicAdmission(peer,true) is not null?"not_ready":"ready";
        return new(){PolicyId=MobileGsNpcHealthDomain is null?MobileBasicAttackPolicy.Id:MobileNpcHealthDomainContract.BasicAttackPolicy,NpcHealthDomainV2=MobileGsNpcHealthDomain,ConfiguredPopulationDigest=MobileConfiguredPoolEnabled?MobileConfiguredSpawnCatalog.Digest:null,Innate=true,Available=status=="ready",Revision=m.Revision,
            ServerTimeMs=Now,NextCastSequence=(v?.Casts.Count??0)+1L,PendingCastId=last is {Status:"pending"}?last.OperationId:"",
            CooldownUntilMs=0,OccupiedUntilMs=last is {Status:"pending"}?last.OccupiedUntilMs:0,Status=status};
    }
    private T CommitMobileBasic<T>(Peer peer,Func<OnlineState,T> stage,Action? validate=null,bool mutation=true)
    {
        if(MobileBasicAdmission(peer,mutation) is {} denial)throw new InvalidOperationException(denial);
        if(!AllBusinessSaved||_mobileGrowthLease is not null)throw new InvalidOperationException("basic_commit_busy");
        var lease=peer.MobileWorld!.PlayerConnection!;uint id=lease.Character;
        var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];var before=_store.State.MobileMetricRecords[id];
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        T result=stage(next);BusinessStore.Validate(next);
        if(next.MobileMetricRecords[id].Revision==before.Revision)return result;
        validate?.Invoke();_mobileGrowthLease=lease;_mobilePracticeTargetValidator=validate;
        try{CommitMobileManualGrowth(next,()=>{player.Revision=next.AdventurePlayers[id].Revision;actor.Revision=next.Gameplay.Actors[id].Revision;_store.State.MobileMetricRecords[id]=next.MobileMetricRecords[id];});}
        catch{if(_store.WholeTransitionUnpublished)EnterMobileGlobalRecovery();throw;}
        finally{_mobileGrowthLease=null;_mobilePracticeTargetValidator=null;}
        return result;
    }
    private void CancelMobileBasic(Peer peer,MobileBasicRootReceipt root,string reason)
    {
        uint id=peer.Character!.Value;
        CommitMobileBasic(peer,next=>_store.StageMobileBasicCancel(next,id,checked((int)peer.MobileWorld!.PlayerConnection!.CharacterGeneration),root.Sequence,Now,reason),mutation:false);
        _mobileBasicCasts.Remove(id);PracticeChanged(peer);
    }
    private void RetireMobileBasicAttack(Peer peer)
    {
        _mobileBasicAvailability.Remove(peer.Id);
        // Scope retirement never resumes a durable pending root. Its next actual
        // ready owner cancels the stale epoch before admitting a fresh request.
        foreach(var item in _mobileBasicCasts.Where(p=>ReferenceEquals(p.Value.Owner.Scope,peer.MobileWorld)).ToArray())_mobileBasicCasts.Remove(item.Key);
    }
}
