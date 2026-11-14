using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Paired-version normal ordinary mode; unsupported independent profiles keep their legacy wire.
 [Export] public bool RequestOrdinaryMotion {get;set;}=true;
 private readonly NewOrdinaryMotionWireClient ordinaryMotionWire=new();
 private ActorView? ordinaryMotionActor;
 private NewMotionReceiveLease MotionReceiveLease()=>new(connection,generation,connection.CaptureReceiveLease().Generation);
 private string? BeginOrdinaryMotionRequest()
 {
  var request=NewOrdinaryMotionWireClient.ShouldRequest(RequestOrdinaryMotion,options?.ManualLevelEnabled==true,options?.All31CombatEnabled==true,options?.FieldAiEnabled==true,options?.PlayerHealthEnabled==true);
  return ordinaryMotionWire.Begin(request,MotionReceiveLease());
 }
 private void AdmitOrdinaryMotionJoin(NewConfiguredWorldJoinResult join)
 {
  if(join.OrdinaryMotionMode is not null&&(!OrdinaryPlayerLifeEnabled||join.OrdinaryPlayerLifeConnectionGeneration!=guideServerGeneration))throw new InvalidDataException("ordinary_motion_join_life");
  ordinaryMotionWire.AdmitJoin(MotionReceiveLease(),join.OrdinaryMotionMode,join.OrdinaryPlayerLifeConnectionGeneration??0);
 }
 private bool EnsureOrdinaryMotionActor()
 {
  if(!ordinaryMotionWire.Negotiated||!OrdinaryLifeOwnerCurrent||!OrdinaryLifeWorldCurrent||!ready||travelSent||hero is null||map is null||map.UsesExperimentalPointRoad||position is not{} p||mountedEpoch!=p.MapEpoch)return false;
  if(OrdinaryPlayerLifeHeroDead){RetireOrdinaryMotionEntry();return false;}
  var owner=ordinaryMotionWire.BindEntry(MotionReceiveLease(),p.ClientMapId,p.MapEpoch,p.Revision,hero,true,true);
  if(owner is not null)
  {
   ordinaryMotionActor=hero;hero.ConfigureAuthoritativeMotion(owner,p.Revision,p.X,p.Z,(float)NewConfiguredWorldContract.Speed);
   hero.UpdateAuthoritativeState(p.Revision,p.X,p.Z,map.RenderConfiguredActorPosition(p.X,p.Z),false,false);
  }
  return ReferenceEquals(ordinaryMotionActor,hero)&&ordinaryMotionWire.Owner is not null;
 }
 private bool ApplyOrdinaryMotionPosition(NewConfiguredWorldPosition p,bool moving)
 {
  if(!EnsureOrdinaryMotionActor())return false;
  hero!.UpdateAuthoritativeState(p.Revision,p.X,p.Z,map!.RenderConfiguredActorPosition(p.X,p.Z),moving,PlayerHealthHeroDead);
  return true;
 }
 private void ReceiveMotionInventoryOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewConfiguredOrdinaryMotionTransport.Frame){ReceiveTrainingEquipmentOrOther(captured,packet);return;}
  var receive=new NewMotionReceiveLease(captured.Transport,captured.LocalGeneration,captured.ReceiveGeneration);
  if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||!connection.Connected||!connection.IsReceiveGeneration(captured.ReceiveGeneration)||!ordinaryMotionWire.Matches(receive))return;
  EnsureOrdinaryMotionActor();
  var disposition=ordinaryMotionWire.Decode(receive,packet.Payload,out var frame);
  if(disposition!=NewMotionDispatch.Frame)return;
  if(ordinaryMotionActor is null||!GodotObject.IsInstanceValid(ordinaryMotionActor))throw new InvalidDataException("ordinary_motion_actor_missing");
  var admitted=ordinaryMotionActor.AcceptAuthoritativeMotion(frame!);
  if(admitted is not (NewMotionAdmission.Accepted or NewMotionAdmission.AwaitingPosition or NewMotionAdmission.Duplicate))throw new InvalidDataException("ordinary_motion_actor_"+admitted);
 }
 private void TickOrdinaryMotion()
 {
  if(!connection.Connected||exiting||ordinaryMotionWire.Negotiated&&!ordinaryMotionWire.Matches(MotionReceiveLease())){RetireOrdinaryMotionSession();return;}
  if(OrdinaryPlayerLifeHeroDead){RetireOrdinaryMotionEntry();return;}
  EnsureOrdinaryMotionActor();TickConfirmedSamples();
 }
 private void RetireOrdinaryMotionEntry()
 {
  RetireConfirmedSamples();
  if(ordinaryMotionActor is{} old&&GodotObject.IsInstanceValid(old)&&!old.IsQueuedForDeletion())old.RetireAuthoritativeMotion();
  ordinaryMotionActor=null;ordinaryMotionWire.RetireEntry();
 }
 private void RetireOrdinaryMotionSession(){RetireOrdinaryMotionEntry();ordinaryMotionWire.RetireSession();}
}
