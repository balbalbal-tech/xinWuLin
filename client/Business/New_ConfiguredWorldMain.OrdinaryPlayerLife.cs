using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewOrdinaryPlayerLifeClientState ordinaryLife=new();
 private string ordinaryLifeCharacter="";private long ordinaryLifeServerGeneration,ordinaryLifeAckEpoch;
 private readonly HashSet<int> ordinaryLifeAckPages=new();private int ordinaryLifeAckCount;
 private double ordinaryLifeWaitAt;
 private bool OrdinaryPlayerLifeEnabled=>ordinaryLife.Active;
 private bool OrdinaryLifeOwnerCurrent
 {get{var lease=connection.CaptureReceiveLease();return !exiting&&connection.Connected&&lease.CanDrain&&ordinaryLife.Matches(generation,connection,lease.Generation);}}
 private bool OrdinaryLifeWorldCurrent=>OrdinaryLifeOwnerCurrent&&ready&&position is{} p&&mountedEpoch==p.MapEpoch&&
  all31Scope?.ConnectionGeneration==generation&&all31Scope.MapEpoch==p.MapEpoch&&all31Client.HasPublished&&
  ordinaryLifeAckEpoch==p.MapEpoch&&ordinaryLifeAckCount>0&&ordinaryLifeAckPages.Count==ordinaryLifeAckCount&&
  ordinaryLife.State is{} s&&s.Scope.MapId==p.ClientMapId&&s.Scope.RuntimeMapId==p.RuntimeMapId&&s.Scope.MapEpoch==p.MapEpoch&&
  s.Scope.InstanceId==all31Client.InstanceId&&s.WorldRevision<=p.Revision;
 private bool OrdinaryPlayerLifeAllowsAction=>!OrdinaryPlayerLifeEnabled||OrdinaryLifeWorldCurrent&&ordinaryLife.CanAct;
 private bool OrdinaryPlayerLifeHeroDead=>OrdinaryPlayerLifeEnabled&&ordinaryLife.IsDead;
 private NewOrdinaryPlayerLifeState? CurrentOrdinaryPlayerLifeDisplay=>OrdinaryLifeWorldCurrent&&ordinaryLife.WorldAdmitted?ordinaryLife.State:null;
 private bool OrdinaryPlayerLifeCanRevive=>OrdinaryLifeWorldCurrent&&ordinaryLife.CanRevive;
 private bool OrdinaryPlayerLifeRevivePending=>ordinaryLife.RevivePending;
 private bool OrdinaryPlayerLifeReviveUnconfirmed=>ordinaryLife.ReviveUnconfirmed(FieldAiNow);
 private void RetireOrdinaryPlayerLifeSession()
 {RetireOrdinaryWarningSession();ordinaryLife.Invalidate();ordinaryLifeCharacter="";ordinaryLifeServerGeneration=ordinaryLifeAckEpoch=0;ordinaryLifeAckPages.Clear();ordinaryLifeAckCount=0;RetireOrdinaryPlayerLifeView();}
 private void AdmitOrdinaryPlayerLifeJoin(NewConfiguredWorldJoinResult join)
 {
  if(join.OrdinaryPlayerLifeMode is null&&join.OrdinaryPlayerLifeCharacterId is null&&join.OrdinaryPlayerLifeConnectionGeneration is null)return;
  if(options?.ManualLevelEnabled!=true||options.All31CombatEnabled!=true||options.FieldAiEnabled||PlayerHealthEnabled||
   join.OrdinaryPlayerLifeMode!=NewConfiguredOrdinaryPlayerLifeProtocol.Mode||join.OrdinaryPlayerLifeCharacterId is not{Length:>0} character||
   join.OrdinaryPlayerLifeConnectionGeneration is not >0||join.OrdinaryPlayerLifeConnectionGeneration!=join.GuideConnectionGeneration||
   join.OrdinaryReactionCharacterId is{} reactionCharacter&&reactionCharacter!=character||join.Position is null||join.All31CombatInstanceId is null)
   throw new InvalidDataException("ordinary_life_join_owner");
  var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)throw new InvalidDataException("ordinary_life_join_receive_retired");
  var p=join.Position;ordinaryLifeCharacter=character;ordinaryLifeServerGeneration=join.OrdinaryPlayerLifeConnectionGeneration.Value;
  ordinaryLife.Join(generation,connection,lease.Generation,new(character,ordinaryLifeServerGeneration,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,join.All31CombatInstanceId),p.Revision);
  ordinaryLifeWaitAt=FieldAiNow;
 }
 private void BeginOrdinaryLifeRosterEntry()
 {if(!OrdinaryPlayerLifeEnabled||position is not{} p)return;ordinaryLifeAckEpoch=p.MapEpoch;ordinaryLifeAckPages.Clear();ordinaryLifeAckCount=0;ordinaryLifeWaitAt=FieldAiNow;}
 private void CompleteOrdinaryLifeRosterPage(int own,object transport,int receive,NewConfiguredWorldRosterPage page)
 {
  if(!OrdinaryPlayerLifeEnabled||!ordinaryLife.Matches(own,transport,receive)||!ReferenceEquals(transport,connection)||own!=generation||!connection.IsReceiveGeneration(receive)||!connection.Connected||page.MapEpoch!=ordinaryLifeAckEpoch)return;
  if(page.Pages<1||page.Page<0||page.Page>=page.Pages||ordinaryLifeAckCount!=0&&ordinaryLifeAckCount!=page.Pages)throw new InvalidDataException("ordinary_life_ack_pages");
  ordinaryLifeAckCount=page.Pages;ordinaryLifeAckPages.Add(page.Page);ObserveOrdinaryPlayerLifeWorld();
 }
 private void ObserveOrdinaryPlayerLifeWorld()
 {
  if(!OrdinaryLifeOwnerCurrent||position is not{} p||all31Scope?.MapEpoch!=p.MapEpoch||!all31Client.HasPublished)return;
  var lease=connection.CaptureReceiveLease();
  ordinaryLife.ObserveWorld(generation,connection,lease.Generation,new(ordinaryLifeCharacter,ordinaryLifeServerGeneration,p.ClientMapId,p.RuntimeMapId,p.MapEpoch,all31Client.InstanceId),p.Revision,
   ready&&mountedEpoch==p.MapEpoch&&ordinaryLifeAckEpoch==p.MapEpoch&&ordinaryLifeAckCount>0&&ordinaryLifeAckPages.Count==ordinaryLifeAckCount);
  ApplyOrdinaryPlayerLifeVisual();RefreshOrdinaryPlayerLifeView();
 }
 private void ApplyOrdinaryPlayerLifeVisual()
 {
  if(!OrdinaryPlayerLifeEnabled||ordinaryLife.State is null||hero is null||map is null||position is null)return;
  if(!OrdinaryPlayerLifeHeroDead&&!hero.Dead)return;
  hero.UpdateState(map.RenderConfiguredActorPosition(position.X,position.Z),false,OrdinaryPlayerLifeHeroDead,snap:OrdinaryPlayerLifeHeroDead);
 }
 private void AcceptOrdinaryPlayerLife(NewOrdinaryPlayerLifeMessage message)
 {
  if(!OrdinaryLifeOwnerCurrent)return;var lease=connection.CaptureReceiveLease();bool wasDead=ordinaryLife.IsDead;
  var update=ordinaryLife.Accept(generation,connection,lease.Generation,message,CurrentOrdinaryDamageAttacker(message));if(update is null)return;
  if(update.State.Hp==0&&!wasDead){RetireOrdinaryWarning();CancelClickAttack();RetireInventory();RetirePlayerGameplayForDeath();}
  if(update.Damaged&&message.Damage is{} proof)
  {
   ObserveOrdinaryReceivedNumber(update.State,proof);
   SetMeta("ordinary_player_damage_sequence",proof.EventSequence);SetMeta("ordinary_player_damage_attacker",proof.AttackerEntityId);
   // Admission already consumed the authoritative event. Player death does not revoke
   // this last attacker's visual receipt; no CanAct gate and no inferred local heading.
   bool displayed=presentation?.ApplyOrdinaryAttackCue(generation,update.State,proof)==true;
   SetMeta("ordinary_attack_cue_applied",displayed);
  }
  if(update.Revived)ordinaryLifeWaitAt=FieldAiNow;
  ObserveOrdinaryPlayerLifeWorld();ApplyOrdinaryPlayerLifeVisual();RefreshOrdinaryPlayerLifeView();
 }
 private NewConfiguredAll31HealthRow? CurrentOrdinaryDamageAttacker(NewOrdinaryPlayerLifeMessage message)
 {
  if(message.Code!="Damaged"||message.Damage is not{} proof||!OrdinaryLifeOwnerCurrent||options?.FieldAiEnabled==true||
   !ready||position is not{} p||mountedEpoch!=p.MapEpoch||all31Scope?.ConnectionGeneration!=generation||all31Scope.MapEpoch!=p.MapEpoch||
   !all31Client.HasPublished||all31MapRegistry is null||all31MapRegistry.MapId!=p.ClientMapId||
   message.State.Scope.MapId!=p.ClientMapId||message.State.Scope.MapEpoch!=p.MapEpoch||message.State.Scope.InstanceId!=all31Client.InstanceId||
   !all31MapRegistry.Candidates.TryGetValue(proof.AttackerEntityId,out var source)||source.Role!="Monster"||source.SourceTable!="creature_spawn"||
   !source.SourceJoinCombat||source.SourceUndead||!all31Client.Published.TryGetValue(proof.AttackerEntityId,out var health))return null;
  return health;
 }
 private bool BeginOrdinaryPlayerLifeTravel(NewConfiguredPortal portal)
 {
  if(!OrdinaryPlayerLifeAllowsAction||position is null||!BeginFieldManualTravel())return false;
  RetireOrdinaryWarning(); // Capture exact old VisibilityCancel before local travel removes CanAct.
  var lease=connection.CaptureReceiveLease();if(!ordinaryLife.BeginTravel(generation,connection,lease.Generation,portal.TargetClientMapId,position.Revision))return false;
  ordinaryLifeWaitAt=FieldAiNow;RefreshOrdinaryPlayerLifeView();return true;
 }
 private void RejectOrdinaryPlayerLifeTravel(NewConfiguredWorldRejected value)
 {
  if(!OrdinaryLifeOwnerCurrent||value.NpcRequestId is not null)return;var lease=connection.CaptureReceiveLease();
  ordinaryLife.RejectTravel(generation,connection,lease.Generation,value.MapEpoch,value.Revision);ObserveOrdinaryPlayerLifeWorld();
 }
 private bool RequestOrdinaryPlayerRevive()
 {
  if(!OrdinaryPlayerLifeCanRevive)return false;var lease=connection.CaptureReceiveLease();
  var request=ordinaryLife.BeginRevive(generation,connection,lease.Generation,FieldAiNow);if(request is null)return false;
  RefreshOrdinaryPlayerLifeView();_ =SendOrdinaryPlayerRevive(request,generation,connection,lease.Generation);return true;
 }
 private async Task SendOrdinaryPlayerRevive(NewOrdinaryPlayerLifeRevive request,int own,GameConnection transport,int receive)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  try
  {
   int outcome=-1;
   await transport.SendPacketObservedAsync(new Packet(NewConfiguredOrdinaryPlayerLifeProtocol.Revive,WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(own==generation&&ReferenceEquals(transport,connection)&&ordinaryLife.Matches(own,transport,receive)&&
    (Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.IsReceiveGeneration(receive)||!transport.Connected))
    Fail("NEW普通复活发送未确认；不自动重试，请显式重连核对");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(own==generation&&ReferenceEquals(transport,connection))Fail("NEW普通复活发送未确认："+e.Message);}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendOrdinaryPlayerRevive_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void TickOrdinaryPlayerLife()
 {
  if(!OrdinaryPlayerLifeEnabled)return;
  if(!OrdinaryLifeOwnerCurrent){RetireOrdinaryPlayerLifeView();return;}
  if(!ordinaryLife.WorldAdmitted&&!ordinaryLife.RevivePending&&FieldAiNow-ordinaryLifeWaitAt>30000){Fail("NEW持久生命或真实入场未确认；未解锁行动，请显式重连");return;}
  ApplyOrdinaryPlayerLifeVisual();RefreshOrdinaryPlayerLifeView();
 }
}

