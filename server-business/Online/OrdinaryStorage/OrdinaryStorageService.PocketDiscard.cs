using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
internal sealed record PocketDiscardResult(bool Accepted,bool Saved,string Code,string Outcome="unknown",bool WasReplay=false,OrdinaryBandageDiscardAck? Ack=null);
internal sealed partial class OrdinaryStorageService
{
 private sealed record PocketSession(string Token,uint Character,int Generation,long Player,long Actor,AdventurePosition Position,string Movement,long PositionRevision,int Map);
 private readonly Dictionary<long,PocketSession> pocketSessions=[];
 private void RetirePocketCharacter(uint id){foreach(var key in pocketSessions.Where(x=>x.Value.Character==id).Select(x=>x.Key).ToArray())pocketSessions.Remove(key);}
 private string PocketGate(StorageCaller c,AdventureMovementState m,Func<bool,string> authority,bool full)
 {
  string code=authority(full);if(code.Length!=0)return code;
  if(!Owner(c,out var p,out var a,out code)||!OrdinaryBagMovePolicy.OrdinaryOwner(state,p))return "pocket_discard_owner";
  if(faulted||executing||!saved())return "pocket_discard_recovery_required";
  if(!OrdinaryStoragePolicy.Unlocked(p))return "storage_locked";
  if(!full)return "";
  if(m.GsMap is not (100 or 204)||!m.Saved||m.Moving||p.Hp<=0||a.Travel is not{FightState:0})return "pocket_discard_actor_unavailable";
  if(OrdinaryCraftingPolicy.Pending(p)is not null||OrdinaryCraftingRestHistory.Pending(p)is not null||p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false})return "pocket_discard_activity_pending";
  return "";
 }
 internal PocketDiscardResult OpenPocketDiscard(StorageCaller c,AdventureMovementState m,Func<bool,string> authority)
 {
  string code=PocketGate(c,m,authority,true);if(code.Length!=0){pocketSessions.Remove(c.OwnerToken);return new(false,IsSaved&&saved(),code,"rejected");}
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];
  pocketSessions[c.OwnerToken]=new(Guid.NewGuid().ToString("N"),c.CharacterId,c.Generation,p.Revision,a.Revision,p.Position,m.Session,m.PositionRevision,m.GsMap);
  return new(true,true,"","read");
 }
 internal OrdinaryBandagePocketDiscardState? PocketDiscardView(StorageCaller c,AdventureMovementState m,Func<bool,string> authority)
 {
  if(authority(false).Length!=0||!Owner(c,out var p,out var a,out _)||!OrdinaryBagMovePolicy.OrdinaryOwner(state,p))return null;
  string code=PocketGate(c,m,authority,true);var session=pocketSessions.GetValueOrDefault(c.OwnerToken);
  bool current=session is not null&&session.Character==c.CharacterId&&session.Generation==c.Generation&&session.Player==p.Revision&&session.Actor==a.Revision&&session.Position==p.Position&&session.Movement==m.Session&&session.PositionRevision==m.PositionRevision&&session.Map==m.GsMap;
  if(code.Length==0&&!current)code="pocket_discard_read_required";
  var items=p.Inventory.BagSlots.Select((id,cell)=>(id,cell)).Where(x=>x.id>0&&OrdinaryBandageDiscardPolicy.Eligible(p,x.id)).Select(x=>new OrdinaryBandagePocketDiscardItem(x.id,p.Inventory.Items[x.id].Generation,x.cell,"自制绷带")).ToArray();
  int count=p.BandageDiscards?.Receipts.Count??0;
  if(code.Length==0&&count>=OrdinaryBandageDiscardRules.MaximumReceipts)code="bandage_discard_history_full";
  if(code.Length==0&&items.Length==0)code="bandage_discard_no_item";
  return new(){CharacterId=c.CharacterId,Generation=c.Generation,ActorRevision=a.Revision,PlayerRevision=p.Revision,PositionRevision=m.PositionRevision,GsMap=m.GsMap,MovementSession=m.Session,Session=current?session!.Token:"",Saved=IsSaved&&saved(),CanDiscard=code.Length==0,Code=code,DiscardRevision=count,Items=items};
 }
 internal PocketDiscardResult CheckPocketDiscard(StorageCaller c,AdventureMovementState m,Func<bool,string> authority,OrdinaryBandagePocketDiscardCheck request)
 {
  string code=PocketGate(c,m,authority,false);if(code.Length!=0)return new(false,IsSaved&&saved(),code);
  if(!OrdinaryCraftingPolicy.RequestValid(request.OriginalRequestId)||!OrdinaryBandageDiscardRules.Shape(request.Command)||request.Command.Generation!=c.Generation)return new(false,true,"pocket_discard_invalid","rejected");
  // No mutation, no warehouse Open/View. Only the authenticated, saved current root is evidence.
  BusinessStore.Validate(state);
  var p=state.AdventurePlayers[c.CharacterId];var prior=p.BandageDiscards?.Receipts.SingleOrDefault(x=>x.RequestId==request.OriginalRequestId);
  if(prior is not null)return prior.Command==request.Command?new(true,true,"","committed",true,new(prior.RequestId,prior.Command,prior.Command.ExpectedDiscardRevision+1)):new(false,true,"bandage_discard_id_conflict","rejected");
  // Retire all portable tokens for this character before absence is reported: a delayed
  // request bearing a previously issued token cannot mutate after this check.
  RetirePocketCharacter(c.CharacterId);
  return new(false,true,"pocket_discard_not_committed","not_committed");
 }
 internal PocketDiscardResult DiscardPocketBandage(StorageCaller c,AdventureMovementState m,Func<bool,string> authority,OrdinaryBandagePocketDiscardRequest request)
 {
  string code=PocketGate(c,m,authority,true);if(code.Length!=0)return new(false,IsSaved&&saved(),code,"rejected");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var q=request.Command;
  if(!OrdinaryCraftingPolicy.RequestValid(request.RequestId)||!OrdinaryBandageDiscardRules.Shape(q)||q.Generation!=c.Generation)return new(false,true,"pocket_discard_invalid","rejected");
  var prior=p.BandageDiscards?.Receipts.SingleOrDefault(x=>x.RequestId==request.RequestId);
  if(prior is not null)return prior.Command==q?new(true,true,"","committed",true,new(prior.RequestId,q,q.ExpectedDiscardRevision+1)):new(false,true,"bandage_discard_id_conflict","rejected");
  var session=pocketSessions.GetValueOrDefault(c.OwnerToken);
  if(session is null||request.Session is not{Length:32}||!request.Session.All(char.IsAsciiHexDigit)||session.Token!=request.Session||session.Character!=c.CharacterId||session.Generation!=c.Generation||session.Player!=p.Revision||session.Actor!=a.Revision||session.Position!=p.Position||session.Movement!=m.Session||session.PositionRevision!=m.PositionRevision||session.Map!=m.GsMap||request.MovementSession!=m.Session||request.PositionRevision!=m.PositionRevision)return new(false,true,"pocket_discard_session_stale","rejected");
  if(q.ExpectedPlayerRevision!=p.Revision||q.ExpectedActorRevision!=a.Revision||q.ExpectedDiscardRevision!=(p.BandageDiscards?.Receipts.Count??0))return new(false,true,"storage_revision_stale","rejected");
  if(p.Revision>=AdventureInitialPolicy.MaximumRevision-OrdinaryStoragePolicy.ReservedRevisions(p)||a.Revision>=long.MaxValue-OrdinaryStoragePolicy.ReservedRevisions(p))return new(false,true,"storage_revision_exhausted","rejected");
  if(q.ExpectedDiscardRevision>=OrdinaryBandageDiscardRules.MaximumReceipts)return new(false,true,"bandage_discard_history_full","rejected");
  if(q.BagCell>=p.Inventory.BagSlots.Count||p.Inventory.BagSlots[q.BagCell]!=q.InstanceId||!OrdinaryBandageDiscardPolicy.Eligible(p,q.InstanceId))return new(false,true,"bandage_discard_item_changed","rejected");
  if((p.BandageUses?.Receipts.Any(x=>x.RequestId==request.RequestId)??false)||(p.OrdinaryStorage?.Receipts.Any(x=>x.RequestId==request.RequestId)??false)||(p.OrdinaryStorage?.BagMoves?.Receipts.Any(x=>x.RequestId==request.RequestId)??false)||(p.OrdinaryStorage?.EmptyMoves?.Receipts.Any(x=>x.RequestId==request.RequestId)??false))return new(false,true,"bandage_discard_id_conflict","rejected");
  int published=0;bool handoff=false;executing=true;
  try
  {
   BusinessStore.Validate(state);
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
   var np=next.AdventurePlayers[c.CharacterId];var na=next.Gameplay.Actors[c.CharacterId];var item=np.Inventory.Items[q.InstanceId];
   np.BandageDiscards??=new();np.BandageDiscards.Receipts.Add(new(request.RequestId,q,item));np.Inventory.BagSlots[q.BagCell]=0;np.Inventory.Items.Remove(q.InstanceId);np.Revision++;na.Revision++;
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return new(false,true,"storage_snapshot_capacity","rejected");
   // executing belongs to this transaction; the external authority and saved/root identities
   // are rechecked without treating our own guard as a foreign pending operation.
   if(authority(true).Length!=0||!saved()||faulted||!ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(c.CharacterId),p)||!ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(c.CharacterId),a)||p.Revision!=q.ExpectedPlayerRevision||a.Revision!=q.ExpectedActorRevision||pocketSessions.GetValueOrDefault(c.OwnerToken)!=session)return new(false,IsSaved&&saved(),"pocket_discard_commit_fence","rejected");
   handoff=true;commit(next,()=>{if(++published!=1){faulted=true;return;}p.Inventory=np.Inventory;p.BandageDiscards=np.BandageDiscards;p.Revision=np.Revision;a.Revision=na.Revision;pocketSessions[c.OwnerToken]=session with{Player=np.Revision,Actor=na.Revision};});
   if(published!=1||faulted){faulted=true;return new(false,false,"pocket_discard_outcome_unknown");}
   return new(true,true,"","committed",false,new(request.RequestId,q,q.ExpectedDiscardRevision+1));
  }
  catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
  {if(handoff||published!=0)faulted=true;return new(false,IsSaved&&saved(),faulted?"pocket_discard_outcome_unknown":"pocket_discard_admission_failed",faulted?"unknown":"rejected");}
  finally{executing=false;}
 }
}
