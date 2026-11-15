using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCrafting;
using Jianxia2.BusinessHost.OrdinaryStorage;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryLoafDiscard;
internal sealed record LoafDiscardCaller(uint CharacterId,int Generation,string Account,long OwnerToken);
internal sealed record LoafDiscardResult(bool Accepted,bool Saved,string Code,string Outcome="unknown",bool WasReplay=false,OrdinaryLoafDiscardAcknowledgement? Ack=null);
// Caller serializes all entry points under the existing Host gate.
internal sealed class OrdinaryLoafDiscardService
{
 private readonly OnlineState state;
 private readonly Func<bool> saved;
 private readonly Func<long> now;
 private readonly Action<OnlineState,Action,Action> commit;
 private sealed record Admission(uint Character,int Generation,string Token,long Player,long Actor,AdventurePosition Position,string Movement,int Map,long Issued);
 private readonly Dictionary<long,Admission> admissions=[];
 private bool executing,faulted;
 internal bool Faulted=>faulted;
 internal OrdinaryLoafDiscardService(OnlineState state,Func<bool> saved,Func<long> now,Action<OnlineState,Action,Action> commit)
 {this.state=state;this.saved=saved;this.now=now;this.commit=commit;}
 internal void Retire(long peer,uint? character=null)
 {if(admissions.TryGetValue(peer,out var a)&&(!character.HasValue||a.Character==character))admissions.Remove(peer);}
 internal void Prune(Func<long,uint,AdventureMovementState?> movement)
 {
  foreach(var pair in admissions.ToArray())
  {
   var x=pair.Value;var m=movement(pair.Key,x.Character);
   if(m is null||!state.AdventurePlayers.TryGetValue(x.Character,out var p)||!state.Gameplay.Actors.TryGetValue(x.Character,out var a)||
    p.CharacterGeneration!=x.Generation||a.Generation!=x.Generation||p.Revision!=x.Player||a.Revision!=x.Actor||p.Position!=x.Position||
    m.Session!=x.Movement||m.PositionRevision!=x.Player||m.GsMap!=x.Map||m.Moving||!m.Saved||now()-x.Issued is <0 or >=60000)
    admissions.Remove(pair.Key);
  }
 }
 private void RetireCharacter(uint id){foreach(long peer in admissions.Where(x=>x.Value.Character==id).Select(x=>x.Key).ToArray())admissions.Remove(peer);}
 private bool Owner(LoafDiscardCaller c,out StoredAdventurePlayer p,out LearningActor a)
 {
  p=null!;a=null!;
  if(c.OwnerToken<=0||!state.Characters.TryGetValue(c.CharacterId,out var owner)||owner.Account!=c.Account||owner.ProvenanceKind!=AdventureInitialPolicy.ProvenanceKind||
   !state.AdventurePlayers.TryGetValue(c.CharacterId,out var player)||!state.Gameplay.Actors.TryGetValue(c.CharacterId,out var actor)||player.CharacterGeneration!=c.Generation||actor.Generation!=c.Generation||
   !OrdinaryBagMovePolicy.OrdinaryOwner(state,player))return false;
  p=player;a=actor;return true;
 }
 private string Gate(LoafDiscardCaller c,AdventureMovementState m,Func<bool,string> authority,bool full,bool ownExecution=false)
 {
  string code=authority(full);if(code.Length!=0)return code;
  if(!Owner(c,out var p,out var a))return "loaf_discard_owner";
  if(m.CharacterId!=c.CharacterId||m.CharacterGeneration!=c.Generation||m.PositionRevision!=p.Revision||m.GsMap!=p.Position.Map||m.GsMap is not(100 or 204))return "loaf_discard_position_stale";
  if(faulted||executing&&!ownExecution)return "loaf_discard_recovery_required";
  if(!full)return "";
  if(!saved())return "loaf_discard_save_pending";
  if(m.CharacterId!=c.CharacterId||m.CharacterGeneration!=c.Generation||m.GsMap is not(100 or 204)||!m.Saved||m.Moving||m.PositionRevision!=p.Revision||p.Hp<=0||a.Travel is not{FightState:0})return "loaf_discard_actor_unavailable";
  if(OrdinaryCraftingPolicy.Pending(p)is not null||OrdinaryCraftingRestHistory.Pending(p)is not null||p.OrdinaryGrowth?.Receipts.LastOrDefault()?.Timer is{Completed:false})return "loaf_discard_activity_pending";
  return "";
 }
 private bool Current(LoafDiscardCaller c,StoredAdventurePlayer p,LearningActor a,AdventureMovementState m,Admission? x)=>x is not null&&
  x.Character==c.CharacterId&&x.Generation==c.Generation&&x.Player==p.Revision&&x.Actor==a.Revision&&x.Position==p.Position&&x.Movement==m.Session&&x.Map==m.GsMap&&
  m.PositionRevision==p.Revision&&now()-x.Issued is >=0 and <60000;
 private static OrdinaryLoafDiscardAcknowledgement Ack(LoafDiscardReceipt r)=>new(){OriginalRequestId=r.RequestId,Intent=r.Intent,DiscardRevision=r.Command.ExpectedDiscardRevision+1,PlayerRevision=r.Command.ExpectedPlayerRevision+1,ActorRevision=r.Command.ExpectedActorRevision+1};
 private static bool Nonce(string? s)=>s is{Length:32}&&s.All(c=>char.IsAsciiHexDigit(c)&&!char.IsAsciiLetterUpper(c));
 private LoafDiscardResult Reject(string code)=>new(false,!faulted&&saved(),code,"rejected");
 internal LoafDiscardResult Read(LoafDiscardCaller c,AdventureMovementState m,Func<bool,string> authority,OrdinaryLoafDiscardReadRequest request)
 {
  string code=Gate(c,m,authority,false);if(code.Length!=0)return Reject(code);
  if(request.Version!=1||request.Generation!=c.Generation||request.MovementSession!=m.Session)return Reject("loaf_discard_read_stale");
  BusinessStore.Validate(state);Retire(c.OwnerToken);
  code=Gate(c,m,authority,true);
  if(code.Length==0&&Owner(c,out var p,out var a))admissions[c.OwnerToken]=new(c.CharacterId,c.Generation,Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(),p.Revision,a.Revision,p.Position,m.Session,m.GsMap,now());
  return new(true,!faulted&&saved(),code,"read");
 }
 internal OrdinaryLoafDiscardState? View(LoafDiscardCaller c,AdventureMovementState m,Func<bool,string> authority)
 {
  if(Gate(c,m,authority,false).Length!=0||!Owner(c,out var p,out var a))return null;
  string code=Gate(c,m,authority,true);var admission=admissions.GetValueOrDefault(c.OwnerToken);
  bool current=Current(c,p,a,m,admission);
  if(code.Length==0&&!current)code="loaf_discard_read_required";
  int count=p.LoafDiscards?.Receipts.Count??0;
  bool completed=p.NoviceHunting?.Completions.ContainsKey(282)==true;
  var items=p.Inventory.BagSlots.Select((id,cell)=>(id,cell)).Where(x=>x.id>0&&OrdinaryLoafDiscardPolicy.CandidateCode(p,p.LoafDiscards,new(c.Generation,p.Revision,a.Revision,count,x.id,1,x.cell))=="")
   .Select(x=>new OrdinaryLoafDiscardItem(x.id,1,x.cell)).ToArray();
  if(code.Length==0&&!completed)code="loaf_discard_complete282_first";
  if(code.Length==0&&count>=OrdinaryLoafDiscardPlan.MaximumReceipts)code="loaf_discard_history_full";
  if(code.Length==0&&items.Length==0)code="loaf_discard_no_item";
  return new(){CharacterId=c.CharacterId,Generation=c.Generation,PlayerRevision=p.Revision,ActorRevision=a.Revision,PositionRevision=m.PositionRevision,MovementSession=m.Session,GsMap=m.GsMap,
   AdmissionToken=current?admission!.Token:"",Saved=!faulted&&saved(),Completed282=completed,CanDiscard=code.Length==0,DiscardRevision=count,Code=code,Items=items};
 }
 internal LoafDiscardResult Check(LoafDiscardCaller c,AdventureMovementState m,Func<bool,string> authority,OrdinaryLoafDiscardCheckRequest request)
 {
  string code=Gate(c,m,authority,false);if(code.Length!=0)return Reject(code);
  if(!saved())return Reject("loaf_discard_save_pending");
  if(request.Version!=1||!Nonce(request.OriginalRequestId)||!OrdinaryLoafDiscardPolicy.IntentShape(request.Intent)||request.Intent.Command.Generation!=c.Generation)return Reject("loaf_discard_invalid");
  BusinessStore.Validate(state);var p=state.AdventurePlayers[c.CharacterId];
  var prior=p.LoafDiscards?.Receipts.SingleOrDefault(r=>r.RequestId==request.OriginalRequestId);
  if(prior is not null)return prior.Intent==request.Intent?new(true,true,"","committed",true,Ack(prior)):Reject("loaf_discard_id_conflict");
  RetireCharacter(c.CharacterId);
  return new(true,true,"loaf_discard_not_committed","not_committed",false,new(){OriginalRequestId=request.OriginalRequestId,Intent=request.Intent});
 }
 internal LoafDiscardResult Discard(LoafDiscardCaller c,AdventureMovementState m,Func<bool,string> authority,OrdinaryLoafDiscardRequest request)
 {
  string code=Gate(c,m,authority,true);if(code.Length!=0)return Reject(code);
  if(request.Version!=1||!Nonce(request.RequestId)||!OrdinaryLoafDiscardPolicy.IntentShape(request.Intent)||request.Intent.Command.Generation!=c.Generation)return Reject("loaf_discard_invalid");
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var intent=request.Intent;var q=intent.Command;
  BusinessStore.Validate(state);
  var prior=p.LoafDiscards?.Receipts.SingleOrDefault(r=>r.RequestId==request.RequestId);
  if(prior is not null)return prior.Intent==intent?new(true,true,"","committed",true,Ack(prior)):Reject("loaf_discard_id_conflict");
  var admission=admissions.GetValueOrDefault(c.OwnerToken);
  bool Cuts()=>Current(c,p,a,m,admission)&&ReferenceEquals(admissions.GetValueOrDefault(c.OwnerToken),admission)&&intent.AdmissionToken==admission!.Token&&intent.MovementSession==m.Session&&intent.GsMap==m.GsMap&&intent.PositionRevision==m.PositionRevision&&q.ExpectedPlayerRevision==p.Revision&&q.ExpectedActorRevision==a.Revision&&q.ExpectedDiscardRevision==(p.LoafDiscards?.Receipts.Count??0);
  if(!Cuts())return Reject("loaf_discard_admission_stale");
  code=OrdinaryLoafDiscardPolicy.CandidateCode(p,p.LoafDiscards,q);if(code.Length!=0)return Reject(code);
  if(!OrdinaryLoafDiscardPlan.TryPlan(q,p.Revision,a.Revision,p.LoafDiscards?.Receipts.Count??0,p.Inventory.NextInstanceId,AdventureInitialPolicy.MaximumRevision,checked(OrdinaryStoragePolicy.ReservedRevisions(p)+FactionTravel.FactionTravelPolicy.ReservedRevisions(p)),out var plan))return Reject("loaf_discard_revision_exhausted");
  if(!OrdinaryLoafDiscardWireBudget.FitsMaximumReply())return Reject("loaf_discard_reply_capacity");
  int published=0;bool handoff=false;executing=true;
  try
  {
   var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json),BusinessStore.Json)!;
   var np=next.AdventurePlayers[c.CharacterId];var na=next.Gameplay.Actors[c.CharacterId];var item=np.Inventory.Items[q.InstanceId];
   var completion=np.NoviceHunting!.Completions[282];var birth=np.OrdinaryCrafting!.Receipts.Single(r=>r.Status=="completed"&&r.RecipeId==1&&r.ItemInstanceId==q.InstanceId);
   var receipt=new LoafDiscardReceipt(request.RequestId,intent,item,birth.RequestId,completion.Revision,OrdinaryLoafDiscardPolicy.CompletionHash(completion),now());
   np.LoafDiscards??=new();np.LoafDiscards.Receipts.Add(receipt);np.Inventory.BagSlots[q.BagCell]=0;np.Inventory.Items.Remove(q.InstanceId);np.Revision=plan!.PlayerAfter;na.Revision=plan.ActorAfter;
   BusinessStore.Validate(next);
   if(!OnlineSnapshotCapacity.CanCommitStaged(next,OnlineSnapshotCapacity.ProtectedBytes(state))||!OnlineSnapshotCapacity.CanAdmitActor(next,0))return Reject("loaf_discard_snapshot_capacity");
   void Fence()
   {
    if(Gate(c,m,authority,true,true)!=""||!ReferenceEquals(state.AdventurePlayers.GetValueOrDefault(c.CharacterId),p)||!ReferenceEquals(state.Gameplay.Actors.GetValueOrDefault(c.CharacterId),a)||!Cuts())throw new InvalidOperationException("loaf_discard_context_changed");
   }
   Fence();handoff=true;
   commit(next,()=>{if(++published!=1){faulted=true;return;}p.Inventory=np.Inventory;p.LoafDiscards=np.LoafDiscards;p.Revision=np.Revision;a.Revision=na.Revision;RetireCharacter(c.CharacterId);},Fence);
   if(published!=1||faulted){faulted=true;return new(false,false,"loaf_discard_outcome_unknown");}
   return new(true,true,"","committed",false,Ack(receipt));
  }
  catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException or JsonException)
  {if(handoff||published!=0)faulted=true;return faulted?new(false,false,"loaf_discard_outcome_unknown"):Reject("loaf_discard_admission_failed");}
  catch{if(handoff||published!=0)faulted=true;throw;}
  finally{executing=false;}
 }
}

