using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

internal sealed record NewOrdinaryPlayerLifeUpdate(NewOrdinaryPlayerLifeState State,bool Revived,bool Damaged=false);
// Admission only: never creates health, healing, a world entry or a damage event.
internal sealed class NewOrdinaryPlayerLifeClientState
{
 private object? transport;
 private long local,lastLocal,receive,nextRequest,entryWorldRevision,observedRevision;
 private NewOrdinaryPlayerLifeScope? scope,observed;
 private bool complete,reviveEntry;
 private NewOrdinaryPlayerLifeRead? readPending;
 private NewOrdinaryPlayerLifeRevive? revivePending;
 private NewOrdinaryPlayerLifeState? reviveBefore;
 private (NewOrdinaryPlayerLifeScope From,long Revision,uint Target)? travel;
 private double requestAt;private long damageSequence;
 internal NewOrdinaryPlayerLifeState? State{get;private set;}
 internal bool Active=>scope is not null;
 internal bool WorldAdmitted=>State is{} s&&complete&&observed==s.Scope&&observedRevision>=s.WorldRevision&&travel is null;
 internal bool CanAct=>WorldAdmitted&&State!.Hp>0&&revivePending is null;
 internal bool CanRevive=>WorldAdmitted&&State!.Hp==0&&revivePending is null;
 internal bool IsDead=>State is{Hp:0}||reviveEntry&&!WorldAdmitted;
 internal bool RevivePending=>revivePending is not null;
 internal bool AwaitingReviveEntry=>reviveEntry&&!WorldAdmitted;
 internal bool Matches(long own,object connection,long reader)=>Active&&own==local&&ReferenceEquals(connection,transport)&&reader==receive;
 internal void Join(long own,object connection,long reader,NewOrdinaryPlayerLifeScope initial,long revision)
 {
  NewConfiguredOrdinaryPlayerLifeProtocol.Validate(initial);
  if(own<1||own<=lastLocal||connection is null||reader<1||revision<1)throw new InvalidDataException("ordinary_life_client_join_owner");
  Invalidate();local=lastLocal=own;transport=connection;receive=reader;scope=initial;entryWorldRevision=revision;
 }
 private bool SameSession(NewOrdinaryPlayerLifeScope value)=>scope is{} s&&value.CharacterId==s.CharacterId&&value.ConnectionGeneration==s.ConnectionGeneration;
 private bool ExpectedNewWorld(NewOrdinaryPlayerLifeScope value)=>
  revivePending is{} r&&r.Scope.MapEpoch<long.MaxValue&&value.MapEpoch==r.Scope.MapEpoch+1&&value.MapId==r.Scope.MapId&&value.RuntimeMapId==r.Scope.RuntimeMapId||
  travel is{} t&&t.From.MapEpoch<long.MaxValue&&value.MapEpoch==t.From.MapEpoch+1&&value.MapId==t.Target;
 internal void ObserveWorld(long own,object connection,long reader,NewOrdinaryPlayerLifeScope world,long revision,bool fullRosterAckAndMonsterHealth)
 {
  if(!Matches(own,connection,reader))return;NewConfiguredOrdinaryPlayerLifeProtocol.Validate(world);
  if(!SameSession(world)||revision<1)return;
  if(observed is{} previous&&(world.MapEpoch<previous.MapEpoch||world.MapEpoch==previous.MapEpoch&&revision<observedRevision))return;
  if(world!=scope&&!ExpectedNewWorld(world))throw new InvalidDataException("ordinary_life_unproven_world_entry");
  observed=world;observedRevision=revision;complete=fullRosterAckAndMonsterHealth;
  if(WorldAdmitted)reviveEntry=false;
 }
 private static bool SameHealth(NewOrdinaryPlayerLifeState a,NewOrdinaryPlayerLifeState b)=>
  a.LifeSequence==b.LifeSequence&&a.HealthRevision==b.HealthRevision&&a.Hp==b.Hp&&a.MaxHp==b.MaxHp&&a.Phase==b.Phase&&a.DeathNonce==b.DeathNonce;
 private static bool RootNotOlder(NewOrdinaryPlayerLifeState old,NewOrdinaryPlayerLifeState next)
 {
  if(next.StoreRevision<old.StoreRevision)return false;
  if(next.StoreRevision==old.StoreRevision&&next.AggregateSha256!=old.AggregateSha256)throw new InvalidDataException("ordinary_life_store_revision_alias");
  return true;
 }
 internal NewOrdinaryPlayerLifeRead? BeginRead(long own,object connection,long reader)
 {
  if(!Matches(own,connection,reader)||!complete||observed is null||readPending is not null||revivePending is not null||nextRequest==long.MaxValue)return null;
  readPending=new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++nextRequest,observed,observedRevision);return readPending;
 }
 internal NewOrdinaryPlayerLifeRevive? BeginRevive(long own,object connection,long reader,double now)
 {
  if(!Matches(own,connection,reader)||!CanRevive||!double.IsFinite(now)||now<0||nextRequest==long.MaxValue)return null;
  var s=State!;reviveBefore=s;revivePending=new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,++nextRequest,s.Scope,observedRevision,s.LifeSequence,s.HealthRevision,s.DeathNonce);requestAt=now;readPending=null;return revivePending;
 }
 internal bool ReviveUnconfirmed(double now)=>revivePending is not null&&double.IsFinite(now)&&now>=requestAt+5000;
 internal bool BeginTravel(long own,object connection,long reader,uint target,long revision)
 {
  if(!Matches(own,connection,reader)||!CanAct||State is null||target==0||revision!=observedRevision||travel is not null)return false;
  travel=(State.Scope,revision,target);readPending=null;complete=false;return true;
 }
 internal void RejectTravel(long own,object connection,long reader,long epoch,long revision)
 {
  if(!Matches(own,connection,reader)||travel is not{} t||epoch!=t.From.MapEpoch||revision<t.Revision)return;
  travel=null; // Only subsequent current world observation can re-admit input.
 }
 internal NewOrdinaryPlayerLifeUpdate? Accept(long own,object connection,long reader,NewOrdinaryPlayerLifeMessage message,NewConfiguredAll31HealthRow? attacker=null)
 {
  if(!Matches(own,connection,reader))return null;NewConfiguredOrdinaryPlayerLifeProtocol.Validate(message);
  var next=message.State;if(!SameSession(next.Scope))return null;
  if(message.Code=="Damaged")
  {
   if(State is not{Hp:>0} current||message.Previous is not{} previous||message.Damage is not{} proof||
    next.Scope!=scope||observed!=scope||next.HealthRevision<=current.HealthRevision||proof.EventSequence<=damageSequence)return null;
   if(previous.Scope!=current.Scope||previous.WorldRevision!=observedRevision||previous.WorldRevision<current.WorldRevision||
    !SameHealth(current,previous)||!RootNotOlder(current,previous)||
    attacker is null||attacker.EntityId!=proof.AttackerEntityId||attacker.Generation!=proof.AttackerGeneration||
    attacker.TargetRevision!=proof.AttackerRevision||attacker.Hp<=0||attacker.LifeId!=$"{current.Scope.InstanceId}:{attacker.EntityId}:{attacker.Generation}")return null;
   // Complete health proof was checked by the shared protocol; attacker is supplied
   // only from Main's current full registry/health publication, never from this packet.
   damageSequence=proof.EventSequence;State=next;readPending=null;
   if(next.Hp==0)travel=null;
   return new(next,false,true);
  }
  if(message.Code=="Revived")
  {
   if(revivePending is not{} request||reviveBefore is not{} held||message.RequestId!=request.RequestId||message.Previous is not{} previous||State is not{Hp:0} current)return null;
   if(previous.Scope!=request.Scope||previous.WorldRevision!=request.WorldRevision||previous.LifeSequence!=request.LifeSequence||previous.HealthRevision!=request.HealthRevision||previous.DeathNonce!=request.DeathNonce||!SameHealth(held,previous)||!SameHealth(current,previous)||!RootNotOlder(current,previous))return null;
   scope=next.Scope;entryWorldRevision=next.WorldRevision;State=next;revivePending=null;reviveBefore=null;readPending=null;travel=null;reviveEntry=true;
   if(WorldAdmitted)reviveEntry=false;return new(next,true);
  }
  bool readReply=readPending is{} read&&message.RequestId==read.RequestId&&next.Scope==read.Scope&&next.WorldRevision>=read.WorldRevision;
  bool reviveReply=revivePending is{} pending&&message.RequestId==pending.RequestId&&next.Scope==pending.Scope;
  if(!message.Accepted)
  {
   if(!readReply&&!reviveReply||State is not{} current||next.Scope!=current.Scope||!SameHealth(current,next)||!RootNotOlder(current,next))return null;
   State=next;if(readReply)readPending=null;if(reviveReply){revivePending=null;reviveBefore=null;}return new(next,false);
  }
  if(message.Code!="Snapshot"||message.RequestId!=0&&!readReply)return null;
  if(next.WorldRevision<entryWorldRevision)return null;
  if(State is null)
  {
   if(next.Scope!=scope)return null;
   // A durable reconnect can legitimately start injured/dead or at a later life.
   State=next;if(readReply)readPending=null;return new(next,false);
  }
  var old=State;
  if(next.LifeSequence<old.LifeSequence||next.HealthRevision<old.HealthRevision||!RootNotOlder(old,next))return null;
  if(!SameHealth(old,next))
  {
   // A genuine revive entry may be observed before its proof. It is not a heal.
   if(revivePending is not null&&ExpectedNewWorld(next.Scope))return null;
   throw new InvalidDataException("ordinary_life_snapshot_changed_health_without_proof");
  }
  if(next.Scope!=scope)
  {
   if(travel is null||!ExpectedNewWorld(next.Scope)||observed!=next.Scope||!complete||next.WorldRevision>observedRevision)return null;
   scope=next.Scope;entryWorldRevision=next.WorldRevision;travel=null;
  }
  else if(next.WorldRevision<old.WorldRevision)return null;
  State=next;if(readReply)readPending=null;return new(next,false);
 }
 internal void Invalidate()
 {transport=null;local=receive=0;scope=observed=null;entryWorldRevision=observedRevision=0;complete=reviveEntry=false;State=null;readPending=null;revivePending=null;reviveBefore=null;travel=null;requestAt=0;damageSequence=0;}
}
