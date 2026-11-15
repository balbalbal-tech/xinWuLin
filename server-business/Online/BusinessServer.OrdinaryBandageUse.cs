using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryBandageUse;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool ordinaryBandageUseFaulted;
 private static bool OrdinaryBandageUseOpcode(ushort op)=>op is OrdinaryBandageUseOp.Read or OrdinaryBandageUseOp.Use or OrdinaryBandageUseOp.Check;
 private bool BandageUseIdentity(Peer peer,out uint id)
 {
  id=0;return !peer.MobileBootstrap&&OrdinaryCombatOwner(peer,out id)&&OrdinaryCombat.Ordinary36UpgradePolicy.OwnerDomain(_store.State,id)&&_store.State.CombatTestWorld?.Players.ContainsKey(id)!=true;
 }
 private string BandageUseGate(Peer peer)
 {
  if(ordinaryBandageUseFaulted)return "bandage_use_recovery_required";
  if(!BandageUseIdentity(peer,out uint id))return "bandage_use_owner";
  // Same ordinary identity and stopped/saved activity checks, no warehouse279 or Sect0 gate.
  string code=OrdinaryCombatAdmission(peer,false);if(code!="")return code;
  var p=_store.State.AdventurePlayers[id];
  if(p.OrdinarySparring is null)return "bandage_use_health_history_required";
  if(OrdinaryPractice.OrdinaryPracticePolicy.BusyCode(p)!="")return "bandage_use_activity_pending";
  if(_store.State.ActiveSkills.TryGetValue(id,out var active)&&!OrdinaryCombat.Ordinary36UpgradePolicy.NoPendingActivity(p,active))return "bandage_use_cast_pending";
  return "";
 }
 private OrdinaryBandageUseState? BandageUseView(Peer peer)
 {
  if(!BandageUseIdentity(peer,out uint id))return null;
  var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];var m=_adventureMovement?.State(id,peer.Id);if(m is null)return null;
  string code=BandageUseGate(peer);int count=p.BandageUses?.Receipts.Count??0;
  var items=p.Inventory.BagSlots.Select((id,cell)=>(id,cell)).Where(x=>x.id>0&&OrdinaryBandageUsePolicy.Eligible(p,x.id)).Select(x=>new OrdinaryBandageUseItem(x.id,p.Inventory.Items[x.id].Generation,x.cell,"自制绷带")).ToArray();
  if(code==""&&p.Hp>=p.MaxHp)code="bandage_use_full_health";
  if(code==""&&count>=128)code="bandage_use_history_full";
  if(code==""&&items.Length==0)code="bandage_use_no_owned_item";
  return new(){CharacterId=id,Generation=p.CharacterGeneration,ActorRevision=a.Revision,PlayerRevision=p.Revision,PositionRevision=m.PositionRevision,MovementSession=m.Session,
   Saved=AllBusinessSaved,CanUse=code=="",Code=code,Hp=p.Hp,MaxHp=p.MaxHp,UseRevision=count,Items=items};
 }
 private void HandleOrdinaryBandageUse(Peer peer,Packet packet,string requestId)
 {
  var request=Read<OrdinaryBandageUseRequest>(packet);var q=request.Command;
  bool accepted=false,replay=false;string code="bandage_use_owner",outcome="unknown";OrdinaryBandageUseAck? ack=null;
  if(BandageUseIdentity(peer,out uint id)&&q is not null&&q.Generation==_store.State.AdventurePlayers[id].CharacterGeneration)
  {
   if(packet.Opcode==OrdinaryBandageUseOp.Read)
   {accepted=AllBusinessSaved&&!ordinaryBandageUseFaulted;code=accepted?"":"bandage_use_save_pending";outcome=accepted?"read":"unknown";}
   else (accepted,replay,code,outcome,ack)=CommitBandageUse(peer,request,packet.Opcode==OrdinaryBandageUseOp.Check);
  }
  // Publish the authoritative actor before the read reply; client freshness stays strict.
  if(accepted&&AllBusinessSaved&&packet.Opcode==OrdinaryBandageUseOp.Read)State(peer,"");
  Send(peer,OrdinaryBandageUseOp.Reply,new OrdinaryBandageUseReply{RequestId=requestId,RequestOpcode=packet.Opcode,Accepted=accepted,Saved=AllBusinessSaved,WasReplay=replay,Code=code,Outcome=outcome,Ack=ack,State=BandageUseView(peer)});
  if(accepted&&!replay&&packet.Opcode==OrdinaryBandageUseOp.Use){InvalidateStarterSessions(peer);State(peer,"");PublishAdventureWorlds();}
 }
 private (bool,bool,string,string,OrdinaryBandageUseAck?) CommitBandageUse(Peer peer,OrdinaryBandageUseRequest request,bool check)
 {
  if(!BandageUseIdentity(peer,out uint id)||!Jianxia2.BusinessHost.OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(request.RequestId)||!OrdinaryBandageUsePolicy.Shape(request.Command))return(false,false,"bandage_use_invalid","rejected",null);
  var q=request.Command;var p=_store.State.AdventurePlayers[id];var a=_store.State.Gameplay.Actors[id];
  if(q.Generation!=p.CharacterGeneration||ordinaryBandageUseFaulted||!AllBusinessSaved)return(false,false,"bandage_use_recovery_required","unknown",null);
  var prior=p.BandageUses?.Receipts.SingleOrDefault(r=>r.RequestId==request.RequestId);
  if(prior is not null)
   return prior.Command==q&&prior.RequestSha256==OrdinaryBandageUsePolicy.Hash(q)?(true,true,"","committed",new(prior.RequestId,q,q.ExpectedUseRevision+1,prior.HpAfter,prior.Restored)):(false,false,"bandage_use_id_conflict","rejected",null);
  // A check can only read the original intent, never perform the missing operation.
  if(check)return(false,false,"bandage_use_not_committed","not_committed",null);
  string code=BandageUseGate(peer);if(code!="")return(false,false,code,"rejected",null);
  if((p.BandageDiscards?.Receipts.Any(r=>r.RequestId==request.RequestId)??false)||(p.OrdinaryStorage?.Receipts.Any(r=>r.RequestId==request.RequestId)??false)||
   (p.OrdinaryStorage?.BagMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)??false)||(p.OrdinaryStorage?.EmptyMoves?.Receipts.Any(r=>r.RequestId==request.RequestId)??false))return(false,false,"bandage_use_id_conflict","rejected",null);
  var m=_adventureMovement!.State(id,peer.Id)!;
  if(q.ExpectedActorRevision!=a.Revision||q.ExpectedPlayerRevision!=p.Revision||q.PositionRevision!=m.PositionRevision||q.MovementSession!=m.Session||q.HpBefore!=p.Hp||q.MaxHp!=p.MaxHp||
   q.ExpectedUseRevision!=(p.BandageUses?.Receipts.Count??0)||q.BagCell>=p.Inventory.BagSlots.Count||p.Inventory.BagSlots[q.BagCell]!=q.InstanceId||!OrdinaryBandageUsePolicy.Eligible(p,q.InstanceId))return(false,false,"bandage_use_stale","rejected",null);
  int reserve=checked(OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p)+1);
  if(p.Revision>AdventureInitialPolicy.MaximumRevision-reserve||a.Revision>long.MaxValue-reserve)return(false,false,"bandage_use_revision_capacity","rejected",null);
  long now=Now;if(now<OrdinaryCombat.SecondCombatLessonPolicy.LatestRecordedTime(p,_store.State.ActiveSkills.GetValueOrDefault(id)))return(false,false,"bandage_use_clock_stale","rejected",null);
  bool handed=false;int published=0;
  try
  {
   BusinessStore.Validate(_store.State);
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
   var np=next.AdventurePlayers[id];var na=next.Gameplay.Actors[id];var item=np.Inventory.Items[q.InstanceId];int restored=Math.Min(20,np.MaxHp-np.Hp);
   if(restored<=0)return(false,false,"bandage_use_full_health","rejected",null);
   var birth=np.OrdinaryCrafting!.Receipts.Single(x=>x.Status=="completed"&&x.RecipeId==2&&x.ItemInstanceId==item.InstanceId);
   np.BandageUses??=new();np.BandageUses.Receipts.Add(new(request.RequestId,OrdinaryBandageUsePolicy.Hash(q),q,item,birth.RequestId,now,np.Hp+restored,restored));
   np.Inventory.BagSlots[q.BagCell]=0;np.Inventory.Items.Remove(q.InstanceId);np.Hp+=restored;np.Revision++;na.Revision++;
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(_store.State))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return(false,false,"bandage_use_snapshot_capacity","rejected",null);
   code=BandageUseGate(peer);
   if(code!=""||!ReferenceEquals(_store.State.AdventurePlayers[id],p)||!ReferenceEquals(_store.State.Gameplay.Actors[id],a)||p.Revision!=q.ExpectedPlayerRevision||a.Revision!=q.ExpectedActorRevision||_adventureMovement.State(id,peer.Id)!=m)return(false,false,"bandage_use_commit_fence","rejected",null);
   handed=true;_store.CommitStarterStory(next,()=>
   {
    if(++published!=1){ordinaryBandageUseFaulted=true;return;}
    p.Inventory=np.Inventory;p.BandageUses=np.BandageUses;p.Hp=np.Hp;p.Revision=np.Revision;a.Revision=na.Revision;
   });
   if(published!=1||ordinaryBandageUseFaulted)throw new InvalidOperationException("bandage_use_publish_uncertain");
   return(true,false,"","committed",new(request.RequestId,q,q.ExpectedUseRevision+1,np.Hp,restored));
  }
  catch
  {
   if(handed){ordinaryBandageUseFaulted=true;_unpublishedRecoveryRequired=true;_store.LatchWholeTransitionRecoveryRequired();return(false,false,"bandage_use_save_unknown","unknown",null);}
   throw;
  }
 }
}
