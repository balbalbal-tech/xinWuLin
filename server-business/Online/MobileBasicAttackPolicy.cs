using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;

internal static class MobileBasicAttackPolicy
{
 internal const string Id="new-mobile-innate-unarmed-gs1-v1";
 internal const int MaximumCasts=128,MinimumActionMs=1067;
 internal static string SourceSha256=>AdventureInitialPolicy.Digest("gs5988037;root1;c053160a0741ef5be58f94fb331e0213ed79fa5e;skills965d2b04a914b5aa486dfa7ddb920beb4487b56d;missile74;Type0;X100;5c372a;e236ae");
 // Explicit NEW practice values, deliberately neither fresh native attributes nor mobile X40.
 internal static BasicAttackKnownInputs Inputs {get;}=new(true,new(60,101),0,100,0,4,3,10,0,0);
 internal static string ProfileSha256=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(Inputs,BusinessStore.Json)+":"+BasicAttackSource.FiniteContract+":NEW-xorshift32;selected-only-width1;source-Core-frames;mobile-action1067;cap128");
 internal static string ProfileFor(Jianxia2.Shared.MobileNpcHealthDomainV2? domain)=>domain is null?ProfileSha256:AdventureInitialPolicy.Digest(ProfileSha256+":npc-health-v2:"+domain.DomainId+":population:"+Jianxia2.Shared.MobileConfiguredSpawnCatalog.Digest);
 internal static Jianxia2.Shared.MobileNpcHealthDomainV2? RequireDomain(StoredMobileBasicAttack value)
 {
  if(value.Policy==Jianxia2.Shared.MobileNpcLifecycleDomainContract.BasicAttackPolicy)
  {
   var lifecycle=value.NpcLifecycleDomain??throw new InvalidDataException("basic_lifecycle_header_required");
   Jianxia2.Shared.MobileNpcLifecycleDomainContract.RequireHealth(lifecycle,value.NpcHealthDomainV2);
   OrdinaryGsLifecycleDomains.Current.Require(lifecycle,value.NpcHealthDomainV2);
   return OrdinaryGsHealthDomains.Current.Require(value.NpcHealthDomainV2!);
  }
  if(value.NpcLifecycleDomain is not null)throw new InvalidDataException("basic_lifecycle_policy_required");
  if(value.Policy==Id&&value.NpcHealthDomainV2 is null)return null;
  if(value.Policy!=Jianxia2.Shared.MobileNpcHealthDomainContract.BasicAttackPolicy||value.NpcHealthDomainV2 is not {} domain)throw new InvalidDataException("basic_health_version");
  return OrdinaryGsHealthDomains.Current.Require(domain);
 }
 internal static void RequireTarget(MobilePracticeTargetStamp target,Jianxia2.Shared.MobileNpcHealthDomainV2? domain)
 {
  if(domain is null){MobilePracticeSkillPolicy.RequireTarget(target);return;}
  Jianxia2.Shared.MobileNpcHealthDomainContract.ValidateDescriptor(domain);
  if(target is null||!MobilePracticeSkillPolicy.ValidOperation(target.SessionEpoch)||!Jianxia2.Shared.MobileConfiguredSpawnCatalog.IsMonster(target.TargetUid)||target.PopulationDigest!=Jianxia2.Shared.MobileConfiguredSpawnCatalog.Digest||target.WorldIdentity!="1/8/1"||target.CreationGeneration<=0||target.Revision<=0||
   target.Hp<1||target.Hp>domain.MaxHp||target.MaxHp!=domain.MaxHp||target.TargetLevel!=9)throw new InvalidDataException("basic_health_v2_target");
 }
 internal static string Hash<T>(T value)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(value,BusinessStore.Json));
 internal static int NextAttack(ref uint seed){unchecked{seed^=seed<<13;seed^=seed>>17;seed^=seed<<5;}return (int)(seed&0x7fffffffu);}
 internal static void RequireOwner(OnlineState state,uint id,int generation)
 {
  if(!MobileMetricGrowthPolicy.Eligible(state,id)||!state.MobileMetricRecords.TryGetValue(id,out var m)||
   m.CharacterGeneration!=generation||!state.MobileEquipmentPreviews.TryGetValue(id,out var inventory)||inventory.Generation!=generation||
   state.AdventurePlayers[id] is not {AppearanceId:1011,Gender:"male"}||state.Gameplay.Actors[id].Generation!=generation)
   throw new InvalidDataException("basic_actual_owner_required");
 }
 internal static void RequireOrigin(MobileWenshuOrigin p)
 {if(p is null||p.MapId!=8||p.Region<0||p.NativeX<0||p.NativeY<0)throw new InvalidDataException("basic_origin");}
 internal static void Validate(OnlineState state)
 {
  foreach(var(id,m)in state.MobileMetricRecords)
  {
   if(m.BasicAttack is not {} v)continue;
   RequireOwner(state,id,checked((int)m.CharacterGeneration));
   var domain=RequireDomain(v);
   if(v.NpcLifecycleDomain!=state.NpcLifecycleDomain)throw new InvalidDataException("basic_lifecycle_save_binding");
   if(v.SourceSha256!=SourceSha256||v.ProfileSha256!=ProfileFor(domain)||v.Generation!=m.CharacterGeneration||
    v.InitialAttackSeed==0||v.Casts is null||v.Casts.Count is <1 or >MaximumCasts)
    throw new InvalidDataException("basic_store_header");
   uint probability=v.InitialProbabilitySeed,attack=v.InitialAttackSeed;long sequence=0,lastTime=state.AdventurePlayers[id].CreatedUtc.ToUnixTimeMilliseconds();
   var operations=new HashSet<string>();
   foreach(var c in v.Casts)
   {
    if(c is null||c.Sequence!=++sequence||!MobilePracticeSkillPolicy.ValidOperation(c.OperationId)||!operations.Add(c.OperationId)||
     c.AcceptedMs<lastTime||c.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-MinimumActionMs||
     c.OccupiedUntilMs!=c.AcceptedMs+MinimumActionMs||c.DispatchFrame<0||c.Status is not("pending" or "resolved" or "cancelled"))
     throw new InvalidDataException("basic_root_order");
    if(domain is not null&&(c.IntentSha256 is not {Length:64}||!c.IntentSha256.All(char.IsAsciiHexDigit)))throw new InvalidDataException("configured_basic_intent_hash");
    RequireTarget(c.Target,domain);RequireOrigin(c.Origin);
    long eventTime=c.AcceptedMs;
    if(c.ActivatedFrame is {} activation)
    {
     if(c.ActivatedMs is not {} activatedMs||activatedMs<eventTime||
      BasicAttackMissileSource.InspectTick(c.DispatchFrame,activation,null,null)!=BasicAttackMissileSource.TickAction.Activate)
      throw new InvalidDataException("basic_activation");
     eventTime=activatedMs;
    }
    else if(c.ActivatedMs is not null||c.Impact is not null)throw new InvalidDataException("basic_missing_activation");
    if(c.Impact is {} impact)
    {
     RequireOrigin(impact.TargetPoint);RequireTarget(impact.TargetBefore,domain);
     var t=impact.TargetBefore;
     if(impact.ResolvedMs<eventTime||t.SessionEpoch!=c.Target.SessionEpoch||t.TargetUid!=c.Target.TargetUid||
      t.PopulationDigest!=c.Target.PopulationDigest||t.WorldIdentity!=c.Target.WorldIdentity||t.CreationGeneration!=c.Target.CreationGeneration||t.Revision<c.Target.Revision||
      impact.TargetPoint.Region!=c.Origin.Region||(impact.TargetPoint.NativeX>>5)!=(c.Origin.NativeX>>5)||
      (impact.TargetPoint.NativeY>>5)!=(c.Origin.NativeY>>5)||
      BasicAttackMissileSource.InspectTick(c.DispatchFrame,impact.Frame,c.ActivatedFrame,null)!=BasicAttackMissileSource.TickAction.ProbeCollision)
      throw new InvalidDataException("basic_collision_proof");
     var expected=BasicAttackSource.Resolve(1,1,BasicAttackSource.FiniteContract,Inputs,t.Hp,probability,()=>NextAttack(ref attack));
     if(Hash(impact.Trace)!=Hash(expected))throw new InvalidDataException("basic_impact_replay");
     probability=expected.SeedAfter;eventTime=impact.ResolvedMs;
    }
    if(c.RetiredFrame is {} retire)
    {
     if(c.RetiredMs is not {} retiredMs||retiredMs<eventTime||
      BasicAttackMissileSource.InspectTick(c.DispatchFrame,retire,c.ActivatedFrame,c.Impact?.Frame)!=BasicAttackMissileSource.TickAction.Retire)
      throw new InvalidDataException("basic_retirement");
     eventTime=retiredMs;
    }
    else if(c.RetiredMs is not null)throw new InvalidDataException("basic_retired_time_without_frame");
    if(c.Status=="pending")
    {if(sequence!=v.Casts.Count||c.CompletedMs is not null||c.CancelReason is not null)throw new InvalidDataException("basic_pending_tail");}
    else
    {
     if(c.CompletedMs is not {} completed||completed<eventTime)throw new InvalidDataException("basic_completion_time");
     if(c.Status=="resolved"&&(c.RetiredFrame is null||completed<c.OccupiedUntilMs||c.CancelReason is not null))throw new InvalidDataException("basic_unfinished_resolution");
     if(c.Status=="cancelled"&&c.CancelReason is not("scope" or "movement" or "dead" or "equipment" or "target_retired" or "source_unavailable" or "reload"))throw new InvalidDataException("basic_cancel_reason");
     eventTime=completed;
    }
    lastTime=eventTime;
   }
   if(probability!=v.ProbabilitySeed||attack!=v.AttackSeed)throw new InvalidDataException("basic_rng_tail");
  }
 }
}
