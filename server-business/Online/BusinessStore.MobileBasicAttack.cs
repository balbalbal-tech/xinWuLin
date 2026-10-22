using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
 internal bool MobileBasicAttackEnabled {get;private set;}
 internal Jianxia2.Shared.MobileNpcHealthDomainV2? MobileBasicNpcHealthDomain {get;private set;}
 internal void ConfigureMobileBasicAttack(bool enabled,Jianxia2.Shared.MobileNpcHealthDomainV2? npcHealthDomain=null)
 {if(enabled&&!MobileGrowthEnabled)throw new InvalidOperationException("basic_requires_growth_owner");if(npcHealthDomain is not null){if(!enabled)throw new InvalidOperationException("basic_health_requires_basic");OrdinaryGsHealthDomains.Current.Require(npcHealthDomain);}MobileBasicAttackEnabled=enabled;MobileBasicNpcHealthDomain=npcHealthDomain;}
 private StoredMobileMetric RequireBasicProposal(OnlineState next,uint id,int generation,long now)
 {
  if(!MobileBasicAttackEnabled||ReferenceEquals(next,State))throw new InvalidOperationException("basic_private_proposal_required");
  NpcLifecyclePersistence.RequireExpected(next,openedNpcLifecycleDomain);
  MobileBasicAttackPolicy.RequireOwner(next,id,generation);MobileBasicAttackPolicy.Validate(next);
  if(now<next.AdventurePlayers[id].CreatedUtc.ToUnixTimeMilliseconds()||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-MobileBasicAttackPolicy.MinimumActionMs)
   throw new InvalidDataException("basic_clock_domain");
  var metric=next.MobileMetricRecords[id];
  if(metric.BasicAttack is {} old&&MobileBasicAttackPolicy.RequireDomain(old)!=MobileBasicNpcHealthDomain)throw new InvalidOperationException("basic_health_history_domain_mismatch_fresh_profile_required");
  if(metric.BasicAttack is {} history&&history.NpcLifecycleDomain!=MobileBasicNpcLifecycleDomain)throw new InvalidOperationException("basic_lifecycle_history_domain_mismatch_fresh_profile_required");
  return metric;
 }
 private static void PutBasic(OnlineState next,uint id,StoredMobileMetric metric,StoredMobileBasicAttack value)
 {
  var p=next.AdventurePlayers[id];var a=next.Gameplay.Actors[id];
  if(metric.Revision>=AdventureInitialPolicy.MaximumRevision||p.Revision>=AdventureInitialPolicy.MaximumRevision||a.Revision==long.MaxValue)
   throw new InvalidOperationException("basic_revision_capacity");
  p.Revision++;a.Revision++;next.MobileMetricRecords[id]=metric with{Revision=metric.Revision+1,BasicAttack=value};
  MobileBasicAttackPolicy.Validate(next);
 }
 internal MobileBasicRootReceipt StageMobileBasicRoot(OnlineState next,uint id,int generation,string operation,long now,long frame,
  MobilePracticeTargetStamp target,MobileWenshuOrigin origin,uint initialProbability,uint initialAttack,string? intentSha256=null)
 {
  var m=RequireBasicProposal(next,id,generation,now);var v=m.BasicAttack;
  if(v?.Casts.FirstOrDefault(c=>c.OperationId==operation) is {} prior)
  {if(prior.Target!=target||prior.Origin!=origin||prior.IntentSha256!=intentSha256)throw new InvalidOperationException("basic_replay_conflict");return prior;}
  if(MobilePlayerDeathPolicy.IsDead(m))throw new InvalidOperationException("basic_dead");
  if(MobileEquipmentExchangePolicy.CurrentWeapon(next,id) is not null)throw new InvalidOperationException("basic_weapon_equipped");
  if(m.PracticeSkill?.Casts.LastOrDefault()?.Status=="pending"||v?.Casts.LastOrDefault()?.Status=="pending")throw new InvalidOperationException("basic_shared_pending");
  if(!MobilePracticeSkillPolicy.ValidOperation(operation)||frame<0||(v?.Casts.Count??0)>=MobileBasicAttackPolicy.MaximumCasts)
   throw new InvalidDataException("basic_operation_frame_capacity");
  MobileBasicAttackPolicy.RequireTarget(target,MobileBasicNpcHealthDomain);MobileBasicAttackPolicy.RequireOrigin(origin);
  if(v is null)
  {
   if(initialAttack==0)throw new InvalidDataException("basic_attack_seed_zero");
   v=new(MobileBasicNpcLifecycleDomain is not null?Jianxia2.Shared.MobileNpcLifecycleDomainContract.BasicAttackPolicy:MobileBasicNpcHealthDomain is null?MobileBasicAttackPolicy.Id:Jianxia2.Shared.MobileNpcHealthDomainContract.BasicAttackPolicy,MobileBasicAttackPolicy.SourceSha256,MobileBasicAttackPolicy.ProfileFor(MobileBasicNpcHealthDomain),generation,
    initialProbability,initialAttack,initialProbability,initialAttack,[]){NpcHealthDomainV2=MobileBasicNpcHealthDomain,NpcLifecycleDomain=MobileBasicNpcLifecycleDomain};
  }
  var root=new MobileBasicRootReceipt(v.Casts.Count+1L,operation,now,checked(now+MobileBasicAttackPolicy.MinimumActionMs),frame,origin,target,"pending"){IntentSha256=intentSha256};
  PutBasic(next,id,m,v with{Casts=v.Casts.Append(root).ToArray()});return root;
 }
 private (StoredMobileMetric Metric,StoredMobileBasicAttack Value,MobileBasicRootReceipt Root) RequireBasicRoot(OnlineState next,uint id,int generation,long sequence,long now)
 {
  var m=RequireBasicProposal(next,id,generation,now);var v=m.BasicAttack??throw new InvalidOperationException("basic_no_root");var c=v.Casts.Last();
  if(c.Sequence!=sequence||c.Status!="pending")throw new InvalidOperationException("basic_inactive_root");
  return(m,v,c);
 }
 private MobileBasicRootReceipt PutBasicRoot(OnlineState next,uint id,StoredMobileMetric m,StoredMobileBasicAttack v,MobileBasicRootReceipt c,uint? probability=null,uint? attack=null)
 {PutBasic(next,id,m,v with{Casts=v.Casts.Take(v.Casts.Count-1).Append(c).ToArray(),ProbabilitySeed=probability??v.ProbabilitySeed,AttackSeed=attack??v.AttackSeed});return c;}
 internal MobileBasicRootReceipt StageMobileBasicActivate(OnlineState next,uint id,int generation,long sequence,long now,long frame)
 {
  var(m,v,c)=RequireBasicRoot(next,id,generation,sequence,now);
  if(c.ActivatedFrame is not null||c.RetiredFrame is not null)throw new InvalidOperationException("basic_duplicate_activation");
  return PutBasicRoot(next,id,m,v,c with{ActivatedFrame=frame,ActivatedMs=now});
 }
 internal MobileBasicRootReceipt StageMobileBasicImpact(OnlineState next,uint id,int generation,long sequence,long now,long frame,MobilePracticeTargetStamp target,MobileWenshuOrigin point)
 {
  var(m,v,c)=RequireBasicRoot(next,id,generation,sequence,now);
  if(c.Impact is not null||c.RetiredFrame is not null||MobilePlayerDeathPolicy.IsDead(m)||MobileEquipmentExchangePolicy.CurrentWeapon(next,id) is not null)
   throw new InvalidOperationException("basic_duplicate_or_unavailable_impact");
  MobileBasicAttackPolicy.RequireTarget(target,MobileBasicNpcHealthDomain);MobileBasicAttackPolicy.RequireOrigin(point);
  uint attack=v.AttackSeed;
  var trace=BasicAttackSource.Resolve(1,1,BasicAttackSource.FiniteContract,MobileBasicAttackPolicy.Inputs,target.Hp,v.ProbabilitySeed,()=>MobileBasicAttackPolicy.NextAttack(ref attack));
  return PutBasicRoot(next,id,m,v,c with{Impact=new(frame,now,target,point,trace)},trace.SeedAfter,attack);
 }
 internal MobileBasicRootReceipt StageMobileBasicRetire(OnlineState next,uint id,int generation,long sequence,long now,long frame)
 {
  var(m,v,c)=RequireBasicRoot(next,id,generation,sequence,now);
  if(c.RetiredFrame is not null)throw new InvalidOperationException("basic_duplicate_retirement");
  return PutBasicRoot(next,id,m,v,c with{RetiredFrame=frame,RetiredMs=now});
 }
 internal MobileBasicRootReceipt StageMobileBasicFinish(OnlineState next,uint id,int generation,long sequence,long now)
 {var(m,v,c)=RequireBasicRoot(next,id,generation,sequence,now);return PutBasicRoot(next,id,m,v,c with{Status="resolved",CompletedMs=now});}
 internal MobileBasicRootReceipt StageMobileBasicCancel(OnlineState next,uint id,int generation,long sequence,long now,string reason)
 {var(m,v,c)=RequireBasicRoot(next,id,generation,sequence,now);return PutBasicRoot(next,id,m,v,c with{Status="cancelled",CompletedMs=now,CancelReason=reason});}
}
