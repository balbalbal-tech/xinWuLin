using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed partial class NewConfiguredManualLevelCombatSession
{
 readonly NewConfiguredOrdinaryWarningGate ordinaryWarning=new();
 readonly Queue<NewOrdinaryWarningState> ordinaryWarningEvents=new();
 readonly bool ordinaryWarningEnabled;
 NewOrdinaryWarningState? ordinaryWarningStart;long ordinaryWarningSequence;
 bool WarningCandidate(OrdinaryRetaliator entry)=>ordinaryWarningEnabled&&save.OrdinaryProximityPolicy is not null&&entry.Proximity;
 void WarningEvent(NewOrdinaryWarningState message)
 {
  NewConfiguredOrdinaryWarningProtocol.Validate(message);
  if(ordinaryWarningEvents.Count>=4)throw new InvalidOperationException("ordinary_warning_event_budget");
  ordinaryWarningEvents.Enqueue(message);
 }
 void WarningEnd(NewOrdinaryWarningIdentity? id)
 {
  if(id is null)return;
  if(ordinaryWarningStart is not{} start||start.Identity!=id)throw new InvalidOperationException("ordinary_warning_terminal_identity");
  WarningEvent(start with{Phase="End"});ordinaryWarningStart=null;
 }
 void CancelOrdinaryWarning(long now,uint? entity=null)
 {
  if(entity is null||ordinaryWarning.Active?.AttackerEntityId==entity)WarningEnd(ordinaryWarning.Cancel(now));
 }
 internal NewOrdinaryWarningState[] DrainOrdinaryWarnings()
 {lock(gate){var result=ordinaryWarningEvents.ToArray();ordinaryWarningEvents.Clear();return result;}}
 internal void OrdinaryWarningRequest(NewOrdinaryWarningRequest request,long now)
 {
  lock(gate)
  {
   NewConfiguredOrdinaryWarningProtocol.Validate(request);
   if(!ordinaryWarningEnabled||IsFaulted||ordinaryWarning.Active!=request.Identity)return;
   // Exact current actual owned root, not merely the supplied identity.
   var root=save.Aggregate.Read();var p=position();var s=core.Snapshot();var life=root.PlayerLife;
   if(life is not{Hp:>0}||request.Identity.Scope!=new NewOrdinaryPlayerLifeScope(root.CharacterId,save.ConnectionGeneration,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,s.InstanceId)||request.Identity.LifeSequence!=life.LifeSequence)return;
   _=TalkFamilyOwnedJournal;
   if(request.Operation=="VisibilityCancel")CancelOrdinaryWarning(now);
   else {ordinaryWarning.Acknowledge(request.Identity,now);WarningEnd(ordinaryWarning.Advance(now));}
  }
 }
 bool WarningReady(OrdinaryRetaliator entry,TargetState target,long now)
 {
  if(!WarningCandidate(entry))return true;
  if(target.Identity.MapId!=3||target.Identity.PrototypeId!=1183||target.Identity.ModelId!=4058||!NewConfiguredOrdinaryReactionSource.Eligible(target.Identity)){CancelOrdinaryWarning(now,entry.EntityId);return false;}
  _=TalkFamilyOwnedJournal;
  var root=save.Aggregate.Read();var p=position();var s=core.Snapshot();var life=root.PlayerLife;
  if(life is not{Hp:>0}||life.LifeSequence!=entry.PlayerLife||target.Generation!=entry.Generation)return false;
  var scope=new NewOrdinaryPlayerLifeScope(root.CharacterId,save.ConnectionGeneration,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,s.InstanceId);
  if(ordinaryWarning.Active is{} active&&(active.Scope!=scope||active.LifeSequence!=life.LifeSequence||active.AttackerEntityId!=entry.EntityId||active.AttackerGeneration!=target.Generation))CancelOrdinaryWarning(now);
  if(ordinaryWarning.Active is null)
  {
   if(ordinaryWarningSequence==long.MaxValue)return false;
   var id=new NewOrdinaryWarningIdentity(scope,life.LifeSequence,entry.EntityId,target.Generation,ordinaryWarningSequence+1);
   if(ordinaryWarning.TryIssue(id,now,entry.NextAt))
   {
    ordinaryWarningSequence=id.WarningSequence;
    ordinaryWarningStart=new(1,NewConfiguredOrdinaryWarningProtocol.Mode,id,p.Revision,target.Revision,"Start");WarningEvent(ordinaryWarningStart);
   }
  }
  return ordinaryWarning.Active is{} current&&ordinaryWarning.Ready(current,now);
 }
}