// Serialization-only upper bound: these are width witnesses, never gameplay state or a sent reply.
// All variable strings in this family are lowercase hex or bounded ASCII codes, not user labels.
internal static class OrdinaryLoafDiscardWireBudget
{
 internal static bool FitsMaximumReply()
 {
  var intent=new OrdinaryLoafDiscardIntent{AdmissionToken=new('f',64),MovementSession=new('f',32),PositionRevision=long.MaxValue,GsMap=int.MaxValue,
   Command=new(int.MaxValue,long.MaxValue,long.MaxValue,int.MaxValue,long.MaxValue,int.MaxValue,int.MaxValue)};
  var state=new OrdinaryLoafDiscardState{CharacterId=uint.MaxValue,Generation=int.MaxValue,ActorRevision=long.MaxValue,PlayerRevision=long.MaxValue,PositionRevision=long.MaxValue,
   GsMap=int.MaxValue,MovementSession=new('f',32),AdmissionToken=new('f',64),Saved=false,Completed282=false,CanDiscard=false,DiscardRevision=int.MaxValue,Code=new('x',128),
   Items=Enumerable.Range(0,OrdinaryLoafDiscardContract.BagCells).Select(_=>new OrdinaryLoafDiscardItem(long.MaxValue,int.MaxValue,int.MaxValue)).ToArray()};
  var reply=new OrdinaryLoafDiscardReply{RequestId=new('f',32),RequestOpcode=ushort.MaxValue,Accepted=false,Saved=false,WasReplay=false,Outcome="not_committed",Code=new('x',128),State=state,
   Acknowledgement=new(){OriginalRequestId=new('f',32),Intent=intent,DiscardRevision=int.MaxValue,PlayerRevision=long.MaxValue,ActorRevision=long.MaxValue}};
  return WireJson.Encode(reply).Length<=Math.Min(OrdinaryLoafDiscardContract.ReplyBytes,FrameCodec.MaxPayload);
 }
}
