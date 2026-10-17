using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;
internal sealed partial class BusinessStore
{
 private (StoredMobileMetric Metric,StoredMobilePracticeSkill Skill,MobilePracticeRootReceipt Root) RequireWenshuStage(
  OnlineState next,uint id,int generation,long sequence,long now)
 {
  var m=RequireMobilePracticeProposal(next,id,generation,now);
  var v=m.PracticeSkill??throw new InvalidOperationException("wenshu_unlearned");
  MobilePracticeSkillPolicy.Validate(next);
  var root=v.Casts.LastOrDefault()??throw new InvalidOperationException("wenshu_no_root");
  if(root.Sequence!=sequence||!MobilePracticeMissileSource.IsMissileRoot(MobilePracticeSkillPolicy.RootSkill(root))||root.Status!="pending"||root.MissileLedger is null)
   throw new InvalidOperationException("wenshu_inactive_root");
  if(now<root.AcceptedMs||root.MissileLedger.Events.Any(e=>now<e.AcceptedMs))throw new InvalidOperationException("wenshu_clock");
  return(m,v,root);
 }
 private static IReadOnlyList<MobileWenshuCell> CloneWenshuCells(IReadOnlyList<MobileWenshuCell> cells)=>
  cells.Select(c=>c with{Candidates=Array.AsReadOnly(c.Candidates.ToArray())}).ToArray();
 private MobileWenshuEvent WenshuEvent(StoredMobileMetric m,MobilePracticeRootReceipt root,string kind,long now,long frame)
 {
  if(root.MissileLedger!.Events.Count>=(kind=="cancel"?64:63))throw new InvalidOperationException("wenshu_event_capacity");
  return new(root.MissileLedger.Events.Count+1L,kind,frame,now,m.Revision,checked(m.Revision+1));
 }
 private MobilePracticeRootReceipt PutWenshuEvent(OnlineState next,uint id,StoredMobileMetric m,StoredMobilePracticeSkill v,
  MobilePracticeRootReceipt root,MobileWenshuEvent e,uint probability,uint bytes,uint selection)
 {
  var ledger=root.MissileLedger??throw new InvalidDataException("wenshu_ledger_missing");
  var events=ledger.Events.Append(e).ToArray();
  var dispatched=events.Where(x=>x.Kind=="dispatch").ToArray();
  var keys=dispatched.SelectMany(x=>x.Allocations!).Select(x=>x.Key).ToArray();
  string status=e.Kind=="cancel"?"cancelled":dispatched.Length==MobilePracticeMissileSource.StageCount(MobilePracticeSkillPolicy.RootSkill(root))&&keys.All(k=>events.Any(x=>x.Kind=="retire"&&x.Missile==k))?"resolved":"pending";
  var updated=root with{Status=status,MissileLedger=ledger with{Events=events}};
  PutMobilePractice(next,id,m,MobilePracticeMissileSource.WithSelection(v,MobilePracticeSkillPolicy.RootSkill(root),selection) with{ProbabilitySeed=probability,ByteSeed=bytes,
   Casts=v.Casts.Take(v.Casts.Count-1).Append(updated).ToArray()});return updated;
 }
 internal MobilePracticeRootReceipt StageMobileWenshuDispatch(OnlineState next,uint id,int generation,long sequence,long now,long frame,
  int stageOrdinal,MobileWenshuOrigin origin,IReadOnlyList<MobileWenshuAllocation> allocations,MobilePracticeTargetStamp? dispatchTarget=null)
 {
  var(m,v,r)=RequireWenshuStage(next,id,generation,sequence,now);
  if(MobilePlayerDeathPolicy.IsDead(m))throw new InvalidOperationException("wenshu_caster_dead");
  int rootSkill=MobilePracticeSkillPolicy.RootSkill(r);
  var sub=MobilePracticeMissileSource.DispatchSub(rootSkill,stageOrdinal,v.ByteSeed);
  var e=WenshuEvent(m,r,"dispatch",now,frame) with{StageOrdinal=stageOrdinal,StageSkill=MobilePracticeMissileSource.StageSkill(rootSkill,stageOrdinal),
   Origin=origin,DispatchTarget=dispatchTarget,Allocations=allocations.ToArray(),DispatchSub=sub};
  return PutWenshuEvent(next,id,m,v,r,e,v.ProbabilitySeed,sub?.SeedAfter??v.ByteSeed,MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)));
 }
 internal MobilePracticeRootReceipt StageMobileWenshuActivate(OnlineState next,uint id,int generation,long sequence,long now,long frame,MobileWenshuMissileKey key)
 {
  var(m,v,r)=RequireWenshuStage(next,id,generation,sequence,now);
  if(MobilePlayerDeathPolicy.IsDead(m))throw new InvalidOperationException("wenshu_caster_dead");
  return PutWenshuEvent(next,id,m,v,r,WenshuEvent(m,r,"activate",now,frame) with{Missile=key},v.ProbabilitySeed,v.ByteSeed,MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)));
 }
 internal MobilePracticeRootReceipt StageMobileWenshuCollision(OnlineState next,uint id,int generation,long sequence,long now,long frame,
  MobileWenshuMissileKey key,IReadOnlyList<MobileWenshuCell> directCells,IReadOnlyList<MobileWenshuCell> areaCells)
 {
  var(m,v,r)=RequireWenshuStage(next,id,generation,sequence,now);
  if(MobilePlayerDeathPolicy.IsDead(m))throw new InvalidOperationException("wenshu_caster_dead");
  var calculated=MobilePracticeSkillPolicy.ResolveWenshuCollision(r,key,now,directCells,areaCells,v.ProbabilitySeed,MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)));
  var e=WenshuEvent(m,r,"collision",now,frame) with{Missile=key,DirectCells=CloneWenshuCells(directCells),AreaCells=CloneWenshuCells(areaCells),
   SelectionSeedBefore=MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)),SelectionSeedAfter=calculated.Selection,Cells=calculated.Cells};
  return PutWenshuEvent(next,id,m,v,r,e,calculated.Probability,v.ByteSeed,calculated.Selection);
 }
 internal MobilePracticeRootReceipt StageMobileWenshuRetire(OnlineState next,uint id,int generation,long sequence,long now,long frame,
  MobileWenshuMissileKey key,string reason)
 {
  var(m,v,r)=RequireWenshuStage(next,id,generation,sequence,now);
  return PutWenshuEvent(next,id,m,v,r,WenshuEvent(m,r,"retire",now,frame) with{Missile=key,Reason=reason},v.ProbabilitySeed,v.ByteSeed,MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)));
 }
 internal MobilePracticeRootReceipt StageMobileWenshuCancel(OnlineState next,uint id,int generation,long sequence,long now,long frame,string reason)
 {
  var(m,v,r)=RequireWenshuStage(next,id,generation,sequence,now);
  return PutWenshuEvent(next,id,m,v,r,WenshuEvent(m,r,"cancel",now,frame) with{Reason=reason},v.ProbabilitySeed,v.ByteSeed,MobilePracticeMissileSource.Selection(v,MobilePracticeSkillPolicy.RootSkill(r)));
 }
}
